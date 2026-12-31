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
namespace SshdSharp.Common.Session;

using Sharpen;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ChannelListenerManager = SshdSharp.Common.Channel.ChannelListenerManager;
using ChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolverManager;
using ConnectionEndpointsIndicator = SshdSharp.Common.Util.Net.ConnectionEndpointsIndicator;
using FactoryManagerHolder = SshdSharp.Common.FactoryManagerHolder;
using GlobalRequestFuture = SshdSharp.Common.Future.GlobalRequestFuture;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexFactoryManager = SshdSharp.Common.Kex.KexFactoryManager;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFuture = SshdSharp.Common.Future.KeyExchangeFuture;
using MutableUserHolder = SshdSharp.Common.Auth.MutableUserHolder;
using PortForwardingEventListenerManager = SshdSharp.Common.Forward.PortForwardingEventListenerManager;
using PortForwardingInformationProvider = SshdSharp.Common.Forward.PortForwardingInformationProvider;
using Service = SshdSharp.Common.Service;
using SshException = SshdSharp.Common.SshException;
using TimeoutIndicator = SshdSharp.Common.Session.Helpers.TimeoutIndicator;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Represents an SSH session. Note: the associated username for the session may be <c>null</c>/empty if the
/// session is not yet authenticated
/// </summary>
public interface Session : SessionContext, MutableUserHolder, KexFactoryManager, SessionListenerManager, ReservedSessionMessagesManager, SessionDisconnectHandlerManager, ChannelListenerManager, ChannelStreamWriterResolverManager, PortForwardingEventListenerManager, UnknownChannelReferenceHandlerManager, FactoryManagerHolder, PortForwardingInformationProvider {
	/// <summary>
	/// Create a new buffer for the specified SSH packet and reserve the needed space (5 bytes) for the packet header.
	/// </summary>
	/// <param name="cmd">the SSH command</param>
	/// <returns>a new buffer (of unknown size) ready for write</returns>
	/// <seealso cref="Session.CreateBuffer"/>
	Buffer CreateBuffer(byte cmd) {
		return CreateBuffer(cmd, 0);
	}

	/// <summary>
	/// Create a new buffer for the specified SSH packet and reserve the needed space (5 bytes) for the packet header.
	/// </summary>
	/// <param name="cmd">The SSH command to initialize the buffer with</param>
	/// <param name="estimatedSize">Estimated number of bytes the buffer will hold, 0 if unknown.</param>
	/// <returns>a new buffer ready for write</returns>
	/// <seealso cref="Session.PrepareBuffer"/>
	Buffer CreateBuffer(byte cmd, int estimatedSize);

	/// <summary>
	/// Prepare a new &quot;clean&quot; buffer while reserving the needed space (5 bytes) for the packet header.
	/// </summary>
	/// <param name="cmd">The SSH command to initialize the buffer with</param>
	/// <param name="buffer">The <see cref="Buffer"/> instance to initialize</param>
	/// <returns>The initialized buffer</returns>
	Buffer PrepareBuffer(byte cmd, Buffer buffer);

	/// <summary>Sends an <c>SSH_MSG_DEBUG</c> to the peer session</summary>
	/// <param name="display"><c>true</c> if OK to display the message at the peer as-is</param>
	/// <param name="msg">
	/// The message object whose <c>toString()</c> value to be used - if <c>null</c> then the
	///                     &quot;null&quot; string is sent
	/// </param>
	/// <param name="lang">The language - <c>null</c>/empty if some pre-agreed default is used</param>
	/// <returns>An <c>IoWriteFuture</c> that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	IoWriteFuture SendDebugMessage(bool display, object msg, string lang);

	/// <summary>Sends an <c>SSH_MSG_IGNORE</c> to the peer session</summary>
	/// <param name="data">The message data</param>
	/// <returns>An <c>IoWriteFuture</c> that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	IoWriteFuture SendIgnoreMessage(params byte[] data);

	/// <summary>
	/// Encode and send the given buffer. The buffer has to have 5 bytes free at the beginning to allow the encoding to
	/// take place. Also, the write position of the buffer has to be set to the position of the last byte to write.
	/// </summary>
	/// <param name="buffer">the buffer to encode and send</param>
	/// <returns>An <c>IoWriteFuture</c> that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding sending the packet</exception>
	IoWriteFuture WritePacket(Buffer buffer);

	/// <summary>
	/// Encode and send the given buffer with the specified timeout. If the buffer could not be written before the
	/// timeout elapses, the returned <see cref="IoWriteFuture"/> will be set with a
	/// <c>java.util.concurrent.TimeoutException</c> exception to indicate a timeout.
	/// </summary>
	/// <param name="buffer">the buffer to encode and spend</param>
	/// <param name="timeout">
	/// the (never <c>null</c>) timeout value - its <c>milliseconds</c> value
	///                     will be used
	/// </param>
	/// <returns>a future that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	/// <seealso cref="Session.WritePacket"/>
	IoWriteFuture WritePacket(Buffer buffer, Duration timeout) {
		Objects.RequireNonNull<Duration>(timeout, "No timeout was specified");
		return WritePacket(buffer, timeout.ToMillis());
	}

	/// <summary>
	/// Encode and send the given buffer with the specified timeout. If the buffer could not be written before the
	/// timeout elapses, the returned <see cref="IoWriteFuture"/> will be set with a
	/// <c>java.util.concurrent.TimeoutException</c> exception to indicate a timeout.
	/// </summary>
	/// <param name="buffer">the buffer to encode and spend</param>
	/// <param name="maxWaitMillis">the timeout in milliseconds</param>
	/// <returns>a future that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	IoWriteFuture WritePacket(Buffer buffer, long maxWaitMillis) {
		return WritePacket(buffer, maxWaitMillis, TimeUnit.MILLISECONDS);
	}

	/// <summary>
	/// Encode and send the given buffer with the specified timeout. If the buffer could not be written before the
	/// timeout elapses, the returned <see cref="IoWriteFuture"/> will be set with a
	/// <c>java.util.concurrent.TimeoutException</c> exception to indicate a timeout.
	/// </summary>
	/// <param name="buffer">the buffer to encode and spend</param>
	/// <param name="timeout">the timeout</param>
	/// <param name="unit">the time unit of the timeout parameter</param>
	/// <returns>a future that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	IoWriteFuture WritePacket(Buffer buffer, long timeout, TimeUnit unit);

	/// <summary>
	/// Send a global request and wait for the response, if the request is sent with <c>want-reply = true</c>.
	/// </summary>
	/// <param name="request">the request name - used mainly for logging and debugging</param>
	/// <param name="buffer">the buffer containing the global request</param>
	/// <param name="timeout">The number of time units to wait - must be positive</param>
	/// <param name="unit">The <c>TimeUnit</c> to wait for the response</param>
	/// <returns>the return buffer if the request was successful, <c>null</c> otherwise.</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	/// <remarks>
	/// Throws <c>java.net.SocketTimeoutException</c> If no response received within specified timeout
	/// </remarks>
	Buffer Request(string request, Buffer buffer, long timeout, TimeUnit unit) {
		ValidateUtils.CheckTrue(timeout > 0L, "Non-positive timeout requested: %d", timeout);
		return Request(request, buffer, TimeUnit.MILLISECONDS.Convert(timeout, unit));
	}

	/// <summary>
	/// Send a global request and wait for the response, if the request is sent with <c>want-reply = true</c>.
	/// </summary>
	/// <param name="request">the request name - used mainly for logging and debugging</param>
	/// <param name="buffer">the buffer containing the global request</param>
	/// <param name="timeout">The (never <c>null</c>) timeout to wait - its milliseconds value is used</param>
	/// <returns>the return buffer if the request was successful, <c>null</c> otherwise.</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	/// <remarks>
	/// Throws <c>java.net.SocketTimeoutException</c> If no response received within specified timeout
	/// </remarks>
	Buffer Request(string request, Buffer buffer, Duration timeout) {
		Objects.RequireNonNull<Duration>(timeout, "No timeout specified");
		return Request(request, buffer, timeout.ToMillis());
	}

	/// <summary>
	/// Send a global request and wait for the response, if the request is sent with <c>want-reply = true</c>.
	/// </summary>
	/// <param name="request">the request name - used mainly for logging and debugging</param>
	/// <param name="buffer">the buffer containing the global request</param>
	/// <param name="maxWaitMillis">
	/// maximum time in milliseconds to wait for the request to finish - must be
	///                                         positive
	/// </param>
	/// <returns>the return buffer if the request was successful, <c>null</c> otherwise.</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	/// <remarks>
	/// Throws <c>java.net.SocketTimeoutException</c> If no response received within specified timeout
	/// </remarks>
	Buffer Request(string request, Buffer buffer, long maxWaitMillis);

	/// <summary>
	/// Send a global request and handle the reply asynchronously. If <c>want-reply = true</c>, pass the received
	/// <see cref="Buffer"/> to the given <see cref="GlobalRequestFuture.ReplyHandler"/>, which may execute in a different thread.
	/// </summary>
	/// <param name="buffer">
	/// the <see cref="Buffer"/> containing the global request, with the <c>want-reply</c> flag set as
	///                      appropriate
	/// </param>
	/// <param name="request">the request name</param>
	/// <param name="replyHandler"><see cref="GlobalRequestFuture.ReplyHandler"/> for handling the reply; may be <c>null</c></param>
	/// <returns>Created <see cref="GlobalRequestFuture"/></returns>
	/// <exception cref="System.IO.IOException">if an error occurred while encoding or sending the packet</exception>
	/// <remarks>
	/// want-reply == true &amp;&amp; replyHandler != null
	/// The returned future is fulfilled with <c>null</c> when the request was sent, or with an exception if the
	/// request could not be sent. The <c>replyHandler</c> is invoked once the reply is received, with the SSH reply
	/// code and the data received.
	/// want-reply == true &amp;&amp; replyHandler == null
	/// The returned future is fulfilled with an exception if the request could not be sent, or a failure reply was
	/// received. If a success reply was received, the future is fulfilled with the received data buffer.
	/// want-reply == false
	/// The returned future is fulfilled with an empty <see cref="Buffer"/> when the request was sent, or with an exception
	/// if the request could not be sent. If a reply handler is given, it is invoked with that empty buffer. The handler
	/// is not invoked if sending the request failed.
	/// </remarks>
	GlobalRequestFuture Request(Buffer buffer, string request, GlobalRequestFuture.ReplyHandler replyHandler);

	/// <summary>
	/// Handle any exceptions that occurred on this session. The session will be closed and a disconnect packet will be
	/// sent before if the given exception is an <see cref="SshException"/> with a positive error code
	/// </summary>
	/// <param name="t">the exception to process</param>
	void ExceptionCaught(System.Exception t);

	/// <summary>Initiate a new key exchange.</summary>
	/// <returns>A <see cref="KeyExchangeFuture"/> for awaiting the completion of the exchange</returns>
	/// <exception cref="System.IO.IOException">If failed to request keys re-negotiation</exception>
	KeyExchangeFuture ReExchangeKeys();

	/// <summary>
	/// Get the service of the specified type. If the service is not of the specified class, an IllegalStateException
	/// will be thrown.
	/// </summary>
	/// <typeparam name="T">The generic <see cref="Service"/> type</typeparam>
	/// <param name="clazz">The service class</param>
	/// <returns>The service instance</returns>
	/// <exception cref="System.InvalidOperationException">If failed to find a matching service</exception>
	T GetService<T>(System.Type clazz) where T : Service;

	/// <summary>The <see cref="global::SshdSharp.Common.Io.IoSession"/> associated to this session</summary>
	/// <value>The <see cref="global::SshdSharp.Common.Io.IoSession"/> associated to this session</value>
	global::SshdSharp.Common.Io.IoSession IoSession { get; }

	SocketAddress LocalAddress {
		get {
			global::SshdSharp.Common.Io.IoSession s = IoSession;
			return (s == null) ? null : s.LocalAddress;
		}
	}

	SocketAddress RemoteAddress {
		get {
			global::SshdSharp.Common.Io.IoSession s = IoSession;
			return (s == null) ? null : s.RemoteAddress;
		}
	}

	/// <summary>Check if timeout has occurred.</summary>
	/// <value>the timeout status - never <c>null</c></value>
	TimeoutIndicator TimeoutStatus { get; }

	/// <summary>Timeout value in milliseconds for communication</summary>
	/// <value>Timeout value in milliseconds for communication</value>
	Duration IdleTimeout { get; }

	/// <summary>The timestamp value (milliseconds since EPOCH) when timer was started</summary>
	/// <value>The timestamp value (milliseconds since EPOCH) when timer was started</value>
	Instant IdleTimeoutStart { get; }

	/// <summary>Re-start idle timeout timer</summary>
	/// <returns>The timestamp value (milliseconds since EPOCH) when timer was started</returns>
	/// <seealso cref="Session.IdleTimeoutStart"/>
	Instant ResetIdleTimeout();

	/// <summary>Timeout value in milliseconds for authentication stage</summary>
	/// <value>Timeout value in milliseconds for authentication stage</value>
	Duration AuthTimeout { get; }

	/// <summary>The timestamp value (milliseconds since EPOCH) when timer was started</summary>
	/// <value>The timestamp value (milliseconds since EPOCH) when timer was started</value>
	Instant AuthTimeoutStart { get; }

	/// <summary>Re-start the authentication timeout timer</summary>
	/// <returns>The timestamp value (milliseconds since EPOCH) when timer was started</returns>
	/// <seealso cref="Session.AuthTimeoutStart"/>
	Instant ResetAuthTimeout();

	void SetAuthenticated();

	/// <summary>
	/// The current <see cref="KeyExchange"/> in progress - <c>null</c> if KEX not started or successfully completed
	/// </summary>
	/// <value>
	/// The current <see cref="KeyExchange"/> in progress - <c>null</c> if KEX not started or successfully completed
	/// </value>
	KeyExchange Kex { get; }

	/// <summary>
	/// Send a disconnect packet with the given reason and message. Once the packet has been sent, the session will be
	/// closed asynchronously.
	/// </summary>
	/// <param name="reason">the reason code for this disconnect</param>
	/// <param name="msg">the text message</param>
	/// <exception cref="System.IO.IOException">if an error occurred sending the packet</exception>
	void Disconnect(int reason, string msg);

	/// <param name="name">Service name</param>
	/// <param name="buffer">Extra information provided when the service start request was received</param>
	/// <exception cref="System.Exception">If failed to start it</exception>
	void StartService(string name, Buffer buffer);

	T ResolveAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return Session.ResolveAttribute<T>(this, key);
	}

	/// <summary>Attempts to use the session's attribute, if not found then tries the factory manager</summary>
	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="session">The <see cref="Session"/> - ignored if <c>null</c></param>
	/// <param name="key">The attribute key - never <c>null</c></param>
	/// <returns>Associated value - <c>null</c> if not found</returns>
	/// <seealso cref="FactoryManagerHolder.FactoryManager"/>
	/// <seealso cref="global::SshdSharp.Common.FactoryManager.ResolveAttribute"/>
	public static T ResolveAttribute<T>(Session session, AttributeRepository.AttributeKey<T> key) {
		Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key");
		if (session == null) {
			return default;
		}
		T value = session.GetAttribute<T>(key);
		return (value != null) ? value : global::SshdSharp.Common.FactoryManager.ResolveAttribute<T>(session.FactoryManager, key);
	}

	SocketAddress ConnectionEndpointsIndicator.LocalAddress => LocalAddress;

	SocketAddress ConnectionEndpointsIndicator.RemoteAddress => RemoteAddress;

	T AttributeRepository.ResolveAttribute<T>(AttributeRepository.AttributeKey<T> a0) {
		return ResolveAttribute(a0);
	}
}
