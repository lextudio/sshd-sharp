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
 * @see    <A HREF="http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html"><I>LogLevel</I>
 *         configuration value</A>
 */
public class LogLevelValue : Sharpen.Enum {
	/*
	 * NOTE(s): 1. DEBUG and DEBUG1 are EQUIVALENT 2. Order is important (!!!)
	 */
	public static readonly LogLevelValue QUIET = (LogLevelValue)new LogLevelValue(Level.OFF).Init("QUIET", 0);

	public static readonly LogLevelValue FATAL = (LogLevelValue)new LogLevelValue(Level.SEVERE).Init("FATAL", 1);

	public static readonly LogLevelValue ERROR = (LogLevelValue)new LogLevelValue(Level.SEVERE).Init("ERROR", 2);

	public static readonly LogLevelValue INFO = (LogLevelValue)new LogLevelValue(Level.INFO).Init("INFO", 3);

	public static readonly LogLevelValue VERBOSE = (LogLevelValue)new LogLevelValue(Level.FINE).Init("VERBOSE", 4);

	public static readonly LogLevelValue DEBUG = (LogLevelValue)new LogLevelValue(Level.FINE).Init("DEBUG", 5);

	public static readonly LogLevelValue DEBUG1 = (LogLevelValue)new LogLevelValue(Level.FINE).Init("DEBUG1", 6);

	public static readonly LogLevelValue DEBUG2 = (LogLevelValue)new LogLevelValue(Level.FINER).Init("DEBUG2", 7);

	public static readonly LogLevelValue DEBUG3 = (LogLevelValue)new LogLevelValue(Level.FINEST).Init("DEBUG3", 8);

	private static readonly LogLevelValue[] values_ = { QUIET, FATAL, ERROR, INFO, VERBOSE, DEBUG, DEBUG1, DEBUG2, DEBUG3 };

	public static LogLevelValue[] Values() {
		return (LogLevelValue[])values_.Clone();
	}

	public static LogLevelValue ValueOf(string name) {
		return (LogLevelValue)Sharpen.Enum.ValueOf(typeof(LogLevelValue), name);
	}

	public static readonly Set<LogLevelValue> VALUES = Collections.UnmodifiableSet<LogLevelValue>(EnumSet.AllOf<LogLevelValue>(typeof(LogLevelValue)));

	private readonly Level level;

	internal LogLevelValue(Level level) {
		this.level = level;
	}

	public virtual Level GetLoggingLevel() {
		return level;
	}

	public static LogLevelValue FromName(string n) {
		if (GenericUtils.IsEmpty(Strings.Chars(n))) {
			return null;
		}
		foreach (LogLevelValue l in VALUES) {
			if (n.EqualsIgnoreCase(l.Name())) {
				return l;
			}
		}
		return null;
	}
}
