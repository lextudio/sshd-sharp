/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements. See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership. The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License. You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied. See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
namespace SshdSharp.Common.Cipher;

using Sharpen;
using BuiltinDigests = SshdSharp.Common.Digest.BuiltinDigests;
using Digest = SshdSharp.Common.Digest.Digest;
using DigestFactory = SshdSharp.Common.Digest.DigestFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeySizeIndicator = SshdSharp.Common.Keyprovider.KeySizeIndicator;
using KeyTypeIndicator = SshdSharp.Common.Keyprovider.KeyTypeIndicator;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using OptionalFeature = SshdSharp.Common.OptionalFeature;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Utilities for working with elliptic curves.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ECCurves : Sharpen.Enum, KeyTypeIndicator, KeySizeIndicator, NamedResource, OptionalFeature {
	// See RFC 5656: https://datatracker.ietf.org/doc/html/rfc5656#section-10.1
	public static readonly ECCurves nistp256 = (ECCurves)new ECCurves(ECCurves.Constants.NISTP256, "secp256r1", new int[] { 1, 2, 840, 10045, 3, 1, 7 }, 32, BuiltinDigests.sha256).Init("nistp256", 0);

	public static readonly ECCurves nistp384 = (ECCurves)new ECCurves(ECCurves.Constants.NISTP384, "secp384r1", new int[] { 1, 3, 132, 0, 34 }, 48, BuiltinDigests.sha384).Init("nistp384", 1);

	public static readonly ECCurves nistp521 = (ECCurves)new ECCurves(ECCurves.Constants.NISTP521, "secp521r1", new int[] { 1, 3, 132, 0, 35 }, 66, BuiltinDigests.sha512).Init("nistp521", 2);

	private static readonly ECCurves[] values_ = { nistp256, nistp384, nistp521 };

	public static ECCurves[] Values() {
		return (ECCurves[])values_.Clone();
	}

	public static ECCurves ValueOf(string name) {
		return (ECCurves)Sharpen.Enum.ValueOf(typeof(ECCurves), name);
	}

	/*
	 * A {@link Set} of all the known curves
	 */
	public static readonly Set<ECCurves> VALUES = Collections.UnmodifiableSet<ECCurves>(EnumSet.AllOf<ECCurves>(typeof(ECCurves)));

	/*
	 * A {@link Set} of all the known curves names
	 */
	public static readonly NavigableSet<string> NAMES = Collections.UnmodifiableNavigableSet<string>(GenericUtils.MapSort<ECCurves, string>(VALUES, new FunctionLambda<ECCurves, string>((a0_) => a0_.GetName()), Strings.CASE_INSENSITIVE_ORDER));

	/*
	 * A {@link Set} of all the known curves key types
	 */
	public static readonly NavigableSet<string> KEY_TYPES = Collections.UnmodifiableNavigableSet<string>(GenericUtils.MapSort<ECCurves, string>(VALUES, new FunctionLambda<ECCurves, string>((a0_) => a0_.GetKeyType()), Strings.CASE_INSENSITIVE_ORDER));

	public static readonly Comparator<ECCurves> BY_KEY_SIZE = new ComparatorLambda<ECCurves>((o1, o2) => {
		int k1 = (o1 == null) ? Integer.MAX_VALUE : o1.GetKeySize();
		int k2 = (o2 == null) ? Integer.MAX_VALUE : o2.GetKeySize();
		return Integer.Compare(k1, k2);
	});

	public static readonly List<ECCurves> SORTED_KEY_SIZE = Collections.UnmodifiableList<ECCurves>(VALUES.Stream().Sorted(BY_KEY_SIZE).Collect<List<ECCurves>, object>(Collectors.ToList<ECCurves>()));

	private readonly string name;

	private readonly string secName;

	private readonly string keyType;

	private readonly string oidString;

	private readonly List<int?> oidValue;

	private ECParameterSpec @params;

	private volatile int keySize = -1;

	private readonly int numOctets;

	private readonly DigestFactory digestFactory;

	internal ECCurves(string name, string secName, int[] oid, int numOctets, DigestFactory digestFactory) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No curve name");
		this.secName = ValidateUtils.CheckNotNullAndNotEmpty(secName, "No SEC curve name");
		this.oidString = NumberUtils.Join('.', ValidateUtils.CheckNotNullAndNotEmpty(oid, "No OID"));
		this.oidValue = Collections.UnmodifiableList<int?>(NumberUtils.AsList(oid));
		this.keyType = ECCurves.Constants.ECDSA_SHA2_PREFIX + name;
		this.numOctets = numOctets;
		this.digestFactory = Objects.RequireNonNull<DigestFactory>(digestFactory, "No digestFactory");
	}

	private ECParameterSpec GetParams(string secName) {
		try {
			AlgorithmParameters paramsFactory = SecurityUtils.GetAlgorithmParameters(KeyUtils.EC_ALGORITHM);
			// Although ECGenParameterSpec exists since Java 1.5 the parameter names were documented only in Java 14
			// with JDK-8210755. But the names were available all the time and are also supported in Bouncy Castle.
			//
			// Note that the names must not be the NIST names but the SEC names.
			//
			// See also https://www.secg.org/sec2-v2.pdf for the name definitions and the exact numerical parameters.
			paramsFactory.Init(new ECGenParameterSpec(secName));
			return paramsFactory.GetParameterSpec<ECParameterSpec>(typeof(ECParameterSpec));
		}
		catch (GeneralSecurityException e) {
			return null;
		}
	}

	// The curve's standard name
	public string GetName() {
		return name;
	}

	public string GetOID() {
		return oidString;
	}

	public List<int?> GetOIDValue() {
		return oidValue;
	}

	public string GetKeyType() {
		return keyType;
	}

	public bool IsSupported() {
		return SecurityUtils.IsECCSupported() && digestFactory.IsSupported();
	}

	public ECParameterSpec GetParameters() {
		lock (this) {
			if (@params == null) {
				@params = ValidateUtils.CheckNotNull<ECParameterSpec>(GetParams(secName), "No EC params for %s", name);
			}
			return @params;
		}
	}

	public int GetKeySize() {
		int sz = keySize;
		if (sz < 0) {
			sz = GetCurveSize(GetParameters());
			keySize = sz;
		}
		return sz;
	}

	/*
	 * @return The number of octets used to represent the point(s) for the curve
	 */
	public int GetNumPointOctets() {
		return numOctets;
	}

	/*
	 * @return The {@link Digest} to use when hashing the curve's parameters
	 */
	public Digest GetDigestForParams() {
		return digestFactory.Create();
	}

	/*
	 * @param  type The key type value - ignored if {@code null}/empty
	 * @return      The matching {@link ECCurves} constant - {@code null} if no match found case <U>insensitive</U>
	 */
	public static ECCurves FromKeyType(string type) {
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			return null;
		}
		foreach (ECCurves c in VALUES) {
			if (type.EqualsIgnoreCase(c.GetKeyType())) {
				return c;
			}
		}
		return null;
	}

	/*
	 * @param  name The curve name (case <U>insensitive</U> - ignored if {@code null}/empty
	 * @return      The matching {@link ECCurves} instance - {@code null} if no match found
	 */
	public static ECCurves FromCurveName(string name) {
		return NamedResource.FindByName<ECCurves>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/*
	 * @param  key The {@link ECKey} - ignored if {@code null}
	 * @return     The matching {@link ECCurves} instance - {@code null} if no match found
	 */
	public static ECCurves FromECKey(ECKey key) {
		return FromCurveParameters((key == null) ? null : key.GetParams());
	}

	/*
	 * @param  params The curve's {@link ECParameterSpec} - ignored if {@code null}
	 * @return        The matching {@link ECCurves} value - {@code null} if no match found
	 * @see           #getCurveSize(ECParameterSpec)
	 * @see           #fromCurveSize(int)
	 */
	public static ECCurves FromCurveParameters(ECParameterSpec @params) {
		if (@params == null) {
			return null;
		}
		else {
			return FromCurveSize(GetCurveSize(@params));
		}
	}

	/*
	 * @param  keySize The key size (in bits)
	 * @return         The matching {@link ECCurves} value - {@code null} if no match found
	 */
	public static ECCurves FromCurveSize(int keySize) {
		if (keySize <= 0) {
			return null;
		}
		foreach (ECCurves c in VALUES) {
			if (keySize == c.GetKeySize()) {
				return c;
			}
		}
		return null;
	}

	public static ECCurves FromOIDValue<T0_>(List<T0_> oid) {
		if (GenericUtils.IsEmpty(oid)) {
			return null;
		}
		foreach (ECCurves c in VALUES) {
			List<int?> v = c.GetOIDValue();
			if (oid.Size() != v.Size()) {
				continue;
			}
			bool matches = true;
			for (int index = 0; index < v.Size(); index++) {
				object exp = v.Get(index);
				object act = oid.Get(index);
				if (Number.IntValue(exp) != Number.IntValue(act)) {
					matches = false;
					break;
				}
			}
			if (matches) {
				return c;
			}
		}
		return null;
	}

	public static ECCurves FromOID(string oid) {
		if (GenericUtils.IsEmpty(Strings.Chars(oid))) {
			return null;
		}
		foreach (ECCurves c in VALUES) {
			if (oid.EqualsIgnoreCase(c.GetOID())) {
				return c;
			}
		}
		return null;
	}

	/*
	 * @param  params                   The curve's {@link ECParameterSpec}
	 * @return                          The curve's key size in bits
	 * @throws IllegalArgumentException if invalid parameters provided
	 */
	public static int GetCurveSize(ECParameterSpec @params) {
		EllipticCurve curve = Objects.RequireNonNull<ECParameterSpec>(@params, "No EC params").GetCurve();
		ECField field = Objects.RequireNonNull<EllipticCurve>(curve, "No EC curve").GetField();
		return Objects.RequireNonNull<ECField>(field, "No EC field").GetFieldSize();
	}

	public static byte[] EncodeECPoint(ECPoint group, ECParameterSpec @params) {
		return EncodeECPoint(group, @params.GetCurve());
	}

	public static byte[] EncodeECPoint(ECPoint group, EllipticCurve curve) {
		// M has len 2 ceil(log_2(q)/8) + 1 ?
		int elementSize = (curve.GetField().GetFieldSize() + 7) / 8;
		byte[] m = new byte[2 * elementSize + 1];
		// Uncompressed format
		m[0] = 0x04;
		byte[] affineX = RemoveLeadingZeroes(group.GetAffineX().ToByteArray());
		JavaSystem.Arraycopy(affineX, 0, m, 1 + elementSize - affineX.Length, affineX.Length);
		byte[] affineY = RemoveLeadingZeroes(group.GetAffineY().ToByteArray());
		JavaSystem.Arraycopy(affineY, 0, m, 1 + elementSize + elementSize - affineY.Length, affineY.Length);
		return m;
	}

	private static byte[] RemoveLeadingZeroes(byte[] input) {
		if (input[0] != 0x00) {
			return input;
		}
		int pos = 1;
		while (pos < input.Length - 1 && input[pos] == 0x00) {
			pos++;
		}
		byte[] output = new byte[input.Length - pos];
		JavaSystem.Arraycopy(input, pos, output, 0, output.Length);
		return output;
	}

	/*
	 * Converts the given octet string (defined by ASN.1 specifications) to a {@link BigInteger} As octet strings always
	 * represent positive integers, a zero-byte is prepended to the given array if necessary (if is MSB equal to 1),
	 * then this is converted to BigInteger The conversion is defined in the Section 2.3.8
	 *
	 * @param  octets - octet string bytes to be converted
	 * @return        The {@link BigInteger} representation of the octet string
	 */
	public static BigInteger OctetStringToInteger(params byte[] octets) {
		if (octets == null) {
			return null;
		}
		else if (octets.Length == 0) {
			return BigInteger.ZERO;
		}
		else {
			return new BigInteger(1, octets);
		}
	}

	public static ECPoint OctetStringToEcPoint(params byte[] octets) {
		if (NumberUtils.IsEmpty(octets)) {
			return null;
		}
		int startIndex = FindFirstNonZeroIndex(octets);
		if (startIndex < 0) {
			throw new System.ArgumentException("All zeroes ECPoint N/A");
		}
		byte indicator = octets[startIndex];
		ECCurves.ECPointCompression compression = ECCurves.ECPointCompression.FromIndicatorValue((sbyte)indicator);
		if (compression == null) {
			throw new System.NotSupportedException("Unknown compression indicator value: 0x" + Integer.ToHexString(indicator & 0xFF));
		}
		// The coordinates actually start after the compression indicator
		return compression.OctetStringToEcPoint(octets, startIndex + 1, octets.Length - startIndex - 1);
	}

	private static int FindFirstNonZeroIndex(params byte[] octets) {
		if (NumberUtils.IsEmpty(octets)) {
			return -1;
		}
		for (int index = 0; index < octets.Length; index++) {
			if (octets[index] != 0) {
				return index;
			}
		}
		return -1;
		// all zeroes
	}

	public sealed class Constants {
		/*
		 * Standard prefix of NISTP key types when encoded
		 */
		public const string ECDSA_SHA2_PREFIX = "ecdsa-sha2-";

		public const string NISTP256 = "nistp256";

		public const string NISTP384 = "nistp384";

		public const string NISTP521 = "nistp521";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/*
	 * The various {@link ECPoint} representation compression indicators
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 * @see    <A HREF="https://tools.ietf.org/html/rfc5480#section-2.2">RFC-5480 - section 2.2</A>
	 */
	public abstract class ECPointCompression : Sharpen.Enum {
		internal sealed class ECPointCompression_1 : ECCurves.ECPointCompression {
			internal ECPointCompression_1(byte base0_) : base(base0_) {
			}

			public override ECPoint OctetStringToEcPoint(byte[] octets, int startIndex, int len) {
				byte[] xp = new byte[len];
				JavaSystem.Arraycopy(octets, startIndex, xp, 0, len);
				BigInteger x = ECCurves.OctetStringToInteger(xp);
				// TODO derive even Y...
				throw new System.NotSupportedException("octetStringToEcPoint(" + Name() + ")(X=" + x + ") compression support N/A");
			}
		}

		// see http://tools.ietf.org/html/draft-jivsov-ecc-compact-00
		// see
		// http://crypto.stackexchange.com/questions/8914/ecdsa-compressed-public-key-point-back-to-uncompressed-public-key-point
		public static readonly ECPointCompression VARIANT2 = (ECPointCompression)new ECPointCompression_1(unchecked((byte)(0x02))).Init("VARIANT2", 0);

		internal sealed class ECPointCompression_2 : ECCurves.ECPointCompression {
			internal ECPointCompression_2(byte base0_) : base(base0_) {
			}

			public override ECPoint OctetStringToEcPoint(byte[] octets, int startIndex, int len) {
				byte[] xp = new byte[len];
				JavaSystem.Arraycopy(octets, startIndex, xp, 0, len);
				BigInteger x = ECCurves.OctetStringToInteger(xp);
				// TODO derive odd Y...
				throw new System.NotSupportedException("octetStringToEcPoint(" + Name() + ")(X=" + x + ") compression support N/A");
			}
		}

		public static readonly ECPointCompression VARIANT3 = (ECPointCompression)new ECPointCompression_2(unchecked((byte)(0x03))).Init("VARIANT3", 1);

		internal sealed class ECPointCompression_3 : ECCurves.ECPointCompression {
			internal ECPointCompression_3(byte base0_) : base(base0_) {
			}

			public override ECPoint OctetStringToEcPoint(byte[] octets, int startIndex, int len) {
				int numElements = len / 2;
				/* x, y */
				if (len != (numElements * 2)) {
					// make sure length is not odd
					throw new System.ArgumentException("octetStringToEcPoint(" + Name() + ") " + " invalid remainder octets representation: " + " expected=" + (2 * numElements) + ", actual=" + len);
				}
				byte[] xp = new byte[numElements];
				byte[] yp = new byte[numElements];
				JavaSystem.Arraycopy(octets, startIndex, xp, 0, numElements);
				JavaSystem.Arraycopy(octets, startIndex + numElements, yp, 0, numElements);
				BigInteger x = ECCurves.OctetStringToInteger(xp);
				BigInteger y = ECCurves.OctetStringToInteger(yp);
				return new ECPoint(x, y);
			}

			public override void WriteECPoint(OutputStream s, string curveName, ECPoint p) {
				ECCurves curve = ECCurves.FromCurveName(curveName);
				if (curve == null) {
					throw new StreamCorruptedException("writeECPoint(" + Name() + ")[" + curveName + "] cannot determine octets count");
				}
				int numElements = curve.GetNumPointOctets();
				global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeInt(s, 1 + 2 * numElements);
				s.Write((sbyte)GetIndicatorValue());
				WriteCoordinate(s, "X", p.GetAffineX(), numElements);
				WriteCoordinate(s, "Y", p.GetAffineY(), numElements);
			}
		}

		public static readonly ECPointCompression UNCOMPRESSED = (ECPointCompression)new ECPointCompression_3(unchecked((byte)(0x04))).Init("UNCOMPRESSED", 2);

		private static readonly ECPointCompression[] values_ = { VARIANT2, VARIANT3, UNCOMPRESSED };

		public static ECPointCompression[] Values() {
			return (ECPointCompression[])values_.Clone();
		}

		public static ECPointCompression ValueOf(string name) {
			return (ECPointCompression)Sharpen.Enum.ValueOf(typeof(ECPointCompression), name);
		}

		public static readonly Set<ECCurves.ECPointCompression> VALUES = Collections.UnmodifiableSet<ECCurves.ECPointCompression>(EnumSet.AllOf<ECCurves.ECPointCompression>(typeof(ECCurves.ECPointCompression)));

		internal readonly byte indicatorValue;

		internal ECPointCompression(byte indicator) {
			indicatorValue = indicator;
		}

		public byte GetIndicatorValue() {
			return indicatorValue;
		}

		public abstract ECPoint OctetStringToEcPoint(byte[] octets, int startIndex, int len);

		public virtual byte[] EcPointToOctetString(string curveName, ECPoint p) {
			try {
				using (ByteArrayOutputStream baos = new ByteArrayOutputStream((2 * 66) + Long.SIZE))
				{
					WriteECPoint(baos, curveName, p);
					return baos.ToByteArray();
				}
			}
			catch (System.IO.IOException e) {
				throw new UncheckedIOException("ecPointToOctetString(" + curveName + ")" + " failed (" + e.GetType().GetSimpleName() + ")" + " to write data: " + e.Message, e);
			}
		}

		public virtual void WriteECPoint(OutputStream s, string curveName, ECPoint p) {
			if (s == null) {
				throw new System.IO.EndOfStreamException("No output stream");
			}
			throw new StreamCorruptedException("writeECPoint(" + Name() + ")[" + p + "] N/A");
		}

		protected internal virtual void WriteCoordinate(OutputStream s, string n, BigInteger v, int numElements) {
			byte[] vp = v.ToByteArray();
			int startIndex = 0;
			int vLen = vp.Length;
			if (vLen > numElements) {
				if (vp[0] == 0) {
					// skip artificial positive sign
					startIndex++;
					vLen--;
				}
			}
			if (vLen > numElements) {
				throw new StreamCorruptedException("writeCoordinate(" + Name() + ")[" + n + "]" + " value length (" + vLen + ") exceeds max. (" + numElements + ")" + " for " + v);
			}
			if (vLen < numElements) {
				byte[] tmp = new byte[numElements];
				JavaSystem.Arraycopy(vp, startIndex, tmp, numElements - vLen, vLen);
				vp = tmp;
				startIndex = 0;
				vLen = vp.Length;
			}
			s.Write(vp, startIndex, vLen);
		}

		public static ECCurves.ECPointCompression FromIndicatorValue(int value) {
			if ((value < 0) || (value > 0xFF)) {
				return null;
				// must be a byte value
			}
			foreach (ECCurves.ECPointCompression c in VALUES) {
				if (value == (sbyte)c.GetIndicatorValue()) {
					return c;
				}
			}
			return null;
		}
	}
}
