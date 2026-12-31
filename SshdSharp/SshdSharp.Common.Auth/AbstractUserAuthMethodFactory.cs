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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <typeparam name="S">The type of <see cref="ISessionContext"/> being provided</typeparam>
/// <typeparam name="M">Type of user authentication method</typeparam>
public abstract class AbstractUserAuthMethodFactory<S, M> : AbstractLoggingBean, IUserAuthMethodFactory<S, M> where S : ISessionContext where M : IUserAuthInstance<S> {
	internal readonly string name;

	protected internal AbstractUserAuthMethodFactory(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No factory name provided");
	}

	public string Name => name;

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Name + "]";
	}

	public abstract M CreateUserAuth(S a0);
}
