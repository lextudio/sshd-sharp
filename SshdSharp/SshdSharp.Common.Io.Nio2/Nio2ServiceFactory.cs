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
using AbstractIoServiceFactory = SshdSharp.Common.Io.AbstractIoServiceFactory;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using FactoryManager = SshdSharp.Common.FactoryManager;
using IoAcceptor = SshdSharp.Common.Io.IoAcceptor;
using IoConnector = SshdSharp.Common.Io.IoConnector;
using IoHandler = SshdSharp.Common.Io.IoHandler;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class Nio2ServiceFactory : AbstractIoServiceFactory {
	private readonly AsynchronousChannelGroup group;

	private readonly CloseableExecutorService resuming;

	public Nio2ServiceFactory(FactoryManager factoryManager, CloseableExecutorService service, CloseableExecutorService resumeTasks) : base(factoryManager, ThreadUtils.NewFixedThreadPoolIf(service, factoryManager.ToString() + "-nio2", AbstractIoServiceFactory.GetNioWorkers(factoryManager))) {
		try {
			group = AsynchronousChannelGroup.WithThreadPool(ThreadUtils.NoClose(GetExecutorService()));
			resuming = ThreadUtils.NewFixedThreadPoolIf(resumeTasks, factoryManager.ToString() + "-nio2-resume", AbstractIoServiceFactory.GetNioWorkers(factoryManager));
		}
		catch (System.IO.IOException e) {
			Warn("Failed ({}) to start async. channel group: {}", e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
	}

	public override IoConnector CreateConnector(IoHandler handler) {
		return AutowireCreatedService<Nio2Connector>(new Nio2Connector(this, GetFactoryManager(), handler, group, resuming));
	}

	public override IoAcceptor CreateAcceptor(IoHandler handler) {
		return AutowireCreatedService<Nio2Acceptor>(new Nio2Acceptor(this, GetFactoryManager(), handler, group, resuming));
	}

	public virtual Nio2Session CreateSession(Nio2Service service, IoHandler handler, AsynchronousSocketChannel socket, SocketAddress address) {
		return new Nio2Session(service, GetFactoryManager(), handler, socket, address);
	}

	protected internal override void DoCloseImmediately() {
		try {
			if (!resuming.IsShutdown()) {
				resuming.ShutdownNow();
			}
			if (!group.IsShutdown()) {
				log.Debug("Shutdown group");
				group.ShutdownNow();
				// if we protect the executor then the await will fail since we didn't really shut it down...
				if (group.AwaitTermination(5, TimeUnit.SECONDS)) {
					log.Debug("Group successfully shut down");
				}
				else {
					log.Debug("Not all group tasks terminated");
				}
			}
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			log.Debug("Exception caught while closing channel group", e);
		}
		finally {
			base.DoCloseImmediately();
		}
	}
}
