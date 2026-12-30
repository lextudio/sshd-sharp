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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://www.freebsd.org/cgi/man.cgi?query=sshd_config&sektion=5"><I>SyslogFacility</I> configuration
 *         value</A>
 */
public class SyslogFacilityValue : Sharpen.Enum {
	public static readonly SyslogFacilityValue DAEMON = (SyslogFacilityValue)new SyslogFacilityValue().Init("DAEMON", 0);

	public static readonly SyslogFacilityValue USER = (SyslogFacilityValue)new SyslogFacilityValue().Init("USER", 1);

	public static readonly SyslogFacilityValue AUTH = (SyslogFacilityValue)new SyslogFacilityValue().Init("AUTH", 2);

	public static readonly SyslogFacilityValue LOCAL0 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL0", 3);

	public static readonly SyslogFacilityValue LOCAL1 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL1", 4);

	public static readonly SyslogFacilityValue LOCAL2 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL2", 5);

	public static readonly SyslogFacilityValue LOCAL3 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL3", 6);

	public static readonly SyslogFacilityValue LOCAL4 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL4", 7);

	public static readonly SyslogFacilityValue LOCAL5 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL5", 8);

	public static readonly SyslogFacilityValue LOCAL6 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL6", 9);

	public static readonly SyslogFacilityValue LOCAL7 = (SyslogFacilityValue)new SyslogFacilityValue().Init("LOCAL7", 10);

	private static readonly SyslogFacilityValue[] values_ = { DAEMON, USER, AUTH, LOCAL0, LOCAL1, LOCAL2, LOCAL3, LOCAL4, LOCAL5, LOCAL6, LOCAL7 };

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
