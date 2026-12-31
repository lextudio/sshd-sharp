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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using ISession = SshdSharp.Common.Session.ISession;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using ServerSignatureAlgorithms = SshdSharp.Common.Kex.Extension.Parser.ServerSignatureAlgorithms;

/// <summary>
/// A basic default implementation of a server-side <see cref="IKexExtensionHandler"/> handling the
/// <see cref="ServerSignatureAlgorithms"/> KEX extension.
/// </summary>
/// <seealso href="https://tools.ietf.org/html/rfc8308"/>
public class DefaultServerKexExtensionHandler : AbstractLoggingBean, IKexExtensionHandler {
	/// <summary>Default singleton instance.</summary>
	[Sharpen.JavaName("INSTANCE")] public static readonly DefaultServerKexExtensionHandler Instance = new DefaultServerKexExtensionHandler();

	/// <summary>
	/// Session <see cref="IAttributeRepository.AttributeKey{T}"/> storing whether the client requested to get the EXT_INFO message. Possible values
	/// are:
	/// </summary>
	/// <remarks>
	/// <c>null</c>
	/// Unknown. We have not yet received the client's KEX proposal. Do not send the message.
	/// <c>Boolean.TRUE</c>
	/// We have received the client's KEX proposal, and the client has requested to get the EXT_INFO message.
	/// <c>Boolean.FALSE</c>
	/// We have received the client's KEX proposal, and the client did not request to get the EXT_INFO message. Do
	/// not send the message.
	/// </remarks>
	[Sharpen.JavaName("CLIENT_REQUESTED_EXT_INFO")] public static readonly IAttributeRepository.AttributeKey<bool?> ClientRequestedExtInfo = new IAttributeRepository.AttributeKey<bool?>();

	/// <summary>
	/// Session <see cref="IAttributeRepository.AttributeKey{T}"/> storing whether the server sent an EXT_INFO message at <see cref="IKexExtensionHandler.KexPhase.Newkeys"/>. A
	/// server is supposed to send the message at that point only on the very first NEWKEYS message. Possible values are:
	/// </summary>
	/// <remarks>
	/// <c>null</c> or <c>Boolean.FALSE</c>
	/// The EXT_INFO message at <see cref="IKexExtensionHandler.KexPhase.Newkeys"/> was not done yet.
	/// <c>Boolean.TRUE</c>
	/// The EXT_INFO message at <see cref="IKexExtensionHandler.KexPhase.Newkeys"/> was done.
	/// </remarks>
	[Sharpen.JavaName("EXT_INFO_SENT_AT_NEWKEYS")] public static readonly IAttributeRepository.AttributeKey<bool?> ExtInfoSentAtNewkeys = new IAttributeRepository.AttributeKey<bool?>();

	public DefaultServerKexExtensionHandler() {
	}

	public virtual void HandleKexInitProposal(ISession session, bool initiator, Map<KexProposalOption, string> proposal) {
		if (!initiator) {
			if (session.GetAttribute<bool?>(ClientRequestedExtInfo) == null) {
				// Only the first time, not on re-KEX
				string algorithms = proposal.Get(KexProposalOption.Algorithms);
				bool clientWantsExtInfo = Arrays.AsList<string>(GenericUtils.Split(algorithms, ',')).Contains(KexExtensions.ClientKexExtension);
				session.SetAttribute<bool?>(ClientRequestedExtInfo, clientWantsExtInfo);
				if (clientWantsExtInfo && log.IsTraceEnabled()) {
					log.Trace("handleKexInitProposal({}): got ext-info-c from client", session);
				}
			}
		}
	}

	public virtual void SendKexExtensions(ISession session, IKexExtensionHandler.KexPhase phase) {
		if (phase == IKexExtensionHandler.KexPhase.Newkeys) {
			bool? alreadySent = session.GetAttribute<bool?>(ExtInfoSentAtNewkeys);
			if ((alreadySent != null) && alreadySent.BooleanValue()) {
				// It's not the first NEWKEYS.
				return;
			}
			session.SetAttribute<bool?>(ExtInfoSentAtNewkeys, Boolean.TRUE);
		}
		bool? doExtInfo = session.GetAttribute<bool?>(ClientRequestedExtInfo);
		if ((doExtInfo == null) || !doExtInfo.BooleanValue()) {
			if (log.IsTraceEnabled()) {
				log.Trace("sendKexExtensions({})[{}]: client did not send ext-info-c; skipping sending SSH_MSG_EXT_INFO", session, phase);
			}
			return;
		}
		Map<string, object> extensions = new LinkedHashMap<string, object>();
		CollectExtensions(session, phase, new BiConsumerLambda<string, object>((arg0, arg1) => extensions.Put(arg0, arg1)));
		if (!extensions.IsEmpty()) {
			Buffer buffer = session.CreateBuffer(KexExtensions.SshMsgExtInfo);
			KexExtensions.PutExtensions(extensions.EntrySet(), buffer);
			if (log.IsDebugEnabled()) {
				log.Debug("sendKexExtensions({})[{}]: sending SSH_MSG_EXT_INFO with {} info records", session, phase, extensions.Size());
			}
			// We must send the SSH_MSG_EXT_INFO as the next packet following our SSH_MSG_NEWKEYS message, which we just
			// sent. RFC 8308 recommends that "the server sends its SSH_MSG_EXT_INFO not only as the next packet after
			// SSH_MSG_NEWKEYS, but without delay". Note that the message will never be queued since it has low command
			// ID; SSH_MSG_EXT_INFO is 7.
			session.WritePacket(buffer);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug("sendKexExtensions({})[{}]: no extension info; skipping sending SSH_MSG_EXT_INFO", session, phase);
		}
	}

	/// <summary>
	/// Collects extension info records, handing them off to the given <c>marshaller</c> for writing into an
	/// <see cref="KexExtensions.SshMsgExtInfo"/> message.
	/// </summary>
	/// <param name="session"><see cref="ISession"/> to send the KEX extension information for</param>
	/// <param name="phase"><see cref="IKexExtensionHandler.KexPhase"/> of the SSH protocol</param>
	/// <param name="marshaller"><c>BiConsumer</c> writing the extensions into an SSH message</param>
	/// <remarks>
	/// This default implementation marshals a <see cref="ServerSignatureAlgorithms"/> extension if the <c>phase</c> is
	/// <see cref="IKexExtensionHandler.KexPhase.Newkeys"/>.
	/// </remarks>
	public virtual void CollectExtensions(ISession session, IKexExtensionHandler.KexPhase phase, BiConsumer<string, object> marshaller) {
		if (phase == IKexExtensionHandler.KexPhase.Newkeys) {
			Collection<string> algorithms = session.SignatureFactoriesNames;
			if (!GenericUtils.IsEmpty(algorithms)) {
				marshaller.Accept(ServerSignatureAlgorithms.NAME, algorithms);
				if (log.IsDebugEnabled()) {
					log.Debug("collectExtensions({})[{}]: extension info {}: {}", session, phase, ServerSignatureAlgorithms.NAME, Strings.Join(",", algorithms));
				}
			}
			else if (log.IsWarnEnabled()) {
				log.Warn("collectExtensions({})[{}]: extension info {} has no algorithms; skipping", session, phase, ServerSignatureAlgorithms.NAME);
			}
		}
	}
}
