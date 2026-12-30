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
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using FactoryManager = SshdSharp.Common.FactoryManager;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractIoServiceFactoryFactory : AbstractLoggingBean, IoServiceFactoryFactory {
	private global::SshdSharp.Common.Factory<CloseableExecutorService> executorServiceFactory;

	/*
	 * @param factory The {@link CloseableExecutorService} factory to use for spawning threads. If {@code null} then an
	 *                internal service will be allocated.
	 */
	protected internal AbstractIoServiceFactoryFactory(global::SshdSharp.Common.Factory<CloseableExecutorService> factory) {
		executorServiceFactory = factory;
	}

	public virtual global::SshdSharp.Common.Factory<CloseableExecutorService> GetExecutorServiceFactory() {
		return executorServiceFactory;
	}

	public virtual void SetExecutorServiceFactory(global::SshdSharp.Common.Factory<CloseableExecutorService> factory) {
		executorServiceFactory = factory;
	}

	protected internal virtual CloseableExecutorService NewExecutor() {
		return executorServiceFactory != null ? executorServiceFactory.Create() : null;
	}

	public abstract IoServiceFactory Create(FactoryManager a0);
}
