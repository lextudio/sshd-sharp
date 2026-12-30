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
namespace SshdSharp.Common.Kex.Extension;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using Session = SshdSharp.Common.Session.Session;

/*
 * Used to support <A HREF="https://tools.ietf.org/html/rfc8308">RFC 8308</A>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KexExtensionHandler {
	/*
	 * Provides a hint as to the context in which {@code isKexExtensionsAvailable} is invoked
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class AvailabilityPhase : Sharpen.Enum {
		/*
		 * Decide whether to delay sending the KEX-INIT message until the peer one has been received. <B>Note:</B>
		 * currently invoked only by client sessions, but code should not rely on this implicit assumption.
		 */
		public static readonly AvailabilityPhase PREKEX = (AvailabilityPhase)new AvailabilityPhase().Init("PREKEX", 0);

		/*
		 * About to create the KEX-INIT proposal - should this session declare it support the KEX negotiation extension
		 * mechanism or not.
		 */
		public static readonly AvailabilityPhase PROPOSAL = (AvailabilityPhase)new AvailabilityPhase().Init("PROPOSAL", 1);

		/*
		 * About to send the {@code SSH_MSG_NEWKEYS} message
		 */
		public static readonly AvailabilityPhase NEWKEYS = (AvailabilityPhase)new AvailabilityPhase().Init("NEWKEYS", 2);

		/*
		 * About to send {@code SSH_MSG_USERAUTH_SUCCESS} message. <B>Note:</B> currently invoked only by server
		 * sessions, but code should not rely on this implicit assumption.
		 */
		public static readonly AvailabilityPhase AUTHOK = (AvailabilityPhase)new AvailabilityPhase().Init("AUTHOK", 3);

		private static readonly AvailabilityPhase[] values_ = { PREKEX, PROPOSAL, NEWKEYS, AUTHOK };

		public static AvailabilityPhase[] Values() {
			return (AvailabilityPhase[])values_.Clone();
		}

		public static AvailabilityPhase ValueOf(string name) {
			return (AvailabilityPhase)Sharpen.Enum.ValueOf(typeof(AvailabilityPhase), name);
		}
	}

	/*
	 * @param  session     The {@link Session} about to execute KEX
	 * @param  phase       The {@link AvailabilityPhase} hint as to why the query is being made
	 * @return             {@code true} whether to KEX extensions are supported/allowed for the session
	 * @throws IOException If failed to process the request
	 */
	bool IsKexExtensionsAvailable(Session session, KexExtensionHandler.AvailabilityPhase phase) {
		return true;
	}

	/*
	 * Invoked when a peer is ready to send the KEX options proposal or has received such a proposal. <B>Note:</B> this
	 * method is called during the negotiation phase even if {@code isKexExtensionsAvailable} returns {@code false} for
	 * the session.
	 *
	 * @param  session   The {@link Session} initiating or receiving the proposal
	 * @param  initiator {@code true} if the proposal is about to be sent, {@code false} if this is a proposal received
	 *                   from the peer.
	 * @param  proposal  The proposal contents - <B>Caveat emptor:</B> the proposal is <U>modifiable</U> i.e., the
	 *                   handler can modify it before being sent or before being processed (if incoming)
	 * @throws Exception If failed to handle the request
	 */
	void HandleKexInitProposal(Session session, bool initiator, Map<KexProposalOption, string> proposal) {
		// ignored
	}

	/*
	 * Invoked during the KEX negotiation phase to inform about option being negotiated. <B>Note:</B> this method is
	 * called during the negotiation phase even if {@code isKexExtensionsAvailable} returns {@code false} for the
	 * session.
	 *
	 * @param  session    The {@link Session} executing the negotiation
	 * @param  option     The negotiated {@link KexProposalOption}
	 * @param  nValue     The negotiated option value (may be {@code null}/empty).
	 * @param  c2sOptions The client proposals
	 * @param  cValue     The client-side value for the option (may be {@code null}/empty).
	 * @param  s2cOptions The server proposals
	 * @param  sValue     The server-side value for the option (may be {@code null}/empty).
	 * @throws Exception  If failed to handle the invocation
	 */
	void HandleKexExtensionNegotiation(Session session, KexProposalOption option, string nValue, Map<KexProposalOption, string> c2sOptions, string cValue, Map<KexProposalOption, string> s2cOptions, string sValue) {
		// do nothing
	}

	/*
	 * The phase at which {@code sendKexExtensions} is invoked
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class KexPhase : Sharpen.Enum {
		public static readonly KexPhase NEWKEYS = (KexPhase)new KexPhase().Init("NEWKEYS", 0);

		public static readonly KexPhase AUTHOK = (KexPhase)new KexPhase().Init("AUTHOK", 1);

		private static readonly KexPhase[] values_ = { NEWKEYS, AUTHOK };

		public static KexPhase[] Values() {
			return (KexPhase[])values_.Clone();
		}

		public static KexPhase ValueOf(string name) {
			return (KexPhase)Sharpen.Enum.ValueOf(typeof(KexPhase), name);
		}

		public static readonly Set<KexExtensionHandler.KexPhase> VALUES = Collections.UnmodifiableSet<KexExtensionHandler.KexPhase>(EnumSet.AllOf<KexExtensionHandler.KexPhase>(typeof(KexExtensionHandler.KexPhase)));
	}

	/*
	 * Invoked in order to allow the handler to send an {@code SSH_MSG_EXT_INFO} message. <B>Note:</B> this method is
	 * called only if {@code isKexExtensionsAvailable} returns {@code true} for the session.
	 *
	 * @param  session   The {@link Session}
	 * @param  phase     The phase at which the handler is invoked
	 * @throws Exception If failed to handle the invocation
	 * @see              <A HREF="https://tools.ietf.org/html/rfc8308#section-2.4">RFC-8308 - section 2.4</A>
	 */
	void SendKexExtensions(Session session, KexExtensionHandler.KexPhase phase) {
		// do nothing
	}

	/*
	 * Parses the {@code SSH_MSG_EXT_INFO} message. <B>Note:</B> this method is called regardless of whether
	 * {@code isKexExtensionsAvailable} returns {@code true} for the session.
	 *
	 * @param  session   The {@link Session} through which the message was received
	 * @param  buffer    The message buffer
	 * @return           {@code true} if message handled - if {@code false} then {@code SSH_MSG_UNIMPLEMENTED} will be
	 *                   generated
	 * @throws Exception If failed to handle the message
	 * @see              <A HREF="https://tools.ietf.org/html/rfc8308#section-2.3">RFC-8308 - section 2.3</A>
	 * @see              #handleKexExtensionRequest(Session, int, int, String, byte[])
	 */
	bool HandleKexExtensionsMessage(Session session, Buffer buffer) {
		int count = buffer.GetInt();
		for (int index = 0; index < count; index++) {
			string name = buffer.GetString();
			byte[] data = buffer.GetBytes();
			if (!HandleKexExtensionRequest(session, index, count, name, data)) {
				break;
			}
		}
		return true;
	}

	/*
	 * Parses the {@code SSH_MSG_NEWCOMPRESS} message. <B>Note:</B> this method is called regardless of whether
	 * {@code isKexExtensionsAvailable} returns {@code true} for the session.
	 *
	 * @param  session   The {@link Session} through which the message was received
	 * @param  buffer    The message buffer
	 * @return           {@code true} if message handled - if {@code false} then {@code SSH_MSG_UNIMPLEMENTED} will be
	 *                   generated
	 * @throws Exception If failed to handle the message
	 * @see              <A HREF="https://tools.ietf.org/html/rfc8308#section-3.2">RFC-8308 - section 3.2</A>
	 */
	bool HandleKexCompressionMessage(Session session, Buffer buffer) {
		return true;
	}

	/*
	 * Invoked by {@link #handleKexExtensionsMessage(Session, Buffer)} in order to handle a specific extension.
	 *
	 * @param  session   The {@link Session} through which the message was received
	 * @param  index     The 0-based extension index
	 * @param  count     The total extensions in the message
	 * @param  name      The extension name
	 * @param  data      The extension data
	 * @return           {@code true} whether to proceed to the next extension or stop processing the rest
	 * @throws Exception If failed to handle the extension
	 */
	bool HandleKexExtensionRequest(Session session, int index, int count, string name, byte[] data) {
		return true;
	}
}
