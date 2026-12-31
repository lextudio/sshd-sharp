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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IDigest = SshdSharp.Common.Digest.IDigest;
using IDigestFactory = SshdSharp.Common.Digest.IDigestFactory;
using IKeySizeIndicator = SshdSharp.Common.Keyprovider.IKeySizeIndicator;
using IKeyTypeIndicator = SshdSharp.Common.Keyprovider.IKeyTypeIndicator;
using INamedResource = SshdSharp.Common.INamedResource;
using IOptionalFeature = SshdSharp.Common.IOptionalFeature;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Utilities for working with elliptic curves.</summary>
public class ECCurves : Sharpen.Enum, IKeyTypeIndicator, IKeySizeIndicator, INamedResource, IOptionalFeature {
	// See RFC 5656: https://datatracker.ietf.org/doc/html/rfc5656#section-10.1
	public static readonly ECCurves nistp256 = (ECCurves)new ECCurves(ECCurves.Constants.Nistp256, "secp256r1", new int[] { 1, 2, 840, 10045, 3, 1, 7 }, 32, BuiltinDigests.sha256).Init("nistp256", 0);

	public static readonly ECCurves nistp384 = (ECCurves)new ECCurves(ECCurves.Constants.Nistp384, "secp384r1", new int[] { 1, 3, 132, 0, 34 }, 48, BuiltinDigests.sha384).Init("nistp384", 1);

	public static readonly ECCurves nistp521 = (ECCurves)new ECCurves(ECCurves.Constants.Nistp521, "secp521r1", new int[] { 1, 3, 132, 0, 35 }, 66, BuiltinDigests.sha512).Init("nistp521", 2);

	private static readonly ECCurves[] values_ = { nistp256, nistp384, nistp521 };

	public static ECCurves[] Values() {
		return (ECCurves[])values_.Clone();
	}

	public static ECCurves ValueOf(string name) {
		return (ECCurves)Sharpen.Enum.ValueOf(typeof(ECCurves), name);
	}

	/// <summary>A <c>Set</c> of all the known curves</summary>
	public static readonly Set<ECCurves> VALUES = Collections.UnmodifiableSet<ECCurves>(EnumSet.AllOf<ECCurves>(typeof(ECCurves)));

	/// <summary>A <c>Set</c> of all the known curves names</summary>
	[Sharpen.JavaName("NAMES")] public static readonly NavigableSet<string> Names = Collections.UnmodifiableNavigableSet<string>(GenericUtils.MapSort<ECCurves, string>(VALUES, new FunctionLambda<ECCurves, string>((a0_) => a0_.Name), Strings.CASE_INSENSITIVE_ORDER));

	/// <summary>A <c>Set</c> of all the known curves key types</summary>
	[Sharpen.JavaName("KEY_TYPES")] public static readonly NavigableSet<string> KeyTypes = Collections.UnmodifiableNavigableSet<string>(GenericUtils.MapSort<ECCurves, string>(VALUES, new FunctionLambda<ECCurves, string>((a0_) => a0_.KeyType), Strings.CASE_INSENSITIVE_ORDER));

	[Sharpen.JavaName("BY_KEY_SIZE")] public static readonly Comparator<ECCurves> ByKeySize = new ComparatorLambda<ECCurves>((o1, o2) => {
		int k1 = (o1 == null) ? Integer.MAX_VALUE : o1.KeySize;
		int k2 = (o2 == null) ? Integer.MAX_VALUE : o2.KeySize;
		return Integer.Compare(k1, k2);
	});

	[Sharpen.JavaName("SORTED_KEY_SIZE")] public static readonly List<ECCurves> SortedKeySize = Collections.UnmodifiableList<ECCurves>(VALUES.Stream().Sorted(ByKeySize).Collect<List<ECCurves>, object>(Collectors.ToList<ECCurves>()));

	private readonly string name;

	private readonly string secName;

	private readonly string keyType;

	private readonly string oidString;

	private readonly List<int?> oidValue;

	private ECParameterSpec @params;

	private volatile int keySize = -1;

	private readonly int numOctets;

	private readonly IDigestFactory digestFactory;

	internal ECCurves(string name, string secName, int[] oid, int numOctets, IDigestFactory digestFactory) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No curve name");
		this.secName = ValidateUtils.CheckNotNullAndNotEmpty(secName, "No SEC curve name");
		this.oidString = NumberUtils.Join('.', ValidateUtils.CheckNotNullAndNotEmpty(oid, "No OID"));
		this.oidValue = Collections.UnmodifiableList<int?>(NumberUtils.AsList(oid));
		this.keyType = ECCurves.Constants.EcdsaSha2Prefix + name;
		this.numOctets = numOctets;
		this.digestFactory = Objects.RequireNonNull<IDigestFactory>(digestFactory, "No digestFactory");
	}

	private ECParameterSpec GetParams(string secName) {
		try {
			AlgorithmParameters paramsFactory = SecurityUtils.GetAlgorithmParameters(KeyUtils.EcAlgorithm);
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
	public string Name => name;

	public string OID => oidString;

	public List<int?> OIDValue => oidValue;

	public string KeyType => keyType;

	public bool IsSupported => SecurityUtils.IsECCSupported() && digestFactory.IsSupported;

	public ECParameterSpec Parameters {
		get {
			lock (this) {
				if (@params == null) {
					@params = ValidateUtils.CheckNotNull<ECParameterSpec>(GetParams(secName), "No EC params for %s", name);
				}
				return @params;
			}
		}
	}

	public int KeySize {
		get {
			int sz = keySize;
			if (sz < 0) {
				sz = GetCurveSize(Parameters);
				keySize = sz;
			}
			return sz;
		}
	}

	/// <summary>The number of octets used to represent the point(s) for the curve</summary>
	/// <value>The number of octets used to represent the point(s) for the curve</value>
	public int NumPointOctets => numOctets;

	/// <summary>The <see cref="IDigest"/> to use when hashing the curve's parameters</summary>
	/// <value>The <see cref="IDigest"/> to use when hashing the curve's parameters</value>
	public IDigest DigestForParams => digestFactory.Create();

	/// <param name="type">The key type value - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="ECCurves"/> constant - <c>null</c> if no match found case insensitive
	/// </returns>
	public static ECCurves FromKeyType(string type) {
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			return null;
		}
		foreach (ECCurves c in VALUES) {
			if (type.EqualsIgnoreCase(c.KeyType)) {
				return c;
			}
		}
		return null;
	}

	/// <param name="name">The curve name (case insensitive - ignored if <c>null</c>/empty</param>
	/// <returns>The matching <see cref="ECCurves"/> instance - <c>null</c> if no match found</returns>
	public static ECCurves FromCurveName(string name) {
		return INamedResource.FindByName<ECCurves>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/// <param name="key">The <c>ECKey</c> - ignored if <c>null</c></param>
	/// <returns>The matching <see cref="ECCurves"/> instance - <c>null</c> if no match found</returns>
	public static ECCurves FromECKey(ECKey key) {
		return FromCurveParameters((key == null) ? null : key.GetParams());
	}

	/// <param name="params">The curve's <c>ECParameterSpec</c> - ignored if <c>null</c></param>
	/// <returns>The matching <see cref="ECCurves"/> value - <c>null</c> if no match found</returns>
	/// <seealso cref="ECCurves.GetCurveSize"/>
	/// <seealso cref="ECCurves.FromCurveSize"/>
	public static ECCurves FromCurveParameters(ECParameterSpec @params) {
		if (@params == null) {
			return null;
		}
		else {
			return FromCurveSize(GetCurveSize(@params));
		}
	}

	/// <param name="keySize">The key size (in bits)</param>
	/// <returns>The matching <see cref="ECCurves"/> value - <c>null</c> if no match found</returns>
	public static ECCurves FromCurveSize(int keySize) {
		if (keySize <= 0) {
			return null;
		}
		foreach (ECCurves c in VALUES) {
			if (keySize == c.KeySize) {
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
			List<int?> v = c.OIDValue;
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
			if (oid.EqualsIgnoreCase(c.OID)) {
				return c;
			}
		}
		return null;
	}

	/// <param name="params">The curve's <c>ECParameterSpec</c></param>
	/// <returns>The curve's key size in bits</returns>
	/// <exception cref="System.ArgumentException">if invalid parameters provided</exception>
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

	/// <summary>
	/// Converts the given octet string (defined by ASN.1 specifications) to a <c>BigInteger</c> As octet strings always
	/// represent positive integers, a zero-byte is prepended to the given array if necessary (if is MSB equal to 1),
	/// then this is converted to BigInteger The conversion is defined in the Section 2.3.8
	/// </summary>
	/// <param name="octets">- octet string bytes to be converted</param>
	/// <returns>The <c>BigInteger</c> representation of the octet string</returns>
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
		/// <summary>Standard prefix of NISTP key types when encoded</summary>
		[Sharpen.JavaName("ECDSA_SHA2_PREFIX")] public const string EcdsaSha2Prefix = "ecdsa-sha2-";

		[Sharpen.JavaName("NISTP256")] public const string Nistp256 = "nistp256";

		[Sharpen.JavaName("NISTP384")] public const string Nistp384 = "nistp384";

		[Sharpen.JavaName("NISTP521")] public const string Nistp521 = "nistp521";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <summary>The various <c>ECPoint</c> representation compression indicators</summary>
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
		[Sharpen.JavaName("VARIANT2")] public static readonly ECPointCompression Variant2 = (ECPointCompression)new ECPointCompression_1(unchecked((byte)(0x02))).Init("VARIANT2", 0);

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

		[Sharpen.JavaName("VARIANT3")] public static readonly ECPointCompression Variant3 = (ECPointCompression)new ECPointCompression_2(unchecked((byte)(0x03))).Init("VARIANT3", 1);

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
				int numElements = curve.NumPointOctets;
				global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeInt(s, 1 + 2 * numElements);
				s.Write((sbyte)IndicatorValue);
				WriteCoordinate(s, "X", p.GetAffineX(), numElements);
				WriteCoordinate(s, "Y", p.GetAffineY(), numElements);
			}
		}

		[Sharpen.JavaName("UNCOMPRESSED")] public static readonly ECPointCompression Uncompressed = (ECPointCompression)new ECPointCompression_3(unchecked((byte)(0x04))).Init("UNCOMPRESSED", 2);

		private static readonly ECPointCompression[] values_ = { Variant2, Variant3, Uncompressed };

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

		public byte IndicatorValue => indicatorValue;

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
				if (value == (sbyte)c.IndicatorValue) {
					return c;
				}
			}
			return null;
		}
	}
}
