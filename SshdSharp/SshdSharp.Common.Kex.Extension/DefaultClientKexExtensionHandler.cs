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
using HostBoundPubkeyAuthentication = SshdSharp.Common.Kex.Extension.Parser.HostBoundPubkeyAuthentication;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using ISession = SshdSharp.Common.Session.ISession;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ServerSignatureAlgorithms = SshdSharp.Common.Kex.Extension.Parser.ServerSignatureAlgorithms;

/// <summary>
/// Detects if the server sends a
/// &quot;server-sig-algs&quot; and updates the client
/// session by adding the &quot;rsa-sha2-256/512&quot; signature
/// factories (if not already added).
/// </summary>
public class DefaultClientKexExtensionHandler : AbstractLoggingBean, IKexExtensionHandler {
	/// <summary>Default singleton instance.</summary>
	[Sharpen.JavaName("INSTANCE")] public static readonly DefaultClientKexExtensionHandler Instance = new DefaultClientKexExtensionHandler();

	/// <summary>
	/// Session <see cref="IAttributeRepository.AttributeKey{T}"/> storing the algorithms announced by the server as known.
	/// </summary>
	[Sharpen.JavaName("SERVER_ALGORITHMS")] public static readonly IAttributeRepository.AttributeKey<Set<string>> ServerAlgorithms = new IAttributeRepository.AttributeKey<Set<string>>();

	/// <summary>
	/// Session <see cref="IAttributeRepository.AttributeKey{T}"/> storing the version if the server supports host-bound public key authentication.
	/// </summary>
	[Sharpen.JavaName("HOSTBOUND_AUTHENTICATION")] public static readonly IAttributeRepository.AttributeKey<int?> HostboundAuthentication = new IAttributeRepository.AttributeKey<int?>();

	public DefaultClientKexExtensionHandler() {
	}

	public virtual bool IsKexExtensionsAvailable(ISession session, IKexExtensionHandler.AvailabilityPhase phase) {
		return !IKexExtensionHandler.AvailabilityPhase.Prekex.Equals(phase);
	}

	public virtual bool HandleKexExtensionRequest(ISession session, int index, int count, string name, byte[] data) {
		if (ServerSignatureAlgorithms.NAME.Equals(name)) {
			HandleServerSignatureAlgorithms(session, ((IKexExtensionParser<List<string>>)ServerSignatureAlgorithms.Instance).ParseExtension(data));
		}
		else if (HostBoundPubkeyAuthentication.NAME.Equals(name)) {
			int? version = ((IKexExtensionParser<int?>)HostBoundPubkeyAuthentication.Instance).ParseExtension(data);
			if (version == null) {
				if (log.IsDebugEnabled()) {
					log.Debug("handleKexExtensionRequest({}) : ignoring unknown {} extension", session, HostBoundPubkeyAuthentication.NAME);
				}
			}
			else if (version.IntValue() != 0) {
				if (log.IsDebugEnabled()) {
					log.Debug("handleKexExtensionRequest({}) : ignoring unknown {} version {}", session, HostBoundPubkeyAuthentication.NAME, version);
				}
			}
			else {
				session.SetAttribute<int?>(HostboundAuthentication, version);
			}
		}
		return true;
	}

	/// <summary>
	/// Perform updates after a server-sig-algs extension has been received. The set of algorithms announced by the
	/// server is set as attribute <see cref="DefaultClientKexExtensionHandler.ServerAlgorithms"/> of the <c>session</c>.
	/// </summary>
	/// <param name="session">the message was received for</param>
	/// <param name="serverAlgorithms">signature algorithm names announced by the server</param>
	protected internal virtual void HandleServerSignatureAlgorithms(ISession session, Collection<string> serverAlgorithms) {
		if (log.IsDebugEnabled()) {
			log.Debug("handleServerSignatureAlgorithms({}): {}", session, serverAlgorithms);
		}
		// Client determines order; server says what it supports. Re-order such that supported ones are
		// at the front, in client order, followed by unsupported ones, also in client order.
		if (serverAlgorithms != null && !serverAlgorithms.IsEmpty()) {
			List<global::SshdSharp.Common.INamedFactory<ISignature>> clientAlgorithms = new ArrayList<global::SshdSharp.Common.INamedFactory<ISignature>>(session.SignatureFactories);
			if (log.IsDebugEnabled()) {
				log.Debug("handleServerSignatureAlgorithms({}): PubkeyAcceptedAlgorithms before: {}", session, clientAlgorithms);
			}
			List<global::SshdSharp.Common.INamedFactory<ISignature>> unknown = new ArrayList<global::SshdSharp.Common.INamedFactory<ISignature>>();
			Set<string> known = new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER);
			known.AddAll(serverAlgorithms);
			for (Iterator<global::SshdSharp.Common.INamedFactory<ISignature>> i = clientAlgorithms.Iterator(); i.HasNext(); ) {
				global::SshdSharp.Common.INamedFactory<ISignature> algo = i.Next();
				if (!known.Contains(algo.Name)) {
					unknown.Add(algo);
					i.Remove();
				}
			}
			// Re-add the unknown ones at the end. Per RFC 8308, some servers may not announce _all_ their
			// supported algorithms, and a client may use unknown algorithms.
			clientAlgorithms.AddAll(unknown);
			if (log.IsDebugEnabled()) {
				log.Debug("handleServerSignatureAlgorithms({}): PubkeyAcceptedAlgorithms after: {}", session, clientAlgorithms);
			}
			session.SetAttribute<Set<string>>(ServerAlgorithms, known);
			session.SetSignatureFactories(clientAlgorithms);
		}
	}
}
