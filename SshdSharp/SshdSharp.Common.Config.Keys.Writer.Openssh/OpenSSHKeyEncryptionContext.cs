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
namespace SshdSharp.Common.Config.Keys.Writer.Openssh;

using Sharpen;
using PrivateKeyEncryptionContext = SshdSharp.Common.Config.Keys.Loader.PrivateKeyEncryptionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// A <see cref="PrivateKeyEncryptionContext"/> for use with a <see cref="OpenSSHKeyPairResourceWriter"/>.
/// </summary>
public class OpenSSHKeyEncryptionContext : PrivateKeyEncryptionContext {
	/// <summary>Default number of bcrypt KDF rounds to apply.</summary>
	[Sharpen.JavaName("DEFAULT_KDF_ROUNDS")] public const int DefaultKdfRounds = 16;

	[Sharpen.JavaName("AES")] public const string Aes = "AES";

	private int kdfRounds = DefaultKdfRounds;

	public OpenSSHKeyEncryptionContext() {
		CipherMode = "CTR";
		// Set default to CTR, as in OpenSSH
	}

	public override string CipherName {
		get {
			return Aes;
		}
		set {
			ValidateUtils.CheckTrue((value != null) && value.EqualsIgnoreCase(Aes), "OpenSSHKeyEncryptionContext works only with AES encryption");
		}
	}

	/// <summary>Retrieves the number of KDF rounds to apply.</summary>
	/// <value>
	/// the default number of KDF rounds, &gt;= <see cref="OpenSSHKeyEncryptionContext.DefaultKdfRounds"/>
	/// </value>
	public virtual int KdfRounds {
		get {
			return kdfRounds;
		}
		set {
			this.kdfRounds = JavaMath.Max(DefaultKdfRounds, value);
		}
	}

	/// <summary>The cipher's factory name.</summary>
	/// <value>the cipher's factory name.</value>
	protected internal virtual string CipherFactoryName => CipherName.ToLowerCase() + CipherType + '-' + CipherMode.ToLowerCase();
}
