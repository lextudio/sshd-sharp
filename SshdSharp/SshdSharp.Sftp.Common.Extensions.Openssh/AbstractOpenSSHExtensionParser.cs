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
namespace SshdSharp.Sftp.Common.Extensions.Openssh;

using Sharpen;
using NamedResource = SshdSharp.Common.NamedResource;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Base class for various {@code XXX@openssh.com} extension data reports
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractOpenSSHExtensionParser : global::SshdSharp.Sftp.Common.Extensions.AbstractParser<AbstractOpenSSHExtensionParser.OpenSSHExtension> {
	public class OpenSSHExtension : NamedResource {
		internal readonly string name;

		internal string version;

		public OpenSSHExtension(string name) : this(name, null) {
		}

		public OpenSSHExtension(string name, string version) {
			this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No extension name");
			this.version = version;
		}

		public string GetName() {
			return name;
		}

		public virtual string GetVersion() {
			return version;
		}

		public virtual void SetVersion(string version) {
			this.version = version;
		}

		public override int GetHashCode() {
			return Objects.Hash(GetName(), GetVersion());
		}

		public override bool Equals(object obj) {
			if (obj == null) {
				return false;
			}
			if ((object)this == (object)obj) {
				return true;
			}
			if (this.GetType() != obj.GetType()) {
				return false;
			}
			AbstractOpenSSHExtensionParser.OpenSSHExtension other = (AbstractOpenSSHExtensionParser.OpenSSHExtension)obj;
			return Objects.Equals(GetName(), other.GetName()) && Objects.Equals(GetVersion(), other.GetVersion());
		}

		public virtual AbstractOpenSSHExtensionParser.OpenSSHExtension Clone() {
			try {
				return ((AbstractOpenSSHExtensionParser.OpenSSHExtension)this.GetType().Cast(MemberwiseClone()));
			}
			catch (System.NotSupportedException e) {
				throw new System.NotSupportedException("Unexpected clone exception " + ToString() + ": " + e.Message);
			}
		}

		public override string ToString() {
			return GetName() + " " + GetVersion();
		}
	}

	protected internal AbstractOpenSSHExtensionParser(string name) : base(name) {
	}

	public override AbstractOpenSSHExtensionParser.OpenSSHExtension Parse(byte[] input, int offset, int len) {
		return Parse(Strings.New(input, offset, len, StandardCharsets.UTF_8));
	}

	public virtual AbstractOpenSSHExtensionParser.OpenSSHExtension Parse(string version) {
		return new AbstractOpenSSHExtensionParser.OpenSSHExtension(GetName(), version);
	}
}
