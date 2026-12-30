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
using Digest = SshdSharp.Common.Digest.Digest;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;

/*
 * Key exchange algorithm.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KeyExchange : NamedResource, global::SshdSharp.Common.Session.SessionHolder<Session> {
	public static readonly NavigableMap<int?, string> GROUP_KEX_OPCODES_MAP = Collections.UnmodifiableNavigableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH_MSG_KEX_DH_GEX_"));

	public static readonly NavigableMap<int?, string> SIMPLE_KEX_OPCODES_MAP = Collections.UnmodifiableNavigableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SshConstants), "SSH_MSG_KEXDH_"));

	/*
	 * Initialize the key exchange algorithm.
	 *
	 * @param  v_s       the server identification string
	 * @param  v_c       the client identification string
	 * @param  i_s       the server key initialization packet
	 * @param  i_c       the client key initialization packet
	 * @throws Exception if an error occurs
	 */
	void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c);

	/*
	 * Process the next packet
	 *
	 * @param  cmd       the command
	 * @param  buffer    the packet contents positioned after the command
	 * @return           a boolean indicating if the processing is complete or if more packets are to be received
	 * @throws Exception if an error occurs
	 */
	bool Next(int cmd, Buffer buffer);

	/*
	 * The message digest used by this key exchange algorithm.
	 *
	 * @return the message digest
	 */
	Digest GetHash();

	/*
	 * Retrieves the computed {@code h} parameter
	 *
	 * @return The {@code h} parameter
	 */
	byte[] GetH();

	/*
	 * Retrieves the computed k parameter
	 *
	 * @return The {@code k} parameter
	 */
	byte[] GetK();

	public static string GetGroupKexOpcodeName(int cmd) {
		string name = KeyExchange.GROUP_KEX_OPCODES_MAP.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return SshConstants.GetCommandMessageName(cmd);
		}
		else {
			return name;
		}
	}

	public static string GetSimpleKexOpcodeName(int cmd) {
		string name = KeyExchange.SIMPLE_KEX_OPCODES_MAP.Get(cmd);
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
