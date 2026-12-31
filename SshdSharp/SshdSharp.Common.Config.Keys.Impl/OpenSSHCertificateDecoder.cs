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
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OpenSSHCertPublicKeyParser = SshdSharp.Common.Util.Buffer.Keys.OpenSSHCertPublicKeyParser;

public class OpenSSHCertificateDecoder : AbstractPublicKeyEntryDecoder<IOpenSshCertificate, IOpenSshCertificate> {
	[Sharpen.JavaName("INSTANCE")] public static readonly OpenSSHCertificateDecoder Instance = new OpenSSHCertificateDecoder();

	public OpenSSHCertificateDecoder() : base(typeof(IOpenSshCertificate), typeof(IOpenSshCertificate), Collections.UnmodifiableList<string>(Arrays.AsList<string>(KeyUtils.RsaSha256CertTypeAlias, KeyUtils.RsaSha512CertTypeAlias, IKeyPairProvider.SshRsaCert, IKeyPairProvider.SshDssCert, IKeyPairProvider.SshEd25519Cert, IKeyPairProvider.SshEcdsaSha2Nistp256Cert, IKeyPairProvider.SshEcdsaSha2Nistp384Cert, IKeyPairProvider.SshEcdsaSha2Nistp521Cert))) {
	}

	public override IOpenSshCertificate DecodePublicKey(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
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
		IOpenSshCertificate cert = OpenSSHCertPublicKeyParser.Instance.GetRawPublicKey(keyType, buffer);
		return cert;
	}

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		IOpenSshCertificate key = (IOpenSshCertificate)key0;
		Objects.RequireNonNull<IOpenSshCertificate>(key, "No public key provided");
		ByteArrayBuffer buffer = new ByteArrayBuffer();
		// use Buffer.putRawPublicKey so the certificate type is prepended
		buffer.PutRawPublicKey(key);
		s.Write(buffer.CompactData);
		return key.KeyType;
	}

	public override IOpenSshCertificate ClonePublicKey(PublicKey key0) {
		IOpenSshCertificate key = (IOpenSshCertificate)key0;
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
			throw new GeneralSecurityException("Unable to clone key ID=" + key.Id, e);
		}
	}

	public override IOpenSshCertificate ClonePrivateKey(PrivateKey key0) {
		IOpenSshCertificate key = (IOpenSshCertificate)key0;
		return ClonePublicKey(key);
	}

	public override global::Sharpen.KeyPairGenerator KeyPairGenerator => null;

	public override KeyFactory KeyFactoryInstance => null;
}
