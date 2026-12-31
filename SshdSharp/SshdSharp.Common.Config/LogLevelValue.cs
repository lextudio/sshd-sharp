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

public class LogLevelValue : Sharpen.Enum {
	/*
	 * NOTE(s): 1. DEBUG and DEBUG1 are EQUIVALENT 2. Order is important (!!!)
	 */
	[Sharpen.JavaName("QUIET")] public static readonly LogLevelValue Quiet = (LogLevelValue)new LogLevelValue(Level.OFF).Init("QUIET", 0);

	[Sharpen.JavaName("FATAL")] public static readonly LogLevelValue Fatal = (LogLevelValue)new LogLevelValue(Level.SEVERE).Init("FATAL", 1);

	[Sharpen.JavaName("ERROR")] public static readonly LogLevelValue Error = (LogLevelValue)new LogLevelValue(Level.SEVERE).Init("ERROR", 2);

	[Sharpen.JavaName("INFO")] public static readonly LogLevelValue Info = (LogLevelValue)new LogLevelValue(Level.INFO).Init("INFO", 3);

	[Sharpen.JavaName("VERBOSE")] public static readonly LogLevelValue Verbose = (LogLevelValue)new LogLevelValue(Level.FINE).Init("VERBOSE", 4);

	[Sharpen.JavaName("DEBUG")] public static readonly LogLevelValue Debug = (LogLevelValue)new LogLevelValue(Level.FINE).Init("DEBUG", 5);

	[Sharpen.JavaName("DEBUG1")] public static readonly LogLevelValue Debug1 = (LogLevelValue)new LogLevelValue(Level.FINE).Init("DEBUG1", 6);

	[Sharpen.JavaName("DEBUG2")] public static readonly LogLevelValue Debug2 = (LogLevelValue)new LogLevelValue(Level.FINER).Init("DEBUG2", 7);

	[Sharpen.JavaName("DEBUG3")] public static readonly LogLevelValue Debug3 = (LogLevelValue)new LogLevelValue(Level.FINEST).Init("DEBUG3", 8);

	private static readonly LogLevelValue[] values_ = { Quiet, Fatal, Error, Info, Verbose, Debug, Debug1, Debug2, Debug3 };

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

	public virtual Level LoggingLevel => level;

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
