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
namespace SshdSharp.Common.Kex;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IDigest = SshdSharp.Common.Digest.IDigest;
using INamedResource = SshdSharp.Common.INamedResource;
using ISession = SshdSharp.Common.Session.ISession;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;
using SshConstants = SshdSharp.Common.SshConstants;

/// <summary>Key exchange algorithm.</summary>
[Sharpen.JavaName("KeyExchange")]
public interface IKeyExchange : INamedResource, global::SshdSharp.Common.Session.ISessionHolder<ISession> {
	[Sharpen.JavaName("GROUP_KEX_OPCODES_MAP")] public static readonly NavigableMap<int?, string> GroupKexOpcodesMap = Collections.UnmodifiableNavigableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH_MSG_KEX_DH_GEX_"));

	[Sharpen.JavaName("SIMPLE_KEX_OPCODES_MAP")] public static readonly NavigableMap<int?, string> SimpleKexOpcodesMap = Collections.UnmodifiableNavigableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH_MSG_KEXDH_"));

	/// <summary>Initialize the key exchange algorithm.</summary>
	/// <param name="v_s">the server identification string</param>
	/// <param name="v_c">the client identification string</param>
	/// <param name="i_s">the server key initialization packet</param>
	/// <param name="i_c">the client key initialization packet</param>
	/// <exception cref="System.Exception">if an error occurs</exception>
	void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c);

	/// <summary>Process the next packet</summary>
	/// <param name="cmd">the command</param>
	/// <param name="buffer">the packet contents positioned after the command</param>
	/// <returns>a boolean indicating if the processing is complete or if more packets are to be received</returns>
	/// <exception cref="System.Exception">if an error occurs</exception>
	bool Next(int cmd, Buffer buffer);

	/// <summary>The message digest used by this key exchange algorithm.</summary>
	/// <value>the message digest</value>
	IDigest Hash { get; }

	/// <summary>Retrieves the computed <c>h</c> parameter</summary>
	/// <value>The <c>h</c> parameter</value>
	byte[] H { get; }

	/// <summary>Retrieves the computed k parameter</summary>
	/// <value>The <c>k</c> parameter</value>
	byte[] K { get; }

	public static string GetGroupKexOpcodeName(int cmd) {
		string name = IKeyExchange.GroupKexOpcodesMap.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return SshConstants.GetCommandMessageName(cmd);
		}
		else {
			return name;
		}
	}

	public static string GetSimpleKexOpcodeName(int cmd) {
		string name = IKeyExchange.SimpleKexOpcodesMap.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return SshConstants.GetCommandMessageName(cmd);
		}
		else {
			return name;
		}
	}

	// see https://tools.ietf.org/html/rfc8268#section-4
	public static bool IsValidDHValue(BigInteger value, BigInteger p) {
		if ((value == null) || (p == null)) {
			return false;
		}
		// 1 < value < p-1
		if (value.CompareTo(BigInteger.ONE) <= 0) {
			return false;
		}
		if (value.CompareTo(p.Subtract(BigInteger.ONE)) >= 0) {
			return false;
		}
		return true;
	}
}
