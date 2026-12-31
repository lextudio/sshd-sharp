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
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAttributeStore = SshdSharp.Common.IAttributeStore;
using ICipherInformation = SshdSharp.Common.Cipher.ICipherInformation;
using ICloseable = SshdSharp.Common.ICloseable;
using ICompressionInformation = SshdSharp.Common.Compression.ICompressionInformation;
using IConnectionEndpointsIndicator = SshdSharp.Common.Util.Net.IConnectionEndpointsIndicator;
using IMacInformation = SshdSharp.Common.Mac.IMacInformation;
using IUsernameHolder = SshdSharp.Common.Auth.IUsernameHolder;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>A &quot;succinct&quot; summary of the most important attributes of an SSH session</summary>
[Sharpen.JavaName("SessionContext")]
public interface ISessionContext : IConnectionEndpointsIndicator, IUsernameHolder, ISessionHeartbeatController, IAttributeStore, ICloseable {
	/// <summary>Default prefix expected for the client / server identification string</summary>
	[Sharpen.JavaName("DEFAULT_SSH_VERSION_PREFIX")] public const string DefaultSshVersionPrefix = "SSH-2.0-";

	/// <summary>Backward compatible special prefix</summary>
	[Sharpen.JavaName("FALLBACK_SSH_VERSION_PREFIX")] public const string FallbackSshVersionPrefix = "SSH-1.99-";

	/// <summary>
	/// Maximum number of characters for any single line sent as part of the initial handshake - according to
	/// RFC 4253 - section 4.2:
	/// </summary>
	/// <remarks>
	/// <c>
	///      The maximum length of the string is 255 characters,
	///      including the Carriage Return and Line Feed.
	/// </c>
	/// </remarks>
	[Sharpen.JavaName("MAX_VERSION_LINE_LENGTH")] public const int MaxVersionLineLength = 256;

	/// <summary>A clone of the established session identifier - <c>null</c> if not yet established</summary>
	/// <value>A clone of the established session identifier - <c>null</c> if not yet established</value>
	byte[] SessionId { get; }

	/// <summary>
	/// Quick indication if this is a server or client session (instead of having to ask <c>instanceof</c>).
	/// </summary>
	/// <value><c>true</c> if this is a server session</value>
	bool IsServerSession { get; }

	/// <summary>Retrieve the client version for this session.</summary>
	/// <value>the client version - may be <c>null</c>/empty if versions not yet exchanged</value>
	string ClientVersion { get; }

	/// <summary>
	/// An un-modifiable map of the latest KEX client proposal options May be empty if KEX not yet
	///         completed or re-keying in progress
	/// </summary>
	/// <value>
	/// An un-modifiable map of the latest KEX client proposal options May be empty if KEX not yet
	///         completed or re-keying in progress
	/// </value>
	/// <seealso cref="ISessionContext.KexState"/>
	Map<KexProposalOption, string> ClientKexProposals { get; }

	/// <summary>Retrieve the server version for this session.</summary>
	/// <value>the server version - may be <c>null</c>/empty if versions not yet exchanged</value>
	string ServerVersion { get; }

	/// <summary>
	/// An un-modifiable map of the latest KEX client proposal options. May be empty if KEX not yet
	///         completed or re-keying in progress
	/// </summary>
	/// <value>
	/// An un-modifiable map of the latest KEX client proposal options. May be empty if KEX not yet
	///         completed or re-keying in progress
	/// </value>
	/// <seealso cref="ISessionContext.KexState"/>
	Map<KexProposalOption, string> ServerKexProposals { get; }

	global::SshdSharp.Common.Kex.KexState KexState { get; }

	Map<KexProposalOption, string> KexNegotiationResult { get; }

	/// <summary>Retrieve one of the negotiated values during the KEX stage</summary>
	/// <param name="paramType">The request <see cref="KexProposalOption"/> value - ignored if <c>null</c></param>
	/// <returns>The negotiated parameter value - <c>null</c> if invalid parameter or no negotiated value.</returns>
	/// <seealso cref="ISessionContext.KexState"/>
	string GetNegotiatedKexParameter(KexProposalOption paramType);

	/// <summary>Retrieves current cipher information - Note: may change if key re-exchange executed</summary>
	/// <param name="incoming">If <c>true</c> then the cipher for the incoming data, otherwise for the outgoing data</param>
	/// <returns>The <see cref="ICipherInformation"/> - or <c>null</c> if not negotiated yet.</returns>
	ICipherInformation GetCipherInformation(bool incoming);

	/// <summary>Retrieves current compression information - Note: may change if key re-exchange executed</summary>
	/// <param name="incoming">If <c>true</c> then the compression for the incoming data, otherwise for the outgoing data</param>
	/// <returns>The <see cref="ICompressionInformation"/> - or <c>null</c> if not negotiated yet.</returns>
	ICompressionInformation GetCompressionInformation(bool incoming);

	/// <summary>Retrieves current MAC information - Note: may change if key re-exchange executed</summary>
	/// <param name="incoming">If <c>true</c> then the MAC for the incoming data, otherwise for the outgoing data</param>
	/// <returns>The <see cref="IMacInformation"/> - or <c>null</c> if not negotiated yet.</returns>
	IMacInformation GetMacInformation(bool incoming);

	/// <summary><c>true</c> if session has successfully completed the authentication phase</summary>
	/// <value><c>true</c> if session has successfully completed the authentication phase</value>
	bool IsAuthenticated { get; }

	/// <param name="version">The reported client/server version</param>
	/// <returns>
	/// <c>true</c> if version not empty and starts with either <c>#DEFAULT_SSH_VERSION_PREFIX</c> or
	///                 <c>#FALLBACK_SSH_VERSION_PREFIX</c>
	/// </returns>
	public static bool IsValidVersionPrefix(string version) {
		return GenericUtils.IsNotEmpty(Strings.Chars(version)) && (version.StartsWithOrdinal(ISessionContext.DefaultSshVersionPrefix) || version.StartsWithOrdinal(ISessionContext.FallbackSshVersionPrefix));
	}

	/// <param name="session">The <see cref="ISessionContext"/> to be examined</param>
	/// <returns>
	/// <c>true</c> if the context is not <c>null</c> and the ciphers have been established to anything
	///                 other than &quot;none&quot;.
	/// </returns>
	/// <seealso cref="ISessionContext.GetNegotiatedKexParameter"/>
	/// <seealso cref="KexProposalOption.CipherProposals"/>
	public static bool IsSecureSessionTransport(ISessionContext session) {
		if (session == null) {
			return false;
		}
		foreach (KexProposalOption opt in KexProposalOption.CipherProposals) {
			string value = session.GetNegotiatedKexParameter(opt);
			if (GenericUtils.IsEmpty(Strings.Chars(value)) || BuiltinCiphers.Constants.None.EqualsIgnoreCase(value)) {
				return false;
			}
		}
		return true;
	}

	/// <param name="session">The <see cref="ISessionContext"/> to be examined</param>
	/// <returns>
	/// <c>true</c> if the context is not <c>null</c> and the MAC(s) used to verify packet integrity
	///                 have been established.
	/// </returns>
	/// <seealso cref="ISessionContext.GetNegotiatedKexParameter"/>
	/// <seealso cref="KexProposalOption.MacProposals"/>
	public static bool IsDataIntegrityTransport(ISessionContext session) {
		if (session == null) {
			return false;
		}
		foreach (KexProposalOption opt in KexProposalOption.MacProposals) {
			string value = session.GetNegotiatedKexParameter(opt);
			if (GenericUtils.IsEmpty(Strings.Chars(value))) {
				return false;
			}
		}
		return true;
	}

	public static bool IsValidSessionPayloadSize(long value) {
		return (value >= 0L) && (value < (Integer.MAX_VALUE - SshConstants.SshPacketHeaderLen - 8));
	}

	public static long ValidateSessionPayloadSize(long value, string format) {
		ValidateUtils.CheckTrue(ISessionContext.IsValidSessionPayloadSize(value), format, value);
		return value;
	}
}
