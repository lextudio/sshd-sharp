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
namespace SshdSharp.Client.Channel;

using Sharpen;
using Channel = SshdSharp.Common.Channel.Channel;
using ClientSessionHolder = SshdSharp.Client.Session.ClientSessionHolder;
using IoInputStream = SshdSharp.Common.Io.IoInputStream;
using IoOutputStream = SshdSharp.Common.Io.IoOutputStream;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using SshConstants = SshdSharp.Common.SshConstants;
using StreamingChannel = SshdSharp.Common.Channel.StreamingChannel;

/// <summary>
/// A client channel used to communicate with the SSH server. Client channels can be shells, simple commands or
/// subsystems. Note: client channels may be associated with a server session if they are opened by the
/// server - e.g., for agent proxy, port forwarding, etc..
/// </summary>
public interface ClientChannel : Channel, StreamingChannel, ClientSessionHolder {
	global::SshdSharp.Client.Session.ClientSession ClientSession => (global::SshdSharp.Client.Session.ClientSession)Session;

	/// <summary>The type of channel reported when it was created</summary>
	/// <value>The type of channel reported when it was created</value>
	string ChannelType { get; }

	IoOutputStream AsyncIn { get; }

	IoInputStream AsyncOut { get; }

	IoInputStream AsyncErr { get; }

	/// <summary>
	/// Obtains an <c>OutputStream</c> to send data directly to the remote end of the channel. This can be used instead
	/// of using <see cref="ClientChannel.SetIn"/> method and having the channel polling for data in that stream.
	/// </summary>
	/// <value>
	/// an <c>OutputStream</c> for sending data, or <c>null</c> if an input stream was set via
	///         <see cref="ClientChannel.SetIn"/>
	/// </value>
	/// <seealso cref="ClientChannel.SetIn"/>
	/// <remarks>
	/// <para>
	/// When the channel closes, it will <c>close</c> the returned stream.
	/// </para>
	/// <para>
	/// This method should be called only after the channel has been opened.
	/// </para>
	/// </remarks>
	OutputStream InvertedIn { get; }

	/// <summary>
	/// Obtains an <c>InputStream</c> to read received <see cref="SshConstants.SSH_MSG_CHANNEL_DATA"/> data directly from the
	/// channel. This is an alternative to <see cref="ClientChannel.SetOut"/>. If the error stream is redirected to the output
	/// stream via <see cref="ClientChannel.SetRedirectErrorStream">setRedirectErrorStream(true)</see>, this stream will also receive
	/// <see cref="SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA"/> data.
	/// </summary>
	/// <value>
	/// an <c>InputStream</c> for reading received data, or <c>null</c> if an output stream was set via
	///         <see cref="ClientChannel.SetOut"/>
	/// </value>
	/// <seealso cref="ClientChannel.SetOut"/>
	/// <seealso cref="ClientChannel.SetRedirectErrorStream"/>
	/// <remarks>
	/// <para>
	/// When the channel closes, it will not close the returned stream. It is the caller's responsibility to
	/// close the returned stream if needed. Closing the stream while the channel is open may cause the channel to be
	/// closed forcibly if more data arrives. The stream remains open after the channel has closed, so that the caller
	/// can read the last arrived data even afterwards.
	/// </para>
	/// <para>
	/// As with all external processes, the application should read this stream to avoid that the channel blocks when the
	/// stream's buffer is full. The buffer size for the returned stream is bounded by the channel's local window size.
	/// If the caller does not read this stream, the channel will block once the local window is exhausted.
	/// </para>
	/// <para>
	/// This method should be called only after the channel has been opened.
	/// </para>
	/// </remarks>
	InputStream InvertedOut { get; }

	/// <summary>
	/// Obtains an <c>InputStream</c> to read received <see cref="SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA"/> data directly
	/// from the channel. This is an alternative to <see cref="ClientChannel.SetErr"/>. If the error stream is redirected to
	/// the output stream via <see cref="ClientChannel.SetRedirectErrorStream">setRedirectErrorStream(true)</see>, the returned stream
	/// will not receive any data and be always at EOF.
	/// </summary>
	/// <value>
	/// an <c>InputStream</c> for reading received data, or <c>null</c> if an output stream was set via
	///         <see cref="ClientChannel.SetErr"/>
	/// </value>
	/// <seealso cref="ClientChannel.SetErr"/>
	/// <seealso cref="ClientChannel.SetRedirectErrorStream"/>
	/// <remarks>
	/// <para>
	/// When the channel closes, it will not close the returned stream. It is the caller's responsibility to
	/// close the returned stream if needed. Closing the stream while the channel is open may cause the channel to be
	/// closed forcibly if more data arrives. The stream remains open after the channel has closed, so that the caller
	/// can read the last arrived data even afterwards.
	/// </para>
	/// <para>
	/// As with all external processes, the application should read this stream (unless it was redirected) to avoid that
	/// the channel blocks when the stream's buffer is full. The buffer size for the returned stream is bounded by the
	/// channel's local window size. If the caller does not read this stream, the channel will block once the local
	/// window is exhausted.
	/// </para>
	/// <para>
	/// This method should be called only after the channel has been opened.
	/// </para>
	/// </remarks>
	InputStream InvertedErr { get; }

	/// <summary>
	/// Sets an <c>InputStream</c> that will be read by this channel and forwarded to the remote channel. Note that
	/// using such a stream will create an additional thread for pumping the stream which will only be able to end when
	/// that stream is actually closed or EOF on the stream is reached. It is recommended to use the
	/// <see cref="ClientChannel.InvertedIn"/> method instead and write data directly.
	/// </summary>
	/// <param name="in">an <c>InputStream</c> to be polled and forwarded</param>
	/// <seealso cref="ClientChannel.InvertedIn"/>
	/// <remarks>
	/// The stream must be set before the channel is opened. When the channel closes, it will <c>close</c> the given stream. If the stream should not be closed (for instance, if it is <c>System.in</c>), wrap it in an <see cref="NoCloseInputStream">NoCloseInputStream</see>.
	/// </remarks>
	void SetIn(InputStream @in);

	/// <summary>
	/// Sets an output stream for the channel to write received <see cref="SshConstants.SSH_MSG_CHANNEL_DATA"/> data to. For
	/// remote command execution, this is typically the remote command's <c>stdout</c>. If the error stream is
	/// redirected to the output stream via <see cref="ClientChannel.SetRedirectErrorStream">setRedirectErrorStream(true)</see>, this
	/// stream will also receive <see cref="SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA"/> data.
	/// </summary>
	/// <param name="out">the <c>OutputStream</c></param>
	/// <seealso cref="ClientChannel.InvertedOut"/>
	/// <seealso cref="ClientChannel.SetRedirectErrorStream"/>
	/// <remarks>
	/// <para>
	/// The stream must be set before the channel is opened. When the channel closes, it will <c>close</c> the given stream.
	/// </para>
	/// <para>
	/// If no stream is set by the time the channel is opened, the channel will internally forward data to a stream that
	/// can be read via the <c>InputStream</c> obtained via <see cref="ClientChannel.InvertedOut"/>.
	/// </para>
	/// </remarks>
	void SetOut(OutputStream @out);

	/// <summary>
	/// Sets an output stream for the channel to write received <see cref="SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA"/> data
	/// to. For remote command execution, this is typically the remote command's <c>stderr</c>.
	/// </summary>
	/// <param name="err">the <c>OutputStream</c></param>
	/// <seealso cref="ClientChannel.InvertedErr"/>
	/// <seealso cref="ClientChannel.SetRedirectErrorStream"/>
	/// <remarks>
	/// <para>
	/// The stream must be set before the channel is opened. When the channel closes, it will <c>close</c> the given stream.
	/// </para>
	/// <para>
	/// If no stream is set by the time the channel is opened, the channel will internally forward data to a stream that
	/// can be read via the <c>InputStream</c> obtained via <see cref="ClientChannel.InvertedErr"/>. (Or it might forward the data to
	/// the output stream if <see cref="ClientChannel.SetRedirectErrorStream">setRedirectErrorStream(true)</see> is set.)
	/// </para>
	/// </remarks>
	void SetErr(OutputStream err);

	/// <summary>
	/// Defines whether to redirect the error stream into the output stream; has no effect if
	/// <see cref="ClientChannel.SetErr"/> has also been called by the time the channel is opened.
	/// </summary>
	/// <param name="redirectErrorStream">whether to redirect the error stream to the output stream.</param>
	void SetRedirectErrorStream(bool redirectErrorStream);

	OpenFuture Open();

	/// <summary>A snapshot of the current channel state</summary>
	/// <value>A snapshot of the current channel state</value>
	/// <seealso cref="ClientChannel.WaitFor"/>
	Set<ClientChannelEvent> ChannelState { get; }

	/// <summary>Waits until any of the specified events in the mask is signaled</summary>
	/// <param name="mask">The <see cref="ClientChannelEvent"/>s mask</param>
	/// <param name="timeout">The timeout to wait (msec.) - if non-positive then forever</param>
	/// <returns>
	/// The actual signaled event - includes <see cref="ClientChannelEvent.TIMEOUT"/> if timeout expired before
	///                 the expected event was signaled
	/// </returns>
	Set<ClientChannelEvent> WaitFor(Collection<ClientChannelEvent> mask, long timeout);

	/// <summary>Waits until any of the specified events in the mask is signaled</summary>
	/// <param name="mask">The <see cref="ClientChannelEvent"/>s mask</param>
	/// <param name="timeout">The timeout to wait - if null then forever</param>
	/// <returns>
	/// The actual signaled event - includes <see cref="ClientChannelEvent.TIMEOUT"/> if timeout expired before
	///                 the expected event was signaled
	/// </returns>
	Set<ClientChannelEvent> WaitFor(Collection<ClientChannelEvent> mask, Duration timeout) {
		return WaitFor(mask, timeout != null ? timeout.ToMillis() : -1);
	}

	/// <summary>The signaled exit status via &quot;exit-status&quot; request - <c>null</c> if not signaled</summary>
	/// <value>The signaled exit status via &quot;exit-status&quot; request - <c>null</c> if not signaled</value>
	int? ExitStatus { get; }

	/// <summary>The signaled exit signal via &quot;exit-signal&quot; - <c>null</c> if not signaled</summary>
	/// <value>The signaled exit signal via &quot;exit-signal&quot; - <c>null</c> if not signaled</value>
	string ExitSignal { get; }

	/// <summary>Makes sure remote command exit status has been provided and it is zero</summary>
	/// <param name="command">The command string - used only for exception text</param>
	/// <param name="exitStatus">The exit status value</param>
	/// <remarks>Throws <c>RemoteException</c> If <c>exitStatus</c> is <c>null</c> or non-zero</remarks>
	public static void ValidateCommandExitStatusCode(string command, int? exitStatus) {
		if (exitStatus == null) {
			throw new RemoteException("No exit status returned for command=" + command);
		}
		if (exitStatus.IntValue() != 0) {
			throw new RemoteException("Remote command failed (" + Strings.Of(exitStatus) + "): " + command, new ServerException(Strings.Of(exitStatus)));
		}
	}

	global::SshdSharp.Client.Session.ClientSession ClientSessionHolder.ClientSession => ClientSession;
}
