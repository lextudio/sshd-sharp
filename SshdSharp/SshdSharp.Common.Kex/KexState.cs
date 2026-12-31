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

/// <summary>Used to track the key-exchange (KEX) protocol progression.</summary>
public class KexState : Sharpen.Enum {
	[Sharpen.JavaName("UNKNOWN")] public static readonly KexState Unknown = (KexState)new KexState().Init("UNKNOWN", 0);

	/// <summary>A key exchange has been initiated by this party.</summary>
	public static readonly KexState INIT = (KexState)new KexState().Init("INIT", 1);

	/// <summary>A key exchange is running. Both sides have received the peer's SSH_MSG_KEX_INIT.</summary>
	[Sharpen.JavaName("RUN")] public static readonly KexState Run = (KexState)new KexState().Init("RUN", 2);

	/// <summary>Keys have been exchanged; this party has sent its SSH_MSG_NEW_KEYS.</summary>
	[Sharpen.JavaName("KEYS")] public static readonly KexState Keys = (KexState)new KexState().Init("KEYS", 3);

	/// <summary>
	/// The key exchange is done; both parties have received the peer's SSH:MSG_NEW_KEYS, and there is no ongoing key
	/// exchange.
	/// </summary>
	[Sharpen.JavaName("DONE")] public static readonly KexState Done = (KexState)new KexState().Init("DONE", 4);

	private static readonly KexState[] values_ = { Unknown, INIT, Run, Keys, Done };

	public static KexState[] Values() {
		return (KexState[])values_.Clone();
	}

	public static KexState ValueOf(string name) {
		return (KexState)Sharpen.Enum.ValueOf(typeof(KexState), name);
	}

	public static readonly Set<KexState> VALUES = Collections.UnmodifiableSet<KexState>(EnumSet.AllOf<KexState>(typeof(KexState)));
}
