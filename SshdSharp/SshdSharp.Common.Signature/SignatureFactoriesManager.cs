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

/*
 * Manage the list of named factories for <code>Signature</code>.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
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
		List<global::SshdSharp.Common.NamedFactory<Signature>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Signature>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Signature>>(ValidateUtils.CheckNotNullAndNotEmpty<SignatureFactory, List<SignatureFactory>>(result.GetParsedFactories(), "No supported signature factories: %s", names)));
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported signature factories found: %s", unsupported);
		SetSignatureFactories(factories);
	}

	/*
	 * Attempts to use the primary manager's signature factories if not {@code null}/empty, otherwise uses the secondary
	 * ones (regardless of whether there are any...)
	 *
	 * @param  primary   The primary {@link SignatureFactoriesManager}
	 * @param  secondary The secondary {@link SignatureFactoriesManager}
	 * @return           The resolved signature factories - may be {@code null}/empty
	 * @see              #getSignatureFactories(SignatureFactoriesManager)
	 */
	public static List<global::SshdSharp.Common.NamedFactory<Signature>> ResolveSignatureFactories(SignatureFactoriesManager primary, SignatureFactoriesManager secondary) {
		List<global::SshdSharp.Common.NamedFactory<Signature>> factories = SignatureFactoriesManager.GetSignatureFactories(primary);
		return GenericUtils.IsEmpty(factories) ? SignatureFactoriesManager.GetSignatureFactories(secondary) : factories;
	}

	/*
	 * @param  manager The {@link SignatureFactoriesManager} instance - ignored if {@code null}
	 * @return         The associated list of named <code>Signature</code> factories or {@code null} if no manager
	 *                 instance
	 */
	public static List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories(SignatureFactoriesManager manager) {
		return (manager == null) ? null : manager.GetSignatureFactories();
	}
}
