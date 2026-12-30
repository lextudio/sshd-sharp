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

/*
 * Used to track the key-exchange (KEX) protocol progression.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class KexState : Sharpen.Enum {
	public static readonly KexState UNKNOWN = (KexState)new KexState().Init("UNKNOWN", 0);

	/*
	 * A key exchange has been initiated by this party.
	 */
	public static readonly KexState INIT = (KexState)new KexState().Init("INIT", 1);

	/*
	 * A key exchange is running. Both sides have received the peer's SSH_MSG_KEX_INIT.
	 */
	public static readonly KexState RUN = (KexState)new KexState().Init("RUN", 2);

	/*
	 * Keys have been exchanged; this party has sent its SSH_MSG_NEW_KEYS.
	 */
	public static readonly KexState KEYS = (KexState)new KexState().Init("KEYS", 3);

	/*
	 * The key exchange is done; both parties have received the peer's SSH:MSG_NEW_KEYS, and there is no ongoing key
	 * exchange.
	 */
	public static readonly KexState DONE = (KexState)new KexState().Init("DONE", 4);

	private static readonly KexState[] values_ = { UNKNOWN, INIT, RUN, KEYS, DONE };

	public static KexState[] Values() {
		return (KexState[])values_.Clone();
	}

	public static KexState ValueOf(string name) {
		return (KexState)Sharpen.Enum.ValueOf(typeof(KexState), name);
	}

	public static readonly Set<KexState> VALUES = Collections.UnmodifiableSet<KexState>(EnumSet.AllOf<KexState>(typeof(KexState)));
}
