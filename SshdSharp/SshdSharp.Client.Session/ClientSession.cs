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
using ChannelDirectTcpip = SshdSharp.Client.Channel.ChannelDirectTcpip;
using ChannelExec = SshdSharp.Client.Channel.ChannelExec;
using ChannelShell = SshdSharp.Client.Channel.ChannelShell;
using ChannelSubsystem = SshdSharp.Client.Channel.ChannelSubsystem;
using ClientChannelEvent = SshdSharp.Client.Channel.ClientChannelEvent;
using DynamicPortForwardingTracker = SshdSharp.Client.Session.Forward.DynamicPortForwardingTracker;
using ExplicitPortForwardingTracker = SshdSharp.Client.Session.Forward.ExplicitPortForwardingTracker;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IAuthFuture = SshdSharp.Client.Future.IAuthFuture;
using IClientAuthenticationManager = SshdSharp.Client.IClientAuthenticationManager;
using IClientChannel = SshdSharp.Client.Channel.IClientChannel;
using IClientFactoryManager = SshdSharp.Client.IClientFactoryManager;
using ICloseable = SshdSharp.Common.ICloseable;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IFactoryManagerHolder = SshdSharp.Common.IFactoryManagerHolder;
using IKeyExchangeFuture = SshdSharp.Common.Future.IKeyExchangeFuture;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using IKeyIdentityProviderHolder = SshdSharp.Common.Keyprovider.IKeyIdentityProviderHolder;
using IPasswordIdentityProvider = SshdSharp.Client.Auth.Password.IPasswordIdentityProvider;
using IPortForwardingManager = SshdSharp.Common.Forward.IPortForwardingManager;
using IPtyChannelConfigurationHolder = SshdSharp.Common.Channel.IPtyChannelConfigurationHolder;
using ISession = SshdSharp.Common.Session.ISession;
using NoCloseOutputStream = SshdSharp.Common.Util.Io.Output.NoCloseOutputStream;
using NullOutputStream = SshdSharp.Common.Util.Io.Output.NullOutputStream;
using SshClient = SshdSharp.Client.SshClient;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>An authenticated session to a given SSH server.</summary>
/// <remarks>
/// <para>
/// A client session is established using the <see cref="SshClient"/>. Once the session has been
/// created, the user has to authenticate using either <see cref="IClientAuthenticationManager.AddPasswordIdentity"/> or
/// <see cref="IClientAuthenticationManager.AddPublicKeyIdentity"/> followed by a call to <see cref="IClientSession.Auth"/>.
/// </para>
///
/// <para>
/// From this session, channels can be created using the <see cref="IClientSession.CreateChannel"/> method. Multiple channels can be
/// created on a given session concurrently.
/// </para>
///
/// <para>
/// When using the client in an interactive mode, the <see cref="IClientSession.WaitFor"/> method can be used to listen to
/// specific events such as the session being established, authenticated or closed.
/// </para>
///
/// When a given session is no longer used, it must be closed using the <see cref="ICloseable.Close"/> method.
/// </remarks>
[Sharpen.JavaName("ClientSession")]
public interface IClientSession : ISession, IClientProxyConnectorHolder, IClientAuthenticationManager, IPortForwardingManager {
	public class ClientSessionEvent : Sharpen.Enum {
		[Sharpen.JavaName("TIMEOUT")] public static readonly ClientSessionEvent Timeout = (ClientSessionEvent)new ClientSessionEvent().Init("TIMEOUT", 0);

		[Sharpen.JavaName("CLOSED")] public static readonly ClientSessionEvent Closed = (ClientSessionEvent)new ClientSessionEvent().Init("CLOSED", 1);

		[Sharpen.JavaName("WAIT_AUTH")] public static readonly ClientSessionEvent WaitAuth = (ClientSessionEvent)new ClientSessionEvent().Init("WAIT_AUTH", 2);

		[Sharpen.JavaName("AUTHED")] public static readonly ClientSessionEvent Authed = (ClientSessionEvent)new ClientSessionEvent().Init("AUTHED", 3);

		private static readonly ClientSessionEvent[] values_ = { Timeout, Closed, WaitAuth, Authed };

		public static ClientSessionEvent[] Values() {
			return (ClientSessionEvent[])values_.Clone();
		}

		public static ClientSessionEvent ValueOf(string name) {
			return (ClientSessionEvent)Sharpen.Enum.ValueOf(typeof(ClientSessionEvent), name);
		}
	}

	[Sharpen.JavaName("REMOTE_COMMAND_WAIT_EVENTS")] public static readonly Set<ClientChannelEvent> RemoteCommandWaitEvents = Collections.UnmodifiableSet<ClientChannelEvent>(EnumSet.Of<ClientChannelEvent>(ClientChannelEvent.Closed));

	/// <summary>
	/// Returns the original address (after having been translated through host configuration entries if any) that was
	/// request to connect. It contains the original host or address string that was used. Note: this may be
	/// different than the result of the <see cref="ISession.IoSession"/> report of the remote peer
	/// </summary>
	/// <value>The original requested address</value>
	SocketAddress ConnectAddress { get; }

	/// <summary>
	/// The &quot;context&quot; data provided when session connection was established - <c>null</c> if none.
	/// </summary>
	/// <value>
	/// The &quot;context&quot; data provided when session connection was established - <c>null</c> if none.
	/// </value>
	IAttributeRepository ConnectionContext { get; }

	/// <summary>
	/// Starts the authentication process. User identities will be tried until the server successfully authenticate the
	/// user. User identities must be provided before calling this method using <see cref="IClientAuthenticationManager.AddPasswordIdentity"/> or
	/// <see cref="IClientAuthenticationManager.AddPublicKeyIdentity"/>.
	/// </summary>
	/// <returns>the authentication future</returns>
	/// <exception cref="System.IO.IOException">if failed to generate the future</exception>
	/// <seealso cref="IClientAuthenticationManager.AddPasswordIdentity"/>
	/// <seealso cref="IClientAuthenticationManager.AddPublicKeyIdentity"/>
	IAuthFuture Auth();

	/// <summary>Retrieves the server's key</summary>
	/// <value>The server's <c>PublicKey</c> - <c>null</c> if KEX not started or not completed</value>
	PublicKey ServerKey { get; }

	/// <summary>Create a channel of the given type. Same as calling <c>createChannel(type, null)</c>.</summary>
	/// <param name="type">The channel type</param>
	/// <returns>The created <see cref="IClientChannel"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	IClientChannel CreateChannel(string type);

	/// <summary>Create a channel of the given type and sub-type.</summary>
	/// <param name="type">The channel type</param>
	/// <param name="subType">The channel sub-type</param>
	/// <returns>The created <see cref="IClientChannel"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	IClientChannel CreateChannel(string type, string subType);

	/// <summary>Create a channel to start a shell using default PTY settings and environment.</summary>
	/// <returns>The created <see cref="ChannelShell"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelShell CreateShellChannel() {
		return CreateShellChannel(null, Collections.EmptyMap<string, object>());
	}

	/// <summary>Create a channel to start a shell using specific PTY settings and/or environment.</summary>
	/// <param name="ptyConfig">The PTY configuration to use - if <c>null</c> then internal defaults are used</param>
	/// <param name="env">
	/// Extra environment configuration to be transmitted to the server - ignored if
	///                     <c>null</c>/empty.
	/// </param>
	/// <returns>The created <see cref="ChannelShell"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelShell CreateShellChannel(IPtyChannelConfigurationHolder ptyConfig, Map<string, object> env);

	/// <summary>Create a channel to execute a command using default PTY settings and environment.</summary>
	/// <param name="command">The command to execute</param>
	/// <returns>The created <see cref="ChannelExec"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelExec CreateExecChannel(string command) {
		return CreateExecChannel(command, null, Collections.EmptyMap<string, object>());
	}

	/// <summary>Create a channel to execute a command using specific PTY settings and/or environment.</summary>
	/// <param name="command">The command to execute</param>
	/// <param name="ptyConfig">The PTY configuration to use - if <c>null</c> then internal defaults are used</param>
	/// <param name="env">
	/// Extra environment configuration to be transmitted to the server - ignored if
	///                     <c>null</c>/empty.
	/// </param>
	/// <returns>The created <see cref="ChannelExec"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelExec CreateExecChannel(string command, IPtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		return CreateExecChannel(command, StandardCharsets.UTF_8, ptyConfig, env);
	}

	/// <summary>Create a channel to execute a command using specific PTY settings and/or environment.</summary>
	/// <param name="command">The command to execute</param>
	/// <param name="charset">The <c>Charset</c> to use for sending the command string</param>
	/// <param name="ptyConfig">The PTY configuration to use - if <c>null</c> then internal defaults are used</param>
	/// <param name="env">
	/// Extra environment configuration to be transmitted to the server - ignored if
	///                     <c>null</c>/empty.
	/// </param>
	/// <returns>The created <see cref="ChannelExec"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelExec CreateExecChannel(string command, Charset charset, IPtyChannelConfigurationHolder ptyConfig, Map<string, object> env);

	/// <summary>Create a channel to execute a command using specific PTY settings and/or environment.</summary>
	/// <param name="command">The command to execute</param>
	/// <param name="ptyConfig">The PTY configuration to use - if <c>null</c> then internal defaults are used</param>
	/// <param name="env">
	/// Extra environment configuration to be transmitted to the server - ignored if
	///                     <c>null</c>/empty.
	/// </param>
	/// <returns>The created <see cref="ChannelExec"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelExec CreateExecChannel(byte[] command, IPtyChannelConfigurationHolder ptyConfig, Map<string, object> env);

	/// <summary>Execute a command that requires no input and returns its output</summary>
	/// <param name="command">The command to execute</param>
	/// <returns>The command's standard output result (assumed to be in US-ASCII)</returns>
	/// <exception cref="System.IO.IOException">
	/// If failed to execute the command - including if anything was written to the standard
	///                     error or a non-zero exit status was received. If this happens, then a <c>RemoteException</c>
	///                     is thrown with a cause of <c>ServerException</c> containing the remote captured standard
	///                     error - including CR/LF(s)
	/// </exception>
	/// <seealso cref="IClientSession.ExecuteRemoteCommand"/>
	string ExecuteRemoteCommand(string command) {
		return ExecuteRemoteCommand(command, Duration.ZERO);
	}

	/// <summary>Execute a command that requires no input and returns its output</summary>
	/// <param name="command">The command to execute</param>
	/// <param name="timeout">
	/// Timeout for the remote command execution. Applies to both channel opening and result waiting.
	///                     A zero or negative value means no timeout.
	/// </param>
	/// <returns>The command's standard output result</returns>
	/// <exception cref="System.IO.IOException">
	/// If failed to execute the command - including if anything was written to the standard
	///                     error or a non-zero exit status was received. If this happens, then a <c>RemoteException</c>
	///                     is thrown with a cause of <c>ServerException</c> containing the remote captured standard
	///                     error - including CR/LF(s)
	/// </exception>
	/// <seealso cref="IClientSession.ExecuteRemoteCommand"/>
	/// <seealso cref="IClientSession.ExecuteRemoteCommand"/>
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

	/// <summary>Execute a command that requires no input and returns its output</summary>
	/// <param name="command">The command to execute - without a terminating LF</param>
	/// <param name="stderr">
	/// Standard error output stream - if <c>null</c> then error stream data is ignored.
	///                     Note: if the stream is not <c>null</c> then it will be left open when this
	///                     method returns or exception is thrown
	/// </param>
	/// <param name="charset">The command <c>Charset</c> for input/output/error - if <c>null</c> then US_ASCII is assumed</param>
	/// <returns>The command's standard output result</returns>
	/// <exception cref="System.IO.IOException">
	/// If failed to manage the command channel - Note: the code does not check if anything
	///                     was output to the standard error stream, but does check the reported exit status (if any) for
	///                     non-zero value. If non-zero exit status received then a <c>RemoteException</c> is thrown
	///                     with' a <c>ServerException</c> cause containing the exits value
	/// </exception>
	/// <seealso cref="IClientSession.ExecuteRemoteCommand"/>
	string ExecuteRemoteCommand(string command, OutputStream stderr, Charset charset) {
		return ExecuteRemoteCommand(command, stderr, charset, Duration.ZERO);
	}

	/// <summary>Execute a command that requires no input and returns its output</summary>
	/// <param name="command">The command to execute - without a terminating LF</param>
	/// <param name="stderr">
	/// Standard error output stream - if <c>null</c> then error stream data is ignored.
	///                     Note: if the stream is not <c>null</c> then it will be left open when this
	///                     method returns or exception is thrown
	/// </param>
	/// <param name="charset">The command <c>Charset</c> for input/output/error - if <c>null</c> then US_ASCII is assumed</param>
	/// <param name="timeout">
	/// Timeout for the remote command execution. Applies to both channel opening and result waiting.
	///                     A zero or negative value means no timeout.
	/// </param>
	/// <returns>The command's standard output result</returns>
	/// <exception cref="System.IO.IOException">
	/// If failed to manage the command channel - Note: the code does not check if anything
	///                     was output to the standard error stream, but does check the reported exit status (if any) for
	///                     non-zero value. If non-zero exit status received then a <c>RemoteException</c> is thrown
	///                     with' a <c>ServerException</c> cause containing the exits value
	/// </exception>
	/// <seealso cref="IClientSession.ExecuteRemoteCommand"/>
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

	/// <summary>
	/// Execute a command that requires no input and redirects its STDOUT/STDERR streams to the user-provided ones
	/// </summary>
	/// <param name="command">The command to execute - without a terminating LF</param>
	/// <param name="stdout">
	/// Standard output stream - if <c>null</c> then stream data is ignored. Note: if the
	///                     stream is not <c>null</c> then it will be left open when this method returns or
	///                     exception is thrown
	/// </param>
	/// <param name="stderr">
	/// Error output stream - if <c>null</c> then stream data is ignored. Note: if the stream
	///                     is not <c>null</c> then it will be left open when this method returns or exception is
	///                     thrown
	/// </param>
	/// <param name="charset">The command <c>Charset</c> for output/error - if <c>null</c> then US_ASCII is assumed</param>
	/// <exception cref="System.IO.IOException">If failed to execute the command or got a non-zero exit status</exception>
	/// <seealso cref="IClientSession.ExecuteRemoteCommand"/>
	void ExecuteRemoteCommand(string command, OutputStream stdout, OutputStream stderr, Charset charset) {
		ExecuteRemoteCommand(command, stdout, stderr, charset, Duration.ZERO);
	}

	/// <summary>
	/// Execute a command that requires no input and redirects its STDOUT/STDERR streams to the user-provided ones
	/// </summary>
	/// <param name="command">The command to execute - without a terminating LF.</param>
	/// <param name="stdout">
	/// Standard output stream - if <c>null</c> then stream data is ignored. Note: if the
	///                     stream is not <c>null</c>, it will be left open when this method returns or an
	///                     exception is thrown.
	/// </param>
	/// <param name="stderr">
	/// Error output stream - if <c>null</c> then error stream data is ignored. Note: if the
	///                     stream is not <c>null</c>, it will be left open when this method returns or an
	///                     exception is thrown.
	/// </param>
	/// <param name="charset">
	/// The charset to use for encoding the command and decoding the output/error streams. If
	///                     <c>null</c>, US-ASCII is assumed.
	/// </param>
	/// <param name="timeout">
	/// Timeout for the remote command execution. Applies to both channel opening and result waiting.
	///                     A zero or negative value means no timeout.
	/// </param>
	/// <exception cref="System.IO.IOException">
	/// If the command execution fails, times out, or returns a non-zero exit code. A
	///                     <c>RemoteException</c> may be thrown if the remote side reports an error.
	/// </exception>
	/// <seealso cref="IClientChannel.WaitFor"/>
	/// <seealso cref="IClientChannel.ValidateCommandExitStatusCode"/>
	void ExecuteRemoteCommand(string command, OutputStream stdout, OutputStream stderr, Charset charset, Duration timeout) {
		if (charset == null) {
			charset = StandardCharsets.US_ASCII;
		}
		if (timeout != null && timeout.IsNegative()) {
			throw new System.ArgumentException("Timeout must be non-negative");
		}
		using (OutputStream channelErr = (stderr == null) ? new NullOutputStream() : new NoCloseOutputStream(stderr))
		using (OutputStream channelOut = (stdout == null) ? new NullOutputStream() : new NoCloseOutputStream(stdout))
		using (IClientChannel channel = CreateExecChannel(command, charset, null, Collections.EmptyMap<string, object>()))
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
			Collection<ClientChannelEvent> waitMask = channel.WaitFor(IClientSession.RemoteCommandWaitEvents, waitTimeoutMillis);
			if (waitMask.Contains(ClientChannelEvent.Timeout)) {
				throw new SocketTimeoutException(Strings.Format("Failed to retrieve command '%s' result within timeout of %s ms", command, timeout));
			}
			int? exitStatus = channel.ExitStatus;
			IClientChannel.ValidateCommandExitStatusCode(command, exitStatus);
		}
	}

	/// <summary>Create a subsystem channel.</summary>
	/// <param name="subsystem">The subsystem name</param>
	/// <returns>The created <see cref="ChannelSubsystem"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelSubsystem CreateSubsystemChannel(string subsystem);

	/// <summary>
	/// Create a direct tcp-ip channel which can be used to stream data to a remote port from the server.
	/// </summary>
	/// <param name="local">The local address</param>
	/// <param name="remote">The remote address</param>
	/// <returns>The created <see cref="ChannelDirectTcpip"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested channel</exception>
	ChannelDirectTcpip CreateDirectTcpipChannel(SshdSocketAddress local, SshdSocketAddress remote);

	/// <summary>
	/// Starts a local port forwarding and returns a tracker that stops the forwarding when the <c>close()</c> method is
	/// called. This tracker can be used in a <c>try-with-resource</c> block to ensure cleanup of the set up forwarding.
	/// </summary>
	/// <param name="localPort">The local port - if zero one is allocated</param>
	/// <param name="remote">The remote address</param>
	/// <returns>The tracker instance</returns>
	/// <exception cref="System.IO.IOException">If failed to set up the requested forwarding</exception>
	/// <seealso cref="IPortForwardingManager.StartLocalPortForwarding"/>
	ExplicitPortForwardingTracker CreateLocalPortForwardingTracker(int localPort, SshdSocketAddress remote) {
		return CreateLocalPortForwardingTracker(new SshdSocketAddress(localPort), remote);
	}

	/// <summary>
	/// Starts a local port forwarding and returns a tracker that stops the forwarding when the <c>close()</c> method is
	/// called. This tracker can be used in a <c>try-with-resource</c> block to ensure cleanup of the set up forwarding.
	/// </summary>
	/// <param name="local">The local address</param>
	/// <param name="remote">The remote address</param>
	/// <returns>The tracker instance</returns>
	/// <exception cref="System.IO.IOException">If failed to set up the requested forwarding</exception>
	/// <seealso cref="IPortForwardingManager.StartLocalPortForwarding"/>
	ExplicitPortForwardingTracker CreateLocalPortForwardingTracker(SshdSocketAddress local, SshdSocketAddress remote) {
		return new ExplicitPortForwardingTracker(this, true, local, remote, StartLocalPortForwarding(local, remote));
	}

	/// <summary>
	/// Starts a remote port forwarding and returns a tracker that stops the forwarding when the <c>close()</c> method
	/// is called. This tracker can be used in a <c>try-with-resource</c> block to ensure cleanup of the set up
	/// forwarding.
	/// </summary>
	/// <param name="remote">The remote address</param>
	/// <param name="local">The local address</param>
	/// <returns>The tracker instance</returns>
	/// <exception cref="System.IO.IOException">If failed to set up the requested forwarding</exception>
	/// <seealso cref="IPortForwardingManager.StartRemotePortForwarding"/>
	ExplicitPortForwardingTracker CreateRemotePortForwardingTracker(SshdSocketAddress remote, SshdSocketAddress local) {
		return new ExplicitPortForwardingTracker(this, false, local, remote, StartRemotePortForwarding(remote, local));
	}

	/// <summary>
	/// Starts a dynamic port forwarding and returns a tracker that stops the forwarding when the <c>close()</c> method
	/// is called. This tracker can be used in a <c>try-with-resource</c> block to ensure cleanup of the set up
	/// forwarding.
	/// </summary>
	/// <param name="local">The local address</param>
	/// <returns>The tracker instance</returns>
	/// <exception cref="System.IO.IOException">If failed to set up the requested forwarding</exception>
	/// <seealso cref="IPortForwardingManager.StartDynamicPortForwarding"/>
	DynamicPortForwardingTracker CreateDynamicPortForwardingTracker(SshdSocketAddress local) {
		return new DynamicPortForwardingTracker(this, local, StartDynamicPortForwarding(local));
	}

	/// <summary>A snapshot of the current session state</summary>
	/// <value>A snapshot of the current session state</value>
	/// <seealso cref="IClientSession.WaitFor"/>
	Set<IClientSession.ClientSessionEvent> SessionState { get; }

	/// <summary>Wait for any one of a specific state to be signaled.</summary>
	/// <param name="mask">The request <see cref="IClientSession.ClientSessionEvent"/>s mask</param>
	/// <param name="timeout">Wait time in milliseconds - non-positive means forever</param>
	/// <returns>
	/// The actual state that was detected either due to the mask yielding one of the states or due to
	///                 timeout (in which case the <see cref="IClientSession.ClientSessionEvent.Timeout"/> value is set)
	/// </returns>
	Set<IClientSession.ClientSessionEvent> WaitFor(Collection<IClientSession.ClientSessionEvent> mask, long timeout);

	/// <summary>Wait for any one of a specific state to be signaled.</summary>
	/// <param name="mask">The request <see cref="IClientSession.ClientSessionEvent"/>s mask</param>
	/// <param name="timeout">Wait time - null means forever</param>
	/// <returns>
	/// The actual state that was detected either due to the mask yielding one of the states or due to
	///                 timeout (in which case the <see cref="IClientSession.ClientSessionEvent.Timeout"/> value is set)
	/// </returns>
	Set<IClientSession.ClientSessionEvent> WaitFor(Collection<IClientSession.ClientSessionEvent> mask, Duration timeout) {
		return WaitFor(mask, timeout != null ? timeout.ToMillis() : -1);
	}

	/// <summary>Access to the metadata.</summary>
	/// <value>
	/// The metadata <c>Map</c> - Note: access to the map is not <c>synchronized</c> in any way - up to
	///         the user to take care of mutual exclusion if necessary
	/// </value>
	Map<object, object> MetadataMap { get; }

	/// <summary>The ClientFactoryManager for this session.</summary>
	/// <value>The ClientFactoryManager for this session.</value>
	IClientFactoryManager FactoryManager { get; }

	/// <summary>Switch to a none cipher for performance.</summary>
	/// <returns>an <see cref="IKeyExchangeFuture"/> that can be used to wait for the exchange to be finished</returns>
	/// <exception cref="System.IO.IOException">if a key exchange is already running</exception>
	/// <remarks>
	/// This should be done after the authentication phase has been performed. After such a switch, interactive channels
	/// are not allowed anymore. Both client and server must have been configured to support the none cipher. If that's
	/// not the case, the returned future will be set with an exception.
	/// </remarks>
	IKeyExchangeFuture SwitchToNoneCipher();

	/// <summary>
	/// Creates a &quot;unified&quot; <see cref="IKeyIdentityProvider"/> of key pairs out of the registered <c>KeyPair</c>
	/// identities and the extra available ones as a single iterator of key pairs
	/// </summary>
	/// <param name="session">The <see cref="IClientSession"/> - ignored if <c>null</c> (i.e., empty iterator returned)</param>
	/// <returns>The wrapping KeyIdentityProvider</returns>
	/// <seealso cref="IClientAuthenticationManager.RegisteredIdentities"/>
	/// <seealso cref="IKeyIdentityProviderHolder.KeyIdentityProvider"/>
	public static IKeyIdentityProvider ProviderOf(IClientSession session) {
		return (session == null) ? IKeyIdentityProvider.EmptyKeysProvider : IKeyIdentityProvider.ResolveKeyIdentityProvider(session.RegisteredIdentities, session.KeyIdentityProvider);
	}

	/// <summary>
	/// Creates a &quot;unified&quot; <c>Iterator</c> of passwords out of the registered passwords and the extra
	/// available ones as a single iterator of passwords
	/// </summary>
	/// <param name="session">
	/// The <see cref="IClientSession"/> - ignored if <c>null</c> (i.e., empty iterator
	///                                  returned)
	/// </param>
	/// <returns>The wrapping iterator</returns>
	/// <exception cref="System.IO.IOException">If failed to load the passwords</exception>
	/// <seealso cref="IClientAuthenticationManager.RegisteredIdentities"/>
	/// <seealso cref="IClientAuthenticationManager.PasswordIdentityProvider"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If some security issue with the passwords</remarks>
	public static Iterator<string> PasswordIteratorOf(IClientSession session) {
		return (session == null) ? Collections.EmptyIterator<string>() : IPasswordIdentityProvider.IteratorOf(session, session.RegisteredIdentities, session.PasswordIdentityProvider);
	}

	IFactoryManager IFactoryManagerHolder.FactoryManager => FactoryManager;
}
