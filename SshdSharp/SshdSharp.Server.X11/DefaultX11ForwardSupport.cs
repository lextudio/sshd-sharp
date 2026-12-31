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
namespace SshdSharp.Server.X11;

using Sharpen;
using AbstractInnerCloseable = SshdSharp.Common.Util.Closeable.AbstractInnerCloseable;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICloseable = SshdSharp.Common.ICloseable;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IIoAcceptor = SshdSharp.Common.Io.IIoAcceptor;
using IIoServiceFactory = SshdSharp.Common.Io.IIoServiceFactory;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IReadable = SshdSharp.Common.Util.IReadable;
using ISession = SshdSharp.Common.Session.ISession;
using OsUtils = SshdSharp.Common.Util.OsUtils;

public class DefaultX11ForwardSupport : AbstractInnerCloseable, IX11ForwardSupport, ICloseable {
	private readonly IConnectionService service;

	private IIoAcceptor acceptor;

	public DefaultX11ForwardSupport(IConnectionService service) {
		this.service = Objects.RequireNonNull<IConnectionService>(service, "No connection service");
	}

	public virtual void Close() {
		Close(true);
	}

	protected internal override ICloseable GetInnerCloseable() {
		return Builder().Close(acceptor).Build();
	}

	// TODO consider reducing the 'synchronized' section to specific code locations rather than entire method
	public virtual string CreateDisplay(bool singleConnection, string authenticationProtocol, string authenticationCookie, int screen) {
		lock (this) {
			bool debugEnabled = log.IsDebugEnabled();
			if (IsClosed) {
				throw new System.InvalidOperationException("X11ForwardSupport is closed");
			}
			if (IsClosing) {
				throw new System.InvalidOperationException("X11ForwardSupport is closing");
			}
			// only support non windows systems
			if (OsUtils.IsWin32()) {
				if (debugEnabled) {
					log.Debug("createDisplay(auth={}, cookie={}, screen={}) Windows O/S N/A", authenticationProtocol, authenticationCookie, screen);
				}
				return null;
			}
			ISession session = Objects.RequireNonNull<ISession>(service.Session, "No session");
			if (acceptor == null) {
				IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
				IIoServiceFactory factory = Objects.RequireNonNull<IIoServiceFactory>(manager.IoServiceFactory, "No I/O service factory");
				acceptor = factory.CreateAcceptor(this);
			}
			int minDisplayNumber = CoreModuleProperties.X11DisplayOffset.GetRequired(session).Value;
			int maxDisplayNumber = CoreModuleProperties.X11MaxDisplays.GetRequired(session).Value;
			int basePort = CoreModuleProperties.X11BasePort.GetRequired(session).Value;
			string bindHost = CoreModuleProperties.X11BindHost.GetRequired(session);
			InetSocketAddress addr = null;
			// try until bind successful or max is reached
			for (int displayNumber = minDisplayNumber; displayNumber < maxDisplayNumber; displayNumber++) {
				int port = basePort + displayNumber;
				addr = new InetSocketAddress(bindHost, port);
				try {
					acceptor.Bind(addr);
					break;
				}
				catch (BindException bindErr) {
					if (debugEnabled) {
						log.Debug("createDisplay(auth={}, cookie={}, screen={}) failed ({}) to bind to address={}: {}", authenticationProtocol, authenticationCookie, screen, bindErr.GetType().GetSimpleName(), addr, bindErr.Message);
					}
					addr = null;
				}
			}
			if (addr == null) {
				log.Warn("createDisplay(auth={}, cookie={}, screen={})" + " failed to allocate internet-domain X11 display socket in range {}-{}", authenticationProtocol, authenticationCookie, screen, minDisplayNumber, maxDisplayNumber);
				Collection<SocketAddress> boundAddresses = acceptor.BoundAddresses;
				if (GenericUtils.IsEmpty(boundAddresses)) {
					if (debugEnabled) {
						log.Debug("createDisplay(auth={}, cookie={}, screen={}) closing - no more bound addresses", authenticationProtocol, authenticationCookie, screen);
					}
					Close();
				}
				else {
					if (debugEnabled) {
						log.Debug("createDisplay(auth={}, cookie={}, screen={}) closing - remaining bound addresses: {}", authenticationProtocol, authenticationCookie, screen, boundAddresses);
					}
				}
				return null;
			}
			int port_1 = addr.GetPort();
			int displayNumber_1 = port_1 - basePort;
			string authDisplay = "unix:" + displayNumber_1 + "." + screen;
			try {
				ProcessBuilder processBuilder = new ProcessBuilder(IX11ForwardSupport.XauthCommand, "remove", authDisplay);
				Process p = processBuilder.Start();
				int result = p.WaitFor();
				if (debugEnabled) {
					log.Debug("createDisplay({}) {} remove result={}", authDisplay, IX11ForwardSupport.XauthCommand, result);
				}
				if (result == 0) {
					processBuilder = new ProcessBuilder(IX11ForwardSupport.XauthCommand, "add", authDisplay, authenticationProtocol, authenticationCookie);
					p = processBuilder.Start();
					result = p.WaitFor();
					if (debugEnabled) {
						log.Debug("createDisplay({}) {} add result={}", authDisplay, IX11ForwardSupport.XauthCommand, result);
					}
				}
				if (result != 0) {
					throw new System.InvalidOperationException("Bad " + IX11ForwardSupport.XauthCommand + " invocation result: " + result);
				}
				return bindHost + ":" + displayNumber_1 + "." + screen;
			}
			catch (System.Exception e) {
				Warn("createDisplay({}) failed ({}) run xauth: {}", authDisplay, e.GetType().GetSimpleName(), e.Message, e);
				return null;
			}
		}
	}

	public virtual void SessionCreated(IIoSession session) {
		ChannelForwardedX11 channel = new ChannelForwardedX11(session);
		session.SetAttribute(typeof(ChannelForwardedX11), channel);
		if (log.IsDebugEnabled()) {
			log.Debug("sessionCreated({}) channel{}", session, channel);
		}
		this.service.RegisterChannel(channel);
		Duration openTimeout = CoreModuleProperties.X11OpenTimeout.GetRequired(channel);
		channel.Open().Verify(openTimeout);
	}

	public virtual void SessionClosed(IIoSession session) {
		ChannelForwardedX11 channel = (ChannelForwardedX11)session.RemoveAttribute(typeof(ChannelForwardedX11));
		System.Exception cause = (System.Exception)session.RemoveAttribute(typeof(IX11ForwardingExceptionMarker));
		if (channel != null) {
			if (log.IsDebugEnabled()) {
				log.Debug("sessionClosed({}) close channel={} - cause={}", session, channel, (cause == null) ? null : cause.GetType().GetSimpleName());
			}
			// If exception signaled then close channel immediately
			channel.Close(cause != null);
		}
	}

	public virtual void MessageReceived(IIoSession session, IReadable message) {
		ChannelForwardedX11 channel = (ChannelForwardedX11)session.GetAttribute(typeof(ChannelForwardedX11));
		Buffer buffer = new ByteArrayBuffer(message.Available() + Long.SIZE, false);
		buffer.PutBuffer(message);
		if (log.IsTraceEnabled()) {
			log.Trace("messageReceived({}) channel={}, len={}", session, channel, buffer.Available());
		}
		OutputStream outputStream = channel.InvertedIn;
		outputStream.Write(buffer.Array(), buffer.Rpos(), buffer.Available());
		outputStream.Flush();
	}

	public virtual void ExceptionCaught(IIoSession session, System.Exception cause) {
		session.SetAttribute(typeof(IX11ForwardingExceptionMarker), cause);
		log.Debug("exceptionCaught({}) {}: {}", session, cause.GetType().GetSimpleName(), cause.Message, cause);
		session.Close(true);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + ": " + service.GetType();
	}
}
