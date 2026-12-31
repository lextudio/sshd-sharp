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
namespace SshdSharp.Common.Session;

using Sharpen;

/// <typeparam name="S">Type of <see cref="ISession"/> being held</typeparam>
[Sharpen.JavaName("SessionHolder")]
public interface ISessionHolder<out S> : ISessionContextHolder where S : ISession {
	ISessionContext SessionContext => Session;

	S Session { get; }

	ISessionContext ISessionContextHolder.SessionContext => SessionContext;
}

public sealed class SessionHolderLambda<S>(System.Func<S> body) : ISessionHolder<S> where S : ISession {
	public S Session => body();
}
