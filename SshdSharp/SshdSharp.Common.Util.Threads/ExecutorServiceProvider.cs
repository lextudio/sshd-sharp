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
namespace SshdSharp.Common.Util.Threads;

using Sharpen;

[Sharpen.JavaName("ExecutorServiceProvider")]
public interface IExecutorServiceProvider {
	/// <returns>
	/// A <c>Supplier</c> of <see cref="ICloseableExecutorService"/> to be used when asynchronous execution required.
	///         If <c>null</c> then a single-threaded ad-hoc service is used.
	/// </returns>
	Supplier<ICloseableExecutorService> GetExecutorServiceProvider();

	ICloseableExecutorService ResolveExecutorService() {
		Supplier<ICloseableExecutorService> provider = GetExecutorServiceProvider();
		return (provider == null) ? null : provider.Get();
	}
}

public sealed class ExecutorServiceProviderLambda(System.Func<Supplier<ICloseableExecutorService>> body) : IExecutorServiceProvider {
	public Supplier<ICloseableExecutorService> GetExecutorServiceProvider() {
		return body();
	}
}
