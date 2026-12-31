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

[Sharpen.JavaName("SimplifiedLog")]
public interface ISimplifiedLog {
	internal sealed class SimplifiedLog_1 : ISimplifiedLog {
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

	/// <summary>An &quot;empty&quot; <see cref="ISimplifiedLog"/> that does nothing</summary>
	[Sharpen.JavaName("EMPTY")] public static readonly ISimplifiedLog Empty = new SimplifiedLog_1();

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
		return ISimplifiedLog.IsLoggable(level, Level.SEVERE);
	}

	public static bool IsWarnEnabled(Level level) {
		return ISimplifiedLog.IsLoggable(level, Level.WARNING);
	}

	public static bool IsInfoEnabled(Level level) {
		return ISimplifiedLog.IsLoggable(level, Level.INFO);
	}

	public static bool IsDebugEnabled(Level level) {
		return ISimplifiedLog.IsLoggable(level, Level.FINE);
	}

	public static bool IsTraceEnabled(Level level) {
		return ISimplifiedLog.IsLoggable(level, Level.FINER);
	}

	/// <summary>Verifies if the given level is above the required threshold for logging.</summary>
	/// <param name="level">The <c>Level</c> to evaluate</param>
	/// <param name="threshold">The threshold <c>Level</c></param>
	/// <returns>
	/// <c>true</c> if the evaluated level is above the required threshold.
	///                   <para>
	///                   Note(s):
	///                   </para>
	///                   <list type="bullet">
	///                   <item><description>
	///                   <para>
	///                   If either argument is <c>null</c> then result is <c>false</c>.
	///                   </para>
	///                   </description></item>
	///
	///                   <item><description>
	///                   <para>
	///                   If the evaluated level is <c>Level.OFF</c> then result is <c>false</c> regardless of the
	///                   threshold.
	///                   </para>
	///                   </description></item>
	///
	///                   <item><description>
	///                   <para>
	///                   If the threshold is <c>Level.ALL</c> and the evaluated level is not <c>Level.OFF</c>
	///                   the result is <c>true</c>.
	///                   </para>
	///                   </description></item>
	///
	///                   <item><description>
	///                   <para>
	///                   Otherwise, the evaluated level <c>Level.intValue()</c> must be greater or equal to the
	///                   threshold.
	///                   </para>
	///                   </description></item>
	///                   </list>
	/// </returns>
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
