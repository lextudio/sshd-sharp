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
namespace SshdSharp.Common;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISession = SshdSharp.Common.Session.ISession;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;

/// <summary>This interface defines constants for the SSH protocol.</summary>
public sealed class SshConstants {
	[Sharpen.JavaName("DEFAULT_PORT")] public const int DefaultPort = 22;

	/// <summary>Converts non-positive port value to <c>#DEFAULT_PORT</c></summary>
	[Sharpen.JavaName("TO_EFFECTIVE_PORT")] public static readonly IntUnaryOperator ToEffectivePort = new IntUnaryOperatorLambda((port) => (port > 0) ? port : DefaultPort);

	//
	// SSH message identifiers
	//
	[Sharpen.JavaName("SSH_MSG_DISCONNECT")] public const byte SshMsgDisconnect = 1;

	[Sharpen.JavaName("SSH_MSG_IGNORE")] public const byte SshMsgIgnore = 2;

	[Sharpen.JavaName("SSH_MSG_UNIMPLEMENTED")] public const byte SshMsgUnimplemented = 3;

	[Sharpen.JavaName("SSH_MSG_DEBUG")] public const byte SshMsgDebug = 4;

	[Sharpen.JavaName("SSH_MSG_SERVICE_REQUEST")] public const byte SshMsgServiceRequest = 5;

	[Sharpen.JavaName("SSH_MSG_SERVICE_ACCEPT")] public const byte SshMsgServiceAccept = 6;

	[Sharpen.JavaName("SSH_MSG_KEXINIT")] public const byte SshMsgKexinit = 20;

	[Sharpen.JavaName("MSG_KEX_COOKIE_SIZE")] public const int MsgKexCookieSize = 16;

	[Sharpen.JavaName("SSH_MSG_NEWKEYS")] public const byte SshMsgNewkeys = 21;

	[Sharpen.JavaName("SSH_MSG_KEX_FIRST")] public const byte SshMsgKexFirst = 30;

	[Sharpen.JavaName("SSH_MSG_KEX_LAST")] public const byte SshMsgKexLast = 49;

	[Sharpen.JavaName("SSH_MSG_KEXDH_INIT")] public const byte SshMsgKexdhInit = 30;

	[Sharpen.JavaName("SSH_MSG_KEXDH_REPLY")] public const byte SshMsgKexdhReply = 31;

	[Sharpen.JavaName("SSH_MSG_KEX_DH_GEX_REQUEST_OLD")] public const byte SshMsgKexDhGexRequestOld = 30;

	[Sharpen.JavaName("SSH_MSG_KEX_DH_GEX_GROUP")] public const byte SshMsgKexDhGexGroup = 31;

	[Sharpen.JavaName("SSH_MSG_KEX_DH_GEX_INIT")] public const byte SshMsgKexDhGexInit = 32;

	[Sharpen.JavaName("SSH_MSG_KEX_DH_GEX_REPLY")] public const byte SshMsgKexDhGexReply = 33;

	[Sharpen.JavaName("SSH_MSG_KEX_DH_GEX_REQUEST")] public const byte SshMsgKexDhGexRequest = 34;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_REQUEST")] public const byte SshMsgUserauthRequest = 50;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_FAILURE")] public const byte SshMsgUserauthFailure = 51;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_SUCCESS")] public const byte SshMsgUserauthSuccess = 52;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_BANNER")] public const byte SshMsgUserauthBanner = 53;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_INFO_REQUEST")] public const byte SshMsgUserauthInfoRequest = 60;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_INFO_RESPONSE")] public const byte SshMsgUserauthInfoResponse = 61;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_PK_OK")] public const byte SshMsgUserauthPkOk = 60;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_PASSWD_CHANGEREQ")] public const byte SshMsgUserauthPasswdChangereq = 60;

	[Sharpen.JavaName("SSH_MSG_USERAUTH_GSSAPI_MIC")] public const byte SshMsgUserauthGssapiMic = 66;

	[Sharpen.JavaName("SSH_MSG_GLOBAL_REQUEST")] public const byte SshMsgGlobalRequest = 80;

	[Sharpen.JavaName("SSH_MSG_REQUEST_SUCCESS")] public const byte SshMsgRequestSuccess = 81;

	[Sharpen.JavaName("SSH_MSG_REQUEST_FAILURE")] public const byte SshMsgRequestFailure = 82;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_OPEN")] public const byte SshMsgChannelOpen = 90;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_OPEN_CONFIRMATION")] public const byte SshMsgChannelOpenConfirmation = 91;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_OPEN_FAILURE")] public const byte SshMsgChannelOpenFailure = 92;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_WINDOW_ADJUST")] public const byte SshMsgChannelWindowAdjust = 93;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_DATA")] public const byte SshMsgChannelData = 94;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_EXTENDED_DATA")] public const byte SshMsgChannelExtendedData = 95;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_EOF")] public const byte SshMsgChannelEof = 96;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_CLOSE")] public const byte SshMsgChannelClose = 97;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_REQUEST")] public const byte SshMsgChannelRequest = 98;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_SUCCESS")] public const byte SshMsgChannelSuccess = 99;

	[Sharpen.JavaName("SSH_MSG_CHANNEL_FAILURE")] public const byte SshMsgChannelFailure = 100;

	//
	// Disconnect error codes
	//
	[Sharpen.JavaName("SSH2_DISCONNECT_HOST_NOT_ALLOWED_TO_CONNECT")] public const int Ssh2DisconnectHostNotAllowedToConnect = 1;

	[Sharpen.JavaName("SSH2_DISCONNECT_PROTOCOL_ERROR")] public const int Ssh2DisconnectProtocolError = 2;

	[Sharpen.JavaName("SSH2_DISCONNECT_KEY_EXCHANGE_FAILED")] public const int Ssh2DisconnectKeyExchangeFailed = 3;

	[Sharpen.JavaName("SSH2_DISCONNECT_HOST_AUTHENTICATION_FAILED")] public const int Ssh2DisconnectHostAuthenticationFailed = 4;

	[Sharpen.JavaName("SSH2_DISCONNECT_RESERVED")] public const int Ssh2DisconnectReserved = 4;

	[Sharpen.JavaName("SSH2_DISCONNECT_MAC_ERROR")] public const int Ssh2DisconnectMacError = 5;

	[Sharpen.JavaName("SSH2_DISCONNECT_COMPRESSION_ERROR")] public const int Ssh2DisconnectCompressionError = 6;

	[Sharpen.JavaName("SSH2_DISCONNECT_SERVICE_NOT_AVAILABLE")] public const int Ssh2DisconnectServiceNotAvailable = 7;

	[Sharpen.JavaName("SSH2_DISCONNECT_PROTOCOL_VERSION_NOT_SUPPORTED")] public const int Ssh2DisconnectProtocolVersionNotSupported = 8;

	[Sharpen.JavaName("SSH2_DISCONNECT_HOST_KEY_NOT_VERIFIABLE")] public const int Ssh2DisconnectHostKeyNotVerifiable = 9;

	[Sharpen.JavaName("SSH2_DISCONNECT_CONNECTION_LOST")] public const int Ssh2DisconnectConnectionLost = 10;

	[Sharpen.JavaName("SSH2_DISCONNECT_BY_APPLICATION")] public const int Ssh2DisconnectByApplication = 11;

	[Sharpen.JavaName("SSH2_DISCONNECT_TOO_MANY_CONNECTIONS")] public const int Ssh2DisconnectTooManyConnections = 12;

	[Sharpen.JavaName("SSH2_DISCONNECT_AUTH_CANCELLED_BY_USER")] public const int Ssh2DisconnectAuthCancelledByUser = 13;

	[Sharpen.JavaName("SSH2_DISCONNECT_NO_MORE_AUTH_METHODS_AVAILABLE")] public const int Ssh2DisconnectNoMoreAuthMethodsAvailable = 14;

	[Sharpen.JavaName("SSH2_DISCONNECT_ILLEGAL_USER_NAME")] public const int Ssh2DisconnectIllegalUserName = 15;

	//
	// Open error codes
	//
	[Sharpen.JavaName("SSH_OPEN_ADMINISTRATIVELY_PROHIBITED")] public const int SshOpenAdministrativelyProhibited = 1;

	[Sharpen.JavaName("SSH_OPEN_CONNECT_FAILED")] public const int SshOpenConnectFailed = 2;

	[Sharpen.JavaName("SSH_OPEN_UNKNOWN_CHANNEL_TYPE")] public const int SshOpenUnknownChannelType = 3;

	[Sharpen.JavaName("SSH_OPEN_RESOURCE_SHORTAGE")] public const int SshOpenResourceShortage = 4;

	// Some more constants
	[Sharpen.JavaName("SSH_EXTENDED_DATA_STDERR")] public const int SshExtendedDataStderr = 1;

	// see RFC4254 section 5.2
	// 32-bit length + 8-bit pad length
	[Sharpen.JavaName("SSH_PACKET_HEADER_LEN")] public const int SshPacketHeaderLen = Integer.BYTES + Byte.BYTES;

	/*
	 * See https://tools.ietf.org/html/rfc4253#section-6.1:
	 *
	 * All implementations MUST be able to process packets with an uncompressed payload length of 32768 bytes or less
	 * and a total packet size of 35000 bytes or less
	 */
	[Sharpen.JavaName("SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT")] public const int SshRequiredPayloadPacketLengthSupport = 32768;

	[Sharpen.JavaName("SSH_REQUIRED_TOTAL_PACKET_LENGTH_SUPPORT")] public const int SshRequiredTotalPacketLengthSupport = 35000;

	private SshConstants() {
		throw new System.NotSupportedException("No instance allowed");
	}

	internal sealed class LazyAmbiguousOpcodesHolder {
		[Sharpen.JavaName("AMBIGUOUS_OPCODES")] internal static readonly Set<int?> AmbiguousOpcodes = Collections.UnmodifiableSet<int?>(new HashSet<int?>(LoggingUtils.GetAmbiguousMenmonics(typeof(SshConstants), "SSH_MSG_").Values()));

		internal LazyAmbiguousOpcodesHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <param name="cmd">The command value</param>
	/// <returns><c>true</c> if this value is used by several different messages</returns>
	/// <seealso cref="SshConstants.GetAmbiguousOpcodes"/>
	public static bool IsAmbiguousOpcode(int cmd) {
		Collection<int?> ambiguousOpcodes = GetAmbiguousOpcodes();
		return ambiguousOpcodes.Contains(cmd);
	}

	/// <returns>A <c>Set</c> of opcodes that are used by several different messages</returns>
	public static Set<int?> GetAmbiguousOpcodes() {
		return SshConstants.LazyAmbiguousOpcodesHolder.AmbiguousOpcodes;
	}

	internal sealed class LazyMessagesMapHolder {
		[Sharpen.JavaName("MESSAGES_MAP")] internal static readonly Map<int?, string> MessagesMap = LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), new PredicateLambda<Field>((f) => {
			string name = f.GetName();
			if (!name.StartsWithOrdinal("SSH_MSG_")) {
				return false;
			}
			try {
				return !SshConstants.IsAmbiguousOpcode((sbyte)f.GetByte(null));
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				return false;
			}
		}));

		internal LazyMessagesMapHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <summary>Converts a command value to a user-friendly name</summary>
	/// <param name="cmd">The command value</param>
	/// <returns>
	/// The user-friendly name - if not one of the defined <c>SSH_MSG_XXX</c> values then returns the string
	///             representation of the command's value
	/// </returns>
	public static string GetCommandMessageName(int cmd) {
		string name = SshConstants.LazyMessagesMapHolder.MessagesMap.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(cmd);
		}
		else {
			return name;
		}
	}

	internal sealed class LazyReasonsMapHolder {
		[Sharpen.JavaName("REASONS_MAP")] internal static readonly Map<int?, string> ReasonsMap = LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH2_DISCONNECT_");

		internal LazyReasonsMapHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <summary>Converts a disconnect reason value to a user-friendly name</summary>
	/// <param name="reason">The disconnect reason value</param>
	/// <returns>
	/// The user-friendly name - if not one of the defined <c>SSH2_DISCONNECT_</c> values then returns
	///                the string representation of the reason's value
	/// </returns>
	public static string GetDisconnectReasonName(int reason) {
		string name = SshConstants.LazyReasonsMapHolder.ReasonsMap.Get(reason);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(reason);
		}
		else {
			return name;
		}
	}

	internal sealed class LazyOpenCodesMapHolder {
		[Sharpen.JavaName("OPEN_CODES_MAP")] internal static readonly Map<int?, string> OpenCodesMap = LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH_OPEN_");

		internal LazyOpenCodesMapHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <summary>Converts an open error value to a user-friendly name</summary>
	/// <param name="code">The open error value</param>
	/// <returns>
	/// The user-friendly name - if not one of the defined <c>SSH_OPEN_</c> values then returns the string
	///              representation of the reason's value
	/// </returns>
	public static string GetOpenErrorCodeName(int code) {
		string name = SshConstants.LazyOpenCodesMapHolder.OpenCodesMap.Get(code);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(code);
		}
		else {
			return name;
		}
	}
}

/// <summary>The constants SSH2_DISCONNECT_* of Java.</summary>
public enum SshDisconnectReason {
	/// <summary>SSH2_DISCONNECT_HOST_NOT_ALLOWED_TO_CONNECT</summary>
	HostNotAllowedToConnect = 1,
	/// <summary>SSH2_DISCONNECT_PROTOCOL_ERROR</summary>
	ProtocolError = 2,
	/// <summary>SSH2_DISCONNECT_KEY_EXCHANGE_FAILED</summary>
	KeyExchangeFailed = 3,
	/// <summary>SSH2_DISCONNECT_HOST_AUTHENTICATION_FAILED</summary>
	HostAuthenticationFailed = 4,
	/// <summary>SSH2_DISCONNECT_RESERVED</summary>
	Reserved = 4,
	/// <summary>SSH2_DISCONNECT_MAC_ERROR</summary>
	MacError = 5,
	/// <summary>SSH2_DISCONNECT_COMPRESSION_ERROR</summary>
	CompressionError = 6,
	/// <summary>SSH2_DISCONNECT_SERVICE_NOT_AVAILABLE</summary>
	ServiceNotAvailable = 7,
	/// <summary>SSH2_DISCONNECT_PROTOCOL_VERSION_NOT_SUPPORTED</summary>
	ProtocolVersionNotSupported = 8,
	/// <summary>SSH2_DISCONNECT_HOST_KEY_NOT_VERIFIABLE</summary>
	HostKeyNotVerifiable = 9,
	/// <summary>SSH2_DISCONNECT_CONNECTION_LOST</summary>
	ConnectionLost = 10,
	/// <summary>SSH2_DISCONNECT_BY_APPLICATION</summary>
	ByApplication = 11,
	/// <summary>SSH2_DISCONNECT_TOO_MANY_CONNECTIONS</summary>
	TooManyConnections = 12,
	/// <summary>SSH2_DISCONNECT_AUTH_CANCELLED_BY_USER</summary>
	AuthCancelledByUser = 13,
	/// <summary>SSH2_DISCONNECT_NO_MORE_AUTH_METHODS_AVAILABLE</summary>
	NoMoreAuthMethodsAvailable = 14,
	/// <summary>SSH2_DISCONNECT_ILLEGAL_USER_NAME</summary>
	IllegalUserName = 15,
}

public static class SshDisconnectReasonExtensions {
	/// <summary>As the method that takes the number.</summary>
	public static void Disconnect(this ISession self, SshDisconnectReason reason, string msg) => self.Disconnect((int)reason, msg);
}

/// <summary>The constants SSH_OPEN_* of Java.</summary>
public enum SshOpenFailureReason {
	/// <summary>SSH_OPEN_ADMINISTRATIVELY_PROHIBITED</summary>
	AdministrativelyProhibited = 1,
	/// <summary>SSH_OPEN_CONNECT_FAILED</summary>
	ConnectFailed = 2,
	/// <summary>SSH_OPEN_UNKNOWN_CHANNEL_TYPE</summary>
	UnknownChannelType = 3,
	/// <summary>SSH_OPEN_RESOURCE_SHORTAGE</summary>
	ResourceShortage = 4,
}
