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
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using WelcomeBannerPhase = SshdSharp.Server.Auth.WelcomeBannerPhase;

/*
 * Configurable properties for sshd-core.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class CoreModuleProperties {
	/*
	 * Value that can be set in order to control the type of authentication channel being requested when forwarding a
	 * PTY session.
	 */
	public static readonly global::SshdSharp.Common.Property<string> PROXY_AUTH_CHANNEL_TYPE = global::SshdSharp.Common.Property.String("ssh-agent-factory-proxy-auth-channel-type", "auth-agent-req@openssh.com");

	/*
	 * See {@link org.apache.sshd.agent.local.ProxyAgentFactory#getChannelForwardingFactories}
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> PREFER_UNIX_AGENT = global::SshdSharp.Common.Property.Bool("ssh-prefer-unix-agent", OsUtils.IsUNIX());

	/*
	 * Value that can be set on the {@link org.apache.sshd.common.FactoryManager} or the session to configure the
	 * channel open timeout value (millis).
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> CHANNEL_OPEN_TIMEOUT = global::SshdSharp.Common.Property.Duration("ssh-agent-server-channel-open-timeout", Duration.OfSeconds(30));

	/*
	 * Value used to configure the type of proxy forwarding channel to be used. See also
	 * https://tools.ietf.org/html/draft-ietf-secsh-agent-02
	 */
	public static readonly global::SshdSharp.Common.Property<string> PROXY_CHANNEL_TYPE = global::SshdSharp.Common.Property.String("ssh-agent-server-channel-proxy-type", "auth-agent@openssh.com");

	/*
	 * Property that can be set on the {@link Session} in order to control the authentication timeout (millis).
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> AUTH_SOCKET_TIMEOUT = global::SshdSharp.Common.Property.Duration("ssh-agent-server-proxy-auth-socket-timeout", Duration.OfHours(1));

	public const int DEFAULT_FORWARDER_BUF_SIZE = 1024;

	public const int MIN_FORWARDER_BUF_SIZE = 127;

	public const int MAX_FORWARDER_BUF_SIZE = 32767;

	/*
	 * Property that can be set on the factory manager in order to control the buffer size used to forward data from the
	 * established channel
	 *
	 * @see #MIN_FORWARDER_BUF_SIZE
	 * @see #MAX_FORWARDER_BUF_SIZE
	 * @see #DEFAULT_FORWARDER_BUF_SIZE
	 */
	public static readonly global::SshdSharp.Common.Property<int?> FORWARDER_BUFFER_SIZE = global::SshdSharp.Common.Property.Integer("channel-agent-fwd-buf-size", DEFAULT_FORWARDER_BUF_SIZE);

	/*
	 * Ordered comma separated list of authentications methods. Authentications methods accepted by the server will be
	 * tried in the given order. If not configured or {@code null}/empty, then the session's
	 * {@link org.apache.sshd.client.ClientAuthenticationManager#getUserAuthFactories()} is used as-is
	 */
	public static readonly global::SshdSharp.Common.Property<string> PREFERRED_AUTHS = global::SshdSharp.Common.Property.String("preferred-auths");

	/*
	 * Specifies the number of interactive attempts at password or keyboard-interactive user authentication before
	 * giving up. The argument to this keyword must be an integer; if &lt;= 0, the value 1 is substituted.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> PASSWORD_PROMPTS = global::SshdSharp.Common.Property.Integer("password-prompts", 3);

	/*
	 * Key used to retrieve the value of the client identification string. If set, then it is <U>appended</U> to the
	 * (standard) &quot;SSH-2.0-&quot; prefix. Otherwise a default is sent that consists of &quot;SSH-2.0-&quot; plus
	 * the current SSHD artifact name and version in uppercase - e.g., &quot;SSH-2.0-APACHE-SSHD-1.0.0&quot;
	 */
	public static readonly global::SshdSharp.Common.Property<string> CLIENT_IDENTIFICATION = global::SshdSharp.Common.Property.String("client-identification");

	/*
	 * Whether to send the identification string immediately upon session connection being established or wait for the
	 * server's identification before sending our own.
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4253#section-4.2">RFC 4253 - section 4.2 - Protocol Version
	 *      Exchange</A>
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> SEND_IMMEDIATE_IDENTIFICATION = global::SshdSharp.Common.Property.Bool("send-immediate-identification", true);

	/*
	 * Whether to send {@code SSH_MSG_KEXINIT} immediately after sending the client identification string or wait until
	 * the severer's one has been received.
	 *
	 * @see #SEND_IMMEDIATE_IDENTIFICATION
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> SEND_IMMEDIATE_KEXINIT = global::SshdSharp.Common.Property.Bool("send-immediate-kex-init", true);

	/*
	 * Whether allowed to fall back to DH group with SHA-1 KEX if exhausted all available primes for SHA-256.
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> ALLOW_DHG1_KEX_FALLBACK = global::SshdSharp.Common.Property.Bool("allow-dhg1-kex-fallback", false);

	/*
	 * Unused.
	 *
	 * @deprecated since 2.14.0
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> KEX_PROPOSAL_SETUP_TIMEOUT = global::SshdSharp.Common.Property.Duration("kex-proposal-setup-timeout", Duration.ZERO);

	/*
	 * Key used to set the heartbeat interval in milliseconds (0 to disable = default)
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> HEARTBEAT_INTERVAL = global::SshdSharp.Common.Property.Duration("heartbeat-interval", Duration.ZERO);

	/*
	 * Key used to check the heartbeat request that should be sent to the server
	 */
	public static readonly global::SshdSharp.Common.Property<string> HEARTBEAT_REQUEST = global::SshdSharp.Common.Property.String("heartbeat-request", "keepalive@sshd.apache.org");

	/*
	 * Key used to indicate that the heartbeat request is also expecting a reply - time in <U>milliseconds</U> to wait
	 * for the reply. If non-positive then no reply is expected (nor requested).
	 *
	 * @deprecated since 2.13.0, use {@link #HEARTBEAT_NO_REPLY_MAX} instead
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> HEARTBEAT_REPLY_WAIT = global::SshdSharp.Common.Property.DurationSec("heartbeat-reply-wait", Duration.OfMinutes(5));

	/*
	 * Key to set the maximum number of heartbeat messages to send without having received a reply. If &gt; 0, heartbeat
	 * messages are sent with a flag that requires the peer to reply. The session will be killed if
	 * {@code HEARTBEAT_NO_REPLY_MAX} heartbeats have been sent without having received a reply. If &lt;= 0, heartbeat
	 * messages will be sent, but no reply is requested or expected, and the client will not kill the session.
	 *
	 * @since 2.13.0
	 */
	public static readonly global::SshdSharp.Common.Property<int?> HEARTBEAT_NO_REPLY_MAX = global::SshdSharp.Common.Property.Integer("heartbeat-no-reply-max", 0);

	/*
	 * Whether to ignore invalid identities files when pre-initializing the client session
	 *
	 * @see ClientIdentityLoader#isValidLocation(org.apache.sshd.common.NamedResource)
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> IGNORE_INVALID_IDENTITIES = global::SshdSharp.Common.Property.Bool("ignore-invalid-identities", true);

	/*
	 * Defines if we should abort in case we encounter an invalid (e.g. expired) openssh certificate.
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> ABORT_ON_INVALID_CERTIFICATE = global::SshdSharp.Common.Property.Bool("abort-on-invalid-certificate", true);

	/*
	 * As per RFC-4256:
	 *
	 * The language tag is deprecated and SHOULD be the empty string. It may be removed in a future revision of this
	 * specification. Instead, the server SHOULD select the language to be used based on the tags communicated during
	 * key exchange
	 */
	public static readonly global::SshdSharp.Common.Property<string> INTERACTIVE_LANGUAGE_TAG = global::SshdSharp.Common.Property.String("kb-client-interactive-language-tag", "");

	/*
	 * As per RFC-4256:
	 *
	 * The submethods field is included so the user can give a hint of which actual methods to use. It is a
	 * comma-separated list of authentication submethods (software or hardware) that the user prefers. If the client has
	 * knowledge of the submethods preferred by the user, presumably through a configuration setting, it MAY use the
	 * submethods field to pass this information to the server. Otherwise, it MUST send the empty string.
	 *
	 * The actual names of the submethods is something the user and the server need to agree upon.
	 *
	 * Server interpretation of the submethods field is implementation- dependent.
	 */
	public static readonly global::SshdSharp.Common.Property<string> INTERACTIVE_SUBMETHODS = global::SshdSharp.Common.Property.String("kb-client-interactive-sub-methods", "");

	/*
	 * Configure whether reply for the &quot;exec&quot; request is required
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> REQUEST_EXEC_REPLY = global::SshdSharp.Common.Property.Bool("channel-exec-want-reply", false);

	/*
	 * On some platforms, a call to {@ode System.in.read(new byte[65536], 0, 32768)} always throws an
	 * {@link IOException}. So we need to protect against that and chunk the call into smaller calls. This problem was
	 * found on Windows, JDK 1.6.0_03-b05.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> INPUT_STREAM_PUMP_CHUNK_SIZE = global::SshdSharp.Common.Property.Integer("stdin-pump-chunk-size", 1024);

	/*
	 * Configure whether reply for the &quot;shell&quot; request is required
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> REQUEST_SHELL_REPLY = global::SshdSharp.Common.Property.Bool("channel-shell-want-reply", false);

	/*
	 * Configure whether reply for the &quot;subsystem&quoot; request is required
	 *
	 * <P>
	 * Default value for {@link #REQUEST_SUBSYSTEM_REPLY} - according to
	 * <A HREF="https://tools.ietf.org/html/rfc4254#section-6.5">RFC4254 section 6.5:</A>
	 * </P>
	 * <P>
	 * It is RECOMMENDED that the reply to these messages be requested and checked.
	 * </P>
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> REQUEST_SUBSYSTEM_REPLY = global::SshdSharp.Common.Property.Bool("channel-subsystem-want-reply", true);

	public static readonly global::SshdSharp.Common.Property<int?> PROP_DHGEX_CLIENT_MIN_KEY = global::SshdSharp.Common.Property.Integer("dhgex-client-min");

	public static readonly global::SshdSharp.Common.Property<int?> PROP_DHGEX_CLIENT_MAX_KEY = global::SshdSharp.Common.Property.Integer("dhgex-client-max");

	public static readonly global::SshdSharp.Common.Property<int?> PROP_DHGEX_CLIENT_PRF_KEY = global::SshdSharp.Common.Property.Integer("dhgex-client-prf");

	public const long DEFAULT_WINDOW_SIZE = 0x200000L;

	/*
	 * Key used to retrieve the value of the channel window size in the configuration properties map.
	 */
	public static readonly global::SshdSharp.Common.Property<long?> WINDOW_SIZE = global::SshdSharp.Common.Property.Long_("window-size", DEFAULT_WINDOW_SIZE);

	/*
	 * Key used to retrieve timeout (msec.) to wait for data to become available when reading from a channel. If not set
	 * or non-positive then infinite value is assumed
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> WINDOW_TIMEOUT = global::SshdSharp.Common.Property.Duration("window-timeout", Duration.ZERO);

	/*
	 * Key used when creating a {@code BufferedIoOutputStream} in order to specify max. allowed unwritten pending bytes.
	 * If this value is exceeded then the code waits up to {@link #BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_WAIT} for the
	 * pending data to be written and thus make room for the new request.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_SIZE = global::SshdSharp.Common.Property.Integer("buffered-io-output-max-pending-write-size", SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT * 8);

	/*
	 * Key used when creating a {@code BufferedIoOutputStream} in order to specify max. wait time (msec.) for pending
	 * writes to be completed before enqueuing a new request
	 *
	 * @see #BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_SIZE
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_WAIT = global::SshdSharp.Common.Property.Duration("buffered-io-output-max-pending-write-wait", Duration.OfSeconds(30L));

	public const long DEFAULT_MAX_PACKET_SIZE = SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT;

	/*
	 * Key used to retrieve the value of the maximum packet size in the configuration properties map.
	 */
	public static readonly global::SshdSharp.Common.Property<long?> MAX_PACKET_SIZE = global::SshdSharp.Common.Property.Long_("packet-size", DEFAULT_MAX_PACKET_SIZE);

	public const long DEFAULT_LIMIT_PACKET_SIZE = 8 * DEFAULT_MAX_PACKET_SIZE;

	/*
	 * A safety value that is designed to avoid an attack that uses large channel packet sizes
	 */
	public static readonly global::SshdSharp.Common.Property<long?> LIMIT_PACKET_SIZE = global::SshdSharp.Common.Property.Long_("max-packet-size", DEFAULT_LIMIT_PACKET_SIZE);

	/*
	 * Number of NIO worker threads to use.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> NIO_WORKERS = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("nio-workers", Runtime.GetRuntime().AvailableProcessors() + 1), new ConsumerLambda<int?>((w) => ValidateUtils.CheckTrue(w.Value > 0, "Number of NIO workers must be positive: %d", w)));

	/*
	 * Key used to retrieve the value of the timeout after which it will close the connection if the other side has not
	 * been authenticated - in milliseconds.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> AUTH_TIMEOUT = global::SshdSharp.Common.Property.Duration("auth-timeout", Duration.OfMinutes(2));

	/*
	 * Key used to retrieve the value of idle timeout after which it will close the connection - in milliseconds.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> IDLE_TIMEOUT = global::SshdSharp.Common.Property.Duration("idle-timeout", Duration.OfMinutes(10));

	/*
	 * Key used to retrieve the value of the socket connect time-out.
	 * <p>
	 * Connection time-outs are generally handled in Apache MINA SSHD at the application level via
	 * {@link org.apache.sshd.client.future.ConnectFuture}.{@link org.apache.sshd.common.future.VerifiableFuture#verify(Duration, org.apache.sshd.common.future.CancelOption...)
	 * verify()}. However, the underlying I/O library may have its own connection time-out. By setting this property on
	 * an {@link org.apache.sshd.client.SshClient} or {@link org.apache.sshd.server.SshServer}, users can explicitly set
	 * this I/O connection time-out to any value. If the duration is zero or negative, or the property is not set on the
	 * client or server, the default of the I/O library used is in effect. These defaults are:
	 * </p>
	 * <table>
	 * <tr>
	 * <th>I/O back-end</th>
	 * <th>Default connection time-out</th>
	 * </tr>
	 * <tr>
	 * <td>NIO2</td>
	 * <td>infinite</td>
	 * </tr>
	 * <tr>
	 * <td>MINA</td>
	 * <td>1 minute</td>
	 * </tr>
	 * <tr>
	 * <td>Netty</td>
	 * <td>30 seconds</td>
	 * </tr>
	 * </table>
	 * <p>
	 * The default value of this property is 1 minute.
	 * </p>
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> IO_CONNECT_TIMEOUT = global::SshdSharp.Common.Property.Duration("io-connect-timeout", Duration.OfMinutes(1));

	/*
	 * Key used to retrieve the value of the socket read timeout for NIO2 session implementation - in milliseconds.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> NIO2_READ_TIMEOUT = global::SshdSharp.Common.Property.Duration("nio2-read-timeout", Duration.ZERO);

	/*
	 * Minimum NIO2 write wait timeout for a single outgoing packet - in milliseconds
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> NIO2_MIN_WRITE_TIMEOUT = global::SshdSharp.Common.Property.Duration("nio2-min-write-timeout", Duration.OfSeconds(30L));

	/*
	 * Key used to retrieve the value of the disconnect timeout which is used when a disconnection is attempted. If the
	 * disconnect message has not been sent before the timeout, the underlying socket will be forcibly closed - in
	 * milliseconds.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> DISCONNECT_TIMEOUT = global::SshdSharp.Common.Property.Duration("disconnect-timeout", Duration.OfSeconds(10));

	/*
	 * Key used to configure the timeout used when writing a close request on a channel. If the message can not be
	 * written before the specified timeout elapses, the channel will be immediately closed. In milliseconds.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> CHANNEL_CLOSE_TIMEOUT = global::SshdSharp.Common.Property.Duration("channel-close-timeout", Duration.OfSeconds(5));

	/*
	 * Timeout (milliseconds) to wait for client / server stop request if immediate stop requested.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> STOP_WAIT_TIME = global::SshdSharp.Common.Property.Duration("stop-wait-time", Duration.OfMinutes(1));

	/*
	 * Socket backlog. See {@link java.nio.channels.AsynchronousServerSocketChannel#bind(java.net.SocketAddress, int)}
	 */
	public static readonly global::SshdSharp.Common.Property<int?> SOCKET_BACKLOG = global::SshdSharp.Common.Property.Integer("socket-backlog", 0);

	/*
	 * Socket keep-alive. See {@link java.net.StandardSocketOptions#SO_KEEPALIVE}
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> SOCKET_KEEPALIVE = global::SshdSharp.Common.Property.Bool("socket-keepalive", false);

	/*
	 * Socket send buffer size. See {@link java.net.StandardSocketOptions#SO_SNDBUF}
	 */
	public static readonly global::SshdSharp.Common.Property<int?> SOCKET_SNDBUF = global::SshdSharp.Common.Property.Integer("socket-sndbuf");

	/*
	 * Socket receive buffer size. See {@link java.net.StandardSocketOptions#SO_RCVBUF}
	 */
	public static readonly global::SshdSharp.Common.Property<int?> SOCKET_RCVBUF = global::SshdSharp.Common.Property.Integer("socket-rcvbuf");

	/*
	 * Socket reuse address. See {@link java.net.StandardSocketOptions#SO_REUSEADDR}
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> SOCKET_REUSEADDR = global::SshdSharp.Common.Property.Bool("socket-reuseaddr", true);

	/*
	 * Socket linger. See {@link java.net.StandardSocketOptions#SO_LINGER}
	 */
	public static readonly global::SshdSharp.Common.Property<int?> SOCKET_LINGER = global::SshdSharp.Common.Property.Integer("socket-linger", -1);

	/*
	 * Socket tcp no-delay. See {@link java.net.StandardSocketOptions#TCP_NODELAY}
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> TCP_NODELAY = global::SshdSharp.Common.Property.Bool("tcp-nodelay", false);

	/*
	 * Read buffer size in bytes. Has no effect on the Netty transport. The NIO2 transport uses this setting as
	 * fixed-size read buffer for all sessions. The MINA transport uses it as the initial read buffer size, MINA
	 * requires this to be in the range [64 .. 65536]; if larger, MINA uses 64kB. If not set explicitly on the
	 * {@link org.apache.sshd.client.SshClient} or {@link org.apache.sshd.server.SshServer}, or if smaller than 64, MINA
	 * will use its built-in default of 2kB.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> NIO2_READ_BUFFER_SIZE = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("nio2-read-buf-size", 32 * 1024), new ConsumerLambda<int?>((p) => {
		if (p != null) {
			ValidateUtils.CheckTrue(p.Value > 0, "Read buffer size must be > 0: %d", p);
		}
	}));

	/*
	 * Minimum read buffer size in bytes. Has an effect only on the MINA transport and must be in the range [64..65536].
	 * If not set, MINA by default uses 64 bytes as minimal read buffer size.
	 * <p>
	 * If larger than {@link #NIO2_READ_BUFFER_SIZE}, MINA will use this value also as the initial read buffer size.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MIN_READ_BUFFER_SIZE = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("min-read-buf-size"), new ConsumerLambda<int?>((p) => {
		if (p != null) {
			ValidateUtils.CheckTrue(p.Value >= 64 && p.Value <= 64 * 1024, "Minimum read buffer size must be in the range [64..65536]: %d", p);
		}
	}));

	/*
	 * Maximum allowed size of the initial identification text sent during the handshake
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_IDENTIFICATION_SIZE = global::SshdSharp.Common.Property.Integer("max-identification-size", 16 * 1024);

	/*
	 * Key re-exchange will be automatically performed after the session has sent or received the given amount of bytes.
	 * If non-positive, then disabled.
	 */
	public static readonly global::SshdSharp.Common.Property<long?> REKEY_BYTES_LIMIT = global::SshdSharp.Common.Property.Long_("rekey-bytes-limit", 1024L * 1024L * 1024L);

	// 1GB
	/*
	 * Key re-exchange will be automatically performed after the specified amount of time has elapsed since the last key
	 * exchange - in milliseconds. If non-positive then disabled.
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4253#section-9">RFC4253 section 9</A>
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> REKEY_TIME_LIMIT = global::SshdSharp.Common.Property.Duration("rekey-time-limit", Duration.OfHours(1));

	/*
	 * Key re-exchange will be automatically performed after the specified number of packets has been exchanged -
	 * positive 64-bit value. If non-positive then disabled.
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4344#section-3.1">RFC4344 section 3.1</A>
	 */
	public static readonly global::SshdSharp.Common.Property<long?> REKEY_PACKETS_LIMIT = global::SshdSharp.Common.Property.Long_("rekey-packets-limit", 1L << 31);

	/*
	 * Key re-exchange will be automatically performed after the specified number of cipher blocks has been processed -
	 * positive 64-bit value. If non-positive then disabled. The default is calculated according to
	 * <A HREF="https://tools.ietf.org/html/rfc4344#section-3.2">RFC4344 section 3.2</A>
	 */
	public static readonly global::SshdSharp.Common.Property<long?> REKEY_BLOCKS_LIMIT = global::SshdSharp.Common.Property.Long_("rekey-blocks-limit", 0L);

	/*
	 * Average number of packets to be skipped before an {@code SSH_MSG_IGNORE} message is inserted in the stream. If
	 * non-positive, then feature is disabled
	 *
	 * @see #IGNORE_MESSAGE_VARIANCE
	 * @see <A HREF="https://tools.ietf.org/html/rfc4251#section-9.3.1">RFC4251 section 9.3.1</A>
	 */
	public static readonly global::SshdSharp.Common.Property<long?> IGNORE_MESSAGE_FREQUENCY = global::SshdSharp.Common.Property.Long_("ignore-message-frequency", 1024L);

	/*
	 * The variance to be used around the configured {@link #IGNORE_MESSAGE_FREQUENCY} value in order to avoid insertion
	 * at a set frequency. If zero, then <U>exact</U> frequency is used. If negative, then the <U>absolute</U> value is
	 * used. If greater or equal to the frequency, then assumed to be zero - i.e., no variance
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4251#section-9.3.1">RFC4251 section 9.3.1</A>
	 */
	public static readonly global::SshdSharp.Common.Property<int?> IGNORE_MESSAGE_VARIANCE = global::SshdSharp.Common.Property.Integer("ignore-message-variance", 32);

	/*
	 * Minimum size of {@code SSH_MSG_IGNORE} payload to send if feature enabled. If non-positive then no message is
	 * sent. Otherwise, the actual size is between this size and twice its value
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4251#section-9.3.1">RFC4251 section 9.3.1</A>
	 */
	public static readonly global::SshdSharp.Common.Property<int?> IGNORE_MESSAGE_SIZE = global::SshdSharp.Common.Property.Integer("ignore-message-size", 16);

	/*
	 * The request type of agent forwarding. The value may be {@value #AGENT_FORWARDING_TYPE_IETF} or
	 * {@value #AGENT_FORWARDING_TYPE_OPENSSH}.
	 */
	public const string AGENT_FORWARDING_TYPE = "agent-fw-auth-type";

	/*
	 * The agent forwarding type defined by IETF (https://tools.ietf.org/html/draft-ietf-secsh-agent-02).
	 */
	public const string AGENT_FORWARDING_TYPE_IETF = "auth-agent-req";

	/*
	 * The agent forwarding type defined by OpenSSH.
	 */
	public const string AGENT_FORWARDING_TYPE_OPENSSH = "auth-agent-req@openssh.com";

	/*
	 * Configure max. wait time (millis) to wait for space to become available
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> WAIT_FOR_SPACE_TIMEOUT = global::SshdSharp.Common.Property.Duration("channel-output-wait-for-space-timeout", Duration.OfSeconds(30L));

	/*
	 * Used to configure the timeout (milliseconds) for receiving a response for the forwarding request
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> FORWARD_REQUEST_TIMEOUT = global::SshdSharp.Common.Property.Duration("tcpip-forward-request-timeout", Duration.OfSeconds(15L));

	/*
	 * Property that can be used to configure max. allowed concurrent active channels
	 *
	 * @see org.apache.sshd.common.session.ConnectionService#registerChannel(Channel)
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_CONCURRENT_CHANNELS = global::SshdSharp.Common.Property.Integer("max-sshd-channels", Integer.MAX_VALUE);

	/*
	 * RFC4254 does not clearly specify how to handle {@code SSH_MSG_CHANNEL_DATA} and
	 * {@code SSH_MSG_CHANNEL_EXTENDED_DATA} received through an unknown channel. Therefore, we provide a configurable
	 * approach to it with the default set to ignore it.
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> SEND_REPLY_FOR_CHANNEL_DATA = global::SshdSharp.Common.Property.Bool("send-unknown-channel-data-reply", false);

	/*
	 * Key used to retrieve the value in the configuration properties map of the maximum number of failed authentication
	 * requests before the server closes the connection.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_AUTH_REQUESTS = global::SshdSharp.Common.Property.Integer("max-auth-requests", 20);

	/*
	 * Key used to retrieve the value of welcome banner that will be displayed when a user connects to the server. If
	 * {@code null}/empty then no banner will be sent. The value can be one of the following:
	 * <UL>
	 * <P>
	 * <LI>A {@link java.io.File} or {@link java.nio.file.Path}, in which case its contents will be transmitted.
	 * <B>Note:</B> if the file is empty or does not exits, no banner will be transmitted.</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>A {@link java.net.URI} or a string starting with &quot;file:/&quot;, in which case it will be converted to a
	 * {@link java.nio.file.Path} and handled accordingly.</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>A string containing a special value indicator - e.g., {@link #AUTO_WELCOME_BANNER_VALUE}, in which case the
	 * relevant banner content will be generated.</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>Any other object whose {@code toString()} value yields a non empty string will be used as the banner
	 * contents.</LI>
	 * </P>
	 * </UL>
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4252#section-5.4">RFC-4252 section 5.4</A>
	 */
	public static readonly global::SshdSharp.Common.Property<object> WELCOME_BANNER = global::SshdSharp.Common.Property.Object("welcome-banner");

	/*
	 * Special value that can be set for the {@link #WELCOME_BANNER} property indicating that the server should generate
	 * a banner consisting of the random art of the server's keys (if any are provided). If no server keys are
	 * available, then no banner will be sent
	 */
	public const string AUTO_WELCOME_BANNER_VALUE = "#auto-welcome-banner";

	/*
	 * Key used to denote the language code for the welcome banner (if such a banner is configured).
	 */
	public static readonly global::SshdSharp.Common.Property<string> WELCOME_BANNER_LANGUAGE = global::SshdSharp.Common.Property.String("welcome-banner-language", "en");

	/*
	 * The {@link WelcomeBannerPhase} value - either as an enum or a string
	 */
	public static readonly global::SshdSharp.Common.Property<WelcomeBannerPhase> WELCOME_BANNER_PHASE = global::SshdSharp.Common.Property.Enum_<WelcomeBannerPhase>("welcome-banner-phase", typeof(WelcomeBannerPhase), WelcomeBannerPhase.IMMEDIATE);

	/*
	 * The charset to use if the configured welcome banner points to a file - if not specified (either as a string or a
	 * {@link java.nio.charset.Charset} then the local default is used.
	 */
	public static readonly global::SshdSharp.Common.Property<Charset> WELCOME_BANNER_CHARSET = global::SshdSharp.Common.Property.Charset("welcome-banner-charset", Charset.DefaultCharset());

	/*
	 * This key is used when configuring multi-step authentications. The value needs to be a blank separated list of
	 * comma separated list of authentication method names. For example, an argument of
	 * <code>publickey,password publickey,keyboard-interactive</code> would require the user to complete public key
	 * authentication, followed by either password or keyboard interactive authentication. Only methods that are next in
	 * one or more lists are offered at each stage, so for this example, it would not be possible to attempt password or
	 * keyboard-interactive authentication before public key.
	 */
	public static readonly global::SshdSharp.Common.Property<string> AUTH_METHODS = global::SshdSharp.Common.Property.String("auth-methods");

	/*
	 * Key used to retrieve the value of the maximum concurrent open session count per username. If not set, then
	 * unlimited
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_CONCURRENT_SESSIONS = global::SshdSharp.Common.Property.Integer("max-concurrent-sessions");

	/*
	 * Key used to retrieve any extra lines to be sent during initial protocol handshake <U>before</U> the
	 * identification. The configured string value should use {@value #SERVER_EXTRA_IDENT_LINES_SEPARATOR} character to
	 * denote line breaks
	 */
	public static readonly global::SshdSharp.Common.Property<string> SERVER_EXTRA_IDENTIFICATION_LINES = global::SshdSharp.Common.Property.String("server-extra-identification-lines");

	/*
	 * Separator used in the {@link #SERVER_EXTRA_IDENTIFICATION_LINES} configuration string to indicate new line break
	 */
	public const char SERVER_EXTRA_IDENT_LINES_SEPARATOR = '|';

	/*
	 * Key used to retrieve the value of the server identification string. If set, then it is <U>appended</U> to the
	 * (standard) &quot;SSH-2.0-&quot; prefix. Otherwise a default is sent that consists of &quot;SSH-2.0-&quot; plus
	 * the current SSHD artifact name and version in uppercase - e.g., &quot;SSH-2.0-APACHE-SSHD-1.0.0&quot;
	 */
	public static readonly global::SshdSharp.Common.Property<string> SERVER_IDENTIFICATION = global::SshdSharp.Common.Property.String("server-identification");

	/*
	 * Key used to configure the timeout used when receiving a close request on a channel to wait until the command
	 * cleanly exits after setting an EOF on the input stream.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> COMMAND_EXIT_TIMEOUT = global::SshdSharp.Common.Property.Duration("command-exit-timeout", Duration.OfMillis(5L));

	/*
	 * A URL pointing to the moduli file. If not specified, the default internal file will be used.
	 */
	public static readonly global::SshdSharp.Common.Property<string> MODULI_URL = global::SshdSharp.Common.Property.String("moduli-url");

	/*
	 * See {@link org.apache.sshd.server.auth.keyboard.DefaultKeyboardInteractiveAuthenticator}.
	 */
	public static readonly global::SshdSharp.Common.Property<string> KB_SERVER_INTERACTIVE_NAME = global::SshdSharp.Common.Property.String("kb-server-interactive-name", "Password authentication");

	/*
	 * See {@link org.apache.sshd.server.auth.keyboard.DefaultKeyboardInteractiveAuthenticator}.
	 */
	public static readonly global::SshdSharp.Common.Property<string> KB_SERVER_INTERACTIVE_INSTRUCTION = global::SshdSharp.Common.Property.String("kb-server-interactive-instruction", "");

	/*
	 * See {@link org.apache.sshd.server.auth.keyboard.DefaultKeyboardInteractiveAuthenticator}.
	 */
	public static readonly global::SshdSharp.Common.Property<string> KB_SERVER_INTERACTIVE_LANG = global::SshdSharp.Common.Property.String("kb-server-interactive-language", "en-US");

	/*
	 * See {@link org.apache.sshd.server.auth.keyboard.DefaultKeyboardInteractiveAuthenticator}.
	 */
	public static readonly global::SshdSharp.Common.Property<string> KB_SERVER_INTERACTIVE_PROMPT = global::SshdSharp.Common.Property.String("kb-server-interactive-prompt", "Password: ");

	/*
	 * See {@link org.apache.sshd.server.auth.keyboard.DefaultKeyboardInteractiveAuthenticator}.
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> KB_SERVER_INTERACTIVE_ECHO_PROMPT = global::SshdSharp.Common.Property.Bool("kb-server-interactive-echo-prompt", false);

	/*
	 * Maximum amount of extended (a.k.a. STDERR) data allowed to be accumulated until a {@link ChannelDataReceiver} for
	 * the data is registered
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_EXTDATA_BUFSIZE = global::SshdSharp.Common.Property.Integer("channel-session-max-extdata-bufsize", 0);

	/*
	 * See {@link org.apache.sshd.server.kex.DHGEXServer}.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> PROP_DHGEX_SERVER_MIN_KEY = global::SshdSharp.Common.Property.Integer("dhgex-server-min");

	/*
	 * See {@link org.apache.sshd.server.kex.DHGEXServer}.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> PROP_DHGEX_SERVER_MAX_KEY = global::SshdSharp.Common.Property.Integer("dhgex-server-max");

	/*
	 * Value used by the {@link org.apache.sshd.server.shell.InvertedShellWrapper} to control the &quot;busy-wait&quot;
	 * sleep time (millis) on the pumping loop if nothing was pumped - must be <U>positive</U>.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> PUMP_SLEEP_TIME = global::SshdSharp.Common.Property.Duration("inverted-shell-wrapper-pump-sleep", Duration.OfMillis(1));

	/*
	 * Value used by the {@link org.apache.sshd.server.shell.InvertedShellWrapper} to control copy buffer size.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> BUFFER_SIZE = global::SshdSharp.Common.Property.Integer("inverted-shell-wrapper-buffer-size", IoUtils.DEFAULT_COPY_SIZE);

	/*
	 * Configuration value for the {@link org.apache.sshd.server.x11.X11ForwardSupport} to control the channel open
	 * timeout.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> X11_OPEN_TIMEOUT = global::SshdSharp.Common.Property.Duration("x11-fwd-open-timeout", Duration.OfSeconds(30L));

	/*
	 * Configuration value for the {@link org.apache.sshd.server.x11.X11ForwardSupport} to control from which X11
	 * display number to start looking for a free value.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> X11_DISPLAY_OFFSET = global::SshdSharp.Common.Property.Integer("x11-fwd-display-offset", 10);

	/*
	 * Configuration value for the {@link org.apache.sshd.server.x11.X11ForwardSupport} to control up to which (but not
	 * including) X11 display number to look or a free value.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> X11_MAX_DISPLAYS = global::SshdSharp.Common.Property.Integer("x11-fwd-max-display", 1000);

	/*
	 * Configuration value for the {@link org.apache.sshd.server.x11.X11ForwardSupport} to control the base port number
	 * for the X11 display number socket binding.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> X11_BASE_PORT = global::SshdSharp.Common.Property.Integer("x11-fwd-base-port", 6000);

	/*
	 * Configuration value for the {@link org.apache.sshd.server.x11.X11ForwardSupport} to control the host used to bind
	 * to for the X11 display when looking for a free port.
	 */
	public static readonly global::SshdSharp.Common.Property<string> X11_BIND_HOST = global::SshdSharp.Common.Property.String("x11-fwd-bind-host", SshdSocketAddress.LOCALHOST_IPV4);

	/*
	 * Configuration value for the maximum number of proxy jumps to allow in an SSH connection; by default 10. If there
	 * are more proxy jumps for an SSH connection, chances are that the proxy chain has a loop.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_PROXY_JUMPS = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("max-proxy-jumps", 10), new ConsumerLambda<int?>((p) => {
		if (p != null) {
			ValidateUtils.CheckTrue(p.IntValue() > 0, "Maximum number of proxy jumps allowed must be greater than zero, is %d", p);
		}
	}));

	/*
	 * Whether to allow SSH user or host certificates without principals. OpenSSH &lt; 10.3 considered such certificates
	 * to be valid for any principal; since OpenSSH 10.3 such certificates are rejected.
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> ALLOW_EMPTY_CERTIFICATE_PRINCIPALS = global::SshdSharp.Common.Property.Bool("empty-cert-principals", false);

	private CoreModuleProperties() {
		throw new System.NotSupportedException("No instance");
	}
}
