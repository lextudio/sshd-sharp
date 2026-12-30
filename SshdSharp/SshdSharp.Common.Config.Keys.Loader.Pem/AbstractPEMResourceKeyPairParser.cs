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
namespace SshdSharp.Common.Config.Keys.Loader.Pem;

using Sharpen;
using AbstractKeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.AbstractKeyPairResourceParser;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.KeyPairResourceParser;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using PrivateKeyEncryptionContext = SshdSharp.Common.Config.Keys.Loader.PrivateKeyEncryptionContext;
using PrivateKeyObfuscator = SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Base class for PEM file key-pair loaders
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractPEMResourceKeyPairParser : AbstractKeyPairResourceParser, KeyPairPEMResourceParser {
	private readonly string algo;

	private readonly string algId;

	protected internal AbstractPEMResourceKeyPairParser(string algo, string algId, List<string> beginners, List<string> enders) : base(beginners, enders) {
		this.algo = ValidateUtils.CheckNotNullAndNotEmpty(algo, "No encryption algorithm provided");
		this.algId = ValidateUtils.CheckNotNullAndNotEmpty(algId, "No algorithm identifier provided");
	}

	public virtual string GetAlgorithm() {
		return algo;
	}

	public virtual string GetAlgorithmIdentifier() {
		return algId;
	}

	public override Collection<KeyPair> ExtractKeyPairs(SessionContext session, NamedResource resourceKey, string beginMarker, string endMarker, FilePasswordProvider passwordProvider, List<string> lines, Map<string, string> headers) {
		if (GenericUtils.IsEmpty(lines)) {
			return Collections.EmptyList<KeyPair>();
		}
		bool? encrypted = null;
		byte[] initVector = null;
		string algInfo = null;
		int dataStartIndex = -1;
		bool hdrsAvailable = MapEntryUtils.IsNotEmpty(headers);
		for (int index = 0; index < lines.Size(); index++) {
			string line = GenericUtils.TrimToEmpty(lines.Get(index));
			if (GenericUtils.IsEmpty(Strings.Chars(line))) {
				continue;
			}
			// check if header line - if not, assume data lines follow
			int headerPos = line.IndexOfOrdinal(':');
			if (headerPos < 0) {
				dataStartIndex = index;
				break;
			}
			string hdrName = line.SubstringTo(0, headerPos).TrimAscii();
			string hdrValue = line.Substring(headerPos + 1).TrimAscii();
			if (!hdrsAvailable) {
				Map<string, string> accHeaders = MapEntryUtils.IsEmpty(headers) ? new TreeMap<string, string>(Strings.CASE_INSENSITIVE_ORDER) : headers;
				accHeaders.Put(hdrName, hdrValue);
			}
			if (hdrName.EqualsIgnoreCase("Proc-Type")) {
				if (encrypted != null) {
					throw new StreamCorruptedException("Multiple encryption indicators in " + resourceKey);
				}
				hdrValue = hdrValue.ToUpperCase();
				encrypted = Boolean.ValueOf(line.Contains("ENCRYPTED"));
			}
			else if (hdrName.EqualsIgnoreCase("DEK-Info")) {
				if ((initVector != null) || (algInfo != null)) {
					throw new StreamCorruptedException("Multiple encryption settings in " + resourceKey);
				}
				int infoPos = hdrValue.IndexOfOrdinal(',');
				if (infoPos < 0) {
					throw new StreamCorruptedException(resourceKey + ": Missing encryption data values separator in line '" + line + "'");
				}
				algInfo = hdrValue.SubstringTo(0, infoPos).TrimAscii();
				string algInitVector = hdrValue.Substring(infoPos + 1).TrimAscii();
				initVector = BufferUtils.DecodeHex(BufferUtils.EMPTY_HEX_SEPARATOR, Strings.Chars(algInitVector));
			}
		}
		if (dataStartIndex < 0) {
			throw new StreamCorruptedException("No data lines (only headers or empty) found in " + resourceKey);
		}
		List<string> dataLines = lines.SubList(dataStartIndex, lines.Size());
		if ((encrypted != null) || (algInfo != null) || (initVector != null)) {
			if (passwordProvider == null) {
				throw new CredentialException("Missing password provider for encrypted resource=" + resourceKey);
			}
			byte[] encryptedData = KeyPairResourceParser.ExtractDataBytes(dataLines);
			string algorithm = algInfo;
			byte[] iv = initVector;
			Collection<KeyPair> keys = passwordProvider.Decode<Collection<KeyPair>>(session, resourceKey, new FilePasswordProvider.DecoderLambda<Collection<KeyPair>>((password) => {
				PrivateKeyEncryptionContext encContext = new PrivateKeyEncryptionContext(algorithm);
				encContext.SetPassword(password);
				encContext.SetInitVector(iv);
				byte[] decodedData = GenericUtils.EMPTY_BYTE_ARRAY;
				try {
					decodedData = ApplyPrivateKeyCipher(encryptedData, encContext, false);
					using (InputStream bais = new ByteArrayInputStream(decodedData))
					{
						return ExtractKeyPairs(session, resourceKey, beginMarker, endMarker, passwordProvider, bais, headers);
					}
				}
				finally {
					Arrays.Fill(decodedData, unchecked((byte)(0)));
				}
			}));
			return keys == null ? Collections.EmptyList<KeyPair>() : keys;
		}
		return base.ExtractKeyPairs(session, resourceKey, beginMarker, endMarker, passwordProvider, dataLines, headers);
	}

	protected internal virtual byte[] ApplyPrivateKeyCipher(byte[] bytes, PrivateKeyEncryptionContext encContext, bool encryptIt) {
		string cipherName = encContext.GetCipherName();
		PrivateKeyObfuscator o = encContext.ResolvePrivateKeyObfuscator();
		if (o == null) {
			throw new NoSuchAlgorithmException("decryptPrivateKeyData(" + encContext + ")[encrypt=" + Strings.Of(encryptIt) + "] unknown cipher: " + cipherName);
		}
		if (encryptIt) {
			byte[] initVector = encContext.GetInitVector();
			if (NumberUtils.IsEmpty(initVector)) {
				initVector = o.GenerateInitializationVector(encContext);
				encContext.SetInitVector(initVector);
			}
		}
		return o.ApplyPrivateKeyCipher(bytes, encContext, encryptIt);
	}
}
