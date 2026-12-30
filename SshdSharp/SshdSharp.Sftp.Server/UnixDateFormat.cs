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
namespace SshdSharp.Sftp.Server;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class UnixDateFormat {
	/*
	 * A {@link List} of <U>short</U> months names where Jan=0, Feb=1, etc.
	 */
	public static readonly List<string> MONTHS = Collections.UnmodifiableList<string>(Arrays.AsList<string>("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"));

	/*
	 * Six months duration in msec.
	 */
	public const long SIX_MONTHS = 183L * 24L * 60L * 60L * 1000L;

	private UnixDateFormat() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * Get unix style date string.
	 *
	 * @param  time The {@link FileTime} to format - ignored if {@code null}
	 * @return      The formatted date string
	 * @see         #getUnixDate(long)
	 */
	public static string GetUnixDate(FileTime time) {
		return GetUnixDate((time != null) ? time.ToMillis() : -1L);
	}

	public static string GetUnixDate(long millis) {
		if (millis < 0L) {
			return "------------";
		}
		StringBuilder sb = new StringBuilder(16);
		Calendar cal = new GregorianCalendar();
		cal.SetTimeInMillis(millis);
		// month
		sb.Append(MONTHS.Get(cal.Get(Calendar.MONTH)));
		sb.Append(' ');
		// day
		int day = cal.Get(Calendar.DATE);
		if (day < 10) {
			sb.Append(' ');
		}
		sb.Append(day);
		sb.Append(' ');
		long nowTime = JavaSystem.CurrentTimeMillis();
		if (JavaMath.Abs(nowTime - millis) > SIX_MONTHS) {
			// year
			int year = cal.Get(Calendar.YEAR);
			sb.Append(' ');
			sb.Append(year);
		}
		else {
			// hour
			int hh = cal.Get(Calendar.HOUR_OF_DAY);
			if (hh < 10) {
				sb.Append('0');
			}
			sb.Append(hh);
			sb.Append(':');
			// minute
			int mm = cal.Get(Calendar.MINUTE);
			if (mm < 10) {
				sb.Append('0');
			}
			sb.Append(mm);
		}
		return sb.ToString();
	}
}
