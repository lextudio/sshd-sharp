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

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KeyTypeNamesSupport {
	/*
	 * @return The case insensitive {@link NavigableSet} of {@code OpenSSH} key type names that are supported by this
	 *         decoder - e.g., {@code ssh-rsa, ssh-dss, ecdsa-sha2-nistp384}. This is not a single name - e.g., ECDSA
	 *         keys have several curve names. <B>Caveat:</B> this collection may be un-modifiable...
	 */
	NavigableSet<string> GetSupportedKeyTypes();

	/*
	 * @param  <S>        Generic supporter type
	 * @param  typeName   The {@code OpenSSH} key type e.g., {@code ssh-rsa, ssh-dss, ecdsa-sha2-nistp384}. Ignored if
	 *                    {@code null}/empty.
	 * @param  supporters The {@link KeyTypeNamesSupport}-ers to query - ignored if {@code null}/empty.
	 * @return            The <U>first</U> instance whose {@link #getSupportedKeyTypes()} contains the type name.
	 */
	public static S FindSupporterByKeyTypeName<S>(string typeName, Collection<S> supporters) where S : KeyTypeNamesSupport {
		return (GenericUtils.IsEmpty(Strings.Chars(typeName)) || GenericUtils.IsEmpty(supporters)) ? default : supporters.Stream().Filter(new PredicateLambda<S>((s) => {
			Collection<string> names = (s == null) ? Collections.EmptyNavigableSet<string>() : s.GetSupportedKeyTypes();
			return GenericUtils.IsNotEmpty(names) && names.Contains(typeName);
		})).FindFirst().OrElse(default);
	}
}

public sealed class KeyTypeNamesSupportLambda(System.Func<NavigableSet<string>> body) : KeyTypeNamesSupport {
	public NavigableSet<string> GetSupportedKeyTypes() {
		return body();
	}
}
