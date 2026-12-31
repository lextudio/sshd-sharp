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
namespace SshdSharp.Common.Signature;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Manage the list of named factories for <c>Signature</c>.</summary>
public interface SignatureFactoriesManager : SignatureFactoriesHolder {
	void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories);

	void SetSignatureFactoriesNameList(string names) {
		SetSignatureFactoriesNames(GenericUtils.Split(names, ','));
	}

	void SetSignatureFactoriesNames(params string[] names) {
		SetSignatureFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetSignatureFactoriesNames(Collection<string> names) {
		BuiltinSignatures.ParseResult result = BuiltinSignatures.ParseSignatureList(names);
		List<global::SshdSharp.Common.NamedFactory<Signature>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Signature>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Signature>>(ValidateUtils.CheckNotNullAndNotEmpty<SignatureFactory, List<SignatureFactory>>(result.ParsedFactories, "No supported signature factories: %s", names)));
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported signature factories found: %s", unsupported);
		SetSignatureFactories(factories);
	}

	/// <summary>
	/// Attempts to use the primary manager's signature factories if not <c>null</c>/empty, otherwise uses the secondary
	/// ones (regardless of whether there are any...)
	/// </summary>
	/// <param name="primary">The primary <see cref="SignatureFactoriesManager"/></param>
	/// <param name="secondary">The secondary <see cref="SignatureFactoriesManager"/></param>
	/// <returns>The resolved signature factories - may be <c>null</c>/empty</returns>
	/// <seealso cref="SignatureFactoriesManager.GetSignatureFactories"/>
	public static List<global::SshdSharp.Common.NamedFactory<Signature>> ResolveSignatureFactories(SignatureFactoriesManager primary, SignatureFactoriesManager secondary) {
		List<global::SshdSharp.Common.NamedFactory<Signature>> factories = SignatureFactoriesManager.GetSignatureFactories(primary);
		return GenericUtils.IsEmpty(factories) ? SignatureFactoriesManager.GetSignatureFactories(secondary) : factories;
	}

	/// <param name="manager">The <see cref="SignatureFactoriesManager"/> instance - ignored if <c>null</c></param>
	/// <returns>
	/// The associated list of named <c>Signature</c> factories or <c>null</c> if no manager
	///                 instance
	/// </returns>
	public static List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories(SignatureFactoriesManager manager) {
		return (manager == null) ? null : manager.SignatureFactories;
	}
}
