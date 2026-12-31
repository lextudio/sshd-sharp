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
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <typeparam name="S">Type of session being managed</typeparam>
/// <typeparam name="M">Type of <c>UserAuth</c> being used</typeparam>
/// <typeparam name="F">Type of user authentication mechanism factory</typeparam>
[Sharpen.JavaName("UserAuthFactoriesManager")]
public interface IUserAuthFactoriesManager<S, M, F> where S : ISessionContext where M : IUserAuthInstance<S> where F : IUserAuthMethodFactory<S, M> {
	/// <summary>Retrieve the list of named factories for <c>UserAuth</c> objects.</summary>
	/// <value>a list of named <c>UserAuth</c> factories, never <c>null</c>/empty</value>
	List<F> UserAuthFactories { get; set; }

	string UserAuthFactoriesNameList {
		get {
			return INamedResource.GetNames<F>(UserAuthFactories);
		}
		set {
			SetUserAuthFactoriesNames(GenericUtils.Split(value, ','));
		}
	}

	List<string> UserAuthFactoriesNames => INamedResource.GetNameList<F>(UserAuthFactories);

	void SetUserAuthFactoriesNames(params string[] names) {
		SetUserAuthFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetUserAuthFactoriesNames(Collection<string> names);
}
