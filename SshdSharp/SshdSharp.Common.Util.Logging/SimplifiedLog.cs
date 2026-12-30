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
namespace SshdSharp.Common.Util.Logging;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SimplifiedLog {
	internal sealed class SimplifiedLog_1 : SimplifiedLog {
		internal SimplifiedLog_1() {
		}

		public bool IsEnabledLevel(Level level) {
			return false;
		}

		public void Log(Level level, object message, System.Exception t) {
			// ignored
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	/*
	 * An &quot;empty&quot; {@link SimplifiedLog} that does nothing
	 */
	public static readonly SimplifiedLog EMPTY = new SimplifiedLog_1();

	bool IsErrorEnabled() {
		return IsEnabledLevel(Level.SEVERE);
	}

	void Error(string msg) {
		Error(msg, null);
	}

	void Error(string msg, System.Exception err) {
		Log(Level.SEVERE, msg, err);
	}

	bool IsWarnEnabled() {
		return IsEnabledLevel(Level.WARNING);
	}

	void Warn(string msg) {
		Warn(msg, null);
	}

	void Warn(string msg, System.Exception err) {
		Log(Level.WARNING, msg, err);
	}

	bool IsInfoEnabled() {
		return IsEnabledLevel(Level.INFO);
	}

	void Info(string msg) {
		Info(msg, null);
	}

	void Info(string msg, System.Exception err) {
		Log(Level.INFO, msg, err);
	}

	bool IsDebugEnabled() {
		return IsEnabledLevel(Level.FINE);
	}

	void Debug(string msg) {
		Debug(msg, null);
	}

	void Debug(string msg, System.Exception err) {
		Log(Level.FINE, msg, err);
	}

	bool IsTraceEnabled() {
		return IsEnabledLevel(Level.FINER);
	}

	void Trace(string msg) {
		Trace(msg, null);
	}

	void Trace(string msg, System.Exception err) {
		Log(Level.FINER, msg, err);
	}

	bool IsEnabledLevel(Level level);

	void Log(Level level, object message) {
		Log(level, message, null);
	}

	void Log(Level level, object message, System.Exception t);

	public static bool IsErrorEnabled(Level level) {
		return SimplifiedLog.IsLoggable(level, Level.SEVERE);
	}

	public static bool IsWarnEnabled(Level level) {
		return SimplifiedLog.IsLoggable(level, Level.WARNING);
	}

	public static bool IsInfoEnabled(Level level) {
		return SimplifiedLog.IsLoggable(level, Level.INFO);
	}

	public static bool IsDebugEnabled(Level level) {
		return SimplifiedLog.IsLoggable(level, Level.FINE);
	}

	public static bool IsTraceEnabled(Level level) {
		return SimplifiedLog.IsLoggable(level, Level.FINER);
	}

	/*
	 * Verifies if the given level is above the required threshold for logging.
	 *
	 * @param  level     The {@link Level} to evaluate
	 * @param  threshold The threshold {@link Level}
	 * @return           {@code true} if the evaluated level is above the required threshold.
	 *                   <P>
	 *                   <B>Note(s):</B>
	 *                   </P>
	 *                   <UL>
	 *                   <LI>
	 *                   <P>
	 *                   If either argument is {@code null} then result is {@code false}.
	 *                   </P>
	 *                   </LI>
	 *
	 *                   <LI>
	 *                   <P>
	 *                   If the evaluated level is {@link Level#OFF} then result is {@code false} regardless of the
	 *                   threshold.
	 *                   </P>
	 *                   </LI>
	 *
	 *                   <LI>
	 *                   <P>
	 *                   If the threshold is {@link Level#ALL} and the evaluated level is <U>not</U> {@link Level#OFF}
	 *                   the result is {@code true}.
	 *                   </P>
	 *                   </LI>
	 *
	 *                   <LI>
	 *                   <P>
	 *                   Otherwise, the evaluated level {@link Level#intValue()} must be greater or equal to the
	 *                   threshold.
	 *                   </P>
	 *                   </LI>
	 *                   </UL>
	 */
	public static bool IsLoggable(Level level, Level threshold) {
		if ((level == null) || (threshold == null)) {
			return false;
		}
		else if (Level.OFF.Equals(level) || Level.OFF.Equals(threshold)) {
			return false;
		}
		else if (Level.ALL.Equals(threshold)) {
			return true;
		}
		else {
			return level.IntValue() >= threshold.IntValue();
		}
	}
}
