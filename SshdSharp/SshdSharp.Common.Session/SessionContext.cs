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
using AttributeStore = SshdSharp.Common.AttributeStore;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using CipherInformation = SshdSharp.Common.Cipher.CipherInformation;
using Closeable = SshdSharp.Common.Closeable;
using CompressionInformation = SshdSharp.Common.Compression.CompressionInformation;
using ConnectionEndpointsIndicator = SshdSharp.Common.Util.Net.ConnectionEndpointsIndicator;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using MacInformation = SshdSharp.Common.Mac.MacInformation;
using SshConstants = SshdSharp.Common.SshConstants;
using UsernameHolder = SshdSharp.Common.Auth.UsernameHolder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * A &quot;succinct&quot; summary of the most important attributes of an SSH session
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SessionContext : ConnectionEndpointsIndicator, UsernameHolder, SessionHeartbeatController, AttributeStore, Closeable {
	/*
	 * Default prefix expected for the client / server identification string
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4253#section-4.2">RFC 4253 - section 4.2</A>
	 */
	public const string DEFAULT_SSH_VERSION_PREFIX = "SSH-2.0-";

	/*
	 * Backward compatible special prefix
	 *
	 * @see <A HREF="https://tools.ietf.org/html/rfc4253#section-5">RFC 4253 - section 5</A>
	 */
	public const string FALLBACK_SSH_VERSION_PREFIX = "SSH-1.99-";

	/*
	 * Maximum number of characters for any single line sent as part of the initial handshake - according to
	 * <A HREF="https://tools.ietf.org/html/rfc4253#section-4.2">RFC 4253 - section 4.2</A>:</BR>
	 *
	 * <P>
	 * <CODE>
	 *      The maximum length of the string is 255 characters,
	 *      including the Carriage Return and Line Feed.
	 * </CODE>
	 * </P>
	 */
	public const int MAX_VERSION_LINE_LENGTH = 256;

	/*
	 * @return A <U>clone</U> of the established session identifier - {@code null} if not yet established
	 */
	byte[] SessionId { get; }

	/*
	 * Quick indication if this is a server or client session (instead of having to ask {@code instanceof}).
	 *
	 * @return {@code true} if this is a server session
	 */
	bool IsServerSession { get; }

	/*
	 * Retrieve the client version for this session.
	 *
	 * @return the client version - may be {@code null}/empty if versions not yet exchanged
	 */
	string ClientVersion { get; }

	/*
	 * @return An <U>un-modifiable</U> map of the latest KEX client proposal options May be empty if KEX not yet
	 *         completed or re-keying in progress
	 * @see    #getKexState()
	 */
	Map<KexProposalOption, string> ClientKexProposals { get; }

	/*
	 * Retrieve the server version for this session.
	 *
	 * @return the server version - may be {@code null}/empty if versions not yet exchanged
	 */
	string ServerVersion { get; }

	/*
	 * @return An <U>un-modifiable</U> map of the latest KEX client proposal options. May be empty if KEX not yet
	 *         completed or re-keying in progress
	 * @see    #getKexState()
	 */
	Map<KexProposalOption, string> ServerKexProposals { get; }

	global::SshdSharp.Common.Kex.KexState KexState { get; }

	Map<KexProposalOption, string> KexNegotiationResult { get; }

	/*
	 * Retrieve one of the negotiated values during the KEX stage
	 *
	 * @param  paramType The request {@link KexProposalOption} value - ignored if {@code null}
	 * @return           The negotiated parameter value - {@code null} if invalid parameter or no negotiated value.
	 * @see              #getKexState()
	 */
	string GetNegotiatedKexParameter(KexProposalOption paramType);

	/*
	 * Retrieves current cipher information - <B>Note:</B> may change if key re-exchange executed
	 *
	 * @param  incoming If {@code true} then the cipher for the incoming data, otherwise for the outgoing data
	 * @return          The {@link CipherInformation} - or {@code null} if not negotiated yet.
	 */
	CipherInformation GetCipherInformation(bool incoming);

	/*
	 * Retrieves current compression information - <B>Note:</B> may change if key re-exchange executed
	 *
	 * @param  incoming If {@code true} then the compression for the incoming data, otherwise for the outgoing data
	 * @return          The {@link CompressionInformation} - or {@code null} if not negotiated yet.
	 */
	CompressionInformation GetCompressionInformation(bool incoming);

	/*
	 * Retrieves current MAC information - <B>Note:</B> may change if key re-exchange executed
	 *
	 * @param  incoming If {@code true} then the MAC for the incoming data, otherwise for the outgoing data
	 * @return          The {@link MacInformation} - or {@code null} if not negotiated yet.
	 */
	MacInformation GetMacInformation(bool incoming);

	/*
	 * @return {@code true} if session has successfully completed the authentication phase
	 */
	bool IsAuthenticated { get; }

	/*
	 * @param  version The reported client/server version
	 * @return         {@code true} if version not empty and starts with either {@value #DEFAULT_SSH_VERSION_PREFIX} or
	 *                 {@value #FALLBACK_SSH_VERSION_PREFIX}
	 */
	public static bool IsValidVersionPrefix(string version) {
		return GenericUtils.IsNotEmpty(Strings.Chars(version)) && (version.StartsWithOrdinal(SessionContext.DEFAULT_SSH_VERSION_PREFIX) || version.StartsWithOrdinal(SessionContext.FALLBACK_SSH_VERSION_PREFIX));
	}

	/*
	 * @param  session The {@link SessionContext} to be examined
	 * @return         {@code true} if the context is not {@code null} and the ciphers have been established to anything
	 *                 other than &quot;none&quot;.
	 * @see            #getNegotiatedKexParameter(KexProposalOption) getNegotiatedKexParameter
	 * @see            KexProposalOption#CIPHER_PROPOSALS CIPHER_PROPOSALS
	 */
	public static bool IsSecureSessionTransport(SessionContext session) {
		if (session == null) {
			return false;
		}
		foreach (KexProposalOption opt in KexProposalOption.CIPHER_PROPOSALS) {
			string value = session.GetNegotiatedKexParameter(opt);
			if (GenericUtils.IsEmpty(Strings.Chars(value)) || BuiltinCiphers.Constants.NONE.EqualsIgnoreCase(value)) {
				return false;
			}
		}
		return true;
	}

	/*
	 * @param  session The {@link SessionContext} to be examined
	 * @return         {@code true} if the context is not {@code null} and the MAC(s) used to verify packet integrity
	 *                 have been established.
	 * @see            #getNegotiatedKexParameter(KexProposalOption) getNegotiatedKexParameter
	 * @see            KexProposalOption#MAC_PROPOSALS MAC_PROPOSALS
	 */
	public static bool IsDataIntegrityTransport(SessionContext session) {
		if (session == null) {
			return false;
		}
		foreach (KexProposalOption opt in KexProposalOption.MAC_PROPOSALS) {
			string value = session.GetNegotiatedKexParameter(opt);
			if (GenericUtils.IsEmpty(Strings.Chars(value))) {
				return false;
			}
		}
		return true;
	}

	public static bool IsValidSessionPayloadSize(long value) {
		return (value >= 0L) && (value < (Integer.MAX_VALUE - SshConstants.SSH_PACKET_HEADER_LEN - 8));
	}

	public static long ValidateSessionPayloadSize(long value, string format) {
		ValidateUtils.CheckTrue(SessionContext.IsValidSessionPayloadSize(value), format, value);
		return value;
	}
}
