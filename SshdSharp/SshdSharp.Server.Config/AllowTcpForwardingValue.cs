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
namespace SshdSharp.Server.Config;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISession = SshdSharp.Common.Session.ISession;
using ITcpForwardingFilter = SshdSharp.Server.Forward.ITcpForwardingFilter;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

public abstract class AllowTcpForwardingValue : Sharpen.Enum, ITcpForwardingFilter {
	internal sealed class AllowTcpForwardingValue_1 : AllowTcpForwardingValue {
		internal AllowTcpForwardingValue_1() {
		}

		public override bool CanListen(SshdSocketAddress address, ISession session) {
			return true;
		}

		public override bool CanConnect(ITcpForwardingFilter.Type type, SshdSocketAddress address, ISession session) {
			return true;
		}
	}

	public static readonly AllowTcpForwardingValue ALL = (AllowTcpForwardingValue)new AllowTcpForwardingValue_1().Init("ALL", 0);

	internal sealed class AllowTcpForwardingValue_2 : AllowTcpForwardingValue {
		internal AllowTcpForwardingValue_2() {
		}

		public override bool CanListen(SshdSocketAddress address, ISession session) {
			return false;
		}

		public override bool CanConnect(ITcpForwardingFilter.Type type, SshdSocketAddress address, ISession session) {
			return false;
		}
	}

	[Sharpen.JavaName("NONE")] public static readonly AllowTcpForwardingValue None = (AllowTcpForwardingValue)new AllowTcpForwardingValue_2().Init("NONE", 1);

	internal sealed class AllowTcpForwardingValue_3 : AllowTcpForwardingValue {
		internal AllowTcpForwardingValue_3() {
		}

		public override bool CanListen(SshdSocketAddress address, ISession session) {
			return true;
		}

		public override bool CanConnect(ITcpForwardingFilter.Type type, SshdSocketAddress address, ISession session) {
			return false;
		}
	}

	[Sharpen.JavaName("LOCAL")] public static readonly AllowTcpForwardingValue Local = (AllowTcpForwardingValue)new AllowTcpForwardingValue_3().Init("LOCAL", 2);

	internal sealed class AllowTcpForwardingValue_4 : AllowTcpForwardingValue {
		internal AllowTcpForwardingValue_4() {
		}

		public override bool CanListen(SshdSocketAddress address, ISession session) {
			return false;
		}

		public override bool CanConnect(ITcpForwardingFilter.Type type, SshdSocketAddress address, ISession session) {
			return true;
		}
	}

	[Sharpen.JavaName("REMOTE")] public static readonly AllowTcpForwardingValue Remote = (AllowTcpForwardingValue)new AllowTcpForwardingValue_4().Init("REMOTE", 3);

	private static readonly AllowTcpForwardingValue[] values_ = { ALL, None, Local, Remote };

	public static AllowTcpForwardingValue[] Values() {
		return (AllowTcpForwardingValue[])values_.Clone();
	}

	public static AllowTcpForwardingValue ValueOf(string name) {
		return (AllowTcpForwardingValue)Sharpen.Enum.ValueOf(typeof(AllowTcpForwardingValue), name);
	}

	public static readonly Set<AllowTcpForwardingValue> VALUES = Collections.UnmodifiableSet<AllowTcpForwardingValue>(EnumSet.AllOf<AllowTcpForwardingValue>(typeof(AllowTcpForwardingValue)));

	// NOTE: it also interprets "yes" as "all" and "no" as "none"
	public static AllowTcpForwardingValue FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		if ("yes".EqualsIgnoreCase(s)) {
			return ALL;
		}
		if ("no".EqualsIgnoreCase(s)) {
			return None;
		}
		foreach (AllowTcpForwardingValue v in VALUES) {
			if (s.EqualsIgnoreCase(v.Name())) {
				return v;
			}
		}
		return null;
	}

	public abstract bool CanConnect(ITcpForwardingFilter.Type a0, SshdSocketAddress a1, ISession a2);

	public abstract bool CanListen(SshdSocketAddress a0, ISession a1);
}
