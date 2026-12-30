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
namespace SshdSharp.Common.Auth;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @param  <S> Type of session being managed
 * @param  <M> Type of {@code UserAuth} being used
 * @param  <F> Type of user authentication mechanism factory
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface UserAuthFactoriesManager<S, M, F> where S : SessionContext where M : UserAuthInstance<S> where F : UserAuthMethodFactory<S, M> {
	/*
	 * Retrieve the list of named factories for <code>UserAuth</code> objects.
	 *
	 * @return a list of named <code>UserAuth</code> factories, never {@code null}/empty
	 */
	List<F> GetUserAuthFactories();

	string GetUserAuthFactoriesNameList() {
		return NamedResource.GetNames<F>(GetUserAuthFactories());
	}

	List<string> GetUserAuthFactoriesNames() {
		return NamedResource.GetNameList<F>(GetUserAuthFactories());
	}

	void SetUserAuthFactories(List<F> userAuthFactories);

	void SetUserAuthFactoriesNameList(string names) {
		SetUserAuthFactoriesNames(GenericUtils.Split(names, ','));
	}

	void SetUserAuthFactoriesNames(params string[] names) {
		SetUserAuthFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetUserAuthFactoriesNames(Collection<string> names);
}
