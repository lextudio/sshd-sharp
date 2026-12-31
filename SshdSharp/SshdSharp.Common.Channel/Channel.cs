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
namespace SshdSharp.Common.Channel;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IAttributeStore = SshdSharp.Common.IAttributeStore;
using IChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.IChannelStreamWriterResolverManager;
using ICloseable = SshdSharp.Common.ICloseable;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using ISession = SshdSharp.Common.Session.ISession;

/// <summary>
/// Represents a channel opened over an SSH session - holds information that is common both to server and client
/// channels.
/// </summary>
[Sharpen.JavaName("Channel")]
public interface IChannel : global::SshdSharp.Common.Session.ISessionHolder<ISession>, IChannelIdentifier, IChannelListenerManager, IPropertyResolver, IAttributeStore, IChannelStreamWriterResolverManager, ICloseable {
	// Known types of channels
	[Sharpen.JavaName("CHANNEL_EXEC")] public const string ChannelExec = "exec";

	[Sharpen.JavaName("CHANNEL_SHELL")] public const string ChannelShell = "shell";

	[Sharpen.JavaName("CHANNEL_SUBSYSTEM")] public const string ChannelSubsystem = "subsystem";

	/// <summary>Remote channel UITN32 identifier</summary>
	/// <value>Remote channel UITN32 identifier</value>
	long Recipient { get; }

	global::SshdSharp.Common.Channel.LocalWindow LocalWindow { get; }

	global::SshdSharp.Common.Channel.RemoteWindow RemoteWindow { get; }

	List<IRequestHandler<IChannel>> RequestHandlers { get; }

	void AddRequestHandler(IRequestHandler<IChannel> handler);

	void AddRequestHandlers<T0_>(Collection<T0_> handlers) where T0_ : class, IRequestHandler<IChannel> {
		GenericUtils.ForEach<IRequestHandler<IChannel>>(handlers, new ConsumerLambda<IRequestHandler<IChannel>>((a0_) => this.AddRequestHandler(a0_)));
	}

	void RemoveRequestHandler(IRequestHandler<IChannel> handler);

	void RemoveRequestHandlers<T0_>(Collection<T0_> handlers) where T0_ : class, IRequestHandler<IChannel> {
		GenericUtils.ForEach<IRequestHandler<IChannel>>(handlers, new ConsumerLambda<IRequestHandler<IChannel>>((a0_) => this.RemoveRequestHandler(a0_)));
	}

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_CLOSE</c> received</summary>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleClose();

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_WINDOW_ADJUST</c> received</summary>
	/// <param name="buffer">The rest of the message data <see cref="Buffer"/> after decoding the channel identifiers</param>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleWindowAdjust(Buffer buffer);

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_REQUEST</c> received</summary>
	/// <param name="buffer">The rest of the message data <see cref="Buffer"/> after decoding the channel identifiers</param>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleRequest(Buffer buffer);

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_DATA</c> received</summary>
	/// <param name="buffer">The rest of the message data <see cref="Buffer"/> after decoding the channel identifiers</param>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleData(Buffer buffer);

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_EXTENDED_DATA</c> received</summary>
	/// <param name="buffer">The rest of the message data <see cref="Buffer"/> after decoding the channel identifiers</param>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleExtendedData(Buffer buffer);

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_EOF</c> received</summary>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleEof();

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_SUCCESS</c> received</summary>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleSuccess();

	/// <summary>Invoked when <c>SSH_MSG_CHANNEL_FAILURE</c> received</summary>
	/// <exception cref="System.IO.IOException">If failed to handle the message</exception>
	void HandleFailure();

	/// <summary>Invoked when the local channel is initial created</summary>
	/// <param name="service">The <see cref="IConnectionService"/> through which the channel is initialized</param>
	/// <param name="session">The <see cref="ISession"/> associated with the channel</param>
	/// <param name="id">The locally assigned channel identifier (UINT32 represented as a <c>long</c>)</param>
	/// <exception cref="System.IO.IOException">If failed to process the initialization</exception>
	void Init(IConnectionService service, ISession session, long id);

	/// <summary>
	/// Invoked after being successfully registered by the connection service - should throw a <see cref="System.Exception"/>
	/// if not registered
	/// </summary>
	/// <param name="service">The <see cref="IConnectionService"/> through which the channel is registered</param>
	/// <param name="session">The <see cref="ISession"/> associated with the channel</param>
	/// <param name="id">The locally assigned channel identifier (UINT32 represented as a <c>long</c>)</param>
	/// <param name="registered">Whether registration was successful or not</param>
	void HandleChannelRegistrationResult(IConnectionService service, ISession session, long id, bool registered);

	/// <summary>Called by the connection service to inform the channel that it has bee unregistered.</summary>
	/// <param name="service">The <see cref="IConnectionService"/> through which the channel is unregistered</param>
	void HandleChannelUnregistration(IConnectionService service);

	/// <summary><c>true</c> if call to <see cref="IChannel.Init"/> was successfully completed</summary>
	/// <value><c>true</c> if call to <see cref="IChannel.Init"/> was successfully completed</value>
	bool IsInitialized { get; }

	/// <summary><c>true</c> if the peer signaled that it will not send any more data</summary>
	/// <value><c>true</c> if the peer signaled that it will not send any more data</value>
	bool IsEofSignalled { get; }

	/// <summary>For a server channel, this method will actually open the channel</summary>
	/// <param name="recipient">Recipient identifier (UINT32 represented as a <c>long</c>)</param>
	/// <param name="rwSize">Read/Write window size (<c>uint32</c>)</param>
	/// <param name="packetSize">Preferred maximum packet size (<c>uint32</c>)</param>
	/// <param name="buffer">
	/// Incoming <see cref="Buffer"/> that triggered the call. Note: the buffer's read position is
	///                    exactly after the information that read to this call was decoded
	/// </param>
	/// <returns>An <see cref="IOpenFuture"/> for the channel open request</returns>
	IOpenFuture Open(long recipient, long rwSize, long packetSize, Buffer buffer);

	/// <summary>
	/// For a client channel, this method will be called internally by the session when the confirmation has been
	/// received.
	/// </summary>
	/// <param name="recipient">Recipient identifier (UINT32 represented as a <c>long</c>)</param>
	/// <param name="rwSize">Read/Write window size (<c>uint32</c>)</param>
	/// <param name="packetSize">Preferred maximum packet size (<c>uint32</c>)</param>
	/// <param name="buffer">
	/// Incoming <see cref="Buffer"/> that triggered the call. Note: the buffer's read position is
	///                     exactly after the information that read to this call was decoded
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to handle the success</exception>
	void HandleOpenSuccess(long recipient, long rwSize, long packetSize, Buffer buffer);

	/// <summary>
	/// For a client channel, this method will be called internally by the session when the server has rejected this
	/// channel opening.
	/// </summary>
	/// <param name="buffer">
	/// Incoming <see cref="Buffer"/> that triggered the call. Note: the buffer's read position is
	///                     exactly after the information that read to this call was decoded
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to handle the success</exception>
	void HandleOpenFailure(Buffer buffer);

	T ResolveAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
		return IChannel.ResolveAttribute<T>(this, key);
	}

	/// <summary>Attempts to use the channel attribute, if not found then tries the session</summary>
	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="channel">The <see cref="IChannel"/> - ignored if <c>null</c></param>
	/// <param name="key">The attribute key - never <c>null</c></param>
	/// <returns>Associated value - <c>null</c> if not found</returns>
	/// <seealso cref="global::SshdSharp.Common.Session.ISessionHolder{S}.Session"/>
	/// <seealso cref="ISession.ResolveAttribute"/>
	public static T ResolveAttribute<T>(IChannel channel, IAttributeRepository.AttributeKey<T> key) {
		Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key");
		if (channel == null) {
			return default;
		}
		T value = channel.GetAttribute<T>(key);
		return (value != null) ? value : ISession.ResolveAttribute<T>(channel.Session, key);
	}

	/// <summary>
	/// Encode and send the given buffer. Note: for session packets the buffer has to have 5 bytes free at the
	/// beginning to allow the encoding to take place. Also, the write position of the buffer has to be set to the
	/// position of the last byte to write.
	/// </summary>
	/// <param name="buffer">
	/// the buffer to encode and send. NOTE: the buffer must not be touched until the returned
	///                     write future is completed.
	/// </param>
	/// <returns>An <c>IoWriteFuture</c> that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	IIoWriteFuture WritePacket(Buffer buffer);

	T IAttributeRepository.ResolveAttribute<T>(IAttributeRepository.AttributeKey<T> a0) {
		return ResolveAttribute(a0);
	}
}
