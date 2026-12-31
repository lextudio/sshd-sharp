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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using ISshdEventListener = SshdSharp.Common.Util.ISshdEventListener;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;

/// <summary>
/// Provides a way to listen and handle the <c>SSH_MSG_IGNORE</c> and <c>SSH_MSG_DEBUG</c> messages that are received
/// by a session, as well as proprietary and/or extension messages and behavior.
/// </summary>
[Sharpen.JavaName("ReservedSessionMessagesHandler")]
public interface IReservedSessionMessagesHandler : ISshdEventListener {
	/// <summary>Send the initial version exchange identification in and independent manner</summary>
	/// <param name="session">The <c>Session</c> through which the version is exchange is being managed</param>
	/// <param name="version">
	/// The version line that was resolved - Note: since this string is part of the KEX and is
	///                    cached in the calling session, any changes to it require updating the session's cached
	///                    value.
	/// </param>
	/// <param name="extraLines">
	/// Extra lines to be sent - valid only for server sessions. Note:/B&gt; the handler may modify
	///                    these lines and return <c>null</c> thus signaling the session to proceed with sending the
	///                    identification
	/// </param>
	/// <returns>
	/// A <see cref="IIoWriteFuture"/> that can be used to wait for the data to be sent successfully. If
	///                    <c>null</c> then the session will send the identification, otherwise it is assumed that the
	///                    handler has sent it.
	/// </returns>
	/// <exception cref="System.Exception">if failed to handle the callback</exception>
	IIoWriteFuture SendIdentification(ISession session, string version, List<string> extraLines) {
		return null;
	}

	/// <summary>Invoked before sending the <c>SSH_MSG_KEXINIT</c> packet</summary>
	/// <param name="session">The <c>Session</c> through which the key exchange is being managed</param>
	/// <param name="proposal">The KEX proposal that was used to build the packet</param>
	/// <param name="packet">
	/// The packet containing the fully encoded message - Caveat: this packet later serves as
	///                   part of the key generation, so care must be taken if manipulating it.
	/// </param>
	/// <returns>
	/// A non-<c>null</c> <see cref="IIoWriteFuture"/> to signal that handler took care of the KEX packet
	///                   delivery.
	/// </returns>
	/// <exception cref="System.Exception">if failed to handle the callback</exception>
	IIoWriteFuture SendKexInitRequest(ISession session, Map<KexProposalOption, string> proposal, Buffer packet) {
		return null;
	}

	/// <summary>Invoked when an <c>SSH_MSG_IGNORE</c> packet is received</summary>
	/// <param name="session">The <c>Session</c> through which the message was received</param>
	/// <param name="buffer">The <c>Buffer</c> containing the data</param>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	void HandleIgnoreMessage(ISession session, Buffer buffer) {
		// ignored
	}

	/// <summary>Invoked when an <c>SSH_MSG_DEBUG</c> packet is received</summary>
	/// <param name="session">The <c>Session</c> through which the message was received</param>
	/// <param name="buffer">The <c>Buffer</c> containing the data</param>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	void HandleDebugMessage(ISession session, Buffer buffer) {
		// ignored
	}

	/// <summary>
	/// Invoked when a packet with an un-implemented message is received - including <c>SSH_MSG_UNIMPLEMENTED</c> itself
	/// </summary>
	/// <param name="session">The <c>Session</c> through which the message was received</param>
	/// <param name="cmd">The received (un-implemented) command</param>
	/// <param name="buffer">The <c>Buffer</c> containing the data - positioned just beyond the command</param>
	/// <returns>
	/// <c>true</c> if message handled internally, <c>false</c> if should return a
	///                   <c>SSH_MSG_UNIMPLEMENTED</c> reply (default behavior)
	/// </returns>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	bool HandleUnimplementedMessage(ISession session, int cmd, Buffer buffer) {
		return false;
	}

	/// <summary>
	/// Invoked if the user configured usage of a proprietary heartbeat mechanism. Note: by default throws
	/// <c>UnsupportedOperationException</c> so users who configure a proprietary heartbeat mechanism option must
	/// provide an implementation for this method.
	/// </summary>
	/// <param name="service">The <see cref="IConnectionService"/> through which the heartbeat is being executed.</param>
	/// <returns><c>true</c> whether heartbeat actually sent - Note: used mainly for debugging purposes.</returns>
	/// <exception cref="System.Exception">If failed to send the heartbeat - Note: causes associated session termination.</exception>
	bool SendReservedHeartbeat(IConnectionService service) {
		throw new System.NotSupportedException("Reserved heartbeat not implemented for " + service);
	}
}
