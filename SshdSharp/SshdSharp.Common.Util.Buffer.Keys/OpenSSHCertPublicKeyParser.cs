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
namespace SshdSharp.Common.Util.Buffer.Keys;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using OpenSshCertificateImpl = SshdSharp.Common.Config.Keys.OpenSshCertificateImpl;
using SshException = SshdSharp.Common.SshException;

public class OpenSSHCertPublicKeyParser : AbstractBufferPublicKeyParser<IOpenSshCertificate> {
	[Sharpen.JavaName("KEY_TYPES")] public static readonly List<string> KeyTypes = Collections.UnmodifiableList<string>(Arrays.AsList<string>(IKeyPairProvider.SshRsaCert, IKeyPairProvider.SshDssCert, IKeyPairProvider.SshEcdsaSha2Nistp256Cert, IKeyPairProvider.SshEcdsaSha2Nistp384Cert, IKeyPairProvider.SshEcdsaSha2Nistp521Cert, IKeyPairProvider.SshEd25519Cert));

	[Sharpen.JavaName("INSTANCE")] public static readonly OpenSSHCertPublicKeyParser Instance = new OpenSSHCertPublicKeyParser();

	public OpenSSHCertPublicKeyParser() : base(typeof(IOpenSshCertificate), KeyTypes) {
	}

	public override IOpenSshCertificate GetRawPublicKey(string keyType, Buffer buffer) {
		OpenSshCertificateImpl certificate = new OpenSshCertificateImpl();
		certificate.SetKeyType(keyType);
		int pos = buffer.Rpos();
		certificate.SetNonce(buffer.GetBytes());
		string rawKeyType = certificate.RawKeyType;
		PublicKey certificatePublicKey = IBufferPublicKeyParser.Default.GetRawPublicKey(rawKeyType, buffer);
		certificate.SetCertPubKey(certificatePublicKey);
		certificate.SetSerial(buffer.GetLong());
		certificate.SetType(IOpenSshCertificate.Type.FromCode(buffer.GetInt()));
		certificate.SetId(buffer.GetString());
		Collection<string> principals = (new ByteArrayBuffer(buffer.GetBytes())).GetStringList(false);
		certificate.SetPrincipals(principals);
		certificate.SetValidAfter(buffer.GetLong());
		certificate.SetValidBefore(buffer.GetLong());
		certificate.SetCriticalOptions(buffer.GetCertificateOptions());
		certificate.SetExtensions(buffer.GetCertificateOptions());
		string reserved = GenericUtils.TrimToEmpty(buffer.GetString());
		certificate.SetReserved(reserved.IsEmpty() ? null : reserved);
		try {
			certificate.SetCaPubKey(buffer.GetPublicKey());
		}
		catch (SshException ex) {
			throw new InvalidKeyException("Could not parse public CA key with ID: " + certificate.Id, ex);
		}
		Buffer tmp = new ByteArrayBuffer();
		tmp.PutString(keyType);
		tmp.PutRawBytes(buffer.GetBytesConsumed(pos));
		certificate.SetMessage(tmp.CompactData);
		certificate.SetSignature(buffer.GetBytes());
		if (buffer.Rpos() != buffer.Wpos()) {
			throw new InvalidKeyException("Cannot read OpenSSH certificate, got more data than expected: " + buffer.Rpos() + ", actual: " + buffer.Wpos() + ". ID of the ca certificate: " + certificate.Id);
		}
		return certificate;
	}
}
