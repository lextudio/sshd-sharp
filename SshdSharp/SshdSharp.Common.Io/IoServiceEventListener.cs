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
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using ISshdEventListener = SshdSharp.Common.Util.ISshdEventListener;

[Sharpen.JavaName("IoServiceEventListener")]
public interface IIoServiceEventListener : ISshdEventListener {
	/// <summary>
	/// Called when a new connection has been created to a remote peer - before it was converted into a session
	/// </summary>
	/// <param name="connector">The <see cref="IIoConnector"/> through which the connection was established</param>
	/// <param name="local">The local connection endpoint</param>
	/// <param name="context">An optional &quot;context&quot; provided by the user when connection was requested</param>
	/// <param name="remote">The remote connection endpoint</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case connection will be aborted</exception>
	void ConnectionEstablished(IIoConnector connector, SocketAddress local, IAttributeRepository context, SocketAddress remote) {
		// Do nothing
	}

	/// <summary>
	/// Called when a previously established connection has been abnormally terminated before it could be turned into a
	/// session
	/// </summary>
	/// <param name="connector">The <see cref="IIoConnector"/> through which the connection was established</param>
	/// <param name="local">The local connection endpoint</param>
	/// <param name="context">An optional &quot;context&quot; provided by the user when connection was requested</param>
	/// <param name="remote">The remote connection endpoint</param>
	/// <param name="reason">
	/// The reason for aborting - may be an exception thrown by
	///                     <see cref="IIoServiceEventListener.ConnectionEstablished">connectionEstablished</see>
	/// </param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - the exception is logged but does not prevent further
	///                     connections from being accepted
	/// </exception>
	void AbortEstablishedConnection(IIoConnector connector, SocketAddress local, IAttributeRepository context, SocketAddress remote, System.Exception reason) {
		// Do nothing
	}

	/// <summary>
	/// Called when a new connection has been accepted from a remote peer - before it was converted into a session
	/// </summary>
	/// <param name="acceptor">The <see cref="IIoAcceptor"/> through which the connection was accepted</param>
	/// <param name="local">The local connection endpoint</param>
	/// <param name="remote">The remote connection endpoint</param>
	/// <param name="service">The service listen endpoint through which the connection was accepted</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case connection will be aborted</exception>
	void ConnectionAccepted(IIoAcceptor acceptor, SocketAddress local, SocketAddress remote, SocketAddress service) {
		// Do nothing
	}

	/// <summary>
	/// Called when a previously accepted connection has been abnormally terminated before it could be turned into a
	/// session
	/// </summary>
	/// <param name="acceptor">The <see cref="IIoAcceptor"/> through which the connection was accepted</param>
	/// <param name="local">The local connection endpoint</param>
	/// <param name="remote">The remote connection endpoint</param>
	/// <param name="service">The service listen endpoint through which the connection was accepted</param>
	/// <param name="reason">
	/// The reason for aborting - may be an exception thrown by
	///                     <see cref="IIoServiceEventListener.ConnectionAccepted">connectionAccepted</see>
	/// </param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - the exception is logged but does not prevent further
	///                     connections from being accepted
	/// </exception>
	void AbortAcceptedConnection(IIoAcceptor acceptor, SocketAddress local, SocketAddress remote, SocketAddress service, System.Exception reason) {
		// Do nothing
	}

	/// <summary>A listener that calls what it is given.</summary>
	public sealed class Handlers : IIoServiceEventListener {
		public System.Action<IIoAcceptor, SocketAddress, SocketAddress, SocketAddress, System.Exception> WhenAbortAcceptedConnection { get; set; }
		public void AbortAcceptedConnection(IIoAcceptor a0, SocketAddress a1, SocketAddress a2, SocketAddress a3, System.Exception a4) => WhenAbortAcceptedConnection?.Invoke(a0, a1, a2, a3, a4);
		public System.Action<IIoConnector, SocketAddress, IAttributeRepository, SocketAddress, System.Exception> WhenAbortEstablishedConnection { get; set; }
		public void AbortEstablishedConnection(IIoConnector a0, SocketAddress a1, IAttributeRepository a2, SocketAddress a3, System.Exception a4) => WhenAbortEstablishedConnection?.Invoke(a0, a1, a2, a3, a4);
		public System.Action<IIoAcceptor, SocketAddress, SocketAddress, SocketAddress> WhenConnectionAccepted { get; set; }
		public void ConnectionAccepted(IIoAcceptor a0, SocketAddress a1, SocketAddress a2, SocketAddress a3) => WhenConnectionAccepted?.Invoke(a0, a1, a2, a3);
		public System.Action<IIoConnector, SocketAddress, IAttributeRepository, SocketAddress> WhenConnectionEstablished { get; set; }
		public void ConnectionEstablished(IIoConnector a0, SocketAddress a1, IAttributeRepository a2, SocketAddress a3) => WhenConnectionEstablished?.Invoke(a0, a1, a2, a3);
	}
}
