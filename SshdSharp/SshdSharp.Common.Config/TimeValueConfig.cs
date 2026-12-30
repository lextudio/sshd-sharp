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
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="http://unixhelp.ed.ac.uk/CGI/man-cgi?sshd_config+5">Time formats for SSH configuration values</A>
 */
public class TimeValueConfig : Sharpen.Enum {
	public static readonly TimeValueConfig SECONDS = (TimeValueConfig)new TimeValueConfig('s', 'S', TimeUnit.SECONDS.ToMillis(1L)).Init("SECONDS", 0);

	public static readonly TimeValueConfig MINUTES = (TimeValueConfig)new TimeValueConfig('m', 'M', TimeUnit.MINUTES.ToMillis(1L)).Init("MINUTES", 1);

	public static readonly TimeValueConfig HOURS = (TimeValueConfig)new TimeValueConfig('h', 'H', TimeUnit.HOURS.ToMillis(1L)).Init("HOURS", 2);

	public static readonly TimeValueConfig DAYS = (TimeValueConfig)new TimeValueConfig('d', 'D', TimeUnit.DAYS.ToMillis(1L)).Init("DAYS", 3);

	public static readonly TimeValueConfig WEEKS = (TimeValueConfig)new TimeValueConfig('w', 'W', TimeUnit.DAYS.ToMillis(7L)).Init("WEEKS", 4);

	private static readonly TimeValueConfig[] values_ = { SECONDS, MINUTES, HOURS, DAYS, WEEKS };

	public static TimeValueConfig[] Values() {
		return (TimeValueConfig[])values_.Clone();
	}

	public static TimeValueConfig ValueOf(string name) {
		return (TimeValueConfig)Sharpen.Enum.ValueOf(typeof(TimeValueConfig), name);
	}

	public static readonly Set<TimeValueConfig> VALUES = Collections.UnmodifiableSet<TimeValueConfig>(EnumSet.AllOf<TimeValueConfig>(typeof(TimeValueConfig)));

	private readonly char loChar;

	private readonly char hiChar;

	private readonly long interval;

	internal TimeValueConfig(char lo, char hi, long interval) {
		loChar = lo;
		hiChar = hi;
		this.interval = interval;
	}

	public char GetLowerCaseValue() {
		return loChar;
	}

	public char GetUpperCaseValue() {
		return hiChar;
	}

	public long GetInterval() {
		return interval;
	}

	public static TimeValueConfig FromValueChar(char ch) {
		if ((ch <= ' ') || (ch >= 0x7F)) {
			return null;
		}
		foreach (TimeValueConfig v in VALUES) {
			if ((v.GetLowerCaseValue() == ch) || (v.GetUpperCaseValue() == ch)) {
				return v;
			}
		}
		return null;
	}

	/*
	 * @param  s A time specification
	 * @return   The specified duration in milliseconds
	 * @see      #parse(String)
	 * @see      #durationOf(Map)
	 */
	public static long DurationOf(string s) {
		Map<TimeValueConfig, long?> spec = Parse(s);
		return DurationOf(spec);
	}

	/*
	 * @param  s                        An input time specification containing possibly mixed numbers and units - e.g.,
	 *                                  {@code 3h10m} to indicate 3 hours and 10 minutes
	 * @return                          A {@link Map} specifying for each time unit its count
	 * @throws NumberFormatException    If bad numbers found - e.g., negative counts
	 * @throws IllegalArgumentException If bad format - e.g., unknown unit
	 */
	public static Map<TimeValueConfig, long?> Parse(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return Collections.EmptyMap<TimeValueConfig, long?>();
		}
		int lastPos = 0;
		Map<TimeValueConfig, long?> spec = new EnumMap<TimeValueConfig, long?>(typeof(TimeValueConfig));
		for (int curPos = 0; curPos < s.Length; curPos++) {
			char ch = s[curPos];
			if ((ch >= '0') && (ch <= '9')) {
				continue;
			}
			if (curPos <= lastPos) {
				throw new System.ArgumentException("parse(" + s + ") missing count value at index=" + curPos);
			}
			TimeValueConfig c = FromValueChar(ch);
			if (c == null) {
				throw new System.ArgumentException("parse(" + s + ") unknown time value character: '" + ch + "'");
			}
			string v = s.SubstringTo(lastPos, curPos);
			long count = Long.ParseLong(v);
			if (count < 0L) {
				throw new System.ArgumentException("parse(" + s + ") negative count (" + v + ") for " + c.Name());
			}
			long? prev = spec.Put(c, count);
			if (prev != null) {
				throw new System.ArgumentException("parse(" + s + ") " + c.Name() + " value re-specified: current=" + count + ", previous=" + Strings.Of(prev));
			}
			lastPos = curPos + 1;
			if (lastPos >= s.Length) {
				break;
			}
		}
		if (lastPos < s.Length) {
			string v = s.Substring(lastPos);
			long count = Long.ParseLong(v);
			if (count < 0L) {
				throw new System.ArgumentException("parse(" + s + ") negative count (" + v + ") for last component");
			}
			long? prev = spec.Put(SECONDS, count);
			if (prev != null) {
				throw new System.ArgumentException("parse(" + s + ") last component (" + SECONDS.Name() + ") value re-specified: current=" + count + ", previous=" + Strings.Of(prev));
			}
		}
		return spec;
	}

	/*
	 * @param  spec                     The {@link Map} specifying the count for each {@link TimeValueConfig}
	 * @return                          The total duration in milliseconds
	 * @throws IllegalArgumentException If negative count for a time unit
	 */
	public static long DurationOf<T0_>(Map<TimeValueConfig, T0_> spec) {
		if (MapEntryUtils.IsEmpty(spec)) {
			return -1L;
		}
		long total = 0L;
		// Cannot use forEach because the total value is not effectively final
		foreach (Map.Entry<TimeValueConfig, object> se in spec.EntrySet()) {
			TimeValueConfig v = se.GetKey();
			object c = se.GetValue();
			long factor = Number.LongValue(c);
			if (factor < 0L) {
				throw new System.ArgumentException("valueOf(" + spec + ") bad factor (" + c + ") for " + v.Name());
			}
			long added = v.GetInterval() * factor;
			total += added;
		}
		return total;
	}
}
