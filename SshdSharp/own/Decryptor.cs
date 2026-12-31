using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;
using Sharpen;

namespace SshdSharp.Common.Util.Security;

/// <summary>Opens a private key of PKCS#8 that has a password.</summary>
internal sealed class EncryptedPrivateKeyInfoDecryptor : IDecryptor {
	internal static readonly EncryptedPrivateKeyInfoDecryptor Instance = new();
	public byte[] Decrypt(byte[] encrypted, char[] password) {
		try {
			return PrivateKeyInfoFactory.CreatePrivateKeyInfo(password, EncryptedPrivateKeyInfo.GetInstance(encrypted)).GetEncoded("DER");
		} catch (System.Exception e) when (e is CryptoException or System.IO.IOException or System.ArgumentException) {
			throw new GeneralSecurityException(e.Message, e);
		}
	}
}
