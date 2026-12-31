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
using ISession = SshdSharp.Common.Session.ISession;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;

/// <summary>Used to support RFC 8308</summary>
[Sharpen.JavaName("KexExtensionHandler")]
public interface IKexExtensionHandler {
	/// <summary>Provides a hint as to the context in which <c>isKexExtensionsAvailable</c> is invoked</summary>
	public class AvailabilityPhase : Sharpen.Enum {
		/// <summary>
		/// Decide whether to delay sending the KEX-INIT message until the peer one has been received. Note:
		/// currently invoked only by client sessions, but code should not rely on this implicit assumption.
		/// </summary>
		[Sharpen.JavaName("PREKEX")] public static readonly AvailabilityPhase Prekex = (AvailabilityPhase)new AvailabilityPhase().Init("PREKEX", 0);

		/// <summary>
		/// About to create the KEX-INIT proposal - should this session declare it support the KEX negotiation extension
		/// mechanism or not.
		/// </summary>
		[Sharpen.JavaName("PROPOSAL")] public static readonly AvailabilityPhase Proposal = (AvailabilityPhase)new AvailabilityPhase().Init("PROPOSAL", 1);

		/// <summary>About to send the <c>SSH_MSG_NEWKEYS</c> message</summary>
		[Sharpen.JavaName("NEWKEYS")] public static readonly AvailabilityPhase Newkeys = (AvailabilityPhase)new AvailabilityPhase().Init("NEWKEYS", 2);

		/// <summary>
		/// About to send <c>SSH_MSG_USERAUTH_SUCCESS</c> message. Note: currently invoked only by server
		/// sessions, but code should not rely on this implicit assumption.
		/// </summary>
		[Sharpen.JavaName("AUTHOK")] public static readonly AvailabilityPhase Authok = (AvailabilityPhase)new AvailabilityPhase().Init("AUTHOK", 3);

		private static readonly AvailabilityPhase[] values_ = { Prekex, Proposal, Newkeys, Authok };

		public static AvailabilityPhase[] Values() {
			return (AvailabilityPhase[])values_.Clone();
		}

		public static AvailabilityPhase ValueOf(string name) {
			return (AvailabilityPhase)Sharpen.Enum.ValueOf(typeof(AvailabilityPhase), name);
		}
	}

	/// <param name="session">The <see cref="ISession"/> about to execute KEX</param>
	/// <param name="phase">
	/// The <see cref="IKexExtensionHandler.AvailabilityPhase"/> hint as to why the query is being made
	/// </param>
	/// <returns><c>true</c> whether to KEX extensions are supported/allowed for the session</returns>
	/// <exception cref="System.IO.IOException">If failed to process the request</exception>
	bool IsKexExtensionsAvailable(ISession session, IKexExtensionHandler.AvailabilityPhase phase) {
		return true;
	}

	/// <summary>
	/// Invoked when a peer is ready to send the KEX options proposal or has received such a proposal. Note: this
	/// method is called during the negotiation phase even if <c>isKexExtensionsAvailable</c> returns <c>false</c> for
	/// the session.
	/// </summary>
	/// <param name="session">The <see cref="ISession"/> initiating or receiving the proposal</param>
	/// <param name="initiator">
	/// <c>true</c> if the proposal is about to be sent, <c>false</c> if this is a proposal received
	///                   from the peer.
	/// </param>
	/// <param name="proposal">
	/// The proposal contents - Caveat emptor: the proposal is modifiable i.e., the
	///                   handler can modify it before being sent or before being processed (if incoming)
	/// </param>
	/// <exception cref="System.Exception">If failed to handle the request</exception>
	void HandleKexInitProposal(ISession session, bool initiator, Map<KexProposalOption, string> proposal) {
		// ignored
	}

	/// <summary>
	/// Invoked during the KEX negotiation phase to inform about option being negotiated. Note: this method is
	/// called during the negotiation phase even if <c>isKexExtensionsAvailable</c> returns <c>false</c> for the
	/// session.
	/// </summary>
	/// <param name="session">The <see cref="ISession"/> executing the negotiation</param>
	/// <param name="option">The negotiated <see cref="KexProposalOption"/></param>
	/// <param name="nValue">The negotiated option value (may be <c>null</c>/empty).</param>
	/// <param name="c2sOptions">The client proposals</param>
	/// <param name="cValue">The client-side value for the option (may be <c>null</c>/empty).</param>
	/// <param name="s2cOptions">The server proposals</param>
	/// <param name="sValue">The server-side value for the option (may be <c>null</c>/empty).</param>
	/// <exception cref="System.Exception">If failed to handle the invocation</exception>
	void HandleKexExtensionNegotiation(ISession session, KexProposalOption option, string nValue, Map<KexProposalOption, string> c2sOptions, string cValue, Map<KexProposalOption, string> s2cOptions, string sValue) {
		// do nothing
	}

	/// <summary>The phase at which <c>sendKexExtensions</c> is invoked</summary>
	public class KexPhase : Sharpen.Enum {
		[Sharpen.JavaName("NEWKEYS")] public static readonly KexPhase Newkeys = (KexPhase)new KexPhase().Init("NEWKEYS", 0);

		[Sharpen.JavaName("AUTHOK")] public static readonly KexPhase Authok = (KexPhase)new KexPhase().Init("AUTHOK", 1);

		private static readonly KexPhase[] values_ = { Newkeys, Authok };

		public static KexPhase[] Values() {
			return (KexPhase[])values_.Clone();
		}

		public static KexPhase ValueOf(string name) {
			return (KexPhase)Sharpen.Enum.ValueOf(typeof(KexPhase), name);
		}

		public static readonly Set<IKexExtensionHandler.KexPhase> VALUES = Collections.UnmodifiableSet<IKexExtensionHandler.KexPhase>(EnumSet.AllOf<IKexExtensionHandler.KexPhase>(typeof(IKexExtensionHandler.KexPhase)));
	}

	/// <summary>
	/// Invoked in order to allow the handler to send an <c>SSH_MSG_EXT_INFO</c> message. Note: this method is
	/// called only if <c>isKexExtensionsAvailable</c> returns <c>true</c> for the session.
	/// </summary>
	/// <param name="session">The <see cref="ISession"/></param>
	/// <param name="phase">The phase at which the handler is invoked</param>
	/// <exception cref="System.Exception">If failed to handle the invocation</exception>
	void SendKexExtensions(ISession session, IKexExtensionHandler.KexPhase phase) {
		// do nothing
	}

	/// <summary>
	/// Parses the <c>SSH_MSG_EXT_INFO</c> message. Note: this method is called regardless of whether
	/// <c>isKexExtensionsAvailable</c> returns <c>true</c> for the session.
	/// </summary>
	/// <param name="session">The <see cref="ISession"/> through which the message was received</param>
	/// <param name="buffer">The message buffer</param>
	/// <returns>
	/// <c>true</c> if message handled - if <c>false</c> then <c>SSH_MSG_UNIMPLEMENTED</c> will be
	///                   generated
	/// </returns>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	/// <seealso cref="IKexExtensionHandler.HandleKexExtensionRequest"/>
	bool HandleKexExtensionsMessage(ISession session, Buffer buffer) {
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

	/// <summary>
	/// Parses the <c>SSH_MSG_NEWCOMPRESS</c> message. Note: this method is called regardless of whether
	/// <c>isKexExtensionsAvailable</c> returns <c>true</c> for the session.
	/// </summary>
	/// <param name="session">The <see cref="ISession"/> through which the message was received</param>
	/// <param name="buffer">The message buffer</param>
	/// <returns>
	/// <c>true</c> if message handled - if <c>false</c> then <c>SSH_MSG_UNIMPLEMENTED</c> will be
	///                   generated
	/// </returns>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	bool HandleKexCompressionMessage(ISession session, Buffer buffer) {
		return true;
	}

	/// <summary>
	/// Invoked by <see cref="IKexExtensionHandler.HandleKexExtensionsMessage"/> in order to handle a specific extension.
	/// </summary>
	/// <param name="session">The <see cref="ISession"/> through which the message was received</param>
	/// <param name="index">The 0-based extension index</param>
	/// <param name="count">The total extensions in the message</param>
	/// <param name="name">The extension name</param>
	/// <param name="data">The extension data</param>
	/// <returns><c>true</c> whether to proceed to the next extension or stop processing the rest</returns>
	/// <exception cref="System.Exception">If failed to handle the extension</exception>
	bool HandleKexExtensionRequest(ISession session, int index, int count, string name, byte[] data) {
		return true;
	}
}
