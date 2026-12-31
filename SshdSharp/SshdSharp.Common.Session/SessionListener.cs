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
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using SshdEventListener = SshdSharp.Common.Util.SshdEventListener;

/// <summary>Represents an interface receiving session events.</summary>
public interface SessionListener : SshdEventListener {
	public class Event : Sharpen.Enum {
		/// <summary>
		/// Fired at the end of a key exchange once both parties have updated the message encoding/decoding; i.e., when
		/// both parties have handled the peer's SSH_MSG_NEWKEY message.
		/// </summary>
		public static readonly Event KeyEstablished = (Event)new Event().Init("KeyEstablished", 0);

		/// <summary>Fired when the session is fully authenticated.</summary>
		public static readonly Event Authenticated = (Event)new Event().Init("Authenticated", 1);

		/// <summary>
		/// Fired at the end of KEX negotiation, i.e., when both proposals have been handled and the
		/// <see cref="KeyExchange"/> is initialized.
		/// </summary>
		public static readonly Event KexCompleted = (Event)new Event().Init("KexCompleted", 2);

		private static readonly Event[] values_ = { KeyEstablished, Authenticated, KexCompleted };

		public static Event[] Values() {
			return (Event[])values_.Clone();
		}

		public static Event ValueOf(string name) {
			return (Event)Sharpen.Enum.ValueOf(typeof(Event), name);
		}
	}

	/// <summary>
	/// An initial session connection has been established - Caveat emptor: the main difference between this
	/// callback and <see cref="SessionListener.SessionCreated"/> is that when this callback is called, the session is not yet fully
	/// initialized so not all API(s) will respond as expected. The main purpose of this callback is to allow the user to
	/// customize some session properties based on the peer's address and/or any provided connection context.
	/// </summary>
	/// <param name="session">The established <c>Session</c></param>
	void SessionEstablished(Session session) {
		// ignored
	}

	/// <summary>A new session just been created</summary>
	/// <param name="session">The created <see cref="Session"/></param>
	void SessionCreated(Session session) {
		// ignored
	}

	/// <summary>About to send identification to peer</summary>
	/// <param name="session">The <see cref="Session"/> instance</param>
	/// <param name="version">The resolved identification version</param>
	/// <param name="extraLines">
	/// Extra data preceding the identification to be sent. Note: the list is modifiable only if
	///                   this is a server session. The user may modify it based on the peer.
	/// </param>
	void SessionPeerIdentificationSend(Session session, string version, List<string> extraLines) {
		// ignored
	}

	/// <summary>Successfully read a line as part of the initial peer identification</summary>
	/// <param name="session">The <see cref="Session"/> instance</param>
	/// <param name="line">
	/// The data that was read so far - Note: might not be a full line if more packets are
	///                   required for full identification data. Furthermore, it may be repeated data due to
	///                   packets segmentation and re-assembly mechanism
	/// </param>
	/// <param name="extraLines">
	/// Previous lines that were before this one - Note: it may be repeated data due to
	///                   packets segmentation and re-assembly mechanism
	/// </param>
	void SessionPeerIdentificationLine(Session session, string line, List<string> extraLines) {
		// ignored
	}

	/// <summary>The peer's identification version was received</summary>
	/// <param name="session">The <see cref="Session"/> instance</param>
	/// <param name="version">The retrieved identification version</param>
	/// <param name="extraLines">Extra data preceding the identification</param>
	void SessionPeerIdentificationReceived(Session session, string version, List<string> extraLines) {
		// ignored
	}

	/// <param name="session">The referenced <see cref="Session"/></param>
	/// <param name="proposal">
	/// The proposals that will be sent to the peer - Caveat emptor: the proposal is
	///                 modifiable i.e., the handler can modify it before being sent
	/// </param>
	void SessionNegotiationOptionsCreated(Session session, Map<KexProposalOption, string> proposal) {
		// ignored
	}

	/// <summary>Signals the start of the negotiation options handling</summary>
	/// <param name="session">The referenced <see cref="Session"/></param>
	/// <param name="clientProposal">The client proposal options (un-modifiable)</param>
	/// <param name="serverProposal">The server proposal options (un-modifiable)</param>
	void SessionNegotiationStart(Session session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal) {
		// ignored
	}

	/// <summary>Signals the end of the negotiation options handling</summary>
	/// <param name="session">The referenced <see cref="Session"/></param>
	/// <param name="clientProposal">The client proposal options (un-modifiable)</param>
	/// <param name="serverProposal">The server proposal options (un-modifiable)</param>
	/// <param name="negotiatedOptions">The successfully negotiated options so far - even if exception occurred (un-modifiable)</param>
	/// <param name="reason">Negotiation end reason - <c>null</c> if successful</param>
	void SessionNegotiationEnd(Session session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal, Map<KexProposalOption, string> negotiatedOptions, System.Exception reason) {
		// ignored
	}

	/// <summary>An event has been triggered</summary>
	/// <param name="session">The referenced <see cref="Session"/></param>
	/// <param name="event">The generated <see cref="SessionListener.Event"/></param>
	void SessionEvent(Session session, SessionListener.Event @event) {
		// ignored
	}

	/// <summary>
	/// An exception was caught and the session will be closed (if not already so). Note: the code makes no
	/// guarantee that at this stage <see cref="SessionListener.SessionClosed"/> will be called or perhaps has already been called
	/// </summary>
	/// <param name="session">The referenced <see cref="Session"/></param>
	/// <param name="t">The caught exception</param>
	void SessionException(Session session, System.Exception t) {
		// ignored
	}

	/// <summary>Invoked when <c>SSH_MSG_DISCONNECT</c> message was sent/received</summary>
	/// <param name="session">The referenced <see cref="Session"/></param>
	/// <param name="reason">The signaled reason code</param>
	/// <param name="msg">The provided description message (may be empty)</param>
	/// <param name="language">The language tag indicator (may be empty)</param>
	/// <param name="initiator">Whether the session is the sender or recipient of the message</param>
	/// <seealso href="https://tools.ietf.org/html/rfc4253#section-11.1"/>
	void SessionDisconnect(Session session, int reason, string msg, string language, bool initiator) {
		// ignored
	}

	/// <summary>A session has been closed</summary>
	/// <param name="session">The closed <see cref="Session"/></param>
	void SessionClosed(Session session) {
		// ignored
	}

	public static L ValidateListener<L>(L listener) where L : SessionListener {
		return SshdEventListener.ValidateListener<L>(listener, (typeof(SessionListener)).GetSimpleName());
	}
}
