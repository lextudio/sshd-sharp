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
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;

/// <summary>This interface defines constants for the SSH protocol.</summary>
public sealed class SshConstants {
	public const int DEFAULT_PORT = 22;

	/// <summary>Converts non-positive port value to <c>#DEFAULT_PORT</c></summary>
	public static readonly IntUnaryOperator TO_EFFECTIVE_PORT = new IntUnaryOperatorLambda((port) => (port > 0) ? port : DEFAULT_PORT);

	//
	// SSH message identifiers
	//
	public const byte SSH_MSG_DISCONNECT = 1;

	public const byte SSH_MSG_IGNORE = 2;

	public const byte SSH_MSG_UNIMPLEMENTED = 3;

	public const byte SSH_MSG_DEBUG = 4;

	public const byte SSH_MSG_SERVICE_REQUEST = 5;

	public const byte SSH_MSG_SERVICE_ACCEPT = 6;

	public const byte SSH_MSG_KEXINIT = 20;

	public const int MSG_KEX_COOKIE_SIZE = 16;

	public const byte SSH_MSG_NEWKEYS = 21;

	public const byte SSH_MSG_KEX_FIRST = 30;

	public const byte SSH_MSG_KEX_LAST = 49;

	public const byte SSH_MSG_KEXDH_INIT = 30;

	public const byte SSH_MSG_KEXDH_REPLY = 31;

	public const byte SSH_MSG_KEX_DH_GEX_REQUEST_OLD = 30;

	public const byte SSH_MSG_KEX_DH_GEX_GROUP = 31;

	public const byte SSH_MSG_KEX_DH_GEX_INIT = 32;

	public const byte SSH_MSG_KEX_DH_GEX_REPLY = 33;

	public const byte SSH_MSG_KEX_DH_GEX_REQUEST = 34;

	public const byte SSH_MSG_USERAUTH_REQUEST = 50;

	public const byte SSH_MSG_USERAUTH_FAILURE = 51;

	public const byte SSH_MSG_USERAUTH_SUCCESS = 52;

	public const byte SSH_MSG_USERAUTH_BANNER = 53;

	public const byte SSH_MSG_USERAUTH_INFO_REQUEST = 60;

	public const byte SSH_MSG_USERAUTH_INFO_RESPONSE = 61;

	public const byte SSH_MSG_USERAUTH_PK_OK = 60;

	public const byte SSH_MSG_USERAUTH_PASSWD_CHANGEREQ = 60;

	public const byte SSH_MSG_USERAUTH_GSSAPI_MIC = 66;

	public const byte SSH_MSG_GLOBAL_REQUEST = 80;

	public const byte SSH_MSG_REQUEST_SUCCESS = 81;

	public const byte SSH_MSG_REQUEST_FAILURE = 82;

	public const byte SSH_MSG_CHANNEL_OPEN = 90;

	public const byte SSH_MSG_CHANNEL_OPEN_CONFIRMATION = 91;

	public const byte SSH_MSG_CHANNEL_OPEN_FAILURE = 92;

	public const byte SSH_MSG_CHANNEL_WINDOW_ADJUST = 93;

	public const byte SSH_MSG_CHANNEL_DATA = 94;

	public const byte SSH_MSG_CHANNEL_EXTENDED_DATA = 95;

	public const byte SSH_MSG_CHANNEL_EOF = 96;

	public const byte SSH_MSG_CHANNEL_CLOSE = 97;

	public const byte SSH_MSG_CHANNEL_REQUEST = 98;

	public const byte SSH_MSG_CHANNEL_SUCCESS = 99;

	public const byte SSH_MSG_CHANNEL_FAILURE = 100;

	//
	// Disconnect error codes
	//
	public const int SSH2_DISCONNECT_HOST_NOT_ALLOWED_TO_CONNECT = 1;

	public const int SSH2_DISCONNECT_PROTOCOL_ERROR = 2;

	public const int SSH2_DISCONNECT_KEY_EXCHANGE_FAILED = 3;

	public const int SSH2_DISCONNECT_HOST_AUTHENTICATION_FAILED = 4;

	public const int SSH2_DISCONNECT_RESERVED = 4;

	public const int SSH2_DISCONNECT_MAC_ERROR = 5;

	public const int SSH2_DISCONNECT_COMPRESSION_ERROR = 6;

	public const int SSH2_DISCONNECT_SERVICE_NOT_AVAILABLE = 7;

	public const int SSH2_DISCONNECT_PROTOCOL_VERSION_NOT_SUPPORTED = 8;

	public const int SSH2_DISCONNECT_HOST_KEY_NOT_VERIFIABLE = 9;

	public const int SSH2_DISCONNECT_CONNECTION_LOST = 10;

	public const int SSH2_DISCONNECT_BY_APPLICATION = 11;

	public const int SSH2_DISCONNECT_TOO_MANY_CONNECTIONS = 12;

	public const int SSH2_DISCONNECT_AUTH_CANCELLED_BY_USER = 13;

	public const int SSH2_DISCONNECT_NO_MORE_AUTH_METHODS_AVAILABLE = 14;

	public const int SSH2_DISCONNECT_ILLEGAL_USER_NAME = 15;

	//
	// Open error codes
	//
	public const int SSH_OPEN_ADMINISTRATIVELY_PROHIBITED = 1;

	public const int SSH_OPEN_CONNECT_FAILED = 2;

	public const int SSH_OPEN_UNKNOWN_CHANNEL_TYPE = 3;

	public const int SSH_OPEN_RESOURCE_SHORTAGE = 4;

	// Some more constants
	public const int SSH_EXTENDED_DATA_STDERR = 1;

	// see RFC4254 section 5.2
	// 32-bit length + 8-bit pad length
	public const int SSH_PACKET_HEADER_LEN = Integer.BYTES + Byte.BYTES;

	/*
	 * See https://tools.ietf.org/html/rfc4253#section-6.1:
	 *
	 * All implementations MUST be able to process packets with an uncompressed payload length of 32768 bytes or less
	 * and a total packet size of 35000 bytes or less
	 */
	public const int SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT = 32768;

	public const int SSH_REQUIRED_TOTAL_PACKET_LENGTH_SUPPORT = 35000;

	private SshConstants() {
		throw new System.NotSupportedException("No instance allowed");
	}

	internal sealed class LazyAmbiguousOpcodesHolder {
		internal static readonly Set<int?> AMBIGUOUS_OPCODES = Collections.UnmodifiableSet<int?>(new HashSet<int?>(LoggingUtils.GetAmbiguousMenmonics(typeof(SshConstants), "SSH_MSG_").Values()));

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
		return SshConstants.LazyAmbiguousOpcodesHolder.AMBIGUOUS_OPCODES;
	}

	internal sealed class LazyMessagesMapHolder {
		internal static readonly Map<int?, string> MESSAGES_MAP = LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), new PredicateLambda<Field>((f) => {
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
		string name = SshConstants.LazyMessagesMapHolder.MESSAGES_MAP.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(cmd);
		}
		else {
			return name;
		}
	}

	internal sealed class LazyReasonsMapHolder {
		internal static readonly Map<int?, string> REASONS_MAP = LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH2_DISCONNECT_");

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
		string name = SshConstants.LazyReasonsMapHolder.REASONS_MAP.Get(reason);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(reason);
		}
		else {
			return name;
		}
	}

	internal sealed class LazyOpenCodesMapHolder {
		internal static readonly Map<int?, string> OPEN_CODES_MAP = LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH_OPEN_");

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
		string name = SshConstants.LazyOpenCodesMapHolder.OPEN_CODES_MAP.Get(code);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(code);
		}
		else {
			return name;
		}
	}
}
