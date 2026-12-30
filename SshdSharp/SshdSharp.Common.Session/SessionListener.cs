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
using SshdEventListener = SshdSharp.Common.Util.SshdEventListener;

/*
 * Represents an interface receiving session events.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SessionListener : SshdEventListener {
	public class Event : Sharpen.Enum {
		/*
		 * Fired at the end of a key exchange once both parties have updated the message encoding/decoding; i.e., when
		 * both parties have handled the peer's SSH_MSG_NEWKEY message.
		 */
		public static readonly Event KeyEstablished = (Event)new Event().Init("KeyEstablished", 0);

		/*
		 * Fired when the session is fully authenticated.
		 */
		public static readonly Event Authenticated = (Event)new Event().Init("Authenticated", 1);

		/*
		 * Fired at the end of KEX negotiation, i.e., when both proposals have been handled and the
		 * {@link org.apache.sshd.common.kex.KeyExchange} is initialized.
		 */
		public static readonly Event KexCompleted = (Event)new Event().Init("KexCompleted", 2);

		private static readonly Event[] values_ = { KeyEstablished, Authenticated, KexCompleted };

		public static Event[] Values() {
			return (Event[])values_.Clone();
		}

		public static Event ValueOf(string name) {
			return (Event)Sharpen.Enum.ValueOf(typeof(Event), name);
		}
	}

	/*
	 * An initial session connection has been established - <B>Caveat emptor:</B> the main difference between this
	 * callback and {@link #sessionCreated(Session)} is that when this callback is called, the session is not yet fully
	 * initialized so not all API(s) will respond as expected. The main purpose of this callback is to allow the user to
	 * customize some session properties based on the peer's address and/or any provided connection context.
	 *
	 * @param session The established {@code Session}
	 */
	void SessionEstablished(Session session) {
		// ignored
	}

	/*
	 * A new session just been created
	 *
	 * @param session The created {@link Session}
	 */
	void SessionCreated(Session session) {
		// ignored
	}

	/*
	 * About to send identification to peer
	 *
	 * @param session    The {@link Session} instance
	 * @param version    The resolved identification version
	 * @param extraLines Extra data preceding the identification to be sent. <B>Note:</B> the list is modifiable only if
	 *                   this is a server session. The user may modify it based on the peer.
	 * @see              <A HREF="https://tools.ietf.org/html/rfc4253#section-4.2">RFC 4253 - section 4.2 - Protocol
	 *                   Version Exchange</A>
	 */
	void SessionPeerIdentificationSend(Session session, string version, List<string> extraLines) {
		// ignored
	}

	/*
	 * Successfully read a line as part of the initial peer identification
	 *
	 * @param session    The {@link Session} instance
	 * @param line       The data that was read so far - <B>Note:</B> might not be a full line if more packets are
	 *                   required for full identification data. Furthermore, it may be <U>repeated</U> data due to
	 *                   packets segmentation and re-assembly mechanism
	 * @param extraLines Previous lines that were before this one - <B>Note:</B> it may be <U>repeated</U> data due to
	 *                   packets segmentation and re-assembly mechanism
	 * @see              <A HREF="https://tools.ietf.org/html/rfc4253#section-4.2">RFC 4253 - section 4.2 - Protocol
	 *                   Version Exchange</A>
	 */
	void SessionPeerIdentificationLine(Session session, string line, List<string> extraLines) {
		// ignored
	}

	/*
	 * The peer's identification version was received
	 *
	 * @param session    The {@link Session} instance
	 * @param version    The retrieved identification version
	 * @param extraLines Extra data preceding the identification
	 * @see              <A HREF="https://tools.ietf.org/html/rfc4253#section-4.2">RFC 4253 - section 4.2 - Protocol
	 *                   Version Exchange</A>
	 */
	void SessionPeerIdentificationReceived(Session session, string version, List<string> extraLines) {
		// ignored
	}

	/*
	 *
	 * @param session  The referenced {@link Session}
	 * @param proposal The proposals that will be sent to the peer - <B>Caveat emptor:</B> the proposal is
	 *                 <U>modifiable</U> i.e., the handler can modify it before being sent
	 */
	void SessionNegotiationOptionsCreated(Session session, Map<KexProposalOption, string> proposal) {
		// ignored
	}

	/*
	 * Signals the start of the negotiation options handling
	 *
	 * @param session        The referenced {@link Session}
	 * @param clientProposal The client proposal options (un-modifiable)
	 * @param serverProposal The server proposal options (un-modifiable)
	 */
	void SessionNegotiationStart(Session session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal) {
		// ignored
	}

	/*
	 * Signals the end of the negotiation options handling
	 *
	 * @param session           The referenced {@link Session}
	 * @param clientProposal    The client proposal options (un-modifiable)
	 * @param serverProposal    The server proposal options (un-modifiable)
	 * @param negotiatedOptions The successfully negotiated options so far - even if exception occurred (un-modifiable)
	 * @param reason            Negotiation end reason - {@code null} if successful
	 */
	void SessionNegotiationEnd(Session session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal, Map<KexProposalOption, string> negotiatedOptions, System.Exception reason) {
		// ignored
	}

	/*
	 * An event has been triggered
	 *
	 * @param session The referenced {@link Session}
	 * @param event   The generated {@link Event}
	 */
	void SessionEvent(Session session, SessionListener.Event @event) {
		// ignored
	}

	/*
	 * An exception was caught and the session will be closed (if not already so). <B>Note:</B> the code makes no
	 * guarantee that at this stage {@link #sessionClosed(Session)} will be called or perhaps has already been called
	 *
	 * @param session The referenced {@link Session}
	 * @param t       The caught exception
	 */
	void SessionException(Session session, System.Exception t) {
		// ignored
	}

	/*
	 * Invoked when {@code SSH_MSG_DISCONNECT} message was sent/received
	 *
	 * @param session   The referenced {@link Session}
	 * @param reason    The signaled reason code
	 * @param msg       The provided description message (may be empty)
	 * @param language  The language tag indicator (may be empty)
	 * @param initiator Whether the session is the sender or recipient of the message
	 * @see             <a href="https://tools.ietf.org/html/rfc4253#section-11.1">RFC 4253 - section 11.1</a>
	 */
	void SessionDisconnect(Session session, int reason, string msg, string language, bool initiator) {
		// ignored
	}

	/*
	 * A session has been closed
	 *
	 * @param session The closed {@link Session}
	 */
	void SessionClosed(Session session) {
		// ignored
	}

	public static L ValidateListener<L>(L listener) where L : SessionListener {
		return SshdEventListener.ValidateListener<L>(listener, (typeof(SessionListener)).GetSimpleName());
	}
}
