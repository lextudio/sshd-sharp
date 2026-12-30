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
namespace SshdSharp.Common.Config.Keys.Impl;

using Sharpen;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OpenSSHCertPublicKeyParser = SshdSharp.Common.Util.Buffer.Keys.OpenSSHCertPublicKeyParser;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class OpenSSHCertificateDecoder : AbstractPublicKeyEntryDecoder<OpenSshCertificate, OpenSshCertificate> {
	public static readonly OpenSSHCertificateDecoder INSTANCE = new OpenSSHCertificateDecoder();

	public OpenSSHCertificateDecoder() : base(typeof(OpenSshCertificate), typeof(OpenSshCertificate), Collections.UnmodifiableList<string>(Arrays.AsList<string>(KeyUtils.RSA_SHA256_CERT_TYPE_ALIAS, KeyUtils.RSA_SHA512_CERT_TYPE_ALIAS, KeyPairProvider.SSH_RSA_CERT, KeyPairProvider.SSH_DSS_CERT, KeyPairProvider.SSH_ED25519_CERT, KeyPairProvider.SSH_ECDSA_SHA2_NISTP256_CERT, KeyPairProvider.SSH_ECDSA_SHA2_NISTP384_CERT, KeyPairProvider.SSH_ECDSA_SHA2_NISTP521_CERT))) {
	}

	public override OpenSshCertificate DecodePublicKey(SessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		// keyType has already been read from keyData, but getRawPublicKey() relies on
		// being able to use the bytes already consumed from the buffer to set the
		// "message" of the certificate, which is supposed to be the raw data that was
		// signed. This must include the key type. Hence create a buffer that contains
		// this key type again, but that is positioned for reading after that key type.
		ByteArrayBuffer buffer = new ByteArrayBuffer();
		buffer.PutString(keyType);
		buffer.PutRawBytes(IoUtils.ToByteArray(keyData));
		buffer.GetString();
		// Skip the key type just prepended
		OpenSshCertificate cert = OpenSSHCertPublicKeyParser.INSTANCE.GetRawPublicKey(keyType, buffer);
		return cert;
	}

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		OpenSshCertificate key = (OpenSshCertificate)key0;
		Objects.RequireNonNull<OpenSshCertificate>(key, "No public key provided");
		ByteArrayBuffer buffer = new ByteArrayBuffer();
		// use Buffer.putRawPublicKey so the certificate type is prepended
		buffer.PutRawPublicKey(key);
		s.Write(buffer.GetCompactData());
		return key.GetKeyType();
	}

	public override OpenSshCertificate ClonePublicKey(PublicKey key0) {
		OpenSshCertificate key = (OpenSshCertificate)key0;
		try {
			using (ByteArrayOutputStream outStream = new ByteArrayOutputStream())
			{
				string keyType = EncodePublicKey(outStream, key);
				using (InputStream inStream = new ByteArrayInputStream(outStream.ToByteArray()))
				{
					return DecodePublicKey(null, keyType, inStream, null);
				}
			}
		}
		catch (System.IO.IOException e) {
			throw new GeneralSecurityException("Unable to clone key ID=" + key.GetId(), e);
		}
	}

	public override OpenSshCertificate ClonePrivateKey(PrivateKey key0) {
		OpenSshCertificate key = (OpenSshCertificate)key0;
		return ClonePublicKey(key);
	}

	public override KeyPairGenerator GetKeyPairGenerator() {
		return null;
	}

	public override KeyFactory GetKeyFactoryInstance() {
		return null;
	}
}
