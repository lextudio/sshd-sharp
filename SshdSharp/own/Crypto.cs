using System.Linq;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.X509;
using Bc = Org.BouncyCastle.Security;
using BcInteger = Org.BouncyCastle.Math.BigInteger;

// The signatures and ciphers of java.security and javax.crypto, made by BouncyCastle.
namespace Sharpen;

internal static class BigIntegers {
	extension(BigInteger b) {
		internal BcInteger Bc => new(b.ToByteArray());
		internal static BigInteger Of(BcInteger of) => new(of.ToByteArray());
	}
}

public interface ECKey { ECParameterSpec GetParams(); }
public interface ECPublicKey : PublicKey, ECKey { ECPoint GetW(); }
public interface ECPrivateKey : PrivateKey, ECKey { BigInteger GetS(); }

public class RSAPublicKeySpec(BigInteger n, BigInteger e) : KeySpec { public BigInteger GetModulus() => n; public BigInteger GetPublicExponent() => e; }
public class RSAPrivateKeySpec(BigInteger n, BigInteger d) : KeySpec { public BigInteger GetModulus() => n; public BigInteger GetPrivateExponent() => d; }
public class RSAPrivateCrtKeySpec(BigInteger n, BigInteger e, BigInteger d, BigInteger p, BigInteger q, BigInteger dp, BigInteger dq, BigInteger inverse) : RSAPrivateKeySpec(n, d) {
	internal RsaPrivateCrtKeyParameters Key => new(n.Bc, e.Bc, d.Bc, p.Bc, q.Bc, dp.Bc, dq.Bc, inverse.Bc);
}
public class DSAPublicKeySpec(BigInteger y, BigInteger p, BigInteger q, BigInteger g) : KeySpec { internal DsaPublicKeyParameters Key => new(y.Bc, new DsaParameters(p.Bc, q.Bc, g.Bc)); }
public class DSAPrivateKeySpec(BigInteger x, BigInteger p, BigInteger q, BigInteger g) : KeySpec { internal DsaPrivateKeyParameters Key => new(x.Bc, new DsaParameters(p.Bc, q.Bc, g.Bc)); }
public class DHParameterSpec(BigInteger p, BigInteger g) : AlgorithmParameterSpec { public BigInteger GetP() => p; public BigInteger GetG() => g; }
public class DHPublicKeySpec(BigInteger y, BigInteger p, BigInteger g) : KeySpec { internal DHPublicKeyParameters Key => new(y.Bc, new DHParameters(p.Bc, g.Bc)); }
public class IvParameterSpec(byte[] iv) : AlgorithmParameterSpec { private readonly byte[] iv = (byte[])iv.Clone(); public virtual byte[] GetIV() => iv; }
public class GCMParameterSpec(int bits, byte[] iv) : AlgorithmParameterSpec { private readonly byte[] iv = (byte[])iv.Clone(); public virtual int GetTLen() => bits; public virtual byte[] GetIV() => iv; }

public interface ECField { int GetFieldSize(); }
public class EllipticCurve : ECField {
	private readonly Org.BouncyCastle.Math.EC.ECCurve of;
	internal EllipticCurve(Org.BouncyCastle.Math.EC.ECCurve of) => this.of = of;
	public virtual ECField GetField() => this;
	public virtual int GetFieldSize() => of.FieldSize;
}
public class ECPoint(BigInteger x, BigInteger y) {
	internal ECPoint(Org.BouncyCastle.Math.EC.ECPoint p) : this(BigInteger.Of(p.Normalize().AffineXCoord.ToBigInteger()), BigInteger.Of(p.Normalize().AffineYCoord.ToBigInteger())) { }
	public virtual BigInteger GetAffineX() => x;
	public virtual BigInteger GetAffineY() => y;
	public override bool Equals(object o) => o is ECPoint p && p.GetAffineX().Equals(x) && p.GetAffineY().Equals(y);
	public override int GetHashCode() => x.GetHashCode() ^ y.GetHashCode();
}
public class ECGenParameterSpec(string name) : AlgorithmParameterSpec { public virtual string GetName() => name; }
public class ECParameterSpec : AlgorithmParameterSpec {
	internal readonly ECDomainParameters of;
	internal ECParameterSpec(ECDomainParameters of) => this.of = of;
	internal static ECParameterSpec Named(string name) => ECNamedCurveTable.GetOid(name) is { } oid ? new(ECNamedDomainParameters.LookupOid(oid)) : throw new InvalidAlgorithmParameterException("Unknown curve " + name);
	private static class ECNamedCurveTable { internal static Org.BouncyCastle.Asn1.DerObjectIdentifier GetOid(string name) => Org.BouncyCastle.Asn1.X9.ECNamedCurveTable.GetOid(name); }
	public virtual EllipticCurve GetCurve() => new(of.Curve);
	public virtual ECPoint GetGenerator() => new(of.G);
	public virtual BigInteger GetOrder() => BigInteger.Of(of.N);
	public virtual int GetCofactor() => of.H.IntValue;
}
public class ECPublicKeySpec(ECPoint w, ECParameterSpec p) : KeySpec { internal ECPublicKeyParameters Key => new("EC", p.of.Curve.CreatePoint(w.GetAffineX().Bc, w.GetAffineY().Bc), p.of); }
public class ECPrivateKeySpec(BigInteger s, ECParameterSpec p) : KeySpec { public ECParameterSpec GetParams() => p; public BigInteger GetS() => s; internal ECPrivateKeyParameters Key => new("EC", s.Bc, p.of); }

/// <summary>A key of BouncyCastle, seen as one of Java. Two are the same if their encoding is.</summary>
public abstract class BcKey(AsymmetricKeyParameter of, string algorithm) : Key {
	internal readonly AsymmetricKeyParameter of = of;
	private byte[] encoded;
	private byte[] Encoded => encoded ??= of.IsPrivate ? PrivateKeyInfoFactory.CreatePrivateKeyInfo(of).GetEncoded("DER") : SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(of).GetEncoded("DER");
	public string GetAlgorithm() => algorithm;
	public string GetFormat() => of.IsPrivate ? "PKCS#8" : "X.509";
	public byte[] GetEncoded() => (byte[])Encoded.Clone();
	public override bool Equals(object o) => o is BcKey k && k.of.IsPrivate == of.IsPrivate && System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(k.Encoded, Encoded);
	public override int GetHashCode() => of.IsPrivate ? of.GetHashCode() : System.Convert.ToHexString(Encoded).GetHashCode();
	public override string ToString() => algorithm + (of.IsPrivate ? " private key" : " public key");

	private sealed class Params(DsaParameters p) : DSAParams { public BigInteger GetP() => BigInteger.Of(p.P); public BigInteger GetQ() => BigInteger.Of(p.Q); public BigInteger GetG() => BigInteger.Of(p.G); }
	private sealed class RsaPublic(RsaKeyParameters k) : BcKey(k, "RSA"), RSAPublicKey { public BigInteger GetModulus() => BigInteger.Of(k.Modulus); public BigInteger GetPublicExponent() => BigInteger.Of(k.Exponent); }
	private sealed class RsaPrivate(RsaPrivateCrtKeyParameters k) : BcKey(k, "RSA"), RSAPrivateCrtKey {
		public BigInteger GetModulus() => BigInteger.Of(k.Modulus);
		public BigInteger GetPrivateExponent() => BigInteger.Of(k.Exponent);
		public BigInteger GetPublicExponent() => BigInteger.Of(k.PublicExponent);
		public BigInteger GetPrimeP() => BigInteger.Of(k.P);
		public BigInteger GetPrimeQ() => BigInteger.Of(k.Q);
		public BigInteger GetPrimeExponentP() => BigInteger.Of(k.DP);
		public BigInteger GetPrimeExponentQ() => BigInteger.Of(k.DQ);
		public BigInteger GetCrtCoefficient() => BigInteger.Of(k.QInv);
	}
	private sealed class DsaPublic(DsaPublicKeyParameters k) : BcKey(k, "DSA"), DSAPublicKey { public DSAParams GetParams() => new Params(k.Parameters); public BigInteger GetY() => BigInteger.Of(k.Y); }
	private sealed class DsaPrivate(DsaPrivateKeyParameters k) : BcKey(k, "DSA"), DSAPrivateKey { public DSAParams GetParams() => new Params(k.Parameters); public BigInteger GetX() => BigInteger.Of(k.X); }
	private sealed class EcPublic(ECPublicKeyParameters k) : BcKey(k, "EC"), ECPublicKey { public ECParameterSpec GetParams() => new(k.Parameters); public ECPoint GetW() => new(k.Q); }
	private sealed class EcPrivate(ECPrivateKeyParameters k) : BcKey(k, "EC"), ECPrivateKey { public ECParameterSpec GetParams() => new(k.Parameters); public BigInteger GetS() => BigInteger.Of(k.D); }
	private sealed class EdPublic(AsymmetricKeyParameter k, string name) : BcKey(k, name), EdDSAPublicKey { }
	private sealed class EdPrivate(AsymmetricKeyParameter k, string name) : BcKey(k, name), EdDSAPrivateKey {
		public EdDSAPublicKey GetPublicKey() => of is Ed25519PrivateKeyParameters e ? new EdPublic(e.GeneratePublicKey(), "Ed25519") : new EdPublic(((Ed448PrivateKeyParameters)of).GeneratePublicKey(), "Ed448");
	}
	private sealed class DhPublic(DHPublicKeyParameters k) : BcKey(k, "DH"), DHPublicKey { public BigInteger GetY() => BigInteger.Of(k.Y); }
	private sealed class OtherPublic(AsymmetricKeyParameter k, string name) : BcKey(k, name), PublicKey { }
	private sealed class OtherPrivate(AsymmetricKeyParameter k, string name) : BcKey(k, name), PrivateKey { }

	internal static PublicKey Public(AsymmetricKeyParameter k) => k switch {
		RsaKeyParameters r => new RsaPublic(r),
		DsaPublicKeyParameters d => new DsaPublic(d),
		ECPublicKeyParameters e => new EcPublic(e),
		Ed25519PublicKeyParameters => new EdPublic(k, "Ed25519"),
		Ed448PublicKeyParameters => new EdPublic(k, "Ed448"),
		DHPublicKeyParameters d => new DhPublic(d),
		X25519PublicKeyParameters => new OtherPublic(k, "X25519"),
		X448PublicKeyParameters => new OtherPublic(k, "X448"),
		_ => throw new InvalidKeySpecException("Unknown key " + k.GetType().Name)
	};
	internal static PrivateKey Private(AsymmetricKeyParameter k) => k switch {
		RsaPrivateCrtKeyParameters r => new RsaPrivate(r),
		DsaPrivateKeyParameters d => new DsaPrivate(d),
		ECPrivateKeyParameters e => new EcPrivate(e),
		Ed25519PrivateKeyParameters => new EdPrivate(k, "Ed25519"),
		Ed448PrivateKeyParameters => new EdPrivate(k, "Ed448"),
		DHPrivateKeyParameters => new OtherPrivate(k, "DH"),
		X25519PrivateKeyParameters => new OtherPrivate(k, "X25519"),
		X448PrivateKeyParameters => new OtherPrivate(k, "X448"),
		_ => throw new InvalidKeySpecException("Unknown key " + k.GetType().Name)
	};
	/// <summary>The key of BouncyCastle in a key of anybody.</summary>
	internal static AsymmetricKeyParameter Of(Key key) {
		if (key is BcKey k) return k.of;
		try {
			byte[] b = key?.GetEncoded() ?? throw new InvalidKeyException("The key has no encoding");
			return key is PrivateKey ? Bc.PrivateKeyFactory.CreateKey(b) : Bc.PublicKeyFactory.CreateKey(b);
		} catch (System.Exception e) when (e is not GeneralSecurityException) {
			throw new InvalidKeyException(e.Message, e);
		}
	}
}

internal static class Algorithms {
	internal static readonly Bc.SecureRandom random = new();
	/// <summary>One name for each way to write it.</summary>
	internal static string Of(string name, string what) => name.ToUpperInvariant() switch {
		"RSA" => "RSA", "DSA" => "DSA", "EC" or "ECDSA" => "EC", "ECDH" => "ECDH", "DH" or "DIFFIEHELLMAN" => "DH", "EDDSA" or "ED25519" => "ED25519", "ED448" => "ED448", "X25519" => "X25519", "X448" => "X448",
		_ => throw new NoSuchAlgorithmException(name + " " + what + " not available")
	};
}
public class KeyFactory {
	private readonly string name;
	private KeyFactory(string name) => this.name = name;
	public static KeyFactory GetInstance(string name) { Algorithms.Of(name, "KeyFactory"); return new(name); }
	public string GetAlgorithm() => name;
	public virtual PublicKey GeneratePublic(KeySpec spec) {
		try {
			return BcKey.Public(spec switch {
				X509EncodedKeySpec x => Bc.PublicKeyFactory.CreateKey(x.GetEncoded()),
				RSAPublicKeySpec r => new RsaKeyParameters(false, r.GetModulus().Bc, r.GetPublicExponent().Bc),
				DSAPublicKeySpec d => d.Key,
				ECPublicKeySpec e => e.Key,
				DHPublicKeySpec d => d.Key,
				_ => throw new InvalidKeySpecException("Unknown KeySpec type: " + spec?.GetType().Name)
			});
		} catch (System.Exception e) when (e is not GeneralSecurityException) {
			throw new InvalidKeySpecException(e.Message, e);
		}
	}
	public virtual PrivateKey GeneratePrivate(KeySpec spec) {
		try {
			return BcKey.Private(spec switch {
				PKCS8EncodedKeySpec p => Bc.PrivateKeyFactory.CreateKey(p.GetEncoded()),
				RSAPrivateCrtKeySpec r => r.Key,
				DSAPrivateKeySpec d => d.Key,
				ECPrivateKeySpec e => e.Key,
				_ => throw new InvalidKeySpecException("Unknown KeySpec type: " + spec?.GetType().Name)
			});
		} catch (System.Exception e) when (e is not GeneralSecurityException) {
			throw new InvalidKeySpecException(e.Message, e);
		}
	}
}
public class KeyPairGenerator {
	private readonly string name, kind;
	private IAsymmetricCipherKeyPairGenerator of;
	private KeyPairGenerator(string name) => (this.name, kind) = (name, Algorithms.Of(name, "KeyPairGenerator"));
	public static KeyPairGenerator GetInstance(string name) => new(name);
	public string GetAlgorithm() => name;
	public virtual void Initialize(int bits) => Initialize(bits, null);
	public virtual void Initialize(int bits, SecureRandom random) {
		switch (kind) {
			case "RSA":
				(of = new RsaKeyPairGenerator()).Init(new RsaKeyGenerationParameters(BcInteger.ValueOf(65537), Algorithms.random, bits, 128));
				break;
			case "DSA":
				DsaParametersGenerator g = new(bits > 1024 ? new Org.BouncyCastle.Crypto.Digests.Sha256Digest() : new Org.BouncyCastle.Crypto.Digests.Sha1Digest());
				if (bits > 1024) g.Init(new DsaParameterGenerationParameters(bits, 256, 80, Algorithms.random));
				else g.Init(bits, 80, Algorithms.random);
				(of = new DsaKeyPairGenerator()).Init(new DsaKeyGenerationParameters(Algorithms.random, g.GenerateParameters()));
				break;
			case "EC":
				Initialize(ECParameterSpec.Named(bits switch { 256 => "secp256r1", 384 => "secp384r1", 521 => "secp521r1", _ => throw new System.ArgumentException("unknown key size " + bits) }));
				break;
		}
	}
	public virtual void Initialize(AlgorithmParameterSpec spec) {
		switch (spec) {
			case ECParameterSpec e: (of = new ECKeyPairGenerator()).Init(new ECKeyGenerationParameters(e.of, Algorithms.random)); break;
			case ECGenParameterSpec e: Initialize(ECParameterSpec.Named(e.GetName())); break;
			// An exponent of 512 bits has twice the strength of any cipher here. OpenSSH and the JDK shorten it as well; without this a prime of 8192 bits takes seconds.
			case DHParameterSpec d: (of = new DHKeyPairGenerator()).Init(new DHKeyGenerationParameters(Algorithms.random, new DHParameters(d.GetP().Bc, d.GetG().Bc, null, System.Math.Min(512, d.GetP().BitLength() - 1)))); break;
			default: throw new InvalidAlgorithmParameterException("Unknown parameters " + spec?.GetType().Name);
		}
	}
	public virtual KeyPair GenerateKeyPair() {
		if (of == null) {
			switch (kind) {
				case "ED25519": (of = new Ed25519KeyPairGenerator()).Init(new Ed25519KeyGenerationParameters(Algorithms.random)); break;
				case "ED448": (of = new Ed448KeyPairGenerator()).Init(new Ed448KeyGenerationParameters(Algorithms.random)); break;
				case "X25519": (of = new X25519KeyPairGenerator()).Init(new X25519KeyGenerationParameters(Algorithms.random)); break;
				case "X448": (of = new X448KeyPairGenerator()).Init(new X448KeyGenerationParameters(Algorithms.random)); break;
				case "EC": Initialize(256); break;
				default: Initialize(2048); break;
			}
		}
		AsymmetricCipherKeyPair made = of.GenerateKeyPair();
		return new(BcKey.Public(made.Public), BcKey.Private(made.Private));
	}
}
public class Signature {
	private readonly string name;
	private ISigner of;
	private bool started;
	private Signature(string name) => this.name = name;
	public static Signature GetInstance(string name) {
		if (!name.EndsWith("EdDSA", System.StringComparison.OrdinalIgnoreCase)) Made(name);
		return new(name);
	}
	private static ISigner Made(string name) {
		try {
			return Bc.SignerUtilities.GetSigner(name);
		} catch (Bc.SecurityUtilityException e) {
			throw new NoSuchAlgorithmException(e.Message);
		}
	}
	public string GetAlgorithm() => name;
	private void Init(Key key, bool sign) {
		AsymmetricKeyParameter k = BcKey.Of(key);
		of = k is Ed448PrivateKeyParameters or Ed448PublicKeyParameters ? new Org.BouncyCastle.Crypto.Signers.Ed448Signer(System.Array.Empty<byte>()) : k is Ed25519PrivateKeyParameters or Ed25519PublicKeyParameters ? new Org.BouncyCastle.Crypto.Signers.Ed25519Signer() : Made(name);
		try {
			of.Init(sign, sign ? new ParametersWithRandom(k, Algorithms.random) is var p && of is Org.BouncyCastle.Crypto.Signers.Ed25519Signer or Org.BouncyCastle.Crypto.Signers.Ed448Signer ? k : p : k);
		} catch (System.Exception e) {
			throw new InvalidKeyException(e.Message, e);
		}
		started = true;
	}
	public virtual void InitSign(PrivateKey key) => Init(key, true);
	public virtual void InitVerify(PublicKey key) => Init(key, false);
	private ISigner Of => started ? of : throw new SignatureException("object not initialized for signature or verification");
	public virtual void Update(byte[] b) => Of.BlockUpdate(b, 0, b.Length);
	public virtual void Update(byte[] b, int off, int len) => Of.BlockUpdate(b, off, len);
	public virtual byte[] Sign() {
		try {
			return Of.GenerateSignature();
		} catch (System.Exception e) when (e is not GeneralSecurityException) {
			throw new SignatureException(e.Message);
		}
	}
	public virtual bool Verify(byte[] signature) {
		try {
			return Of.VerifySignature(signature);
		} catch (System.Exception e) when (e is not GeneralSecurityException) {
			throw new SignatureException(e.Message);
		}
	}
}
public class KeyAgreement {
	private readonly string name, kind;
	private AsymmetricKeyParameter mine;
	private byte[] secret;
	private KeyAgreement(string name) => (this.name, kind) = (name, Algorithms.Of(name, "KeyAgreement"));
	public static KeyAgreement GetInstance(string name) => new(name);
	public string GetAlgorithm() => name;
	public virtual void Init(Key key) => mine = BcKey.Of(key);
	public virtual Key DoPhase(Key key, bool last) {
		AsymmetricKeyParameter theirs = BcKey.Of(key);
		try {
			if (mine is X25519PrivateKeyParameters or X448PrivateKeyParameters) {
				IRawAgreement raw = mine is X25519PrivateKeyParameters ? new Org.BouncyCastle.Crypto.Agreement.X25519Agreement() : new Org.BouncyCastle.Crypto.Agreement.X448Agreement();
				raw.Init(mine);
				raw.CalculateAgreement(theirs, secret = new byte[raw.AgreementSize], 0);
			} else {
				IBasicAgreement of = mine is ECPrivateKeyParameters ? new Org.BouncyCastle.Crypto.Agreement.ECDHBasicAgreement() : new Org.BouncyCastle.Crypto.Agreement.DHBasicAgreement();
				of.Init(mine);
				secret = Org.BouncyCastle.Utilities.BigIntegers.AsUnsignedByteArray(of.GetFieldSize(), of.CalculateAgreement(theirs));
			}
		} catch (System.Exception e) {
			throw new InvalidKeyException(e.Message, e);
		}
		return null;
	}
	public virtual byte[] GenerateSecret() => secret ?? throw new System.InvalidOperationException("Key agreement has not been completed yet");
}
public class AlgorithmParameters {
	private AlgorithmParameterSpec spec;
	public static AlgorithmParameters GetInstance(string name) { Algorithms.Of(name, "AlgorithmParameters"); return new(); }
	public virtual void Init(AlgorithmParameterSpec given) => spec = given is ECGenParameterSpec g ? ECParameterSpec.Named(g.GetName()) : given;
	public virtual T GetParameterSpec<T>(System.Type type) where T : AlgorithmParameterSpec => (T)spec;
}

public class AEADBadTagException(string message) : BadPaddingException(message) { }
public class BadPaddingException(string message) : GeneralSecurityException(message) { }
public class Cipher {
	public const int ENCRYPT_MODE = 1, DECRYPT_MODE = 2;
	private readonly string name;
	private IBufferedCipher of;
	private Org.BouncyCastle.Crypto.Modes.GcmBlockCipher gcm;
	private byte[] iv;
	private Cipher(string name) => this.name = name;
	private static string Known(string name) => name.ToUpperInvariant() is "ARCFOUR" or "ARCFOUR/ECB/NOPADDING" ? "RC4" : name;
	private bool IsGcm => name.Contains("/GCM/", System.StringComparison.OrdinalIgnoreCase);
	public static Cipher GetInstance(string name) {
		try {
			Cipher c = new(name);
			if (!c.IsGcm) c.of = Bc.CipherUtilities.GetCipher(Known(name));
			return c;
		} catch (Bc.SecurityUtilityException e) {
			throw new NoSuchAlgorithmException(e.Message);
		}
	}
	public static int GetMaxAllowedKeyLength(string name) => int.MaxValue;
	public virtual int GetBlockSize() => IsGcm ? 16 : of.GetBlockSize();
	public virtual byte[] GetIV() => iv;
	public virtual void Init(int mode, Key key) => Init(mode, key, null);
	public virtual void Init(int mode, Key key, AlgorithmParameterSpec spec) {
		try {
			ICipherParameters k = name.StartsWith("DESede", System.StringComparison.OrdinalIgnoreCase) ? new DesEdeParameters(key.GetEncoded()) : new KeyParameter(key.GetEncoded());
			if (spec is GCMParameterSpec g) {
				gcm = new(new Org.BouncyCastle.Crypto.Engines.AesEngine());
				gcm.Init(mode == ENCRYPT_MODE, new AeadParameters((KeyParameter)k, g.GetTLen(), iv = g.GetIV()));
			} else of.Init(mode == ENCRYPT_MODE, spec is IvParameterSpec i ? new ParametersWithIV(k, iv = i.GetIV()) : k);
		} catch (System.ArgumentException e) {
			throw new InvalidKeyException(e.Message, e);
		}
	}
	public virtual void UpdateAAD(byte[] b, int off, int len) => gcm.ProcessAadBytes(b, off, len);
	public virtual byte[] Update(byte[] b, int off, int len) {
		byte[] made = new byte[gcm != null ? gcm.GetUpdateOutputSize(len) : of.GetUpdateOutputSize(len)];
		return Update(b, off, len, made, 0) == 0 ? null : made;
	}
	public virtual int Update(byte[] b, int off, int len, byte[] into, int at) => gcm != null ? gcm.ProcessBytes(b, off, len, into, at) : len == 0 ? 0 : of.ProcessBytes(b, off, len, into, at);
	public virtual byte[] DoFinal(byte[] b) {
		byte[] made = new byte[gcm != null ? gcm.GetOutputSize(b.Length) : of.GetOutputSize(b.Length)];
		int n = DoFinal(b, 0, b.Length, made, 0);
		return n == made.Length ? made : made[..n];
	}
	public virtual int DoFinal(byte[] into, int at) => DoFinal(System.Array.Empty<byte>(), 0, 0, into, at);
	/// <summary>The output may lie where the input is.</summary>
	public virtual int DoFinal(byte[] b, int off, int len, byte[] into, int at) {
		if (ReferenceEquals(b, into)) (b, off) = (b[off..(off + len)], 0);
		try {
			int n = Update(b, off, len, into, at);
			return n + (gcm != null ? gcm.DoFinal(into, at + n) : of.DoFinal(into, at + n));
		} catch (InvalidCipherTextException e) {
			throw gcm != null ? new AEADBadTagException(e.Message) : new BadPaddingException(e.Message);
		} catch (Org.BouncyCastle.Crypto.DataLengthException e) {
			throw new GeneralSecurityException(e.Message);
		}
	}
}

public class Provider(string name) { public virtual string GetName() => name; }
public static class Security {
	private static readonly Provider one = new("BC");
	public static Provider GetProvider(string name) => name == "BC" ? one : null;
	public static int AddProvider(Provider p) => -1;
}
public class CertificateFactory {
	public static CertificateFactory GetInstance(string name) => name.ToUpperInvariant() is "X.509" or "X509" ? new() : throw new CertificateException(name + " not found");
	public virtual Certificate GenerateCertificate(InputStream from) {
		try {
			return new BcCertificate(System.Security.Cryptography.X509Certificates.X509CertificateLoader.LoadCertificate(from.ReadAllBytes()));
		} catch (System.Security.Cryptography.CryptographicException e) {
			throw new CertificateException(e.Message);
		}
	}
}
/// <summary>Its key is one that signatures can be verified with.</summary>
internal sealed class BcCertificate(System.Security.Cryptography.X509Certificates.X509Certificate2 of) : X509Certificate(of) {
	public override PublicKey GetPublicKey() => BcKey.Public(Org.BouncyCastle.Security.PublicKeyFactory.CreateKey(Net.PublicKey.ExportSubjectPublicKeyInfo()));
}
