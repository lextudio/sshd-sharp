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
namespace SshdSharp.Common.Keyprovider;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class FileHostKeyCertificateProvider : AbstractLoggingBean, HostKeyCertificateProvider {
	private readonly Collection<Path> files;

	public FileHostKeyCertificateProvider(Path path) : this((path == null) ? Collections.EmptyList<Path>() : Collections.SingletonList<Path>(path)) {
	}

	public FileHostKeyCertificateProvider(params Path[] files) : this(GenericUtils.IsEmpty<Path>(files) ? Collections.EmptyList<Path>() : Arrays.AsList<Path>(files)) {
	}

	public FileHostKeyCertificateProvider(Collection<Path> files) {
		this.files = ValidateUtils.CheckNotNullAndNotEmpty<Path, Collection<Path>>(files, "No paths provided");
	}

	public virtual Collection<Path> GetPaths() {
		return files;
	}

	public virtual Iterable<OpenSshCertificate> LoadCertificates(SessionContext session) {
		Collection<Path> keyPaths = GetPaths();
		List<OpenSshCertificate> certificates = new ArrayList<OpenSshCertificate>();
		bool debugEnabled = log.IsDebugEnabled();
		foreach (Path file in keyPaths) {
			if (debugEnabled) {
				log.Debug("loadCertificates({}) loading file {}", session, file);
			}
			Collection<string> lines = Files.ReadAllLines(file, StandardCharsets.UTF_8);
			int lineNumber = 0;
			foreach (string line_each in lines) {
				string line = line_each;
				lineNumber++;
				line = GenericUtils.ReplaceWhitespaceAndTrim(line);
				if (GenericUtils.IsEmpty(Strings.Chars(line)) || (line[0] == '#')) {
					continue;
				}
				PublicKeyEntry publicKeyEntry = PublicKeyEntry.ParsePublicKeyEntry(line);
				if (publicKeyEntry == null) {
					continue;
				}
				PublicKey publicKey = publicKeyEntry.ResolvePublicKey(session, null, null);
				if (publicKey == null) {
					continue;
				}
				if (!(publicKey is OpenSshCertificate)) {
					throw new InvalidKeyException("Got unexpected key type in " + file + "; line " + lineNumber + ". Expected OpenSSHCertificate.");
				}
				if (!OpenSshCertificate.Type.HOST.Equals(((OpenSshCertificate)publicKey).GetType())) {
					throw new InvalidKeyException("OpenSSHCertificate in " + file + ", line " + lineNumber + ", is not a host certificate.");
				}
				certificates.Add((OpenSshCertificate)publicKey);
			}
		}
		return certificates;
	}
}
