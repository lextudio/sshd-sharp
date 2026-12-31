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
using INamedResource = SshdSharp.Common.INamedResource;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

[Sharpen.JavaName("SecurityProviderChoice")]
public interface ISecurityProviderChoice : INamedResource {
	internal sealed class SecurityProviderChoice_1 : ISecurityProviderChoice {
		internal SecurityProviderChoice_1() {
		}

		public string Name => null;

		public bool IsNamedProviderUsed => false;

		public Provider SecurityProvider => null;

		public override string ToString() {
			return "EMPTY";
		}
	}

	[Sharpen.JavaName("EMPTY")] public static readonly ISecurityProviderChoice Empty = new SecurityProviderChoice_1();

	/// <summary>
	/// <c>true</c> if to use the provider's name rather than its <c>Provider</c> instance -
	///         default=<c>true</c>.
	/// </summary>
	/// <value>
	/// <c>true</c> if to use the provider's name rather than its <c>Provider</c> instance -
	///         default=<c>true</c>.
	/// </value>
	bool IsNamedProviderUsed => true;

	/// <summary>Retrieves the underlying <c>Provider</c>'s name.</summary>
	/// <value>the <c>Provider</c>'s name</value>
	string ProviderName {
		get {
			// By default, assume choice name and provider name are the same. For a SecurityProviderRegistrar, these may be
			// different!
			return Name;
		}
	}

	/// <summary>
	/// The security <c>Provider</c> to use in case <see cref="ISecurityProviderChoice.IsNamedProviderUsed"/> is <c>false</c>. Can be
	///         <c>null</c> if <see cref="ISecurityProviderChoice.IsNamedProviderUsed"/> is <c>true</c>, but not recommended.
	/// </summary>
	/// <value>
	/// The security <c>Provider</c> to use in case <see cref="ISecurityProviderChoice.IsNamedProviderUsed"/> is <c>false</c>. Can be
	///         <c>null</c> if <see cref="ISecurityProviderChoice.IsNamedProviderUsed"/> is <c>true</c>, but not recommended.
	/// </value>
	Provider SecurityProvider { get; }

	internal sealed class SecurityProviderChoice_2 : ISecurityProviderChoice {
		internal SecurityProviderChoice_2(string val_name) {
			this.val_name = val_name;
			Init_();
		}

		internal string s;

		public string Name => val_name;

		public bool IsNamedProviderUsed => true;

		public Provider SecurityProvider => null;

		public override string ToString() {
			return s;
		}

		private void Init_() {
			s = (typeof(ISecurityProviderChoice)).GetSimpleName() + "[" + val_name + "]";
		}

		internal readonly string val_name;
	}

	public static ISecurityProviderChoice ToSecurityProviderChoice(string name) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No name provided");
		return new SecurityProviderChoice_2(name);
	}

	internal sealed class SecurityProviderChoice_3 : ISecurityProviderChoice {
		internal SecurityProviderChoice_3(Provider val_provider) {
			this.val_provider = val_provider;
			Init_();
		}

		internal string s;

		public string Name => val_provider.GetName();

		public bool IsNamedProviderUsed => false;

		public Provider SecurityProvider => val_provider;

		public override string ToString() {
			return s;
		}

		private void Init_() {
			s = (typeof(ISecurityProviderChoice)).GetSimpleName() + "[" + (typeof(Provider)).GetSimpleName() + "]" + "[" + val_provider.GetName() + "]";
		}

		internal readonly Provider val_provider;
	}

	public static ISecurityProviderChoice ToSecurityProviderChoice(Provider provider) {
		Objects.RequireNonNull<Provider>(provider, "No provider instance");
		return new SecurityProviderChoice_3(provider);
	}

	public static Provider CreateProviderInstance(System.Type anchor, string providerClassName) {
		return ThreadUtils.CreateDefaultInstance<Provider>(anchor, typeof(Provider), providerClassName);
	}
}
