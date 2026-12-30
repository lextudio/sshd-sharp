using System.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Kems;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pqc.Crypto.NtruPrime;
using Org.BouncyCastle.Security;

// The two key exchanges against quantum computers, from BouncyCastle.
namespace SshdSharp.Common.Kex;

internal sealed class MLKEM {
	internal sealed class Parameters : OptionalFeature {
		internal static readonly Parameters mlkem768 = new(MLKemParameters.ml_kem_768, 1184), mlkem1024 = new(MLKemParameters.ml_kem_1024, 1568);
		internal readonly MLKemParameters of;
		private readonly int size;
		private Parameters(MLKemParameters of, int size) => (this.of, this.size) = (of, size);
		internal int GetPublicKeySize() => size;
		public bool IsSupported() => true;
	}
	internal static KeyEncapsulationMethod.Client GetClient(Parameters p) => new Client(p);
	internal static KeyEncapsulationMethod.Server GetServer(Parameters p) => new Server(p);

	private sealed class Client(Parameters p) : KeyEncapsulationMethod.Client {
		private MLKemDecapsulator open;
		private byte[] key;
		public void Init() {
			MLKemKeyPairGenerator make = new();
			make.Init(new MLKemKeyGenerationParameters(new SecureRandom(), p.of));
			AsymmetricCipherKeyPair pair = make.GenerateKeyPair();
			(open = new(p.of)).Init(pair.Private);
			key = ((MLKemPublicKeyParameters)pair.Public).GetEncoded();
		}
		public byte[] GetPublicKey() => key;
		public int GetEncapsulationLength() => open.EncapsulationLength;
		public byte[] ExtractSecret(byte[] closed) {
			if (closed.Length != open.EncapsulationLength) throw new System.ArgumentException("KEM encapsulation has wrong length: " + closed.Length);
			byte[] secret = new byte[open.SecretLength];
			open.Decapsulate(closed, 0, closed.Length, secret, 0, secret.Length);
			return secret;
		}
	}
	private sealed class Server(Parameters p) : KeyEncapsulationMethod.Server {
		private byte[] secret, closed;
		public int GetPublicKeyLength() => p.GetPublicKeySize();
		public byte[] Init(byte[] key) {
			int n = GetPublicKeyLength();
			if (key.Length < n) throw new System.ArgumentException("KEM public key too short: " + key.Length);
			MLKemEncapsulator close = new(p.of);
			close.Init(MLKemPublicKeyParameters.FromEncoding(p.of, key[..n]));
			(secret, closed) = (new byte[close.SecretLength], new byte[close.EncapsulationLength]);
			close.Encapsulate(closed, 0, closed.Length, secret, 0, secret.Length);
			return key[n..];
		}
		public byte[] GetSecret() => secret;
		public byte[] GetEncapsulation() => closed;
	}
}
internal sealed class SNTRUP761 {
	internal static bool IsSupported() => true;
	internal sealed class Client : KeyEncapsulationMethod.Client {
		private SNtruPrimeKemExtractor open;
		private byte[] key;
		public void Init() {
			SNtruPrimeKeyPairGenerator make = new();
			make.Init(new SNtruPrimeKeyGenerationParameters(new SecureRandom(), SNtruPrimeParameters.sntrup761));
			AsymmetricCipherKeyPair pair = make.GenerateKeyPair();
			open = new((SNtruPrimePrivateKeyParameters)pair.Private);
			key = ((SNtruPrimePublicKeyParameters)pair.Public).GetEncoded();
		}
		public byte[] GetPublicKey() => key;
		public int GetEncapsulationLength() => open.EncapsulationLength;
		public byte[] ExtractSecret(byte[] closed) => closed.Length == open.EncapsulationLength ? open.ExtractSecret(closed) : throw new System.ArgumentException("KEM encapsulation has wrong length: " + closed.Length);
	}
	internal sealed class Server : KeyEncapsulationMethod.Server {
		private ISecretWithEncapsulation made;
		public int GetPublicKeyLength() => 1158;
		public byte[] Init(byte[] key) {
			int n = GetPublicKeyLength();
			if (key.Length < n) throw new System.ArgumentException("KEM public key too short: " + key.Length);
			made = new SNtruPrimeKemGenerator(new SecureRandom()).GenerateEncapsulated(new SNtruPrimePublicKeyParameters(SNtruPrimeParameters.sntrup761, key[..n]));
			return key[n..];
		}
		public byte[] GetSecret() => made.GetSecret();
		public byte[] GetEncapsulation() => made.GetEncapsulation();
	}
}
