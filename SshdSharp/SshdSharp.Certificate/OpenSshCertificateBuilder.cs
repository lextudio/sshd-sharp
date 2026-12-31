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
namespace SshdSharp.Certificate;

using Sharpen;
using BuiltinSignatures = SshdSharp.Common.Signature.BuiltinSignatures;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ISignatureFactory = SshdSharp.Common.Signature.ISignatureFactory;
using JceRandom = SshdSharp.Common.Random.JceRandom;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using OpenSshCertificateImpl = SshdSharp.Common.Config.Keys.OpenSshCertificateImpl;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds all the data necessary to create a signed OpenSSH Certificate</summary>
public class OpenSshCertificateBuilder {
	// given a supported key type, map to the concrete OpenSSH Certificate type
	[Sharpen.JavaName("SIGNATURE_ALGORITHM_MAP")] protected internal static readonly Map<string, string> SignatureAlgorithmMap = MapEntryUtils.MapBuilder.Builder<string, string>().Put(IKeyPairProvider.SshRsa, IKeyPairProvider.SshRsaCert).Put(IKeyPairProvider.SshEd25519, IKeyPairProvider.SshEd25519Cert).Put(IKeyPairProvider.EcdsaSha2Nistp256, IKeyPairProvider.SshEcdsaSha2Nistp256Cert).Put(IKeyPairProvider.EcdsaSha2Nistp384, IKeyPairProvider.SshEcdsaSha2Nistp384Cert).Put(IKeyPairProvider.EcdsaSha2Nistp521, IKeyPairProvider.SshEcdsaSha2Nistp521Cert).Build();

	protected internal readonly IOpenSshCertificate.Type type;

	protected internal global::Sharpen.PublicKey publicKey;

	protected internal long serial;

	protected internal string id;

	protected internal Collection<string> principals;

	protected internal readonly Map<string, string> criticalOptions = new HashMap<string, string>();

	protected internal readonly Map<string, string> extensions = new HashMap<string, string>();

	// match ssh-keygen behavior where the default would be forever
	protected internal long validAfter = IOpenSshCertificate.MinEpoch;

	// match ssh-keygen behavior where the default would be forever
	protected internal long validBefore = IOpenSshCertificate.Infinity;

	protected internal byte[] nonce;

	protected internal OpenSshCertificateBuilder(IOpenSshCertificate.Type type) {
		this.type = type;
	}

	public static OpenSshCertificateBuilder UserCertificate() {
		return new OpenSshCertificateBuilder(IOpenSshCertificate.Type.User);
	}

	public static OpenSshCertificateBuilder HostCertificate() {
		return new OpenSshCertificateBuilder(IOpenSshCertificate.Type.Host);
	}

	public virtual OpenSshCertificateBuilder PublicKey(global::Sharpen.PublicKey publicKey) {
		this.publicKey = publicKey;
		return this;
	}

	public virtual OpenSshCertificateBuilder Serial(long serial) {
		this.serial = serial;
		return this;
	}

	public virtual OpenSshCertificateBuilder Id(string id) {
		this.id = id;
		return this;
	}

	public virtual OpenSshCertificateBuilder Principals(Collection<string> principals) {
		this.principals = principals;
		return this;
	}

	public virtual OpenSshCertificateBuilder CriticalOption(string name, string data) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "Critical option name must be set");
		this.criticalOptions.Put(key, data == null ? "" : data);
		return this;
	}

	public virtual OpenSshCertificateBuilder CriticalOptions(List<IOpenSshCertificate.CertificateOption> criticalOptions) {
		this.criticalOptions.Clear();
		foreach (IOpenSshCertificate.CertificateOption option in criticalOptions) {
			string key = ValidateUtils.CheckNotNullAndNotEmpty(option.Name, "Critical option name must be set");
			string value = option.Data;
			string prev = this.criticalOptions.Put(key, value == null ? "" : value);
			if (prev != null) {
				throw new System.ArgumentException("Duplicate certificate option " + key);
			}
		}
		return this;
	}

	public virtual OpenSshCertificateBuilder CriticalOptions(Map<string, string> criticalOptions) {
		this.criticalOptions.Clear();
		criticalOptions.ForEach(new BiConsumerLambda<string, string>((k, v) => {
			string key = ValidateUtils.CheckNotNullAndNotEmpty(k, "Critical option name must be set");
			this.criticalOptions.Put(key, v == null ? "" : v);
		}));
		return this;
	}

	public virtual OpenSshCertificateBuilder Extension(string name, string data) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "Extension name must be set");
		this.extensions.Put(key, data == null ? "" : data);
		return this;
	}

	public virtual OpenSshCertificateBuilder Extensions(List<IOpenSshCertificate.CertificateOption> extensions) {
		this.extensions.Clear();
		foreach (IOpenSshCertificate.CertificateOption option in extensions) {
			string key = ValidateUtils.CheckNotNullAndNotEmpty(option.Name, "Extension name must be set");
			string value = option.Data;
			string prev = this.extensions.Put(key, value == null ? "" : value);
			if (prev != null) {
				throw new System.ArgumentException("Duplicate certificate extension " + key);
			}
		}
		return this;
	}

	public virtual OpenSshCertificateBuilder Extensions(Map<string, string> extensions) {
		this.extensions.Clear();
		extensions.ForEach(new BiConsumerLambda<string, string>((k, v) => {
			string key = ValidateUtils.CheckNotNullAndNotEmpty(k, "Extension name must be set");
			this.extensions.Put(key, v == null ? "" : v);
		}));
		return this;
	}

	public virtual OpenSshCertificateBuilder ValidAfter(long validAfter) {
		this.validAfter = validAfter;
		return this;
	}

	public virtual OpenSshCertificateBuilder Nonce(byte[] nonce) {
		this.nonce = nonce;
		return this;
	}

	/// <summary>If null, uses <see cref="IOpenSshCertificate.MinEpoch"/></summary>
	/// <param name="validAfter"><c>Instant</c> to use for validBefore</param>
	/// <returns>Self reference</returns>
	public virtual OpenSshCertificateBuilder ValidAfter(Instant validAfter) {
		if (validAfter == null) {
			return ValidAfter(IOpenSshCertificate.MinEpoch);
		}
		else if (Instant.EPOCH.CompareTo(validAfter) <= 0) {
			return ValidAfter(validAfter.GetEpochSecond());
		}
		throw new System.ArgumentException("Valid-after cannot be < epoch");
	}

	public virtual OpenSshCertificateBuilder ValidBefore(long validBefore) {
		this.validBefore = validBefore;
		return this;
	}

	/// <summary>If null, uses <see cref="IOpenSshCertificate.Infinity"/></summary>
	/// <param name="validBefore"><c>Instant</c> to use for validBefore</param>
	/// <returns>Self reference</returns>
	public virtual OpenSshCertificateBuilder ValidBefore(Instant validBefore) {
		if (validBefore == null) {
			return ValidBefore(IOpenSshCertificate.Infinity);
		}
		else if (Instant.EPOCH.CompareTo(validBefore) <= 0) {
			return ValidBefore(validBefore.GetEpochSecond());
		}
		throw new System.ArgumentException("Valid-before cannot be < epoch");
	}

	protected internal virtual void Validate() {
		// nonce should be 16 or 32 bytes according to
		// https://github.com/openssh/openssh-portable/blob/master/PROTOCOL.certkeys#L151-L153
		if (nonce != null && (nonce.Length != 16 && nonce.Length != 32)) {
			throw new System.InvalidOperationException("'nonce' must be 16 or 32 bytes");
		}
		if (type == null) {
			throw new System.InvalidOperationException("'type' is required");
		}
		if (id == null) {
			throw new System.InvalidOperationException("'id' is required");
		}
		if (publicKey == null) {
			throw new System.InvalidOperationException("'publicKey' is required");
		}
	}

	/// <summary>
	/// Creates a certificate signed with the given CA key. For RSA keys "rsa-sha2-512" is used for the signature.
	/// </summary>
	/// <param name="caKeypair">CA key used to sign</param>
	/// <returns>the signed certificate</returns>
	/// <exception cref="System.Exception">if an error occurred</exception>
	public virtual IOpenSshCertificate Sign(KeyPair caKeypair) {
		return Sign(caKeypair, null);
	}

	/// <summary>
	/// Creates a certificate signed with the given CA key using the specified signature algorithm. If a signature
	/// algorithm is given, it must be appropriate for the CA key type, otherwise an exception is thrown. If
	/// <c>signatureAlgorithm == null</c>, an appropriate signature algorithm is chosen automatically, for RSA keys
	/// "rsa-sha2-512" is used then.
	/// </summary>
	/// <param name="caKeypair">CA key used to sign</param>
	/// <param name="signatureAlgorithm">to use; if <c>null</c> automatically chosen based on the CA key type</param>
	/// <returns>the signed certificate</returns>
	/// <exception cref="System.Exception">if an error occurred</exception>
	public virtual IOpenSshCertificate Sign(KeyPair caKeypair, string signatureAlgorithm) {
		Validate();
		string publicKeyType = KeyUtils.GetKeyType(publicKey);
		string certType = SignatureAlgorithmMap.Get(publicKeyType);
		// only certain kind of keys can be OpenSSH Certificates
		if (certType == null) {
			throw new System.NotSupportedException("unsupported public key type '" + publicKeyType + "' for OpenSSH Certificate");
		}
		OpenSshCertificateImpl cert = new OpenSshCertificateImpl();
		cert.SetKeyType(certType);
		cert.SetType(type);
		cert.SetCertPubKey(publicKey);
		cert.SetSerial(serial);
		cert.SetId(id);
		if (principals != null && !principals.IsEmpty()) {
			cert.SetPrincipals(new ArrayList<string>(principals));
		}
		if (!criticalOptions.IsEmpty()) {
			cert.SetCriticalOptions(criticalOptions);
		}
		if (!extensions.IsEmpty()) {
			cert.SetExtensions(extensions);
		}
		cert.SetValidAfter(validAfter);
		cert.SetValidBefore(validBefore);
		cert.SetCaPubKey(caKeypair.GetPublic());
		if (nonce != null) {
			cert.SetNonce(nonce);
		}
		else {
			SecureRandom rand = JceRandom.GetGlobalInstance();
			byte[] tempNonce = new byte[32];
			rand.NextBytes(tempNonce);
			cert.SetNonce(tempNonce);
		}
		string algo = KeyUtils.GetKeyType(caKeypair.GetPublic());
		global::SshdSharp.Common.INamedFactory<ISignature> factory;
		if (signatureAlgorithm != null) {
			ValidateUtils.CheckTrue(KeyUtils.GetAllEquivalentKeyTypes(algo).Contains(signatureAlgorithm), "Invalid CA signature algorithm %s for CA key type %s", signatureAlgorithm, algo);
			algo = signatureAlgorithm;
			factory = BuiltinSignatures.FromFactoryName(algo);
		}
		else {
			factory = ISignatureFactory.ResolveSignatureFactory(algo, global::SshdSharp.Common.BaseBuilder.DefaultSignaturePreference);
		}
		ISignature signer = factory == null ? null : factory.Create();
		ValidateUtils.CheckNotNull<ISignature>(signer, "No signer could be located for signature algorithm=%s", algo);
		ByteArrayBuffer toBeSignedBuf = new ByteArrayBuffer();
		toBeSignedBuf.PutRawPublicKey(cert);
		byte[] toSign = toBeSignedBuf.CompactData;
		signer.InitSigner(null, caKeypair.GetPrivate());
		signer.Update(null, toSign);
		ByteArrayBuffer tmpBuffer = new ByteArrayBuffer();
		tmpBuffer.PutString(factory.Name);
		tmpBuffer.PutBytes(signer.Sign(null));
		cert.SetMessage(toSign);
		cert.SetSignature(tmpBuffer.CompactData);
		return cert;
	}
}
