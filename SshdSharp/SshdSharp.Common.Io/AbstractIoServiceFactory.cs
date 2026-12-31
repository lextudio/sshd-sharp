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
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using ExecutorServiceCarrier = SshdSharp.Common.Util.Threads.ExecutorServiceCarrier;
using FactoryManagerHolder = SshdSharp.Common.FactoryManagerHolder;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractIoServiceFactory : AbstractCloseable, IoServiceFactory, FactoryManagerHolder, ExecutorServiceCarrier {
	private global::SshdSharp.Common.Io.IoServiceEventListener eventListener;

	private readonly global::SshdSharp.Common.FactoryManager manager;

	private readonly CloseableExecutorService executor;

	protected internal AbstractIoServiceFactory(global::SshdSharp.Common.FactoryManager factoryManager, CloseableExecutorService executorService) {
		manager = Objects.RequireNonNull<global::SshdSharp.Common.FactoryManager>(factoryManager, "No factory manager provided");
		executor = Objects.RequireNonNull<CloseableExecutorService>(executorService, "No executor service provided");
		eventListener = factoryManager.IoServiceEventListener;
	}

	public global::SshdSharp.Common.FactoryManager FactoryManager => manager;

	public CloseableExecutorService ExecutorService => executor;

	public virtual global::SshdSharp.Common.Io.IoServiceEventListener IoServiceEventListener {
		get {
			return eventListener;
		}
		set {
			eventListener = value;
		}
	}

	protected internal override void DoCloseImmediately() {
		try {
			CloseableExecutorService service = ExecutorService;
			if ((service != null) && (!service.IsShutdown())) {
				log.Debug("Shutdown executor");
				service.ShutdownNow();
				if (service.AwaitTermination(5, TimeUnit.SECONDS)) {
					log.Debug("Shutdown complete");
				}
				else {
					log.Debug("Not all tasks terminated");
				}
			}
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			log.Debug("Exception caught while closing executor", e);
		}
		finally {
			base.DoCloseImmediately();
		}
	}

	protected internal virtual S AutowireCreatedService<S>(S service) where S : IoService {
		if (service == null) {
			return service;
		}
		service.IoServiceEventListener = IoServiceEventListener;
		return service;
	}

	public static int GetNioWorkers(global::SshdSharp.Common.FactoryManager manager) {
		return CoreModuleProperties.NIO_WORKERS.GetRequired(manager).Value;
	}

	public abstract IoAcceptor CreateAcceptor(IoHandler a0);

	public abstract IoConnector CreateConnector(IoHandler a0);
}
