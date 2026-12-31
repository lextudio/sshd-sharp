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

public class TimeValueConfig : Sharpen.Enum {
	[Sharpen.JavaName("SECONDS")] public static readonly TimeValueConfig Seconds = (TimeValueConfig)new TimeValueConfig('s', 'S', TimeUnit.SECONDS.ToMillis(1L)).Init("SECONDS", 0);

	[Sharpen.JavaName("MINUTES")] public static readonly TimeValueConfig Minutes = (TimeValueConfig)new TimeValueConfig('m', 'M', TimeUnit.MINUTES.ToMillis(1L)).Init("MINUTES", 1);

	[Sharpen.JavaName("HOURS")] public static readonly TimeValueConfig Hours = (TimeValueConfig)new TimeValueConfig('h', 'H', TimeUnit.HOURS.ToMillis(1L)).Init("HOURS", 2);

	[Sharpen.JavaName("DAYS")] public static readonly TimeValueConfig Days = (TimeValueConfig)new TimeValueConfig('d', 'D', TimeUnit.DAYS.ToMillis(1L)).Init("DAYS", 3);

	[Sharpen.JavaName("WEEKS")] public static readonly TimeValueConfig Weeks = (TimeValueConfig)new TimeValueConfig('w', 'W', TimeUnit.DAYS.ToMillis(7L)).Init("WEEKS", 4);

	private static readonly TimeValueConfig[] values_ = { Seconds, Minutes, Hours, Days, Weeks };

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

	public char LowerCaseValue => loChar;

	public char UpperCaseValue => hiChar;

	public long Interval => interval;

	public static TimeValueConfig FromValueChar(char ch) {
		if ((ch <= ' ') || (ch >= 0x7F)) {
			return null;
		}
		foreach (TimeValueConfig v in VALUES) {
			if ((v.LowerCaseValue == ch) || (v.UpperCaseValue == ch)) {
				return v;
			}
		}
		return null;
	}

	/// <param name="s">A time specification</param>
	/// <returns>The specified duration in milliseconds</returns>
	/// <seealso cref="TimeValueConfig.Parse"/>
	/// <seealso cref="TimeValueConfig.DurationOf"/>
	public static long DurationOf(string s) {
		Map<TimeValueConfig, long?> spec = Parse(s);
		return DurationOf(spec);
	}

	/// <param name="s">
	/// An input time specification containing possibly mixed numbers and units - e.g.,
	///                                  <c>3h10m</c> to indicate 3 hours and 10 minutes
	/// </param>
	/// <returns>A <c>Map</c> specifying for each time unit its count</returns>
	/// <exception cref="System.ArgumentException">If bad format - e.g., unknown unit</exception>
	/// <remarks>Throws <c>NumberFormatException</c> If bad numbers found - e.g., negative counts</remarks>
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
			long? prev = spec.Put(Seconds, count);
			if (prev != null) {
				throw new System.ArgumentException("parse(" + s + ") last component (" + Seconds.Name() + ") value re-specified: current=" + count + ", previous=" + Strings.Of(prev));
			}
		}
		return spec;
	}

	/// <param name="spec">The <c>Map</c> specifying the count for each <see cref="TimeValueConfig"/></param>
	/// <returns>The total duration in milliseconds</returns>
	/// <exception cref="System.ArgumentException">If negative count for a time unit</exception>
	public static long DurationOf<T0_>(Map<TimeValueConfig, T0_> spec) {
		if (MapEntryUtils.IsEmpty(spec)) {
			return -1L;
		}
		long total = 0L;
		// Cannot use forEach because the total value is not effectively final
		foreach (var se in spec.EntrySet()) {
			TimeValueConfig v = se.GetKey();
			object c = se.GetValue();
			long factor = Number.LongValue(c);
			if (factor < 0L) {
				throw new System.ArgumentException("valueOf(" + spec + ") bad factor (" + c + ") for " + v.Name());
			}
			long added = v.Interval * factor;
			total += added;
		}
		return total;
	}
}
