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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IExecutorServiceCarrier = SshdSharp.Common.Util.Threads.IExecutorServiceCarrier;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IFactoryManagerHolder = SshdSharp.Common.IFactoryManagerHolder;

public abstract class AbstractIoServiceFactory : AbstractCloseable, IIoServiceFactory, IFactoryManagerHolder, IExecutorServiceCarrier {
	private IIoServiceEventListener eventListener;

	private readonly IFactoryManager manager;

	private readonly ICloseableExecutorService executor;

	protected internal AbstractIoServiceFactory(IFactoryManager factoryManager, ICloseableExecutorService executorService) {
		manager = Objects.RequireNonNull<IFactoryManager>(factoryManager, "No factory manager provided");
		executor = Objects.RequireNonNull<ICloseableExecutorService>(executorService, "No executor service provided");
		eventListener = factoryManager.IoServiceEventListener;
	}

	public IFactoryManager FactoryManager => manager;

	public ICloseableExecutorService ExecutorService => executor;

	public virtual IIoServiceEventListener IoServiceEventListener {
		get {
			return eventListener;
		}
		set {
			eventListener = value;
		}
	}

	protected internal override void DoCloseImmediately() {
		try {
			ICloseableExecutorService service = ExecutorService;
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

	protected internal virtual S AutowireCreatedService<S>(S service) where S : IIoService {
		if (service == null) {
			return service;
		}
		service.IoServiceEventListener = IoServiceEventListener;
		return service;
	}

	public static int GetNioWorkers(IFactoryManager manager) {
		return CoreModuleProperties.NioWorkers.GetRequired(manager).Value;
	}

	public abstract IIoAcceptor CreateAcceptor(IIoHandler a0);

	public abstract IIoConnector CreateConnector(IIoHandler a0);
}
