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
namespace SshdSharp.Common.Config.Keys.Loader.Openssh;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class OpenSSHParserContext {
	public const string NONE_CIPHER = "none";

	public static readonly Predicate<string> IS_NONE_CIPHER = new PredicateLambda<string>((c) => GenericUtils.IsEmpty(Strings.Chars(c)) || NONE_CIPHER.EqualsIgnoreCase(c));

	private string cipherName;

	private OpenSSHKdfOptions kdfOptions;

	public OpenSSHParserContext() {
	}

	public OpenSSHParserContext(string cipherName, OpenSSHKdfOptions kdfOptions) {
		SetCipherName(cipherName);
		SetKdfOptions(kdfOptions);
	}

	public virtual bool IsEncrypted() {
		if (!IS_NONE_CIPHER.Test(GetCipherName())) {
			return true;
		}
		OpenSSHKdfOptions options = GetKdfOptions();
		return (options != null) && options.IsEncrypted();
	}

	public virtual string GetCipherName() {
		return cipherName;
	}

	public virtual void SetCipherName(string cipherName) {
		this.cipherName = cipherName;
	}

	public virtual OpenSSHKdfOptions GetKdfOptions() {
		return kdfOptions;
	}

	public virtual void SetKdfOptions(OpenSSHKdfOptions kdfOptions) {
		this.kdfOptions = kdfOptions;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[cipher=" + GetCipherName() + ", kdfOptions=" + GetKdfOptions() + "]";
	}
}
