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
namespace SshdSharp.Common.Io;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;

public abstract class AbstractIoServiceFactoryFactory : AbstractLoggingBean, IIoServiceFactoryFactory {
	private global::SshdSharp.Common.IFactory<ICloseableExecutorService> executorServiceFactory;

	/// <param name="factory">
	/// The <see cref="ICloseableExecutorService"/> factory to use for spawning threads. If <c>null</c> then an
	///                internal service will be allocated.
	/// </param>
	protected internal AbstractIoServiceFactoryFactory(global::SshdSharp.Common.IFactory<ICloseableExecutorService> factory) {
		executorServiceFactory = factory;
	}

	public virtual global::SshdSharp.Common.IFactory<ICloseableExecutorService> ExecutorServiceFactory => executorServiceFactory;

	public virtual void SetExecutorServiceFactory(global::SshdSharp.Common.IFactory<ICloseableExecutorService> factory) {
		executorServiceFactory = factory;
	}

	protected internal virtual ICloseableExecutorService NewExecutor() {
		return executorServiceFactory != null ? executorServiceFactory.Create() : null;
	}

	public abstract IIoServiceFactory Create(IFactoryManager a0);
}
