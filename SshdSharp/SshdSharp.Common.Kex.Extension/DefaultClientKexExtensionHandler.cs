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
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using HostBoundPubkeyAuthentication = SshdSharp.Common.Kex.Extension.Parser.HostBoundPubkeyAuthentication;
using ServerSignatureAlgorithms = SshdSharp.Common.Kex.Extension.Parser.ServerSignatureAlgorithms;
using Session = SshdSharp.Common.Session.Session;
using Signature = SshdSharp.Common.Signature.Signature;

/*
 * Detects if the server sends a
 * <A HREF="https://tools.ietf.org/html/rfc8308#section-3.1">&quot;server-sig-algs&quot;</A> and updates the client
 * session by adding the <A HREF="https://tools.ietf.org/html/rfc8332">&quot;rsa-sha2-256/512&quot;</A> signature
 * factories (if not already added).
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultClientKexExtensionHandler : AbstractLoggingBean, KexExtensionHandler {
	/* Default singleton instance. */
	public static readonly DefaultClientKexExtensionHandler INSTANCE = new DefaultClientKexExtensionHandler();

	/*
	 * Session {@link AttributeKey} storing the algorithms announced by the server as known.
	 */
	public static readonly AttributeRepository.AttributeKey<Set<string>> SERVER_ALGORITHMS = new AttributeRepository.AttributeKey<Set<string>>();

	/*
	 * Session {@link AttributeKey} storing the version if the server supports host-bound public key authentication.
	 */
	public static readonly AttributeRepository.AttributeKey<int?> HOSTBOUND_AUTHENTICATION = new AttributeRepository.AttributeKey<int?>();

	public DefaultClientKexExtensionHandler() {
	}

	public virtual bool IsKexExtensionsAvailable(Session session, KexExtensionHandler.AvailabilityPhase phase) {
		return !KexExtensionHandler.AvailabilityPhase.PREKEX.Equals(phase);
	}

	public virtual bool HandleKexExtensionRequest(Session session, int index, int count, string name, byte[] data) {
		if (ServerSignatureAlgorithms.NAME.Equals(name)) {
			HandleServerSignatureAlgorithms(session, ((KexExtensionParser<List<string>>)ServerSignatureAlgorithms.INSTANCE).ParseExtension(data));
		}
		else if (HostBoundPubkeyAuthentication.NAME.Equals(name)) {
			int? version = ((KexExtensionParser<int?>)HostBoundPubkeyAuthentication.INSTANCE).ParseExtension(data);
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
				session.SetAttribute<int?>(HOSTBOUND_AUTHENTICATION, version);
			}
		}
		return true;
	}

	/*
	 * Perform updates after a server-sig-algs extension has been received. The set of algorithms announced by the
	 * server is set as attribute {@link #SERVER_ALGORITHMS} of the {@code session}.
	 *
	 * @param session          the message was received for
	 * @param serverAlgorithms signature algorithm names announced by the server
	 */
	protected internal virtual void HandleServerSignatureAlgorithms(Session session, Collection<string> serverAlgorithms) {
		if (log.IsDebugEnabled()) {
			log.Debug("handleServerSignatureAlgorithms({}): {}", session, serverAlgorithms);
		}
		// Client determines order; server says what it supports. Re-order such that supported ones are
		// at the front, in client order, followed by unsupported ones, also in client order.
		if (serverAlgorithms != null && !serverAlgorithms.IsEmpty()) {
			List<global::SshdSharp.Common.NamedFactory<Signature>> clientAlgorithms = new ArrayList<global::SshdSharp.Common.NamedFactory<Signature>>(session.GetSignatureFactories());
			if (log.IsDebugEnabled()) {
				log.Debug("handleServerSignatureAlgorithms({}): PubkeyAcceptedAlgorithms before: {}", session, clientAlgorithms);
			}
			List<global::SshdSharp.Common.NamedFactory<Signature>> unknown = new ArrayList<global::SshdSharp.Common.NamedFactory<Signature>>();
			Set<string> known = new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER);
			known.AddAll(serverAlgorithms);
			for (Iterator<global::SshdSharp.Common.NamedFactory<Signature>> i = clientAlgorithms.Iterator(); i.HasNext(); ) {
				global::SshdSharp.Common.NamedFactory<Signature> algo = i.Next();
				if (!known.Contains(algo.GetName())) {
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
			session.SetAttribute<Set<string>>(SERVER_ALGORITHMS, known);
			session.SetSignatureFactories(clientAlgorithms);
		}
	}
}
