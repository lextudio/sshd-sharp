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
namespace SshdSharp.Common.Config;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

public class SyslogFacilityValue : Sharpen.Enum {
	[Sharpen.JavaName("DAEMON")] public static readonly SyslogFacilityValue Daemon = (SyslogFacilityValue)new SyslogFacilityValue().Init("DAEMON", 0);

	[Sharpen.JavaName("USER")] public static readonly SyslogFacilityValue User = (SyslogFacilityValue)new SyslogFacilityValue().Init("USER", 1);

	[Sharpen.JavaName("AUTH")] public static readonly SyslogFacilityValue Auth = (SyslogFacilityValue)new SyslogFacilityValue().Init("AUTH", 2);

	[Sharpen.JavaName("LOCAL0")] public static readonly SyslogFacilityValue Local0 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL0", 3);

	[Sharpen.JavaName("LOCAL1")] public static readonly SyslogFacilityValue Local1 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL1", 4);

	[Sharpen.JavaName("LOCAL2")] public static readonly SyslogFacilityValue Local2 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL2", 5);

	[Sharpen.JavaName("LOCAL3")] public static readonly SyslogFacilityValue Local3 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL3", 6);

	[Sharpen.JavaName("LOCAL4")] public static readonly SyslogFacilityValue Local4 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL4", 7);

	[Sharpen.JavaName("LOCAL5")] public static readonly SyslogFacilityValue Local5 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL5", 8);

	[Sharpen.JavaName("LOCAL6")] public static readonly SyslogFacilityValue Local6 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL6", 9);

	[Sharpen.JavaName("LOCAL7")] public static readonly SyslogFacilityValue Local7 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL7", 10);

	private static readonly SyslogFacilityValue[] values_ = { Daemon, User, Auth, Local0, Local1, Local2, Local3, Local4, Local5, Local6, Local7 };

	public static SyslogFacilityValue[] Values() {
		return (SyslogFacilityValue[])values_.Clone();
	}

	public static SyslogFacilityValue ValueOf(string name) {
		return (SyslogFacilityValue)Sharpen.Enum.ValueOf(typeof(SyslogFacilityValue), name);
	}

	public static readonly Set<SyslogFacilityValue> VALUES = Collections.UnmodifiableSet<SyslogFacilityValue>(EnumSet.AllOf<SyslogFacilityValue>(typeof(SyslogFacilityValue)));

	public static SyslogFacilityValue FromName(string n) {
		if (GenericUtils.IsEmpty(Strings.Chars(n))) {
			return null;
		}
		foreach (SyslogFacilityValue f in VALUES) {
			if (n.EqualsIgnoreCase(f.Name())) {
				return f;
			}
		}
		return null;
	}
}
