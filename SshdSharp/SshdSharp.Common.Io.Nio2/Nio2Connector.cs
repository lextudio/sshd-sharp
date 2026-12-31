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
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using CancelFuture = SshdSharp.Common.Future.CancelFuture;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultIoConnectFuture = SshdSharp.Common.Io.DefaultIoConnectFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using IoConnectFuture = SshdSharp.Common.Io.IoConnectFuture;
using IoConnector = SshdSharp.Common.Io.IoConnector;
using IoSession = SshdSharp.Common.Io.IoSession;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class Nio2Connector : Nio2Service, IoConnector {
	private readonly Nio2ServiceFactory nio2ServiceFactory;

	public Nio2Connector(Nio2ServiceFactory nio2ServiceFactory, PropertyResolver propertyResolver, global::SshdSharp.Common.Io.IoHandler handler, AsynchronousChannelGroup group, global::Sharpen.ExecutorService resumeTasks) : base(propertyResolver, handler, group, resumeTasks) {
		this.nio2ServiceFactory = nio2ServiceFactory;
	}

	public virtual IoConnectFuture Connect(SocketAddress address, AttributeRepository context, SocketAddress localAddress) {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("Connecting to {}", address);
		}
		IoConnectFuture future = new DefaultIoConnectFuture(address, null);
		AsynchronousSocketChannel channel = null;
		AsynchronousSocketChannel socket = null;
		try {
			AsynchronousChannelGroup group = ChannelGroup;
			channel = OpenAsynchronousSocketChannel(address, group);
			socket = SetSocketOptions<AsynchronousSocketChannel>(channel);
			if (localAddress != null) {
				socket.Bind(localAddress);
			}
			Nio2CompletionHandler<object, object> completionHandler = ValidateUtils.CheckNotNull<Nio2CompletionHandler<object, object>>(CreateConnectionCompletionHandler(future, socket, context, propertyResolver, IoHandler), "No connection completion handler created for %s", address);
			// With a completion handler there is no way to cancel an ongoing connection attempt. We could only let
			// the attempt proceed to failure or success, and if successful, close the established channel again. With a
			// future, we can cancel the future to abort the connection attempt, but we need to use our own thread pool
			// for waiting on the future and invoking the completion handler.
			Future<object> cf = socket.Connect(address);
			long? connectTimeout = CoreModuleProperties.IO_CONNECT_TIMEOUT.Get(propertyResolver).Map<long?>(new FunctionLambda<Duration, long?>((d) => {
				if (d.IsZero() || d.IsNegative()) {
					return null;
				}
				long millis;
				try {
					millis = d.ToMillis();
				}
				catch (System.ArithmeticException e) {
					millis = Long.MAX_VALUE;
				}
				return Long.ValueOf(millis);
			})).OrElse(null);
			Future<object> rf = ExecutorService.Submit(new RunnableLambda(() => {
				try {
					if (connectTimeout != null) {
						log.Debug("connect({}): waiting for connection (timeout={}ms)", address, connectTimeout);
						cf.Get(connectTimeout.LongValue(), TimeUnit.MILLISECONDS);
					}
					else {
						log.Debug("connect({}): waiting for connection", address);
						cf.Get();
					}
					completionHandler.OnCompleted(null, null);
				}
				catch (CancellationException e) {
					CancelFuture cancellation = future.Cancel();
					if (cancellation != null) {
						cancellation.SetCanceled(e);
					}
				}
				catch (TimeoutException e) {
					cf.Cancel(true);
					ConnectException c = new ConnectException("I/O connection time-out of " + Strings.Of(connectTimeout) + "ms expired");
					c.InitCause(e);
					completionHandler.OnFailed(c, null);
				}
				catch (ExecutionException e) {
					completionHandler.OnFailed(e, null);
				}
				catch (System.Threading.ThreadInterruptedException e) {
					completionHandler.OnFailed(e, null);
					Thread.CurrentThread().Interrupt();
				}
			}));
			future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoConnectFuture>((f) => {
				if (f.IsCanceled) {
					// Don't interrupt if already running; if inside completionHandler.onCompleted() it might cause
					// general confusion.
					rf.Cancel(false);
					cf.Cancel(true);
				}
			}));
		}
		catch (System.Exception exc) {
			System.Exception t = ExceptionUtils.PeelException(exc);
			Debug("connect({}) failed ({}) to schedule connection: {}", address, t.GetType().GetSimpleName(), t.Message, t);
			try {
				if (socket != null) {
					socket.Close();
				}
			}
			catch (System.IO.IOException err) {
				if (debugEnabled) {
					log.Debug("connect({}) - failed ({}) to close socket: {}", address, err.GetType().GetSimpleName(), err.Message);
				}
			}
			try {
				if (channel != null) {
					channel.Close();
				}
			}
			catch (System.IO.IOException err) {
				if (debugEnabled) {
					log.Debug("connect({}) - failed ({}) to close channel: {}", address, err.GetType().GetSimpleName(), err.Message);
				}
			}
			future.SetException(t);
		}
		return future;
	}

	protected internal virtual AsynchronousSocketChannel OpenAsynchronousSocketChannel(SocketAddress address, AsynchronousChannelGroup group) {
		return AsynchronousSocketChannel.Open(group);
	}

	protected internal virtual Nio2CompletionHandler<object, object> CreateConnectionCompletionHandler(IoConnectFuture future, AsynchronousSocketChannel socket, AttributeRepository context, PropertyResolver propertyResolver, global::SshdSharp.Common.Io.IoHandler handler) {
		return new Nio2Connector.ConnectionCompletionHandler(this, future, socket, context, propertyResolver, handler);
	}

	protected internal class ConnectionCompletionHandler : Nio2CompletionHandler<object, object> {
		protected internal readonly IoConnectFuture future;

		protected internal readonly AsynchronousSocketChannel socket;

		protected internal readonly AttributeRepository context;

		protected internal readonly PropertyResolver propertyResolver;

		protected internal readonly global::SshdSharp.Common.Io.IoHandler handler;

		protected internal ConnectionCompletionHandler(Nio2Connector outer_, IoConnectFuture future, AsynchronousSocketChannel socket, AttributeRepository context, PropertyResolver propertyResolver, global::SshdSharp.Common.Io.IoHandler handler) {
			this.outer_ = outer_;
			this.future = future;
			this.socket = socket;
			this.context = context;
			this.propertyResolver = propertyResolver;
			this.handler = handler;
		}

		protected internal override void OnCompleted(object result, object attachment) {
			long? sessionId = null;
			global::SshdSharp.Common.Io.IoServiceEventListener listener = outer_.IoServiceEventListener;
			try {
				if (listener != null) {
					SocketAddress local = socket.GetLocalAddress();
					SocketAddress remote = socket.GetRemoteAddress();
					listener.ConnectionEstablished(this.outer_, local, context, remote);
				}
				Nio2Session session = outer_.CreateSession(propertyResolver, handler, socket);
				if (context != null) {
					session.SetAttribute(typeof(AttributeRepository), context);
				}
				handler.SessionCreated(session);
				sessionId = session.Id;
				IoSession registered = outer_.MapSession(session);
				if ((object)registered == (object)session) {
					future.Session = session;
				}
				if ((object)session != (object)future.Session) {
					session.Close(true);
					throw new CancellationException();
				}
				else if (session.IsClosing) {
					try {
						handler.SessionClosed(session);
					}
					finally {
						outer_.UnmapSession(sessionId);
					}
				}
				else {
					session.StartReading();
				}
			}
			catch (CancellationException e) {
				throw e;
			}
			catch (System.Exception exc) {
				System.Exception t = ExceptionUtils.PeelException(exc);
				bool debugEnabled = outer_.log.IsDebugEnabled();
				if (listener != null) {
					try {
						SocketAddress localAddress = socket.GetLocalAddress();
						SocketAddress remoteAddress = socket.GetRemoteAddress();
						listener.AbortEstablishedConnection(this.outer_, localAddress, context, remoteAddress, t);
					}
					catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
						if (debugEnabled) {
							outer_.log.Debug("onCompleted() listener=" + listener + " ignoring abort event exception", e);
						}
					}
				}
				outer_.log.Debug("onCompleted - failed to start session: {} {}", t.GetType().GetSimpleName(), t.Message, t);
				IoSession session = future.Session;
				if (session != null) {
					try {
						session.Close(true);
					}
					finally {
						future.SetException(t);
					}
				}
				else {
					try {
						socket.Close();
					}
					catch (System.IO.IOException err) {
						if (debugEnabled) {
							outer_.log.Debug("onCompleted - failed to close socket: {} {}", err.GetType().GetSimpleName(), err.Message);
						}
					}
					future.SetException(t);
					outer_.UnmapSession(sessionId);
				}
			}
		}

		protected internal override void OnFailed(System.Exception exc, object attachment) {
			future.SetException(exc);
		}

		internal readonly Nio2Connector outer_;
	}

	protected internal virtual Nio2Session CreateSession(PropertyResolver propertyResolver, global::SshdSharp.Common.Io.IoHandler handler, AsynchronousSocketChannel socket) {
		return nio2ServiceFactory.CreateSession(this, handler, socket, null);
	}
}
