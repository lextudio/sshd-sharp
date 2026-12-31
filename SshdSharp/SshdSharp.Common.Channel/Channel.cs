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
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using AttributeStore = SshdSharp.Common.AttributeStore;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolverManager;
using Closeable = SshdSharp.Common.Closeable;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using PropertyResolver = SshdSharp.Common.PropertyResolver;

/*
 * Represents a channel opened over an SSH session - holds information that is common both to server and client
 * channels.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface Channel : global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Common.Session.Session>, ChannelIdentifier, ChannelListenerManager, PropertyResolver, AttributeStore, ChannelStreamWriterResolverManager, Closeable {
	// Known types of channels
	public const string CHANNEL_EXEC = "exec";

	public const string CHANNEL_SHELL = "shell";

	public const string CHANNEL_SUBSYSTEM = "subsystem";

	/*
	 * @return Remote channel UITN32 identifier
	 */
	long Recipient { get; }

	global::SshdSharp.Common.Channel.LocalWindow LocalWindow { get; }

	global::SshdSharp.Common.Channel.RemoteWindow RemoteWindow { get; }

	List<RequestHandler<Channel>> RequestHandlers { get; }

	void AddRequestHandler(RequestHandler<Channel> handler);

	void AddRequestHandlers<T0_>(Collection<T0_> handlers) where T0_ : class, RequestHandler<Channel> {
		GenericUtils.ForEach<RequestHandler<Channel>>(handlers, new ConsumerLambda<RequestHandler<Channel>>((a0_) => this.AddRequestHandler(a0_)));
	}

	void RemoveRequestHandler(RequestHandler<Channel> handler);

	void RemoveRequestHandlers<T0_>(Collection<T0_> handlers) where T0_ : class, RequestHandler<Channel> {
		GenericUtils.ForEach<RequestHandler<Channel>>(handlers, new ConsumerLambda<RequestHandler<Channel>>((a0_) => this.RemoveRequestHandler(a0_)));
	}

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_CLOSE</code> received
	 *
	 * @throws IOException If failed to handle the message
	 */
	void HandleClose();

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_WINDOW_ADJUST</code> received
	 *
	 * @param  buffer      The rest of the message data {@link Buffer} after decoding the channel identifiers
	 * @throws IOException If failed to handle the message
	 */
	void HandleWindowAdjust(Buffer buffer);

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_REQUEST</code> received
	 *
	 * @param  buffer      The rest of the message data {@link Buffer} after decoding the channel identifiers
	 * @throws IOException If failed to handle the message
	 */
	void HandleRequest(Buffer buffer);

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_DATA</code> received
	 *
	 * @param  buffer      The rest of the message data {@link Buffer} after decoding the channel identifiers
	 * @throws IOException If failed to handle the message
	 */
	void HandleData(Buffer buffer);

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_EXTENDED_DATA</code> received
	 *
	 * @param  buffer      The rest of the message data {@link Buffer} after decoding the channel identifiers
	 * @throws IOException If failed to handle the message
	 */
	void HandleExtendedData(Buffer buffer);

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_EOF</code> received
	 *
	 * @throws IOException If failed to handle the message
	 */
	void HandleEof();

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_SUCCESS</code> received
	 *
	 * @throws IOException If failed to handle the message
	 */
	void HandleSuccess();

	/*
	 * Invoked when <code>SSH_MSG_CHANNEL_FAILURE</code> received
	 *
	 * @throws IOException If failed to handle the message
	 */
	void HandleFailure();

	/*
	 * Invoked when the local channel is initial created
	 *
	 * @param  service     The {@link ConnectionService} through which the channel is initialized
	 * @param  session     The {@link Session} associated with the channel
	 * @param  id          The locally assigned channel identifier (UINT32 represented as a {@code long})
	 * @throws IOException If failed to process the initialization
	 */
	void Init(ConnectionService service, global::SshdSharp.Common.Session.Session session, long id);

	/*
	 * Invoked after being successfully registered by the connection service - should throw a {@link RuntimeException}
	 * if not registered
	 *
	 * @param service    The {@link ConnectionService} through which the channel is registered
	 * @param session    The {@link Session} associated with the channel
	 * @param id         The locally assigned channel identifier (UINT32 represented as a {@code long})
	 * @param registered Whether registration was successful or not
	 */
	void HandleChannelRegistrationResult(ConnectionService service, global::SshdSharp.Common.Session.Session session, long id, bool registered);

	/*
	 * Called by the connection service to inform the channel that it has bee unregistered.
	 *
	 * @param service The {@link ConnectionService} through which the channel is unregistered
	 */
	void HandleChannelUnregistration(ConnectionService service);

	/*
	 * @return {@code true} if call to {@link #init(ConnectionService, Session, long)} was successfully completed
	 */
	bool IsInitialized { get; }

	/*
	 * @return {@code true} if the peer signaled that it will not send any more data
	 * @see    <A HREF="https://tools.ietf.org/html/rfc4254#section-5.3">RFC 4254 - section 5.3 -
	 *         SSH_MSG_CHANNEL_EOF</A>
	 */
	bool IsEofSignalled { get; }

	/*
	 * For a server channel, this method will actually open the channel
	 *
	 * @param  recipient  Recipient identifier (UINT32 represented as a {@code long})
	 * @param  rwSize     Read/Write window size ({@code uint32})
	 * @param  packetSize Preferred maximum packet size ({@code uint32})
	 * @param  buffer     Incoming {@link Buffer} that triggered the call. <B>Note:</B> the buffer's read position is
	 *                    exactly <U>after</U> the information that read to this call was decoded
	 * @return            An {@link OpenFuture} for the channel open request
	 */
	OpenFuture Open(long recipient, long rwSize, long packetSize, Buffer buffer);

	/*
	 * For a client channel, this method will be called internally by the session when the confirmation has been
	 * received.
	 *
	 * @param  recipient   Recipient identifier (UINT32 represented as a {@code long})
	 * @param  rwSize      Read/Write window size ({@code uint32})
	 * @param  packetSize  Preferred maximum packet size ({@code uint32})
	 * @param  buffer      Incoming {@link Buffer} that triggered the call. <B>Note:</B> the buffer's read position is
	 *                     exactly <U>after</U> the information that read to this call was decoded
	 * @throws IOException If failed to handle the success
	 */
	void HandleOpenSuccess(long recipient, long rwSize, long packetSize, Buffer buffer);

	/*
	 * For a client channel, this method will be called internally by the session when the server has rejected this
	 * channel opening.
	 *
	 * @param  buffer      Incoming {@link Buffer} that triggered the call. <B>Note:</B> the buffer's read position is
	 *                     exactly <U>after</U> the information that read to this call was decoded
	 * @throws IOException If failed to handle the success
	 */
	void HandleOpenFailure(Buffer buffer);

	T ResolveAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return Channel.ResolveAttribute<T>(this, key);
	}

	/*
	 * Attempts to use the channel attribute, if not found then tries the session
	 *
	 * @param  <T>     The generic attribute type
	 * @param  channel The {@link Channel} - ignored if {@code null}
	 * @param  key     The attribute key - never {@code null}
	 * @return         Associated value - {@code null} if not found
	 * @see            #getSession()
	 * @see            Session#resolveAttribute(Session, AttributeRepository.AttributeKey)
	 */
	public static T ResolveAttribute<T>(Channel channel, AttributeRepository.AttributeKey<T> key) {
		Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key");
		if (channel == null) {
			return default;
		}
		T value = channel.GetAttribute<T>(key);
		return (value != null) ? value : global::SshdSharp.Common.Session.Session.ResolveAttribute<T>(channel.Session, key);
	}

	/*
	 * Encode and send the given buffer. <B>Note:</B> for session packets the buffer has to have 5 bytes free at the
	 * beginning to allow the encoding to take place. Also, the write position of the buffer has to be set to the
	 * position of the last byte to write.
	 *
	 * @param  buffer      the buffer to encode and send. <B>NOTE:</B> the buffer must not be touched until the returned
	 *                     write future is completed.
	 * @return             An {@code IoWriteFuture} that can be used to check when the packet has actually been sent
	 * @throws IOException if an error occurred when encoding or sending the packet
	 */
	IoWriteFuture WritePacket(Buffer buffer);

	T AttributeRepository.ResolveAttribute<T>(AttributeRepository.AttributeKey<T> a0) {
		return ResolveAttribute(a0);
	}
}
