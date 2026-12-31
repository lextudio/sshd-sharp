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
namespace SshdSharp.Core;

using Sharpen;
using DHGEXServer = SshdSharp.Server.Kex.DHGEXServer;
using DefaultKeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.DefaultKeyboardInteractiveAuthenticator;
using IChannelDataReceiver = SshdSharp.Server.Channel.IChannelDataReceiver;
using IClientIdentityLoader = SshdSharp.Client.Config.Keys.IClientIdentityLoader;
using IConnectFuture = SshdSharp.Client.Future.IConnectFuture;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using ISession = SshdSharp.Common.Session.ISession;
using IX11ForwardSupport = SshdSharp.Server.X11.IX11ForwardSupport;
using InvertedShellWrapper = SshdSharp.Server.Shell.InvertedShellWrapper;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using ProxyAgentFactory = SshdSharp.Agent.Local.ProxyAgentFactory;
using SshClient = SshdSharp.Client.SshClient;
using SshConstants = SshdSharp.Common.SshConstants;
using SshServer = SshdSharp.Server.SshServer;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Configurable properties for sshd-core.</summary>
public sealed class CoreModuleProperties {
	/// <summary>
	/// Value that can be set in order to control the type of authentication channel being requested when forwarding a
	/// PTY session.
	/// </summary>
	[Sharpen.JavaName("PROXY_AUTH_CHANNEL_TYPE")] public static readonly global::SshdSharp.Common.IProperty<string> ProxyAuthChannelType = global::SshdSharp.Common.IProperty.String("ssh-agent-factory-proxy-auth-channel-type", "auth-agent-req@openssh.com");

	/// <summary>See <see cref="ProxyAgentFactory.GetChannelForwardingFactories"/></summary>
	[Sharpen.JavaName("PREFER_UNIX_AGENT")] public static readonly global::SshdSharp.Common.IProperty<bool?> PreferUnixAgent = global::SshdSharp.Common.IProperty.Bool("ssh-prefer-unix-agent", OsUtils.IsUNIX());

	/// <summary>
	/// Value that can be set on the <see cref="IFactoryManager"/> or the session to configure the
	/// channel open timeout value (millis).
	/// </summary>
	[Sharpen.JavaName("CHANNEL_OPEN_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> ChannelOpenTimeout = global::SshdSharp.Common.IProperty.Duration("ssh-agent-server-channel-open-timeout", Duration.OfSeconds(30));

	/// <summary>
	/// Value used to configure the type of proxy forwarding channel to be used. See also
	/// https://tools.ietf.org/html/draft-ietf-secsh-agent-02
	/// </summary>
	[Sharpen.JavaName("PROXY_CHANNEL_TYPE")] public static readonly global::SshdSharp.Common.IProperty<string> ProxyChannelType = global::SshdSharp.Common.IProperty.String("ssh-agent-server-channel-proxy-type", "auth-agent@openssh.com");

	/// <summary>
	/// Property that can be set on the <see cref="ISession"/> in order to control the authentication timeout (millis).
	/// </summary>
	[Sharpen.JavaName("AUTH_SOCKET_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> AuthSocketTimeout = global::SshdSharp.Common.IProperty.Duration("ssh-agent-server-proxy-auth-socket-timeout", Duration.OfHours(1));

	[Sharpen.JavaName("DEFAULT_FORWARDER_BUF_SIZE")] public const int DefaultForwarderBufSize = 1024;

	[Sharpen.JavaName("MIN_FORWARDER_BUF_SIZE")] public const int MinForwarderBufSize = 127;

	[Sharpen.JavaName("MAX_FORWARDER_BUF_SIZE")] public const int MaxForwarderBufSize = 32767;

	/// <summary>
	/// Property that can be set on the factory manager in order to control the buffer size used to forward data from the
	/// established channel
	/// </summary>
	/// <seealso cref="CoreModuleProperties.MinForwarderBufSize"/>
	/// <seealso cref="CoreModuleProperties.MaxForwarderBufSize"/>
	/// <seealso cref="CoreModuleProperties.DefaultForwarderBufSize"/>
	[Sharpen.JavaName("FORWARDER_BUFFER_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> ForwarderBufferSize = global::SshdSharp.Common.IProperty.Integer("channel-agent-fwd-buf-size", DefaultForwarderBufSize);

	/// <summary>
	/// Ordered comma separated list of authentications methods. Authentications methods accepted by the server will be
	/// tried in the given order. If not configured or <c>null</c>/empty, then the session's
	/// <see cref="global::SshdSharp.Common.Auth.IUserAuthFactoriesManager{S,M,F}.UserAuthFactories"/> is used as-is
	/// </summary>
	[Sharpen.JavaName("PREFERRED_AUTHS")] public static readonly global::SshdSharp.Common.IProperty<string> PreferredAuths = global::SshdSharp.Common.IProperty.String("preferred-auths");

	/// <summary>
	/// Specifies the number of interactive attempts at password or keyboard-interactive user authentication before
	/// giving up. The argument to this keyword must be an integer; if &lt;= 0, the value 1 is substituted.
	/// </summary>
	[Sharpen.JavaName("PASSWORD_PROMPTS")] public static readonly global::SshdSharp.Common.IProperty<int?> PasswordPrompts = global::SshdSharp.Common.IProperty.Integer("password-prompts", 3);

	/// <summary>
	/// Key used to retrieve the value of the client identification string. If set, then it is appended to the
	/// (standard) &quot;SSH-2.0-&quot; prefix. Otherwise a default is sent that consists of &quot;SSH-2.0-&quot; plus
	/// the current SSHD artifact name and version in uppercase - e.g., &quot;SSH-2.0-APACHE-SSHD-1.0.0&quot;
	/// </summary>
	[Sharpen.JavaName("CLIENT_IDENTIFICATION")] public static readonly global::SshdSharp.Common.IProperty<string> ClientIdentification = global::SshdSharp.Common.IProperty.String("client-identification");

	/// <summary>
	/// Whether to send the identification string immediately upon session connection being established or wait for the
	/// server's identification before sending our own.
	/// </summary>
	[Sharpen.JavaName("SEND_IMMEDIATE_IDENTIFICATION")] public static readonly global::SshdSharp.Common.IProperty<bool?> SendImmediateIdentification = global::SshdSharp.Common.IProperty.Bool("send-immediate-identification", true);

	/// <summary>
	/// Whether to send <c>SSH_MSG_KEXINIT</c> immediately after sending the client identification string or wait until
	/// the severer's one has been received.
	/// </summary>
	/// <seealso cref="CoreModuleProperties.SendImmediateIdentification"/>
	[Sharpen.JavaName("SEND_IMMEDIATE_KEXINIT")] public static readonly global::SshdSharp.Common.IProperty<bool?> SendImmediateKexinit = global::SshdSharp.Common.IProperty.Bool("send-immediate-kex-init", true);

	/// <summary>
	/// Whether allowed to fall back to DH group with SHA-1 KEX if exhausted all available primes for SHA-256.
	/// </summary>
	[Sharpen.JavaName("ALLOW_DHG1_KEX_FALLBACK")] public static readonly global::SshdSharp.Common.IProperty<bool?> AllowDhg1KexFallback = global::SshdSharp.Common.IProperty.Bool("allow-dhg1-kex-fallback", false);

	/// <summary>Unused.</summary>
	/// <remarks>Deprecated. since 2.14.0</remarks>
	[Sharpen.JavaName("KEX_PROPOSAL_SETUP_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> KexProposalSetupTimeout = global::SshdSharp.Common.IProperty.Duration("kex-proposal-setup-timeout", Duration.ZERO);

	/// <summary>Key used to set the heartbeat interval in milliseconds (0 to disable = default)</summary>
	[Sharpen.JavaName("HEARTBEAT_INTERVAL")] public static readonly global::SshdSharp.Common.IProperty<Duration> HeartbeatInterval = global::SshdSharp.Common.IProperty.Duration("heartbeat-interval", Duration.ZERO);

	/// <summary>Key used to check the heartbeat request that should be sent to the server</summary>
	[Sharpen.JavaName("HEARTBEAT_REQUEST")] public static readonly global::SshdSharp.Common.IProperty<string> HeartbeatRequest = global::SshdSharp.Common.IProperty.String("heartbeat-request", "keepalive@sshd.apache.org");

	/// <summary>
	/// Key used to indicate that the heartbeat request is also expecting a reply - time in milliseconds to wait
	/// for the reply. If non-positive then no reply is expected (nor requested).
	/// </summary>
	/// <remarks>Deprecated. since 2.13.0, use <see cref="CoreModuleProperties.HeartbeatNoReplyMax"/> instead</remarks>
	[Sharpen.JavaName("HEARTBEAT_REPLY_WAIT")] public static readonly global::SshdSharp.Common.IProperty<Duration> HeartbeatReplyWait = global::SshdSharp.Common.IProperty.DurationSec("heartbeat-reply-wait", Duration.OfMinutes(5));

	/// <summary>
	/// Key to set the maximum number of heartbeat messages to send without having received a reply. If &gt; 0, heartbeat
	/// messages are sent with a flag that requires the peer to reply. The session will be killed if
	/// <c>HEARTBEAT_NO_REPLY_MAX</c> heartbeats have been sent without having received a reply. If &lt;= 0, heartbeat
	/// messages will be sent, but no reply is requested or expected, and the client will not kill the session.
	/// </summary>
	[Sharpen.JavaName("HEARTBEAT_NO_REPLY_MAX")] public static readonly global::SshdSharp.Common.IProperty<int?> HeartbeatNoReplyMax = global::SshdSharp.Common.IProperty.Integer("heartbeat-no-reply-max", 0);

	/// <summary>Whether to ignore invalid identities files when pre-initializing the client session</summary>
	/// <seealso cref="IClientIdentityLoader.IsValidLocation"/>
	[Sharpen.JavaName("IGNORE_INVALID_IDENTITIES")] public static readonly global::SshdSharp.Common.IProperty<bool?> IgnoreInvalidIdentities = global::SshdSharp.Common.IProperty.Bool("ignore-invalid-identities", true);

	/// <summary>
	/// Defines if we should abort in case we encounter an invalid (e.g. expired) openssh certificate.
	/// </summary>
	[Sharpen.JavaName("ABORT_ON_INVALID_CERTIFICATE")] public static readonly global::SshdSharp.Common.IProperty<bool?> AbortOnInvalidCertificate = global::SshdSharp.Common.IProperty.Bool("abort-on-invalid-certificate", true);

	/// <summary>
	/// As per RFC-4256:
	///
	/// The language tag is deprecated and SHOULD be the empty string. It may be removed in a future revision of this
	/// specification. Instead, the server SHOULD select the language to be used based on the tags communicated during
	/// key exchange
	/// </summary>
	[Sharpen.JavaName("INTERACTIVE_LANGUAGE_TAG")] public static readonly global::SshdSharp.Common.IProperty<string> InteractiveLanguageTag = global::SshdSharp.Common.IProperty.String("kb-client-interactive-language-tag", "");

	/// <summary>
	/// As per RFC-4256:
	///
	/// The submethods field is included so the user can give a hint of which actual methods to use. It is a
	/// comma-separated list of authentication submethods (software or hardware) that the user prefers. If the client has
	/// knowledge of the submethods preferred by the user, presumably through a configuration setting, it MAY use the
	/// submethods field to pass this information to the server. Otherwise, it MUST send the empty string.
	///
	/// The actual names of the submethods is something the user and the server need to agree upon.
	///
	/// Server interpretation of the submethods field is implementation- dependent.
	/// </summary>
	[Sharpen.JavaName("INTERACTIVE_SUBMETHODS")] public static readonly global::SshdSharp.Common.IProperty<string> InteractiveSubmethods = global::SshdSharp.Common.IProperty.String("kb-client-interactive-sub-methods", "");

	/// <summary>Configure whether reply for the &quot;exec&quot; request is required</summary>
	[Sharpen.JavaName("REQUEST_EXEC_REPLY")] public static readonly global::SshdSharp.Common.IProperty<bool?> RequestExecReply = global::SshdSharp.Common.IProperty.Bool("channel-exec-want-reply", false);

	/// <summary>
	/// On some platforms, a call to  always throws an
	/// <see cref="System.IO.IOException"/>. So we need to protect against that and chunk the call into smaller calls. This problem was
	/// found on Windows, JDK 1.6.0_03-b05.
	/// </summary>
	[Sharpen.JavaName("INPUT_STREAM_PUMP_CHUNK_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> InputStreamPumpChunkSize = global::SshdSharp.Common.IProperty.Integer("stdin-pump-chunk-size", 1024);

	/// <summary>Configure whether reply for the &quot;shell&quot; request is required</summary>
	[Sharpen.JavaName("REQUEST_SHELL_REPLY")] public static readonly global::SshdSharp.Common.IProperty<bool?> RequestShellReply = global::SshdSharp.Common.IProperty.Bool("channel-shell-want-reply", false);

	/// <summary>Configure whether reply for the &quot;subsystem&amp;quoot; request is required</summary>
	/// <remarks>
	/// <para>
	/// Default value for <see cref="CoreModuleProperties.RequestSubsystemReply"/> - according to
	/// RFC4254 section 6.5:
	/// </para>
	/// <para>
	/// It is RECOMMENDED that the reply to these messages be requested and checked.
	/// </para>
	/// </remarks>
	[Sharpen.JavaName("REQUEST_SUBSYSTEM_REPLY")] public static readonly global::SshdSharp.Common.IProperty<bool?> RequestSubsystemReply = global::SshdSharp.Common.IProperty.Bool("channel-subsystem-want-reply", true);

	[Sharpen.JavaName("PROP_DHGEX_CLIENT_MIN_KEY")] public static readonly global::SshdSharp.Common.IProperty<int?> PropDhgexClientMinKey = global::SshdSharp.Common.IProperty.Integer("dhgex-client-min");

	[Sharpen.JavaName("PROP_DHGEX_CLIENT_MAX_KEY")] public static readonly global::SshdSharp.Common.IProperty<int?> PropDhgexClientMaxKey = global::SshdSharp.Common.IProperty.Integer("dhgex-client-max");

	[Sharpen.JavaName("PROP_DHGEX_CLIENT_PRF_KEY")] public static readonly global::SshdSharp.Common.IProperty<int?> PropDhgexClientPrfKey = global::SshdSharp.Common.IProperty.Integer("dhgex-client-prf");

	[Sharpen.JavaName("DEFAULT_WINDOW_SIZE")] public const long DefaultWindowSize = 0x200000L;

	/// <summary>
	/// Key used to retrieve the value of the channel window size in the configuration properties map.
	/// </summary>
	[Sharpen.JavaName("WINDOW_SIZE")] public static readonly global::SshdSharp.Common.IProperty<long?> WindowSize = global::SshdSharp.Common.IProperty.Long_("window-size", DefaultWindowSize);

	/// <summary>
	/// Key used to retrieve timeout (msec.) to wait for data to become available when reading from a channel. If not set
	/// or non-positive then infinite value is assumed
	/// </summary>
	[Sharpen.JavaName("WINDOW_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> WindowTimeout = global::SshdSharp.Common.IProperty.Duration("window-timeout", Duration.ZERO);

	/// <summary>
	/// Key used when creating a <c>BufferedIoOutputStream</c> in order to specify max. allowed unwritten pending bytes.
	/// If this value is exceeded then the code waits up to <see cref="CoreModuleProperties.BufferedIoOutputMaxPendingWriteWait"/> for the
	/// pending data to be written and thus make room for the new request.
	/// </summary>
	[Sharpen.JavaName("BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> BufferedIoOutputMaxPendingWriteSize = global::SshdSharp.Common.IProperty.Integer("buffered-io-output-max-pending-write-size", SshConstants.SshRequiredPayloadPacketLengthSupport * 8);

	/// <summary>
	/// Key used when creating a <c>BufferedIoOutputStream</c> in order to specify max. wait time (msec.) for pending
	/// writes to be completed before enqueuing a new request
	/// </summary>
	/// <seealso cref="CoreModuleProperties.BufferedIoOutputMaxPendingWriteSize"/>
	[Sharpen.JavaName("BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_WAIT")] public static readonly global::SshdSharp.Common.IProperty<Duration> BufferedIoOutputMaxPendingWriteWait = global::SshdSharp.Common.IProperty.Duration("buffered-io-output-max-pending-write-wait", Duration.OfSeconds(30L));

	[Sharpen.JavaName("DEFAULT_MAX_PACKET_SIZE")] public const long DefaultMaxPacketSize = SshConstants.SshRequiredPayloadPacketLengthSupport;

	/// <summary>
	/// Key used to retrieve the value of the maximum packet size in the configuration properties map.
	/// </summary>
	[Sharpen.JavaName("MAX_PACKET_SIZE")] public static readonly global::SshdSharp.Common.IProperty<long?> MaxPacketSize = global::SshdSharp.Common.IProperty.Long_("packet-size", DefaultMaxPacketSize);

	[Sharpen.JavaName("DEFAULT_LIMIT_PACKET_SIZE")] public const long DefaultLimitPacketSize = 8 * DefaultMaxPacketSize;

	/// <summary>A safety value that is designed to avoid an attack that uses large channel packet sizes</summary>
	[Sharpen.JavaName("LIMIT_PACKET_SIZE")] public static readonly global::SshdSharp.Common.IProperty<long?> LimitPacketSize = global::SshdSharp.Common.IProperty.Long_("max-packet-size", DefaultLimitPacketSize);

	/// <summary>Number of NIO worker threads to use.</summary>
	[Sharpen.JavaName("NIO_WORKERS")] public static readonly global::SshdSharp.Common.IProperty<int?> NioWorkers = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("nio-workers", Runtime.GetRuntime().AvailableProcessors() + 1), new ConsumerLambda<int?>((w) => ValidateUtils.CheckTrue(w.Value > 0, "Number of NIO workers must be positive: %d", w)));

	/// <summary>
	/// Key used to retrieve the value of the timeout after which it will close the connection if the other side has not
	/// been authenticated - in milliseconds.
	/// </summary>
	[Sharpen.JavaName("AUTH_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> AuthTimeout = global::SshdSharp.Common.IProperty.Duration("auth-timeout", Duration.OfMinutes(2));

	/// <summary>
	/// Key used to retrieve the value of idle timeout after which it will close the connection - in milliseconds.
	/// </summary>
	[Sharpen.JavaName("IDLE_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> IdleTimeout = global::SshdSharp.Common.IProperty.Duration("idle-timeout", Duration.OfMinutes(10));

	/// <summary>Key used to retrieve the value of the socket connect time-out.</summary>
	/// <remarks>
	/// <para>
	/// Connection time-outs are generally handled in Apache MINA SSHD at the application level via
	/// <see cref="IConnectFuture"/>.<see cref="global::SshdSharp.Common.Future.IVerifiableFuture{T}.Verify">verify()</see>. However, the underlying I/O library may have its own connection time-out. By setting this property on
	/// an <see cref="SshClient"/> or <see cref="SshServer"/>, users can explicitly set
	/// this I/O connection time-out to any value. If the duration is zero or negative, or the property is not set on the
	/// client or server, the default of the I/O library used is in effect. These defaults are:
	/// </para>
	///
	/// I/O back-end
	/// Default connection time-out
	///
	/// NIO2
	/// infinite
	///
	/// MINA
	/// 1 minute
	///
	/// Netty
	/// 30 seconds
	///
	/// <para>
	/// The default value of this property is 1 minute.
	/// </para>
	/// </remarks>
	[Sharpen.JavaName("IO_CONNECT_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> IoConnectTimeout = global::SshdSharp.Common.IProperty.Duration("io-connect-timeout", Duration.OfMinutes(1));

	/// <summary>
	/// Key used to retrieve the value of the socket read timeout for NIO2 session implementation - in milliseconds.
	/// </summary>
	[Sharpen.JavaName("NIO2_READ_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> Nio2ReadTimeout = global::SshdSharp.Common.IProperty.Duration("nio2-read-timeout", Duration.ZERO);

	/// <summary>Minimum NIO2 write wait timeout for a single outgoing packet - in milliseconds</summary>
	[Sharpen.JavaName("NIO2_MIN_WRITE_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> Nio2MinWriteTimeout = global::SshdSharp.Common.IProperty.Duration("nio2-min-write-timeout", Duration.OfSeconds(30L));

	/// <summary>
	/// Key used to retrieve the value of the disconnect timeout which is used when a disconnection is attempted. If the
	/// disconnect message has not been sent before the timeout, the underlying socket will be forcibly closed - in
	/// milliseconds.
	/// </summary>
	[Sharpen.JavaName("DISCONNECT_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> DisconnectTimeout = global::SshdSharp.Common.IProperty.Duration("disconnect-timeout", Duration.OfSeconds(10));

	/// <summary>
	/// Key used to configure the timeout used when writing a close request on a channel. If the message can not be
	/// written before the specified timeout elapses, the channel will be immediately closed. In milliseconds.
	/// </summary>
	[Sharpen.JavaName("CHANNEL_CLOSE_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> ChannelCloseTimeout = global::SshdSharp.Common.IProperty.Duration("channel-close-timeout", Duration.OfSeconds(5));

	/// <summary>Timeout (milliseconds) to wait for client / server stop request if immediate stop requested.</summary>
	[Sharpen.JavaName("STOP_WAIT_TIME")] public static readonly global::SshdSharp.Common.IProperty<Duration> StopWaitTime = global::SshdSharp.Common.IProperty.Duration("stop-wait-time", Duration.OfMinutes(1));

	/// <summary>
	/// Socket backlog. See <c>java.nio.channels.AsynchronousServerSocketChannel.bind(java.net.SocketAddress, int)</c>
	/// </summary>
	[Sharpen.JavaName("SOCKET_BACKLOG")] public static readonly global::SshdSharp.Common.IProperty<int?> SocketBacklog = global::SshdSharp.Common.IProperty.Integer("socket-backlog", 0);

	/// <summary>Socket keep-alive. See <c>java.net.StandardSocketOptions.SO_KEEPALIVE</c></summary>
	[Sharpen.JavaName("SOCKET_KEEPALIVE")] public static readonly global::SshdSharp.Common.IProperty<bool?> SocketKeepalive = global::SshdSharp.Common.IProperty.Bool("socket-keepalive", false);

	/// <summary>Socket send buffer size. See <c>java.net.StandardSocketOptions.SO_SNDBUF</c></summary>
	[Sharpen.JavaName("SOCKET_SNDBUF")] public static readonly global::SshdSharp.Common.IProperty<int?> SocketSndbuf = global::SshdSharp.Common.IProperty.Integer("socket-sndbuf");

	/// <summary>Socket receive buffer size. See <c>java.net.StandardSocketOptions.SO_RCVBUF</c></summary>
	[Sharpen.JavaName("SOCKET_RCVBUF")] public static readonly global::SshdSharp.Common.IProperty<int?> SocketRcvbuf = global::SshdSharp.Common.IProperty.Integer("socket-rcvbuf");

	/// <summary>Socket reuse address. See <c>java.net.StandardSocketOptions.SO_REUSEADDR</c></summary>
	[Sharpen.JavaName("SOCKET_REUSEADDR")] public static readonly global::SshdSharp.Common.IProperty<bool?> SocketReuseaddr = global::SshdSharp.Common.IProperty.Bool("socket-reuseaddr", true);

	/// <summary>Socket linger. See <c>java.net.StandardSocketOptions.SO_LINGER</c></summary>
	[Sharpen.JavaName("SOCKET_LINGER")] public static readonly global::SshdSharp.Common.IProperty<int?> SocketLinger = global::SshdSharp.Common.IProperty.Integer("socket-linger", -1);

	/// <summary>Socket tcp no-delay. See <c>java.net.StandardSocketOptions.TCP_NODELAY</c></summary>
	[Sharpen.JavaName("TCP_NODELAY")] public static readonly global::SshdSharp.Common.IProperty<bool?> TcpNodelay = global::SshdSharp.Common.IProperty.Bool("tcp-nodelay", false);

	/// <summary>
	/// Read buffer size in bytes. Has no effect on the Netty transport. The NIO2 transport uses this setting as
	/// fixed-size read buffer for all sessions. The MINA transport uses it as the initial read buffer size, MINA
	/// requires this to be in the range [64 .. 65536]; if larger, MINA uses 64kB. If not set explicitly on the
	/// <see cref="SshClient"/> or <see cref="SshServer"/>, or if smaller than 64, MINA
	/// will use its built-in default of 2kB.
	/// </summary>
	[Sharpen.JavaName("NIO2_READ_BUFFER_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> Nio2ReadBufferSize = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("nio2-read-buf-size", 32 * 1024), new ConsumerLambda<int?>((p) => {
		if (p != null) {
			ValidateUtils.CheckTrue(p.Value > 0, "Read buffer size must be > 0: %d", p);
		}
	}));

	/// <summary>
	/// Minimum read buffer size in bytes. Has an effect only on the MINA transport and must be in the range [64..65536].
	/// If not set, MINA by default uses 64 bytes as minimal read buffer size.
	/// </summary>
	/// <remarks>
	/// If larger than <see cref="CoreModuleProperties.Nio2ReadBufferSize"/>, MINA will use this value also as the initial read buffer size.
	/// </remarks>
	[Sharpen.JavaName("MIN_READ_BUFFER_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> MinReadBufferSize = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("min-read-buf-size"), new ConsumerLambda<int?>((p) => {
		if (p != null) {
			ValidateUtils.CheckTrue(p.Value >= 64 && p.Value <= 64 * 1024, "Minimum read buffer size must be in the range [64..65536]: %d", p);
		}
	}));

	/// <summary>Maximum allowed size of the initial identification text sent during the handshake</summary>
	[Sharpen.JavaName("MAX_IDENTIFICATION_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxIdentificationSize = global::SshdSharp.Common.IProperty.Integer("max-identification-size", 16 * 1024);

	/// <summary>
	/// Key re-exchange will be automatically performed after the session has sent or received the given amount of bytes.
	/// If non-positive, then disabled.
	/// </summary>
	[Sharpen.JavaName("REKEY_BYTES_LIMIT")] public static readonly global::SshdSharp.Common.IProperty<long?> RekeyBytesLimit = global::SshdSharp.Common.IProperty.Long_("rekey-bytes-limit", 1024L * 1024L * 1024L);

	// 1GB
	/// <summary>
	/// Key re-exchange will be automatically performed after the specified amount of time has elapsed since the last key
	/// exchange - in milliseconds. If non-positive then disabled.
	/// </summary>
	[Sharpen.JavaName("REKEY_TIME_LIMIT")] public static readonly global::SshdSharp.Common.IProperty<Duration> RekeyTimeLimit = global::SshdSharp.Common.IProperty.Duration("rekey-time-limit", Duration.OfHours(1));

	/// <summary>
	/// Key re-exchange will be automatically performed after the specified number of packets has been exchanged -
	/// positive 64-bit value. If non-positive then disabled.
	/// </summary>
	[Sharpen.JavaName("REKEY_PACKETS_LIMIT")] public static readonly global::SshdSharp.Common.IProperty<long?> RekeyPacketsLimit = global::SshdSharp.Common.IProperty.Long_("rekey-packets-limit", 1L << 31);

	/// <summary>
	/// Key re-exchange will be automatically performed after the specified number of cipher blocks has been processed -
	/// positive 64-bit value. If non-positive then disabled. The default is calculated according to
	/// RFC4344 section 3.2
	/// </summary>
	[Sharpen.JavaName("REKEY_BLOCKS_LIMIT")] public static readonly global::SshdSharp.Common.IProperty<long?> RekeyBlocksLimit = global::SshdSharp.Common.IProperty.Long_("rekey-blocks-limit", 0L);

	/// <summary>
	/// Average number of packets to be skipped before an <c>SSH_MSG_IGNORE</c> message is inserted in the stream. If
	/// non-positive, then feature is disabled
	/// </summary>
	/// <seealso cref="CoreModuleProperties.IgnoreMessageVariance"/>
	[Sharpen.JavaName("IGNORE_MESSAGE_FREQUENCY")] public static readonly global::SshdSharp.Common.IProperty<long?> IgnoreMessageFrequency = global::SshdSharp.Common.IProperty.Long_("ignore-message-frequency", 1024L);

	/// <summary>
	/// The variance to be used around the configured <see cref="CoreModuleProperties.IgnoreMessageFrequency"/> value in order to avoid insertion
	/// at a set frequency. If zero, then exact frequency is used. If negative, then the absolute value is
	/// used. If greater or equal to the frequency, then assumed to be zero - i.e., no variance
	/// </summary>
	[Sharpen.JavaName("IGNORE_MESSAGE_VARIANCE")] public static readonly global::SshdSharp.Common.IProperty<int?> IgnoreMessageVariance = global::SshdSharp.Common.IProperty.Integer("ignore-message-variance", 32);

	/// <summary>
	/// Minimum size of <c>SSH_MSG_IGNORE</c> payload to send if feature enabled. If non-positive then no message is
	/// sent. Otherwise, the actual size is between this size and twice its value
	/// </summary>
	[Sharpen.JavaName("IGNORE_MESSAGE_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> IgnoreMessageSize = global::SshdSharp.Common.IProperty.Integer("ignore-message-size", 16);

	/// <summary>
	/// The request type of agent forwarding. The value may be <c>#AGENT_FORWARDING_TYPE_IETF</c> or
	/// <c>#AGENT_FORWARDING_TYPE_OPENSSH</c>.
	/// </summary>
	[Sharpen.JavaName("AGENT_FORWARDING_TYPE")] public const string AgentForwardingType = "agent-fw-auth-type";

	/// <summary>
	/// The agent forwarding type defined by IETF (https://tools.ietf.org/html/draft-ietf-secsh-agent-02).
	/// </summary>
	[Sharpen.JavaName("AGENT_FORWARDING_TYPE_IETF")] public const string AgentForwardingTypeIetf = "auth-agent-req";

	/// <summary>The agent forwarding type defined by OpenSSH.</summary>
	[Sharpen.JavaName("AGENT_FORWARDING_TYPE_OPENSSH")] public const string AgentForwardingTypeOpenssh = "auth-agent-req@openssh.com";

	/// <summary>Configure max. wait time (millis) to wait for space to become available</summary>
	[Sharpen.JavaName("WAIT_FOR_SPACE_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> WaitForSpaceTimeout = global::SshdSharp.Common.IProperty.Duration("channel-output-wait-for-space-timeout", Duration.OfSeconds(30L));

	/// <summary>
	/// Used to configure the timeout (milliseconds) for receiving a response for the forwarding request
	/// </summary>
	[Sharpen.JavaName("FORWARD_REQUEST_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> ForwardRequestTimeout = global::SshdSharp.Common.IProperty.Duration("tcpip-forward-request-timeout", Duration.OfSeconds(15L));

	/// <summary>Property that can be used to configure max. allowed concurrent active channels</summary>
	/// <seealso cref="IConnectionService.RegisterChannel"/>
	[Sharpen.JavaName("MAX_CONCURRENT_CHANNELS")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxConcurrentChannels = global::SshdSharp.Common.IProperty.Integer("max-sshd-channels", Integer.MAX_VALUE);

	/// <summary>
	/// RFC4254 does not clearly specify how to handle <c>SSH_MSG_CHANNEL_DATA</c> and
	/// <c>SSH_MSG_CHANNEL_EXTENDED_DATA</c> received through an unknown channel. Therefore, we provide a configurable
	/// approach to it with the default set to ignore it.
	/// </summary>
	[Sharpen.JavaName("SEND_REPLY_FOR_CHANNEL_DATA")] public static readonly global::SshdSharp.Common.IProperty<bool?> SendReplyForChannelData = global::SshdSharp.Common.IProperty.Bool("send-unknown-channel-data-reply", false);

	/// <summary>
	/// Key used to retrieve the value in the configuration properties map of the maximum number of failed authentication
	/// requests before the server closes the connection.
	/// </summary>
	[Sharpen.JavaName("MAX_AUTH_REQUESTS")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxAuthRequests = global::SshdSharp.Common.IProperty.Integer("max-auth-requests", 20);

	/// <summary>
	/// Key used to retrieve the value of welcome banner that will be displayed when a user connects to the server. If
	/// <c>null</c>/empty then no banner will be sent. The value can be one of the following:
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <para>
	/// <item><description>A <c>java.io.File</c> or <c>java.nio.file.Path</c>, in which case its contents will be transmitted.
	/// Note: if the file is empty or does not exits, no banner will be transmitted.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>A <c>java.net.URI</c> or a string starting with &quot;file:/&quot;, in which case it will be converted to a
	/// <c>java.nio.file.Path</c> and handled accordingly.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>A string containing a special value indicator - e.g., <see cref="CoreModuleProperties.AutoWelcomeBannerValue"/>, in which case the
	/// relevant banner content will be generated.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>Any other object whose <c>toString()</c> value yields a non empty string will be used as the banner
	/// contents.</description></item>
	/// </para>
	/// </list>
	/// </remarks>
	[Sharpen.JavaName("WELCOME_BANNER")] public static readonly global::SshdSharp.Common.IProperty<object> WelcomeBanner = global::SshdSharp.Common.IProperty.Object("welcome-banner");

	/// <summary>
	/// Special value that can be set for the <see cref="CoreModuleProperties.WelcomeBanner"/> property indicating that the server should generate
	/// a banner consisting of the random art of the server's keys (if any are provided). If no server keys are
	/// available, then no banner will be sent
	/// </summary>
	[Sharpen.JavaName("AUTO_WELCOME_BANNER_VALUE")] public const string AutoWelcomeBannerValue = "#auto-welcome-banner";

	/// <summary>
	/// Key used to denote the language code for the welcome banner (if such a banner is configured).
	/// </summary>
	[Sharpen.JavaName("WELCOME_BANNER_LANGUAGE")] public static readonly global::SshdSharp.Common.IProperty<string> WelcomeBannerLanguage = global::SshdSharp.Common.IProperty.String("welcome-banner-language", "en");

	/// <summary>
	/// The <see cref="global::SshdSharp.Server.Auth.WelcomeBannerPhase"/> value - either as an enum or a string
	/// </summary>
	[Sharpen.JavaName("WELCOME_BANNER_PHASE")] public static readonly global::SshdSharp.Common.IProperty<global::SshdSharp.Server.Auth.WelcomeBannerPhase> WelcomeBannerPhase = global::SshdSharp.Common.IProperty.Enum_<global::SshdSharp.Server.Auth.WelcomeBannerPhase>("welcome-banner-phase", typeof(global::SshdSharp.Server.Auth.WelcomeBannerPhase), global::SshdSharp.Server.Auth.WelcomeBannerPhase.Immediate);

	/// <summary>
	/// The charset to use if the configured welcome banner points to a file - if not specified (either as a string or a
	/// <c>java.nio.charset.Charset</c> then the local default is used.
	/// </summary>
	[Sharpen.JavaName("WELCOME_BANNER_CHARSET")] public static readonly global::SshdSharp.Common.IProperty<Charset> WelcomeBannerCharset = global::SshdSharp.Common.IProperty.Charset("welcome-banner-charset", Charset.DefaultCharset());

	/// <summary>
	/// This key is used when configuring multi-step authentications. The value needs to be a blank separated list of
	/// comma separated list of authentication method names. For example, an argument of
	/// <c>publickey,password publickey,keyboard-interactive</c> would require the user to complete public key
	/// authentication, followed by either password or keyboard interactive authentication. Only methods that are next in
	/// one or more lists are offered at each stage, so for this example, it would not be possible to attempt password or
	/// keyboard-interactive authentication before public key.
	/// </summary>
	[Sharpen.JavaName("AUTH_METHODS")] public static readonly global::SshdSharp.Common.IProperty<string> AuthMethods = global::SshdSharp.Common.IProperty.String("auth-methods");

	/// <summary>
	/// Key used to retrieve the value of the maximum concurrent open session count per username. If not set, then
	/// unlimited
	/// </summary>
	[Sharpen.JavaName("MAX_CONCURRENT_SESSIONS")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxConcurrentSessions = global::SshdSharp.Common.IProperty.Integer("max-concurrent-sessions");

	/// <summary>
	/// Key used to retrieve any extra lines to be sent during initial protocol handshake before the
	/// identification. The configured string value should use <c>#SERVER_EXTRA_IDENT_LINES_SEPARATOR</c> character to
	/// denote line breaks
	/// </summary>
	[Sharpen.JavaName("SERVER_EXTRA_IDENTIFICATION_LINES")] public static readonly global::SshdSharp.Common.IProperty<string> ServerExtraIdentificationLines = global::SshdSharp.Common.IProperty.String("server-extra-identification-lines");

	/// <summary>
	/// Separator used in the <see cref="CoreModuleProperties.ServerExtraIdentificationLines"/> configuration string to indicate new line break
	/// </summary>
	[Sharpen.JavaName("SERVER_EXTRA_IDENT_LINES_SEPARATOR")] public const char ServerExtraIdentLinesSeparator = '|';

	/// <summary>
	/// Key used to retrieve the value of the server identification string. If set, then it is appended to the
	/// (standard) &quot;SSH-2.0-&quot; prefix. Otherwise a default is sent that consists of &quot;SSH-2.0-&quot; plus
	/// the current SSHD artifact name and version in uppercase - e.g., &quot;SSH-2.0-APACHE-SSHD-1.0.0&quot;
	/// </summary>
	[Sharpen.JavaName("SERVER_IDENTIFICATION")] public static readonly global::SshdSharp.Common.IProperty<string> ServerIdentification = global::SshdSharp.Common.IProperty.String("server-identification");

	/// <summary>
	/// Key used to configure the timeout used when receiving a close request on a channel to wait until the command
	/// cleanly exits after setting an EOF on the input stream.
	/// </summary>
	[Sharpen.JavaName("COMMAND_EXIT_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> CommandExitTimeout = global::SshdSharp.Common.IProperty.Duration("command-exit-timeout", Duration.OfMillis(5L));

	/// <summary>A URL pointing to the moduli file. If not specified, the default internal file will be used.</summary>
	[Sharpen.JavaName("MODULI_URL")] public static readonly global::SshdSharp.Common.IProperty<string> ModuliUrl = global::SshdSharp.Common.IProperty.String("moduli-url");

	/// <summary>See <see cref="DefaultKeyboardInteractiveAuthenticator"/>.</summary>
	[Sharpen.JavaName("KB_SERVER_INTERACTIVE_NAME")] public static readonly global::SshdSharp.Common.IProperty<string> KbServerInteractiveName = global::SshdSharp.Common.IProperty.String("kb-server-interactive-name", "Password authentication");

	/// <summary>See <see cref="DefaultKeyboardInteractiveAuthenticator"/>.</summary>
	[Sharpen.JavaName("KB_SERVER_INTERACTIVE_INSTRUCTION")] public static readonly global::SshdSharp.Common.IProperty<string> KbServerInteractiveInstruction = global::SshdSharp.Common.IProperty.String("kb-server-interactive-instruction", "");

	/// <summary>See <see cref="DefaultKeyboardInteractiveAuthenticator"/>.</summary>
	[Sharpen.JavaName("KB_SERVER_INTERACTIVE_LANG")] public static readonly global::SshdSharp.Common.IProperty<string> KbServerInteractiveLang = global::SshdSharp.Common.IProperty.String("kb-server-interactive-language", "en-US");

	/// <summary>See <see cref="DefaultKeyboardInteractiveAuthenticator"/>.</summary>
	[Sharpen.JavaName("KB_SERVER_INTERACTIVE_PROMPT")] public static readonly global::SshdSharp.Common.IProperty<string> KbServerInteractivePrompt = global::SshdSharp.Common.IProperty.String("kb-server-interactive-prompt", "Password: ");

	/// <summary>See <see cref="DefaultKeyboardInteractiveAuthenticator"/>.</summary>
	[Sharpen.JavaName("KB_SERVER_INTERACTIVE_ECHO_PROMPT")] public static readonly global::SshdSharp.Common.IProperty<bool?> KbServerInteractiveEchoPrompt = global::SshdSharp.Common.IProperty.Bool("kb-server-interactive-echo-prompt", false);

	/// <summary>
	/// Maximum amount of extended (a.k.a. STDERR) data allowed to be accumulated until a <see cref="IChannelDataReceiver"/> for
	/// the data is registered
	/// </summary>
	[Sharpen.JavaName("MAX_EXTDATA_BUFSIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxExtdataBufsize = global::SshdSharp.Common.IProperty.Integer("channel-session-max-extdata-bufsize", 0);

	/// <summary>See <see cref="DHGEXServer"/>.</summary>
	[Sharpen.JavaName("PROP_DHGEX_SERVER_MIN_KEY")] public static readonly global::SshdSharp.Common.IProperty<int?> PropDhgexServerMinKey = global::SshdSharp.Common.IProperty.Integer("dhgex-server-min");

	/// <summary>See <see cref="DHGEXServer"/>.</summary>
	[Sharpen.JavaName("PROP_DHGEX_SERVER_MAX_KEY")] public static readonly global::SshdSharp.Common.IProperty<int?> PropDhgexServerMaxKey = global::SshdSharp.Common.IProperty.Integer("dhgex-server-max");

	/// <summary>
	/// Value used by the <see cref="InvertedShellWrapper"/> to control the &quot;busy-wait&quot;
	/// sleep time (millis) on the pumping loop if nothing was pumped - must be positive.
	/// </summary>
	[Sharpen.JavaName("PUMP_SLEEP_TIME")] public static readonly global::SshdSharp.Common.IProperty<Duration> PumpSleepTime = global::SshdSharp.Common.IProperty.Duration("inverted-shell-wrapper-pump-sleep", Duration.OfMillis(1));

	/// <summary>Value used by the <see cref="InvertedShellWrapper"/> to control copy buffer size.</summary>
	[Sharpen.JavaName("BUFFER_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> BufferSize = global::SshdSharp.Common.IProperty.Integer("inverted-shell-wrapper-buffer-size", IoUtils.DefaultCopySize);

	/// <summary>
	/// Configuration value for the <see cref="IX11ForwardSupport"/> to control the channel open
	/// timeout.
	/// </summary>
	[Sharpen.JavaName("X11_OPEN_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> X11OpenTimeout = global::SshdSharp.Common.IProperty.Duration("x11-fwd-open-timeout", Duration.OfSeconds(30L));

	/// <summary>
	/// Configuration value for the <see cref="IX11ForwardSupport"/> to control from which X11
	/// display number to start looking for a free value.
	/// </summary>
	[Sharpen.JavaName("X11_DISPLAY_OFFSET")] public static readonly global::SshdSharp.Common.IProperty<int?> X11DisplayOffset = global::SshdSharp.Common.IProperty.Integer("x11-fwd-display-offset", 10);

	/// <summary>
	/// Configuration value for the <see cref="IX11ForwardSupport"/> to control up to which (but not
	/// including) X11 display number to look or a free value.
	/// </summary>
	[Sharpen.JavaName("X11_MAX_DISPLAYS")] public static readonly global::SshdSharp.Common.IProperty<int?> X11MaxDisplays = global::SshdSharp.Common.IProperty.Integer("x11-fwd-max-display", 1000);

	/// <summary>
	/// Configuration value for the <see cref="IX11ForwardSupport"/> to control the base port number
	/// for the X11 display number socket binding.
	/// </summary>
	[Sharpen.JavaName("X11_BASE_PORT")] public static readonly global::SshdSharp.Common.IProperty<int?> X11BasePort = global::SshdSharp.Common.IProperty.Integer("x11-fwd-base-port", 6000);

	/// <summary>
	/// Configuration value for the <see cref="IX11ForwardSupport"/> to control the host used to bind
	/// to for the X11 display when looking for a free port.
	/// </summary>
	[Sharpen.JavaName("X11_BIND_HOST")] public static readonly global::SshdSharp.Common.IProperty<string> X11BindHost = global::SshdSharp.Common.IProperty.String("x11-fwd-bind-host", SshdSocketAddress.LocalhostIpv4);

	/// <summary>
	/// Configuration value for the maximum number of proxy jumps to allow in an SSH connection; by default 10. If there
	/// are more proxy jumps for an SSH connection, chances are that the proxy chain has a loop.
	/// </summary>
	[Sharpen.JavaName("MAX_PROXY_JUMPS")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxProxyJumps = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("max-proxy-jumps", 10), new ConsumerLambda<int?>((p) => {
		if (p != null) {
			ValidateUtils.CheckTrue(p.IntValue() > 0, "Maximum number of proxy jumps allowed must be greater than zero, is %d", p);
		}
	}));

	/// <summary>
	/// Whether to allow SSH user or host certificates without principals. OpenSSH &lt; 10.3 considered such certificates
	/// to be valid for any principal; since OpenSSH 10.3 such certificates are rejected.
	/// </summary>
	[Sharpen.JavaName("ALLOW_EMPTY_CERTIFICATE_PRINCIPALS")] public static readonly global::SshdSharp.Common.IProperty<bool?> AllowEmptyCertificatePrincipals = global::SshdSharp.Common.IProperty.Bool("empty-cert-principals", false);

	private CoreModuleProperties() {
		throw new System.NotSupportedException("No instance");
	}
}
