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
namespace SshdSharp.Client.Auth.Password;

using Sharpen;
using AbstractUserAuthFactory = SshdSharp.Client.Auth.AbstractUserAuthFactory;
using IClientSession = SshdSharp.Client.Session.IClientSession;

public class UserAuthPasswordFactory : AbstractUserAuthFactory {
	public const string NAME = "password";

	[Sharpen.JavaName("INSTANCE")] public static readonly UserAuthPasswordFactory Instance = new UserAuthPasswordFactory();

	public UserAuthPasswordFactory() : base(NAME) {
	}

	public override UserAuthPassword CreateUserAuth(IClientSession session) {
		return new UserAuthPassword();
	}
}
