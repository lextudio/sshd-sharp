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
namespace SshdSharp.Common.Io.Nio2;

using Sharpen;
using AbstractIoServiceFactoryFactory = SshdSharp.Common.Io.AbstractIoServiceFactoryFactory;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IIoServiceFactory = SshdSharp.Common.Io.IIoServiceFactory;

public class Nio2ServiceFactoryFactory : AbstractIoServiceFactoryFactory {
	public Nio2ServiceFactoryFactory() : this(null) {
	}

	/// <param name="executors">
	/// The <see cref="ICloseableExecutorService"/> to use for spawning threads. If <c>null</c> then an
	///                  internal service is allocated - in which case it is automatically shutdown
	/// </param>
	public Nio2ServiceFactoryFactory(global::SshdSharp.Common.IFactory<ICloseableExecutorService> executors) : base(executors) {
		// Make sure NIO2 is available
		Objects.RequireNonNull<System.Type>(typeof(AsynchronousChannel), "Missing NIO2 class");
	}

	public override IIoServiceFactory Create(IFactoryManager manager) {
		return new Nio2ServiceFactory(manager, NewExecutor(), NewExecutor());
	}
}
