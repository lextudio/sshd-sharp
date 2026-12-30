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
namespace SshdSharp.Common.Kex;

using Sharpen;
using BuiltinDigests = SshdSharp.Common.Digest.BuiltinDigests;
using Digest = SshdSharp.Common.Digest.Digest;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class BuiltinDHFactories : Sharpen.Enum, DHFactory {
	internal sealed class BuiltinDHFactories_1 : BuiltinDHFactories {
		internal BuiltinDHFactories_1(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha1, new BigInteger(DHGroupData.GetP1()), new BigInteger(DHGroupData.GetG()));
		}

		// see https://tools.ietf.org/html/rfc4253#page-23
		public override bool IsSupported() {
			return SecurityUtils.IsDHOakelyGroupSupported(1024) && BuiltinDigests.sha1.IsSupported();
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinDHFactories dhg1 = (BuiltinDHFactories)new BuiltinDHFactories_1(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP1_SHA1).Init("dhg1", 0);

	internal sealed class BuiltinDHFactories_2 : BuiltinDHFactories {
		internal BuiltinDHFactories_2(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha1, new BigInteger(DHGroupData.GetP14()), new BigInteger(DHGroupData.GetG()));
		}

		// see https://tools.ietf.org/html/rfc4253#page-23
		public override bool IsSupported() {
			return SecurityUtils.IsDHOakelyGroupSupported(2048) && BuiltinDigests.sha1.IsSupported();
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinDHFactories dhg14 = (BuiltinDHFactories)new BuiltinDHFactories_2(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP14_SHA1).Init("dhg14", 1);

	internal sealed class BuiltinDHFactories_3 : BuiltinDHFactories {
		internal BuiltinDHFactories_3(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha256, new BigInteger(DHGroupData.GetP14()), new BigInteger(DHGroupData.GetG()));
		}

		// see https://tools.ietf.org/html/rfc4253#page-23
		public override bool IsSupported() {
			return SecurityUtils.IsDHOakelyGroupSupported(2048) && BuiltinDigests.sha256.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories dhg14_256 = (BuiltinDHFactories)new BuiltinDHFactories_3(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP14_SHA256).Init("dhg14_256", 2);

	internal sealed class BuiltinDHFactories_4 : BuiltinDHFactories {
		internal BuiltinDHFactories_4(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha512, new BigInteger(DHGroupData.GetP15()), new BigInteger(DHGroupData.GetG()));
		}

		// see https://tools.ietf.org/html/rfc4253#page-23
		public override bool IsSupported() {
			return SecurityUtils.IsDHOakelyGroupSupported(3072) && BuiltinDigests.sha512.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories dhg15_512 = (BuiltinDHFactories)new BuiltinDHFactories_4(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP15_SHA512).Init("dhg15_512", 3);

	internal sealed class BuiltinDHFactories_5 : BuiltinDHFactories {
		internal BuiltinDHFactories_5(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha512, new BigInteger(DHGroupData.GetP16()), new BigInteger(DHGroupData.GetG()));
		}

		// see https://tools.ietf.org/html/rfc4253#page-23
		public override bool IsSupported() {
			return SecurityUtils.IsDHOakelyGroupSupported(4096) && BuiltinDigests.sha512.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories dhg16_512 = (BuiltinDHFactories)new BuiltinDHFactories_5(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP16_SHA512).Init("dhg16_512", 4);

	internal sealed class BuiltinDHFactories_6 : BuiltinDHFactories {
		internal BuiltinDHFactories_6(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha512, new BigInteger(DHGroupData.GetP17()), new BigInteger(DHGroupData.GetG()));
		}

		// see https://tools.ietf.org/html/rfc4253#page-23
		public override bool IsSupported() {
			return SecurityUtils.IsDHOakelyGroupSupported(6144) && BuiltinDigests.sha512.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories dhg17_512 = (BuiltinDHFactories)new BuiltinDHFactories_6(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP17_SHA512).Init("dhg17_512", 5);

	internal sealed class BuiltinDHFactories_7 : BuiltinDHFactories {
		internal BuiltinDHFactories_7(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha512, new BigInteger(DHGroupData.GetP18()), new BigInteger(DHGroupData.GetG()));
		}

		// see https://tools.ietf.org/html/rfc4253#page-23
		public override bool IsSupported() {
			return SecurityUtils.IsDHOakelyGroupSupported(8192) && BuiltinDigests.sha512.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories dhg18_512 = (BuiltinDHFactories)new BuiltinDHFactories_7(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP18_SHA512).Init("dhg18_512", 6);

	internal sealed class BuiltinDHFactories_8 : BuiltinDHFactories {
		internal BuiltinDHFactories_8(string base0_) : base(base0_) {
		}

		public override DHG Create(params object[] @params) {
			if ((GenericUtils.Length<object>(@params) != 2) || (!(@params[0] is BigInteger)) || (!(@params[1] is BigInteger))) {
				throw new System.ArgumentException("Bad parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha1, (BigInteger)@params[0], (BigInteger)@params[1]);
		}

		public override bool IsGroupExchange() {
			return true;
		}

		public override bool IsSupported() {
			// avoid "Prime size must be multiple of 64, and can only range from 512 to 2048
			// (inclusive)"
			return SecurityUtils.IsDHGroupExchangeSupported() && BuiltinDigests.sha1.IsSupported();
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinDHFactories dhgex = (BuiltinDHFactories)new BuiltinDHFactories_8(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP_EXCHANGE_SHA1).Init("dhgex", 7);

	internal sealed class BuiltinDHFactories_9 : BuiltinDHFactories {
		internal BuiltinDHFactories_9(string base0_) : base(base0_) {
		}

		public override AbstractDH Create(params object[] @params) {
			if ((GenericUtils.Length<object>(@params) != 2) || (!(@params[0] is BigInteger)) || (!(@params[1] is BigInteger))) {
				throw new System.ArgumentException("Bad parameters for " + GetName());
			}
			return new DHG(BuiltinDigests.sha256, (BigInteger)@params[0], (BigInteger)@params[1]);
		}

		public override bool IsSupported() {
			// avoid "Prime size must be multiple of 64, and can only range from 512 to 2048
			// (inclusive)"
			return SecurityUtils.IsDHGroupExchangeSupported() && BuiltinDigests.sha256.IsSupported();
		}

		public override bool IsGroupExchange() {
			return true;
		}
	}

	public static readonly BuiltinDHFactories dhgex256 = (BuiltinDHFactories)new BuiltinDHFactories_9(BuiltinDHFactories.Constants.DIFFIE_HELLMAN_GROUP_EXCHANGE_SHA256).Init("dhgex256", 8);

	internal sealed class BuiltinDHFactories_10 : BuiltinDHFactories {
		internal BuiltinDHFactories_10(string base0_) : base(base0_) {
		}

		public override ECDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new ECDH(ECCurves.nistp256);
		}

		public override bool IsSupported() {
			return ECCurves.nistp256.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories ecdhp256 = (BuiltinDHFactories)new BuiltinDHFactories_10(BuiltinDHFactories.Constants.ECDH_SHA2_NISTP256).Init("ecdhp256", 9);

	internal sealed class BuiltinDHFactories_11 : BuiltinDHFactories {
		internal BuiltinDHFactories_11(string base0_) : base(base0_) {
		}

		public override ECDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new ECDH(ECCurves.nistp384);
		}

		public override bool IsSupported() {
			return ECCurves.nistp384.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories ecdhp384 = (BuiltinDHFactories)new BuiltinDHFactories_11(BuiltinDHFactories.Constants.ECDH_SHA2_NISTP384).Init("ecdhp384", 10);

	internal sealed class BuiltinDHFactories_12 : BuiltinDHFactories {
		internal BuiltinDHFactories_12(string base0_) : base(base0_) {
		}

		public override ECDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new ECDH(ECCurves.nistp521);
		}

		public override bool IsSupported() {
			return ECCurves.nistp521.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories ecdhp521 = (BuiltinDHFactories)new BuiltinDHFactories_12(BuiltinDHFactories.Constants.ECDH_SHA2_NISTP521).Init("ecdhp521", 11);

	internal sealed class BuiltinDHFactories_13 : BuiltinDHFactories {
		internal BuiltinDHFactories_13(string base0_) : base(base0_) {
		}

		internal sealed class XDH_14 : XDH {
			internal XDH_14(BuiltinDHFactories_13 outer_, MontgomeryCurve base0_, bool base1_) : base(base0_, base1_) {
				this.outer_ = outer_;
			}

			public override Digest GetHash() {
				return BuiltinDigests.sha256.Create();
			}

			internal readonly BuiltinDHFactories_13 outer_;
		}

		public override XDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new XDH_14(this, MontgomeryCurve.x25519, false);
		}

		public override bool IsSupported() {
			return MontgomeryCurve.x25519.IsSupported() && BuiltinDigests.sha256.IsSupported();
		}
	}

	/*
	 * @see <a href="https://www.rfc-editor.org/info/rfc8731">RFC 8731</a>
	 */
	public static readonly BuiltinDHFactories curve25519 = (BuiltinDHFactories)new BuiltinDHFactories_13(BuiltinDHFactories.Constants.CURVE25519_SHA256).Init("curve25519", 12);

	internal sealed class BuiltinDHFactories_15 : BuiltinDHFactories {
		internal BuiltinDHFactories_15(string base0_) : base(base0_) {
		}

		public override AbstractDH Create(params object[] @params) {
			return curve25519.Create(@params);
		}

		public override bool IsSupported() {
			return curve25519.IsSupported();
		}
	}

	public static readonly BuiltinDHFactories curve25519_libssh = (BuiltinDHFactories)new BuiltinDHFactories_15(BuiltinDHFactories.Constants.CURVE25519_SHA256_LIBSSH).Init("curve25519_libssh", 13);

	internal sealed class BuiltinDHFactories_16 : BuiltinDHFactories {
		internal BuiltinDHFactories_16(string base0_) : base(base0_) {
		}

		internal sealed class XDH_17 : XDH {
			internal XDH_17(BuiltinDHFactories_16 outer_, MontgomeryCurve base0_, bool base1_) : base(base0_, base1_) {
				this.outer_ = outer_;
			}

			public override Digest GetHash() {
				return BuiltinDigests.sha512.Create();
			}

			internal readonly BuiltinDHFactories_16 outer_;
		}

		public override XDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new XDH_17(this, MontgomeryCurve.x448, false);
		}

		public override bool IsSupported() {
			return MontgomeryCurve.x448.IsSupported() && BuiltinDigests.sha512.IsSupported();
		}
	}

	/*
	 * @see <a href="https://www.rfc-editor.org/info/rfc8731">RFC 8731</a>
	 */
	public static readonly BuiltinDHFactories curve448 = (BuiltinDHFactories)new BuiltinDHFactories_16(BuiltinDHFactories.Constants.CURVE448_SHA512).Init("curve448", 14);

	internal sealed class BuiltinDHFactories_18 : BuiltinDHFactories {
		internal BuiltinDHFactories_18(string base0_) : base(base0_) {
		}

		internal sealed class XDH_19 : XDH {
			internal XDH_19(BuiltinDHFactories_18 outer_, MontgomeryCurve base0_, bool base1_) : base(base0_, base1_) {
				this.outer_ = outer_;
			}

			public override KeyEncapsulationMethod GetKeyEncapsulation() {
				return BuiltinKEM.mlkem768;
			}

			public override Digest GetHash() {
				return BuiltinDigests.sha256.Create();
			}

			internal readonly BuiltinDHFactories_18 outer_;
		}

		public override XDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new XDH_19(this, MontgomeryCurve.x25519, true);
		}

		public override bool IsSupported() {
			return MontgomeryCurve.x25519.IsSupported() && BuiltinDigests.sha256.IsSupported() && BuiltinKEM.mlkem768.IsSupported();
		}
	}

	/*
	 * @see <a href= "https://datatracker.ietf.org/doc/html/draft-kampanakis-curdle-ssh-pq-ke-04">PQ/T Hybrid Key
	 *      Exchange in SSH</a>
	 */
	public static readonly BuiltinDHFactories mlkem768x25519 = (BuiltinDHFactories)new BuiltinDHFactories_18(BuiltinDHFactories.Constants.MLKEM768_25519_SHA256).Init("mlkem768x25519", 15);

	internal sealed class BuiltinDHFactories_20 : BuiltinDHFactories {
		internal BuiltinDHFactories_20(string base0_) : base(base0_) {
		}

		internal sealed class ECDH_21 : ECDH {
			internal ECDH_21(BuiltinDHFactories_20 outer_, ECCurves base0_, bool base1_) : base(base0_, base1_) {
				this.outer_ = outer_;
			}

			public override KeyEncapsulationMethod GetKeyEncapsulation() {
				return BuiltinKEM.mlkem768;
			}

			internal readonly BuiltinDHFactories_20 outer_;
		}

		public override ECDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new ECDH_21(this, ECCurves.nistp256, true);
		}

		public override bool IsSupported() {
			return ECCurves.nistp256.IsSupported() && BuiltinKEM.mlkem768.IsSupported();
		}
	}

	/*
	 * @see <a href= "https://datatracker.ietf.org/doc/html/draft-kampanakis-curdle-ssh-pq-ke-04">PQ/T Hybrid Key
	 *      Exchange in SSH</a>
	 */
	public static readonly BuiltinDHFactories mlkem768nistp256 = (BuiltinDHFactories)new BuiltinDHFactories_20(BuiltinDHFactories.Constants.MLKEM768_NISTP256_SHA256).Init("mlkem768nistp256", 16);

	internal sealed class BuiltinDHFactories_22 : BuiltinDHFactories {
		internal BuiltinDHFactories_22(string base0_) : base(base0_) {
		}

		internal sealed class ECDH_23 : ECDH {
			internal ECDH_23(BuiltinDHFactories_22 outer_, ECCurves base0_, bool base1_) : base(base0_, base1_) {
				this.outer_ = outer_;
			}

			public override KeyEncapsulationMethod GetKeyEncapsulation() {
				return BuiltinKEM.mlkem1024;
			}

			internal readonly BuiltinDHFactories_22 outer_;
		}

		public override ECDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new ECDH_23(this, ECCurves.nistp384, true);
		}

		public override bool IsSupported() {
			return ECCurves.nistp384.IsSupported() && BuiltinKEM.mlkem1024.IsSupported();
		}
	}

	/*
	 * @see <a href= "https://datatracker.ietf.org/doc/html/draft-kampanakis-curdle-ssh-pq-ke-04">PQ/T Hybrid Key
	 *      Exchange in SSH</a>
	 */
	public static readonly BuiltinDHFactories mlkem1024nistp384 = (BuiltinDHFactories)new BuiltinDHFactories_22(BuiltinDHFactories.Constants.MLKEM1024_NISTP384_SHA384).Init("mlkem1024nistp384", 17);

	internal sealed class BuiltinDHFactories_24 : BuiltinDHFactories {
		internal BuiltinDHFactories_24(string base0_) : base(base0_) {
		}

		internal sealed class XDH_25 : XDH {
			internal XDH_25(BuiltinDHFactories_24 outer_, MontgomeryCurve base0_, bool base1_) : base(base0_, base1_) {
				this.outer_ = outer_;
			}

			public override KeyEncapsulationMethod GetKeyEncapsulation() {
				return BuiltinKEM.sntrup761;
			}

			public override Digest GetHash() {
				return BuiltinDigests.sha512.Create();
			}

			internal readonly BuiltinDHFactories_24 outer_;
		}

		public override XDH Create(params object[] @params) {
			if (!GenericUtils.IsEmpty<object>(@params)) {
				throw new System.ArgumentException("No accepted parameters for " + GetName());
			}
			return new XDH_25(this, MontgomeryCurve.x25519, true);
		}

		public override bool IsSupported() {
			return MontgomeryCurve.x25519.IsSupported() && BuiltinDigests.sha512.IsSupported() && BuiltinKEM.sntrup761.IsSupported();
		}
	}

	/*
	 * @see <a href=
	 *      "https://www.ietf.org/archive/id/draft-josefsson-ntruprime-ssh-02.html">draft-josefsson-ntruprime-ssh-02.html</a>
	 */
	public static readonly BuiltinDHFactories sntrup761x25519 = (BuiltinDHFactories)new BuiltinDHFactories_24(BuiltinDHFactories.Constants.SNTRUP761_25519_SHA512).Init("sntrup761x25519", 18);

	internal sealed class BuiltinDHFactories_26 : BuiltinDHFactories {
		internal BuiltinDHFactories_26(string base0_) : base(base0_) {
		}

		public override AbstractDH Create(params object[] @params) {
			return sntrup761x25519.Create(@params);
		}

		public override bool IsSupported() {
			return sntrup761x25519.IsSupported();
		}
	}

	/*
	 * @see <a href=
	 *      "https://www.ietf.org/archive/id/draft-josefsson-ntruprime-ssh-02.html">draft-josefsson-ntruprime-ssh-02.html</a>
	 */
	public static readonly BuiltinDHFactories sntrup761x25519_openssh = (BuiltinDHFactories)new BuiltinDHFactories_26(BuiltinDHFactories.Constants.SNTRUP761_25519_SHA512_OPENSSH).Init("sntrup761x25519_openssh", 19);

	private static readonly BuiltinDHFactories[] values_ = { dhg1, dhg14, dhg14_256, dhg15_512, dhg16_512, dhg17_512, dhg18_512, dhgex, dhgex256, ecdhp256, ecdhp384, ecdhp521, curve25519, curve25519_libssh, curve448, mlkem768x25519, mlkem768nistp256, mlkem1024nistp384, sntrup761x25519, sntrup761x25519_openssh };

	public static BuiltinDHFactories[] Values() {
		return (BuiltinDHFactories[])values_.Clone();
	}

	public static BuiltinDHFactories ValueOf(string name) {
		return (BuiltinDHFactories)Sharpen.Enum.ValueOf(typeof(BuiltinDHFactories), name);
	}

	public static readonly Set<BuiltinDHFactories> VALUES = Collections.UnmodifiableSet<BuiltinDHFactories>(EnumSet.AllOf<BuiltinDHFactories>(typeof(BuiltinDHFactories)));

	private static readonly Map<string, DHFactory> EXTENSIONS = new TreeMap<string, DHFactory>(Strings.CASE_INSENSITIVE_ORDER);

	private readonly string factoryName;

	internal BuiltinDHFactories(string name) {
		factoryName = name;
	}

	public string GetName() {
		return factoryName;
	}

	public virtual bool IsSupported() {
		return true;
	}

	public sealed override string ToString() {
		return GetName();
	}

	/*
	 * Registered a {@link org.apache.sshd.common.NamedFactory} to be available besides the built-in ones when parsing
	 * configuration
	 *
	 * @param  extension                The factory to register
	 * @throws IllegalArgumentException if factory instance is {@code null}, or overrides a built-in one or overrides
	 *                                  another registered factory with the same name (case <U>insensitive</U>).
	 */
	public static void RegisterExtension(DHFactory extension) {
		string name = Objects.RequireNonNull<DHFactory>(extension, "No extension provided").GetName();
		ValidateUtils.CheckTrue(FromFactoryName(name) == null, "Extension overrides built-in: %s", name);
		lock (EXTENSIONS) {
			ValidateUtils.CheckTrue(!EXTENSIONS.ContainsKey(name), "Extension overrides existing: %s", name);
			EXTENSIONS.Put(name, extension);
		}
	}

	/*
	 * @return A {@link NavigableSet} of the currently registered extensions, sorted according to the factory name (case
	 *         <U>insensitive</U>)
	 */
	public static NavigableSet<DHFactory> GetRegisteredExtensions() {
		lock (EXTENSIONS) {
			return GenericUtils.AsSortedSet<DHFactory>(NamedResource.BY_NAME_COMPARATOR, EXTENSIONS.Values());
		}
	}

	/*
	 * Unregisters specified extension
	 *
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The registered extension - {@code null} if not found
	 */
	public static DHFactory UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Remove(name);
		}
	}

	/*
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The matching {@link BuiltinDHFactories} (case <U>insensitive</U>) or {@code null} if no match found
	 */
	public static BuiltinDHFactories FromFactoryName(string name) {
		return NamedResource.FindByName<BuiltinDHFactories>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	public virtual bool IsGroupExchange() {
		return false;
	}

	/*
	 * @param  dhList A comma-separated list of ciphers' names - ignored if {@code null}/empty
	 * @return        A {@link ParseResult} of all the {@link DHFactory}-ies whose name appears in the string and
	 *                represent a built-in value. Any unknown name is <U>ignored</U>. The order of the returned result
	 *                is the same as the original order - bar the unknown ones. <B>Note:</B> it is up to caller to
	 *                ensure that the list does not contain duplicates
	 */
	public static BuiltinDHFactories.ParseResult ParseDHFactoriesList(string dhList) {
		return ParseDHFactoriesList(GenericUtils.Split(dhList, ','));
	}

	public static BuiltinDHFactories.ParseResult ParseDHFactoriesList(params string[] dhList) {
		return ParseDHFactoriesList(GenericUtils.IsEmpty<object>((object[])dhList) ? Collections.EmptyList<string>() : Arrays.AsList<string>(dhList));
	}

	public static BuiltinDHFactories.ParseResult ParseDHFactoriesList(Collection<string> dhList) {
		if (GenericUtils.IsEmpty(dhList)) {
			return BuiltinDHFactories.ParseResult.EMPTY;
		}
		List<DHFactory> factories = new ArrayList<DHFactory>(dhList.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in dhList) {
			DHFactory f = ResolveFactory(name);
			if (f != null) {
				factories.Add(f);
			}
			else {
				// replace the (unmodifiable) empty list with a real one
				if (unknown.IsEmpty()) {
					unknown = new ArrayList<string>();
				}
				unknown.Add(name);
			}
		}
		return new BuiltinDHFactories.ParseResult(factories, unknown);
	}

	/*
	 * @param  name The factory name
	 * @return      The factory or {@code null} if it is neither a built-in one or a registered extension
	 */
	public static DHFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		DHFactory s = FromFactoryName(name);
		if (s != null) {
			return s;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Get(name);
		}
	}

	/*
	 * Represents the result of {@link BuiltinDHFactories#parseDHFactoriesList(String)}
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public sealed class ParseResult : global::SshdSharp.Common.Config.NamedResourceListParseResult<DHFactory> {
		public static readonly BuiltinDHFactories.ParseResult EMPTY = new BuiltinDHFactories.ParseResult(Collections.EmptyList<DHFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<DHFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}

		public List<DHFactory> GetParsedFactories() {
			return GetParsedResources();
		}

		public List<string> GetUnsupportedFactories() {
			return GetUnsupportedResources();
		}
	}

	public sealed class Constants {
		public const string DIFFIE_HELLMAN_GROUP1_SHA1 = "diffie-hellman-group1-sha1";

		public const string DIFFIE_HELLMAN_GROUP14_SHA1 = "diffie-hellman-group14-sha1";

		public const string DIFFIE_HELLMAN_GROUP14_SHA256 = "diffie-hellman-group14-sha256";

		public const string DIFFIE_HELLMAN_GROUP15_SHA512 = "diffie-hellman-group15-sha512";

		public const string DIFFIE_HELLMAN_GROUP16_SHA512 = "diffie-hellman-group16-sha512";

		public const string DIFFIE_HELLMAN_GROUP17_SHA512 = "diffie-hellman-group17-sha512";

		public const string DIFFIE_HELLMAN_GROUP18_SHA512 = "diffie-hellman-group18-sha512";

		public const string DIFFIE_HELLMAN_GROUP_EXCHANGE_SHA1 = "diffie-hellman-group-exchange-sha1";

		public const string DIFFIE_HELLMAN_GROUP_EXCHANGE_SHA256 = "diffie-hellman-group-exchange-sha256";

		public const string ECDH_SHA2_NISTP256 = "ecdh-sha2-nistp256";

		public const string ECDH_SHA2_NISTP384 = "ecdh-sha2-nistp384";

		public const string ECDH_SHA2_NISTP521 = "ecdh-sha2-nistp521";

		public const string CURVE25519_SHA256 = "curve25519-sha256";

		public const string CURVE25519_SHA256_LIBSSH = "curve25519-sha256@libssh.org";

		public const string CURVE448_SHA512 = "curve448-sha512";

		public const string MLKEM768_25519_SHA256 = "mlkem768x25519-sha256";

		public const string MLKEM768_NISTP256_SHA256 = "mlkem768nistp256-sha256";

		public const string MLKEM1024_NISTP384_SHA384 = "mlkem1024nistp384-sha384";

		public const string SNTRUP761_25519_SHA512 = "sntrup761x25519-sha512";

		public const string SNTRUP761_25519_SHA512_OPENSSH = "sntrup761x25519-sha512@openssh.com";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	public abstract AbstractDH Create(object[] a0);
}
