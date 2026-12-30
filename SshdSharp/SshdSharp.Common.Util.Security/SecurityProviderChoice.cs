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
namespace SshdSharp.Common.Util.Security;

using Sharpen;
using NamedResource = SshdSharp.Common.NamedResource;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SecurityProviderChoice : NamedResource {
	internal sealed class SecurityProviderChoice_1 : SecurityProviderChoice {
		internal SecurityProviderChoice_1() {
		}

		public string GetName() {
			return null;
		}

		public bool IsNamedProviderUsed() {
			return false;
		}

		public Provider GetSecurityProvider() {
			return null;
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	public static readonly SecurityProviderChoice EMPTY = new SecurityProviderChoice_1();

	/*
	 * @return {@code true} if to use the provider's name rather than its {@link Provider} instance -
	 *         default={@code true}.
	 */
	bool IsNamedProviderUsed() {
		return true;
	}

	/*
	 * Retrieves the underlying {@link Provider}'s name.
	 *
	 * @return the {@link Provider}'s name
	 */
	string GetProviderName() {
		// By default, assume choice name and provider name are the same. For a SecurityProviderRegistrar, these may be
		// different!
		return GetName();
	}

	/*
	 * @return The security {@link Provider} to use in case {@link #isNamedProviderUsed()} is {@code false}. Can be
	 *         {@code null} if {@link #isNamedProviderUsed()} is {@code true}, but not recommended.
	 */
	Provider GetSecurityProvider();

	internal sealed class SecurityProviderChoice_2 : SecurityProviderChoice {
		internal SecurityProviderChoice_2(string val_name) {
			this.val_name = val_name;
			Init_();
		}

		internal string s;

		public string GetName() {
			return val_name;
		}

		public bool IsNamedProviderUsed() {
			return true;
		}

		public Provider GetSecurityProvider() {
			return null;
		}

		public override string ToString() {
			return s;
		}

		private void Init_() {
			s = (typeof(SecurityProviderChoice)).GetSimpleName() + "[" + val_name + "]";
		}

		internal readonly string val_name;
	}

	public static SecurityProviderChoice ToSecurityProviderChoice(string name) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No name provided");
		return new SecurityProviderChoice_2(name);
	}

	internal sealed class SecurityProviderChoice_3 : SecurityProviderChoice {
		internal SecurityProviderChoice_3(Provider val_provider) {
			this.val_provider = val_provider;
			Init_();
		}

		internal string s;

		public string GetName() {
			return val_provider.GetName();
		}

		public bool IsNamedProviderUsed() {
			return false;
		}

		public Provider GetSecurityProvider() {
			return val_provider;
		}

		public override string ToString() {
			return s;
		}

		private void Init_() {
			s = (typeof(SecurityProviderChoice)).GetSimpleName() + "[" + (typeof(Provider)).GetSimpleName() + "]" + "[" + val_provider.GetName() + "]";
		}

		internal readonly Provider val_provider;
	}

	public static SecurityProviderChoice ToSecurityProviderChoice(Provider provider) {
		Objects.RequireNonNull<Provider>(provider, "No provider instance");
		return new SecurityProviderChoice_3(provider);
	}

	public static Provider CreateProviderInstance(System.Type anchor, string providerClassName) {
		return ThreadUtils.CreateDefaultInstance<Provider>(anchor, typeof(Provider), providerClassName);
	}
}
