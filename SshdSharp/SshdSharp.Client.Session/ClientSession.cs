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
namespace SshdSharp.Client.Session;

using Sharpen;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using AuthFuture = SshdSharp.Client.Future.AuthFuture;
using ChannelDirectTcpip = SshdSharp.Client.Channel.ChannelDirectTcpip;
using ChannelExec = SshdSharp.Client.Channel.ChannelExec;
using ChannelShell = SshdSharp.Client.Channel.ChannelShell;
using ChannelSubsystem = SshdSharp.Client.Channel.ChannelSubsystem;
using ClientAuthenticationManager = SshdSharp.Client.ClientAuthenticationManager;
using ClientChannel = SshdSharp.Client.Channel.ClientChannel;
using ClientChannelEvent = SshdSharp.Client.Channel.ClientChannelEvent;
using ClientFactoryManager = SshdSharp.Client.ClientFactoryManager;
using DynamicPortForwardingTracker = SshdSharp.Client.Session.Forward.DynamicPortForwardingTracker;
using ExplicitPortForwardingTracker = SshdSharp.Client.Session.Forward.ExplicitPortForwardingTracker;
using FactoryManager = SshdSharp.Common.FactoryManager;
using FactoryManagerHolder = SshdSharp.Common.FactoryManagerHolder;
using KeyExchangeFuture = SshdSharp.Common.Future.KeyExchangeFuture;
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;
using NoCloseOutputStream = SshdSharp.Common.Util.Io.Output.NoCloseOutputStream;
using NullOutputStream = SshdSharp.Common.Util.Io.Output.NullOutputStream;
using PasswordIdentityProvider = SshdSharp.Client.Auth.Password.PasswordIdentityProvider;
using PortForwardingManager = SshdSharp.Common.Forward.PortForwardingManager;
using PtyChannelConfigurationHolder = SshdSharp.Common.Channel.PtyChannelConfigurationHolder;
using Session = SshdSharp.Common.Session.Session;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * <P>
 * An authenticated session to a given SSH server.
 * </P>
 *
 * <P>
 * A client session is established using the {@link org.apache.sshd.client.SshClient}. Once the session has been
 * created, the user has to authenticate using either {@link #addPasswordIdentity(String)} or
 * {@link #addPublicKeyIdentity(java.security.KeyPair)} followed by a call to {@link #auth()}.
 * </P>
 *
 * <P>
 * From this session, channels can be created using the {@link #createChannel(String)} method. Multiple channels can be
 * created on a given session concurrently.
 * </P>
 *
 * <P>
 * When using the client in an interactive mode, the {@link #waitFor(Collection, long)} method can be used to listen to
 * specific events such as the session being established, authenticated or closed.
 * </P>
 *
 * When a given session is no longer used, it must be closed using the {@link #close(boolean)} method.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ClientSession : Session, ClientProxyConnectorHolder, ClientAuthenticationManager, PortForwardingManager {
	public class ClientSessionEvent : Sharpen.Enum {
		public static readonly ClientSessionEvent TIMEOUT = (ClientSessionEvent)new ClientSessionEvent().Init("TIMEOUT", 0);

		public static readonly ClientSessionEvent CLOSED = (ClientSessionEvent)new ClientSessionEvent().Init("CLOSED", 1);

		public static readonly ClientSessionEvent WAIT_AUTH = (ClientSessionEvent)new ClientSessionEvent().Init("WAIT_AUTH", 2);

		public static readonly ClientSessionEvent AUTHED = (ClientSessionEvent)new ClientSessionEvent().Init("AUTHED", 3);

		private static readonly ClientSessionEvent[] values_ = { TIMEOUT, CLOSED, WAIT_AUTH, AUTHED };

		public static ClientSessionEvent[] Values() {
			return (ClientSessionEvent[])values_.Clone();
		}

		public static ClientSessionEvent ValueOf(string name) {
			return (ClientSessionEvent)Sharpen.Enum.ValueOf(typeof(ClientSessionEvent), name);
		}
	}

	public static readonly Set<ClientChannelEvent> REMOTE_COMMAND_WAIT_EVENTS = Collections.UnmodifiableSet<ClientChannelEvent>(EnumSet.Of<ClientChannelEvent>(ClientChannelEvent.CLOSED));

	/*
	 * Returns the original address (after having been translated through host configuration entries if any) that was
	 * request to connect. It contains the original host or address string that was used. <B>Note:</B> this may be
	 * different than the result of the {@link #getIoSession()} report of the remote peer
	 *
	 * @return The original requested address
	 */
	SocketAddress GetConnectAddress();

	/*
	 * @return The &quot;context&quot; data provided when session connection was established - {@code null} if none.
	 */
	AttributeRepository GetConnectionContext();

	/*
	 * Starts the authentication process. User identities will be tried until the server successfully authenticate the
	 * user. User identities must be provided before calling this method using {@link #addPasswordIdentity(String)} or
	 * {@link #addPublicKeyIdentity(java.security.KeyPair)}.
	 *
	 * @return             the authentication future
	 * @throws IOException if failed to generate the future
	 * @see                #addPasswordIdentity(String)
	 * @see                #addPublicKeyIdentity(java.security.KeyPair)
	 */
	AuthFuture Auth();

	/*
	 * Retrieves the server's key
	 *
	 * @return The server's {@link PublicKey} - {@code null} if KEX not started or not completed
	 */
	PublicKey GetServerKey();

	/*
	 * Create a channel of the given type. Same as calling <code>createChannel(type, null)</code>.
	 *
	 * @param  type        The channel type
	 * @return             The created {@link ClientChannel}
	 * @throws IOException If failed to create the requested channel
	 */
	ClientChannel CreateChannel(string type);

	/*
	 * Create a channel of the given type and sub-type.
	 *
	 * @param  type        The channel type
	 * @param  subType     The channel sub-type
	 * @return             The created {@link ClientChannel}
	 * @throws IOException If failed to create the requested channel
	 */
	ClientChannel CreateChannel(string type, string subType);

	/*
	 * Create a channel to start a shell using default PTY settings and environment.
	 *
	 * @return             The created {@link ChannelShell}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelShell CreateShellChannel() {
		return CreateShellChannel(null, Collections.EmptyMap<string, object>());
	}

	/*
	 * Create a channel to start a shell using specific PTY settings and/or environment.
	 *
	 * @param  ptyConfig   The PTY configuration to use - if {@code null} then internal defaults are used
	 * @param  env         Extra environment configuration to be transmitted to the server - ignored if
	 *                     {@code null}/empty.
	 * @return             The created {@link ChannelShell}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelShell CreateShellChannel(PtyChannelConfigurationHolder ptyConfig, Map<string, object> env);

	/*
	 * Create a channel to execute a command using default PTY settings and environment.
	 *
	 * @param  command     The command to execute
	 * @return             The created {@link ChannelExec}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelExec CreateExecChannel(string command) {
		return CreateExecChannel(command, null, Collections.EmptyMap<string, object>());
	}

	/*
	 * Create a channel to execute a command using specific PTY settings and/or environment.
	 *
	 * @param  command     The command to execute
	 * @param  ptyConfig   The PTY configuration to use - if {@code null} then internal defaults are used
	 * @param  env         Extra environment configuration to be transmitted to the server - ignored if
	 *                     {@code null}/empty.
	 * @return             The created {@link ChannelExec}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelExec CreateExecChannel(string command, PtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		return CreateExecChannel(command, StandardCharsets.UTF_8, ptyConfig, env);
	}

	/*
	 * Create a channel to execute a command using specific PTY settings and/or environment.
	 *
	 * @param  command     The command to execute
	 * @param  charset     The {@link Charset} to use for sending the command string
	 * @param  ptyConfig   The PTY configuration to use - if {@code null} then internal defaults are used
	 * @param  env         Extra environment configuration to be transmitted to the server - ignored if
	 *                     {@code null}/empty.
	 * @return             The created {@link ChannelExec}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelExec CreateExecChannel(string command, Charset charset, PtyChannelConfigurationHolder ptyConfig, Map<string, object> env);

	/*
	 * Create a channel to execute a command using specific PTY settings and/or environment.
	 *
	 * @param  command     The command to execute
	 * @param  ptyConfig   The PTY configuration to use - if {@code null} then internal defaults are used
	 * @param  env         Extra environment configuration to be transmitted to the server - ignored if
	 *                     {@code null}/empty.
	 * @return             The created {@link ChannelExec}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelExec CreateExecChannel(byte[] command, PtyChannelConfigurationHolder ptyConfig, Map<string, object> env);

	/*
	 * Execute a command that requires no input and returns its output
	 *
	 * @param  command     The command to execute
	 * @return             The command's standard output result (assumed to be in US-ASCII)
	 * @throws IOException If failed to execute the command - including if <U>anything</U> was written to the standard
	 *                     error or a non-zero exit status was received. If this happens, then a {@link RemoteException}
	 *                     is thrown with a cause of {@link ServerException} containing the remote captured standard
	 *                     error - including CR/LF(s)
	 * @see                #executeRemoteCommand(String, Duration)
	 */
	string ExecuteRemoteCommand(string command) {
		return ExecuteRemoteCommand(command, Duration.ZERO);
	}

	/*
	 * Execute a command that requires no input and returns its output
	 *
	 * @param  command     The command to execute
	 * @param  timeout     Timeout for the remote command execution. Applies to both channel opening and result waiting.
	 *                     A zero or negative value means no timeout.
	 * @return             The command's standard output result
	 * @return             The command's standard output result (assumed to be in US-ASCII)
	 * @throws IOException If failed to execute the command - including if <U>anything</U> was written to the standard
	 *                     error or a non-zero exit status was received. If this happens, then a {@link RemoteException}
	 *                     is thrown with a cause of {@link ServerException} containing the remote captured standard
	 *                     error - including CR/LF(s)
	 * @see                #executeRemoteCommand(String, OutputStream, Charset)
	 * @see                #executeRemoteCommand(String, OutputStream, Charset, Duration)
	 */
	string ExecuteRemoteCommand(string command, Duration timeout) {
		using (ByteArrayOutputStream stderr = new ByteArrayOutputStream())
		{
			try {
				return ExecuteRemoteCommand(command, stderr, StandardCharsets.US_ASCII, timeout);
			}
			finally {
				if (stderr.Size() > 0) {
					string errorMessage = stderr.ToString(StandardCharsets.US_ASCII.Name());
					throw new RemoteException("Error reported from remote command=" + command, new ServerException(errorMessage));
				}
			}
		}
	}

	/*
	 * Execute a command that requires no input and returns its output
	 *
	 * @param  command     The command to execute - without a terminating LF
	 * @param  stderr      Standard error output stream - if {@code null} then error stream data is ignored.
	 *                     <B>Note:</B> if the stream is not {@code null} then it will be left <U>open</U> when this
	 *                     method returns or exception is thrown
	 * @param  charset     The command {@link Charset} for input/output/error - if {@code null} then US_ASCII is assumed
	 * @return             The command's standard output result
	 * @throws IOException If failed to manage the command channel - <B>Note:</B> the code does not check if anything
	 *                     was output to the standard error stream, but does check the reported exit status (if any) for
	 *                     non-zero value. If non-zero exit status received then a {@link RemoteException} is thrown
	 *                     with' a {@link ServerException} cause containing the exits value
	 * @see                #executeRemoteCommand(String, OutputStream, OutputStream, Charset, Duration)
	 */
	string ExecuteRemoteCommand(string command, OutputStream stderr, Charset charset) {
		return ExecuteRemoteCommand(command, stderr, charset, Duration.ZERO);
	}

	/*
	 * Execute a command that requires no input and returns its output
	 *
	 * @param  command     The command to execute - without a terminating LF
	 * @param  stderr      Standard error output stream - if {@code null} then error stream data is ignored.
	 *                     <B>Note:</B> if the stream is not {@code null} then it will be left <U>open</U> when this
	 *                     method returns or exception is thrown
	 * @param  charset     The command {@link Charset} for input/output/error - if {@code null} then US_ASCII is assumed
	 * @param  timeout     Timeout for the remote command execution. Applies to both channel opening and result waiting.
	 *                     A zero or negative value means no timeout.
	 * @return             The command's standard output result
	 * @throws IOException If failed to manage the command channel - <B>Note:</B> the code does not check if anything
	 *                     was output to the standard error stream, but does check the reported exit status (if any) for
	 *                     non-zero value. If non-zero exit status received then a {@link RemoteException} is thrown
	 *                     with' a {@link ServerException} cause containing the exits value
	 * @see                #executeRemoteCommand(String, OutputStream, OutputStream, Charset, Duration)
	 */
	string ExecuteRemoteCommand(string command, OutputStream stderr, Charset charset, Duration timeout) {
		if (charset == null) {
			charset = StandardCharsets.US_ASCII;
		}
		using (ByteArrayOutputStream stdout = new ByteArrayOutputStream((sbyte)Byte.MAX_VALUE))
		{
			ExecuteRemoteCommand(command, stdout, stderr, charset, timeout);
			byte[] outBytes = stdout.ToByteArray();
			return Strings.New(outBytes, charset);
		}
	}

	/*
	 * Execute a command that requires no input and redirects its STDOUT/STDERR streams to the user-provided ones
	 *
	 * @param  command     The command to execute - without a terminating LF
	 * @param  stdout      Standard output stream - if {@code null} then stream data is ignored. <B>Note:</B> if the
	 *                     stream is not {@code null} then it will be left <U>open</U> when this method returns or
	 *                     exception is thrown
	 * @param  stderr      Error output stream - if {@code null} then stream data is ignored. <B>Note:</B> if the stream
	 *                     is not {@code null} then it will be left <U>open</U> when this method returns or exception is
	 *                     thrown
	 * @param  charset     The command {@link Charset} for output/error - if {@code null} then US_ASCII is assumed
	 * @throws IOException If failed to execute the command or got a non-zero exit status
	 * @see                #executeRemoteCommand(String, OutputStream, OutputStream, Charset, Duration)
	 */
	void ExecuteRemoteCommand(string command, OutputStream stdout, OutputStream stderr, Charset charset) {
		ExecuteRemoteCommand(command, stdout, stderr, charset, Duration.ZERO);
	}

	/*
	 * Execute a command that requires no input and redirects its STDOUT/STDERR streams to the user-provided ones
	 *
	 * @param  command     The command to execute - without a terminating LF.
	 * @param  stdout      Standard output stream - if {@code null} then stream data is ignored. <b>Note:</b> if the
	 *                     stream is not {@code null}, it will be left <u>open</u> when this method returns or an
	 *                     exception is thrown.
	 * @param  stderr      Error output stream - if {@code null} then error stream data is ignored. <b>Note:</b> if the
	 *                     stream is not {@code null}, it will be left <u>open</u> when this method returns or an
	 *                     exception is thrown.
	 * @param  charset     The charset to use for encoding the command and decoding the output/error streams. If
	 *                     {@code null}, US-ASCII is assumed.
	 * @param  timeout     Timeout for the remote command execution. Applies to both channel opening and result waiting.
	 *                     A zero or negative value means no timeout.
	 * @throws IOException If the command execution fails, times out, or returns a non-zero exit code. A
	 *                     {@link RemoteException} may be thrown if the remote side reports an error.
	 * @see                ClientChannel#open()#verify(long, java.util.concurrent.TimeUnit)
	 * @see                ClientChannel#waitFor(Collection, long)
	 * @see                ClientChannel#validateCommandExitStatusCode(String, Integer) validateCommandExitStatusCode
	 */
	void ExecuteRemoteCommand(string command, OutputStream stdout, OutputStream stderr, Charset charset, Duration timeout) {
		if (charset == null) {
			charset = StandardCharsets.US_ASCII;
		}
		if (timeout != null && timeout.IsNegative()) {
			throw new System.ArgumentException("Timeout must be non-negative");
		}
		using (OutputStream channelErr = (stderr == null) ? new NullOutputStream() : new NoCloseOutputStream(stderr))
		using (OutputStream channelOut = (stdout == null) ? new NullOutputStream() : new NoCloseOutputStream(stdout))
		using (ClientChannel channel = CreateExecChannel(command, charset, null, Collections.EmptyMap<string, object>()))
		{
			channel.SetOut(channelOut);
			channel.SetErr(channelErr);
			long waitTimeoutMillis;
			if (timeout != null && !timeout.IsZero()) {
				long timeoutMillis = timeout.ToMillis();
				long startTime = JavaSystem.CurrentTimeMillis();
				channel.Open().Verify(timeoutMillis, TimeUnit.MILLISECONDS);
				long elapsed = JavaSystem.CurrentTimeMillis() - startTime;
				waitTimeoutMillis = JavaMath.Max(1, timeoutMillis - elapsed);
			}
			else {
				channel.Open().Verify();
				// wait indefinitely
				waitTimeoutMillis = 0L;
			}
			Collection<ClientChannelEvent> waitMask = channel.WaitFor(ClientSession.REMOTE_COMMAND_WAIT_EVENTS, waitTimeoutMillis);
			if (waitMask.Contains(ClientChannelEvent.TIMEOUT)) {
				throw new SocketTimeoutException(Strings.Format("Failed to retrieve command '%s' result within timeout of %s ms", command, timeout));
			}
			int? exitStatus = channel.GetExitStatus();
			ClientChannel.ValidateCommandExitStatusCode(command, exitStatus);
		}
	}

	/*
	 * Create a subsystem channel.
	 *
	 * @param  subsystem   The subsystem name
	 * @return             The created {@link ChannelSubsystem}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelSubsystem CreateSubsystemChannel(string subsystem);

	/*
	 * Create a direct tcp-ip channel which can be used to stream data to a remote port from the server.
	 *
	 * @param  local       The local address
	 * @param  remote      The remote address
	 * @return             The created {@link ChannelDirectTcpip}
	 * @throws IOException If failed to create the requested channel
	 */
	ChannelDirectTcpip CreateDirectTcpipChannel(SshdSocketAddress local, SshdSocketAddress remote);

	/*
	 * Starts a local port forwarding and returns a tracker that stops the forwarding when the {@code close()} method is
	 * called. This tracker can be used in a {@code try-with-resource} block to ensure cleanup of the set up forwarding.
	 *
	 * @param  localPort   The local port - if zero one is allocated
	 * @param  remote      The remote address
	 * @return             The tracker instance
	 * @throws IOException If failed to set up the requested forwarding
	 * @see                #startLocalPortForwarding(SshdSocketAddress, SshdSocketAddress)
	 */
	ExplicitPortForwardingTracker CreateLocalPortForwardingTracker(int localPort, SshdSocketAddress remote) {
		return CreateLocalPortForwardingTracker(new SshdSocketAddress(localPort), remote);
	}

	/*
	 * Starts a local port forwarding and returns a tracker that stops the forwarding when the {@code close()} method is
	 * called. This tracker can be used in a {@code try-with-resource} block to ensure cleanup of the set up forwarding.
	 *
	 * @param  local       The local address
	 * @param  remote      The remote address
	 * @return             The tracker instance
	 * @throws IOException If failed to set up the requested forwarding
	 * @see                #startLocalPortForwarding(SshdSocketAddress, SshdSocketAddress)
	 */
	ExplicitPortForwardingTracker CreateLocalPortForwardingTracker(SshdSocketAddress local, SshdSocketAddress remote) {
		return new ExplicitPortForwardingTracker(this, true, local, remote, StartLocalPortForwarding(local, remote));
	}

	/*
	 * Starts a remote port forwarding and returns a tracker that stops the forwarding when the {@code close()} method
	 * is called. This tracker can be used in a {@code try-with-resource} block to ensure cleanup of the set up
	 * forwarding.
	 *
	 * @param  remote      The remote address
	 * @param  local       The local address
	 * @return             The tracker instance
	 * @throws IOException If failed to set up the requested forwarding
	 * @see                #startRemotePortForwarding(SshdSocketAddress, SshdSocketAddress)
	 */
	ExplicitPortForwardingTracker CreateRemotePortForwardingTracker(SshdSocketAddress remote, SshdSocketAddress local) {
		return new ExplicitPortForwardingTracker(this, false, local, remote, StartRemotePortForwarding(remote, local));
	}

	/*
	 * Starts a dynamic port forwarding and returns a tracker that stops the forwarding when the {@code close()} method
	 * is called. This tracker can be used in a {@code try-with-resource} block to ensure cleanup of the set up
	 * forwarding.
	 *
	 * @param  local       The local address
	 * @return             The tracker instance
	 * @throws IOException If failed to set up the requested forwarding
	 * @see                #startDynamicPortForwarding(SshdSocketAddress)
	 */
	DynamicPortForwardingTracker CreateDynamicPortForwardingTracker(SshdSocketAddress local) {
		return new DynamicPortForwardingTracker(this, local, StartDynamicPortForwarding(local));
	}

	/*
	 * @return A snapshot of the current session state
	 * @see    #waitFor(Collection, long)
	 */
	Set<ClientSession.ClientSessionEvent> GetSessionState();

	/*
	 * Wait for any one of a specific state to be signaled.
	 *
	 * @param  mask    The request {@link ClientSessionEvent}s mask
	 * @param  timeout Wait time in milliseconds - non-positive means forever
	 * @return         The actual state that was detected either due to the mask yielding one of the states or due to
	 *                 timeout (in which case the {@link ClientSessionEvent#TIMEOUT} value is set)
	 */
	Set<ClientSession.ClientSessionEvent> WaitFor(Collection<ClientSession.ClientSessionEvent> mask, long timeout);

	/*
	 * Wait for any one of a specific state to be signaled.
	 *
	 * @param  mask    The request {@link ClientSessionEvent}s mask
	 * @param  timeout Wait time - null means forever
	 * @return         The actual state that was detected either due to the mask yielding one of the states or due to
	 *                 timeout (in which case the {@link ClientSessionEvent#TIMEOUT} value is set)
	 */
	Set<ClientSession.ClientSessionEvent> WaitFor(Collection<ClientSession.ClientSessionEvent> mask, Duration timeout) {
		return WaitFor(mask, timeout != null ? timeout.ToMillis() : -1);
	}

	/*
	 * Access to the metadata.
	 *
	 * @return The metadata {@link Map} - <B>Note:</B> access to the map is not {@code synchronized} in any way - up to
	 *         the user to take care of mutual exclusion if necessary
	 */
	Map<object, object> GetMetadataMap();

	/*
	 * @return The ClientFactoryManager for this session.
	 */
	ClientFactoryManager GetFactoryManager();

	/*
	 * <P>
	 * Switch to a none cipher for performance.
	 * </P>
	 *
	 * <P>
	 * This should be done after the authentication phase has been performed. After such a switch, interactive channels
	 * are not allowed anymore. Both client and server must have been configured to support the none cipher. If that's
	 * not the case, the returned future will be set with an exception.
	 * </P>
	 *
	 * @return             an {@link KeyExchangeFuture} that can be used to wait for the exchange to be finished
	 * @throws IOException if a key exchange is already running
	 */
	KeyExchangeFuture SwitchToNoneCipher();

	/*
	 * Creates a &quot;unified&quot; {@link KeyIdentityProvider} of key pairs out of the registered {@link KeyPair}
	 * identities and the extra available ones as a single iterator of key pairs
	 *
	 *
	 * @param  session The {@link ClientSession} - ignored if {@code null} (i.e., empty iterator returned)
	 * @return         The wrapping KeyIdentityProvider
	 * @see            ClientSession#getRegisteredIdentities()
	 * @see            ClientSession#getKeyIdentityProvider()
	 */
	public static KeyIdentityProvider ProviderOf(ClientSession session) {
		return (session == null) ? KeyIdentityProvider.EMPTY_KEYS_PROVIDER : KeyIdentityProvider.ResolveKeyIdentityProvider(session.GetRegisteredIdentities(), session.GetKeyIdentityProvider());
	}

	/*
	 * Creates a &quot;unified&quot; {@link Iterator} of passwords out of the registered passwords and the extra
	 * available ones as a single iterator of passwords
	 *
	 * @param  session                  The {@link ClientSession} - ignored if {@code null} (i.e., empty iterator
	 *                                  returned)
	 * @return                          The wrapping iterator
	 * @throws IOException              If failed to load the passwords
	 * @throws GeneralSecurityException If some security issue with the passwords
	 * @see                             ClientSession#getRegisteredIdentities()
	 * @see                             ClientSession#getPasswordIdentityProvider()
	 */
	public static Iterator<string> PasswordIteratorOf(ClientSession session) {
		return (session == null) ? Collections.EmptyIterator<string>() : PasswordIdentityProvider.IteratorOf(session, session.GetRegisteredIdentities(), session.GetPasswordIdentityProvider());
	}

	FactoryManager FactoryManagerHolder.GetFactoryManager() {
		return GetFactoryManager();
	}
}
