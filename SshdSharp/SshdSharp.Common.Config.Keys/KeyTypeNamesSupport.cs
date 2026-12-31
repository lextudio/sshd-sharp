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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>TODO Add javadoc</summary>
[Sharpen.JavaName("KeyTypeNamesSupport")]
public interface IKeyTypeNamesSupport {
	/// <summary>
	/// The case insensitive <c>NavigableSet</c> of <c>OpenSSH</c> key type names that are supported by this
	///         decoder - e.g., <c>ssh-rsa, ssh-dss, ecdsa-sha2-nistp384</c>. This is not a single name - e.g., ECDSA
	///         keys have several curve names. Caveat: this collection may be un-modifiable...
	/// </summary>
	/// <value>
	/// The case insensitive <c>NavigableSet</c> of <c>OpenSSH</c> key type names that are supported by this
	///         decoder - e.g., <c>ssh-rsa, ssh-dss, ecdsa-sha2-nistp384</c>. This is not a single name - e.g., ECDSA
	///         keys have several curve names. Caveat: this collection may be un-modifiable...
	/// </value>
	NavigableSet<string> SupportedKeyTypes { get; }

	/// <typeparam name="S">Generic supporter type</typeparam>
	/// <param name="typeName">
	/// The <c>OpenSSH</c> key type e.g., <c>ssh-rsa, ssh-dss, ecdsa-sha2-nistp384</c>. Ignored if
	///                    <c>null</c>/empty.
	/// </param>
	/// <param name="supporters">The <see cref="IKeyTypeNamesSupport"/>-ers to query - ignored if <c>null</c>/empty.</param>
	/// <returns>
	/// The first instance whose <see cref="IKeyTypeNamesSupport.SupportedKeyTypes"/> contains the type name.
	/// </returns>
	public static S FindSupporterByKeyTypeName<S>(string typeName, Collection<S> supporters) where S : IKeyTypeNamesSupport {
		return (GenericUtils.IsEmpty(Strings.Chars(typeName)) || GenericUtils.IsEmpty(supporters)) ? default : supporters.Stream().Filter(new PredicateLambda<S>((s) => {
			Collection<string> names = (s == null) ? Collections.EmptyNavigableSet<string>() : s.SupportedKeyTypes;
			return GenericUtils.IsNotEmpty(names) && names.Contains(typeName);
		})).FindFirst().OrElse(default);
	}
}

public sealed class KeyTypeNamesSupportLambda(System.Func<NavigableSet<string>> body) : IKeyTypeNamesSupport {
	public NavigableSet<string> SupportedKeyTypes => body();
}
