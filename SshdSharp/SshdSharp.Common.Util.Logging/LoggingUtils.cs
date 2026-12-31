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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ReflectionUtils = SshdSharp.Common.Util.ReflectionUtils;

public sealed class LoggingUtils {
	private LoggingUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <summary>
	/// Scans using reflection API for all fields that are <c>public static final</c> that start with the given common
	/// prefix (case sensitive) and are of type <c>Number</c>.
	/// </summary>
	/// <param name="clazz">The <c>Class</c> to query</param>
	/// <param name="commonPrefix">The expected common prefix</param>
	/// <returns>
	/// A <c>NavigableMap</c> of all the matching fields, where key=the field's <c>Integer</c>
	///                      value and mapping=the field's name
	/// </returns>
	/// <seealso cref="LoggingUtils.GenerateMnemonicMap"/>
	public static NavigableMap<int?, string> GenerateMnemonicMap(System.Type clazz, string commonPrefix) {
		return GenerateMnemonicMap(clazz, new PredicateLambda<Field>((f) => {
			string name = f.GetName();
			return name.StartsWithOrdinal(commonPrefix);
		}));
	}

	/// <summary>
	/// Scans using reflection API for all numeric <c>public static final</c> fields that are also accepted by
	/// the predicate. Any field that is not such or fail to retrieve its value, or has a duplicate value is
	/// silently skipped.
	/// </summary>
	/// <param name="clazz">The <c>Class</c> to query</param>
	/// <param name="acceptor">
	/// The <c>Predicate</c> used to decide whether to process the <c>Field</c> (besides being a
	///                  <c>Number</c> and <c>public static final</c>).
	/// </param>
	/// <returns>
	/// A <c>NavigableMap</c> of all the matching fields, where key=the field's <c>Integer</c> value
	///                  and mapping=the field's name
	/// </returns>
	/// <seealso cref="LoggingUtils.GetMnemonicFields"/>
	public static NavigableMap<int?, string> GenerateMnemonicMap(System.Type clazz, Predicate<Field> acceptor) {
		Collection<Field> fields = GetMnemonicFields(clazz, acceptor);
		if (GenericUtils.IsEmpty(fields)) {
			return Collections.EmptyNavigableMap<int?, string>();
		}
		NavigableMap<int?, string> result = new TreeMap<int?, string>(Comparator.NaturalOrder<int?>());
		foreach (Field f in fields) {
			string name = f.GetName();
			try {
				object value = (object)f.Get(null);
				string prev = result.Put(NumberUtils.ToInteger(value), name);
				if (prev != null) {
					// noinspection UnnecessaryContinue
					continue;
					// debug breakpoint
				}
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				// noinspection UnnecessaryContinue
				continue;
				// debug breakpoint
			}
		}
		return result;
	}

	/// <summary>
	/// Scans using reflection API for all numeric <c>public static final</c> fields that have a common prefix
	/// and whose value is used by several of the other matching fields
	/// </summary>
	/// <param name="clazz">The <c>Class</c> to query</param>
	/// <param name="commonPrefix">The expected common prefix</param>
	/// <returns>
	/// A <c>Map</c> of all the mnemonic fields names whose value is the same as other fields in
	///                      this map. The key is the field's name and value is its associated opcode.
	/// </returns>
	/// <seealso cref="LoggingUtils.GetAmbiguousMenmonics"/>
	public static Map<string, int?> GetAmbiguousMenmonics(System.Type clazz, string commonPrefix) {
		return GetAmbiguousMenmonics(clazz, new PredicateLambda<Field>((f) => {
			string name = f.GetName();
			return name.StartsWithOrdinal(commonPrefix);
		}));
	}

	/// <summary>
	/// Scans using reflection API for all numeric <c>public static final</c> fields that are also accepted by
	/// the predicate and whose value is used by several of the other matching fields
	/// </summary>
	/// <param name="clazz">The <c>Class</c> to query</param>
	/// <param name="acceptor">
	/// The <c>Predicate</c> used to decide whether to process the <c>Field</c> (besides being a
	///                  <c>Number</c> and <c>public static final</c>).
	/// </param>
	/// <returns>
	/// A <c>Map</c> of all the mnemonic fields names whose value is the same as other fields in this
	///                  map. The key is the field's name and value is its associated opcode.
	/// </returns>
	/// <seealso cref="LoggingUtils.GetMnemonicFields"/>
	public static Map<string, int?> GetAmbiguousMenmonics(System.Type clazz, Predicate<Field> acceptor) {
		Collection<Field> fields = GetMnemonicFields(clazz, acceptor);
		if (GenericUtils.IsEmpty(fields)) {
			return Collections.EmptyMap<string, int?>();
		}
		Map<string, int?> result = new TreeMap<string, int?>(Strings.CASE_INSENSITIVE_ORDER);
		Map<int?, List<string>> opcodesMap = new TreeMap<int?, List<string>>(Comparator.NaturalOrder<int?>());
		foreach (Field f in fields) {
			string name = f.GetName();
			try {
				object value = (object)f.Get(null);
				int? key = NumberUtils.ToInteger(value);
				List<string> nameList = opcodesMap.Get(key);
				if (nameList == null) {
					nameList = new ArrayList<string>();
					opcodesMap.Put(key, nameList);
				}
				nameList.Add(name);
				int numOpcodes = nameList.Size();
				if (numOpcodes > 1) {
					result.Put(name, key);
					if (numOpcodes == 2) {
						// add the 1st name as well
						result.Put(nameList.Get(0), key);
					}
				}
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				continue;
				// debug breakpoint
			}
		}
		return result;
	}

	/// <summary>
	/// Scans using reflection API for all numeric <c>public static final</c> fields that are also accepted by
	/// the predicate.
	/// </summary>
	/// <param name="clazz">The <c>Class</c> to query</param>
	/// <param name="acceptor">
	/// The <c>Predicate</c> used to decide whether to process the <c>Field</c> (besides being a
	///                  <c>Number</c> and <c>public static final</c>).
	/// </param>
	/// <returns>A <c>Collection</c> of all the fields that have satisfied all conditions</returns>
	public static Collection<Field> GetMnemonicFields(System.Type clazz, Predicate<Field> acceptor) {
		return ReflectionUtils.GetMatchingFields(clazz, new PredicateLambda<Field>((f) => {
			int mods = f.GetModifiers();
			if ((!Modifier.IsPublic(mods)) || (!Modifier.IsStatic(mods)) || (!Modifier.IsFinal(mods))) {
				return false;
			}
			System.Type type = f.GetType();
			if (!NumberUtils.IsNumericClass(type)) {
				return false;
			}
			return acceptor.Test(f);
		}));
	}

	internal sealed class SimplifiedLog_1 : ISimplifiedLog {
		internal SimplifiedLog_1(Logger val_logger) {
			this.val_logger = val_logger;
		}

		public void Log(Level level, object message, System.Exception t) {
			if (IsEnabledLevel(level)) {
				LoggingUtils.LogMessage(val_logger, level, message, t);
			}
		}

		public bool IsEnabledLevel(Level level) {
			return LoggingUtils.IsLoggable(val_logger, level);
		}

		internal readonly Logger val_logger;
	}

	public static ISimplifiedLog Wrap(Logger logger) {
		if (logger == null) {
			return ISimplifiedLog.Empty;
		}
		else {
			return new SimplifiedLog_1(logger);
		}
	}

	// NOTE: assume that level enabled has been checked !!!
	public static void LogMessage(Logger logger, Level level, object message, System.Exception t) {
		if ((logger == null) || (level == null) || Level.OFF.Equals(level)) {
			return;
		}
		else if (Level.SEVERE.Equals(level)) {
			logger.Error(Objects.ToString(message), t);
		}
		else if (Level.WARNING.Equals(level)) {
			logger.Warn(Objects.ToString(message), t);
		}
		else if (Level.INFO.Equals(level) || Level.ALL.Equals(level)) {
			logger.Info(Objects.ToString(message), t);
		}
		else if (Level.CONFIG.Equals(level) || Level.FINE.Equals(level)) {
			logger.Debug(Objects.ToString(message), t);
		}
		else {
			logger.Trace(Objects.ToString(message), t);
		}
	}

	/// <param name="logger">The <c>Logger</c> instance - ignored if <c>null</c></param>
	/// <param name="level">The validate log <c>Level</c> - ignored if <c>null</c></param>
	/// <returns>
	/// <para>
	///                <c>true</c> if the level is enabled for the logger. The mapping of the level to the logger is as
	///                follows:
	///                </para>
	///                <list type="bullet">
	///                <item><description><c>Level.OFF</c> always returns <c>false</c></description></item>
	///                <item><description><c>Level.SEVERE</c> returns <c>Logger.isErrorEnabled()</c></description></item>
	///                <item><description><c>Level.WARNING</c> returns <c>Logger.isWarnEnabled()</c></description></item>
	///                <item><description><c>Level.INFO</c> and <c>Level.ALL</c> returns <c>Logger.isInfoEnabled()</c></description></item>
	///                <item><description><c>Level.CONFIG</c> and <c>Level.FINE</c> returns <c>Logger.isDebugEnabled()</c></description></item>
	///                <item><description>All other levels return <c>Logger.isTraceEnabled()</c></description></item>
	///                </list>
	/// </returns>
	public static bool IsLoggable(Logger logger, Level level) {
		if ((logger == null) || (level == null) || Level.OFF.Equals(level)) {
			return false;
		}
		else if (Level.SEVERE.Equals(level)) {
			return logger.IsErrorEnabled();
		}
		else if (Level.WARNING.Equals(level)) {
			return logger.IsWarnEnabled();
		}
		else if (Level.INFO.Equals(level) || Level.ALL.Equals(level)) {
			return logger.IsInfoEnabled();
		}
		else if (Level.CONFIG.Equals(level) || Level.FINE.Equals(level)) {
			return logger.IsDebugEnabled();
		}
		else {
			return logger.IsTraceEnabled();
		}
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <param name="level">
	/// The log <c>Level</c> mapped as follows:
	///
	///                <list type="bullet">
	///                <item><description><c>Level.OFF</c> - <see cref="LoggingUtils.NologClosure"/></description></item>
	///                <item><description><c>Level.SEVERE</c> - <see cref="LoggingUtils.ErrorClosure"/></description></item>
	///                <item><description><c>Level.WARNING</c> - <see cref="LoggingUtils.WarnClosure"/></description></item>
	///                <item><description><c>Level.INFO</c>/<c>Level.ALL</c> - <see cref="LoggingUtils.InfoClosure"/></description></item>
	///                <item><description><c>Level.CONFIG</c>/<c>Level.FINE</c> - <see cref="LoggingUtils.DebugClosure"/></description></item>
	///                <item><description>All others - <see cref="LoggingUtils.TraceClosure"/></description></item>
	///                </list>
	/// </param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if the specific level is enabled
	/// </returns>
	public static Consumer<T> LoggingClosure<T>(Logger logger, Level level) {
		return LoggingClosure<T>(logger, level, null);
	}

	public static Consumer<T> LoggingClosure<T>(Logger logger, Level level, System.Exception t) {
		Objects.RequireNonNull<Level>(level, "No level provided");
		if (Level.OFF.Equals(level)) {
			return NologClosure<T>(logger);
		}
		else if (Level.SEVERE.Equals(level)) {
			return ErrorClosure<T>(logger, t);
		}
		else if (Level.WARNING.Equals(level)) {
			return WarnClosure<T>(logger, t);
		}
		else if (Level.INFO.Equals(level) || Level.ALL.Equals(level)) {
			return InfoClosure<T>(logger, t);
		}
		else if (Level.CONFIG.Equals(level) || Level.FINE.Equals(level)) {
			return DebugClosure<T>(logger, t);
		}
		else {
			return TraceClosure<T>(logger, t);
		}
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <returns>A consumer whose <c>Consumer.accept(Object)</c> method logs nothing when invoked</returns>
	public static Consumer<T> NologClosure<T>(Logger logger) {
		Objects.RequireNonNull<Logger>(logger, "No logger provided");
		return new ConsumerLambda<T>((t) => {
			/* do nothing */
		});
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isErrorEnabled()</c>
	/// </returns>
	public static Consumer<T> ErrorClosure<T>(Logger logger) {
		return ErrorClosure<T>(logger, null);
	}

	internal sealed class Consumer_2<T> : Consumer<T> {
		internal Consumer_2(Logger val_logger, System.Exception val_thrown) {
			this.val_logger = val_logger;
			this.val_thrown = val_thrown;
		}

		public void Accept(T input) {
			if (val_logger.IsErrorEnabled()) {
				string msg = Strings.ValueOf(input);
				if (val_thrown == null) {
					val_logger.Error(msg);
				}
				else {
					val_logger.Error(msg, val_thrown);
				}
			}
		}

		public override string ToString() {
			return "ERROR";
		}

		internal readonly Logger val_logger;

		internal readonly System.Exception val_thrown;
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <param name="thrown">A <c>Throwable</c> to attach to the message - ignored if <c>null</c></param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isErrorEnabled()</c>
	/// </returns>
	public static Consumer<T> ErrorClosure<T>(Logger logger, System.Exception thrown) {
		Objects.RequireNonNull<Logger>(logger, "No logger provided");
		return new Consumer_2<T>(logger, thrown);
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isWarnEnabled()</c>
	/// </returns>
	public static Consumer<T> WarnClosure<T>(Logger logger) {
		return WarnClosure<T>(logger, null);
	}

	internal sealed class Consumer_3<T> : Consumer<T> {
		internal Consumer_3(Logger val_logger, System.Exception val_thrown) {
			this.val_logger = val_logger;
			this.val_thrown = val_thrown;
		}

		public void Accept(T input) {
			if (val_logger.IsWarnEnabled()) {
				string msg = Strings.ValueOf(input);
				if (val_thrown == null) {
					val_logger.Warn(msg);
				}
				else {
					val_logger.Warn(msg, val_thrown);
				}
			}
		}

		public override string ToString() {
			return "WARN";
		}

		internal readonly Logger val_logger;

		internal readonly System.Exception val_thrown;
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <param name="thrown">A <c>Throwable</c> to attach to the message - ignored if <c>null</c></param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isWarnEnabled()</c>
	/// </returns>
	public static Consumer<T> WarnClosure<T>(Logger logger, System.Exception thrown) {
		Objects.RequireNonNull<Logger>(logger, "No logger provided");
		return new Consumer_3<T>(logger, thrown);
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isInfoEnabled()</c>
	/// </returns>
	public static Consumer<T> InfoClosure<T>(Logger logger) {
		return InfoClosure<T>(logger, null);
	}

	internal sealed class Consumer_4<T> : Consumer<T> {
		internal Consumer_4(Logger val_logger, System.Exception val_thrown) {
			this.val_logger = val_logger;
			this.val_thrown = val_thrown;
		}

		public void Accept(T input) {
			if (val_logger.IsInfoEnabled()) {
				string msg = Strings.ValueOf(input);
				if (val_thrown == null) {
					val_logger.Info(msg);
				}
				else {
					val_logger.Info(msg, val_thrown);
				}
			}
		}

		public override string ToString() {
			return "INFO";
		}

		internal readonly Logger val_logger;

		internal readonly System.Exception val_thrown;
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <param name="thrown">A <c>Throwable</c> to attach to the message - ignored if <c>null</c></param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isInfoEnabled()</c>
	/// </returns>
	public static Consumer<T> InfoClosure<T>(Logger logger, System.Exception thrown) {
		Objects.RequireNonNull<Logger>(logger, "No logger provided");
		return new Consumer_4<T>(logger, thrown);
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isDebugEnabled()</c>
	/// </returns>
	public static Consumer<T> DebugClosure<T>(Logger logger) {
		return DebugClosure<T>(logger, null);
	}

	internal sealed class Consumer_5<T> : Consumer<T> {
		internal Consumer_5(Logger val_logger, System.Exception val_thrown) {
			this.val_logger = val_logger;
			this.val_thrown = val_thrown;
		}

		public void Accept(T input) {
			if (val_logger.IsDebugEnabled()) {
				string msg = Strings.ValueOf(input);
				if (val_thrown == null) {
					val_logger.Debug(msg);
				}
				else {
					val_logger.Debug(msg, val_thrown);
				}
			}
		}

		public override string ToString() {
			return "DEBUG";
		}

		internal readonly Logger val_logger;

		internal readonly System.Exception val_thrown;
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <param name="thrown">A <c>Throwable</c> to attach to the message - ignored if <c>null</c></param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isDebugEnabled()</c>
	/// </returns>
	public static Consumer<T> DebugClosure<T>(Logger logger, System.Exception thrown) {
		Objects.RequireNonNull<Logger>(logger, "No logger provided");
		return new Consumer_5<T>(logger, thrown);
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isTraceEnabled()</c>
	/// </returns>
	public static Consumer<T> TraceClosure<T>(Logger logger) {
		return TraceClosure<T>(logger, null);
	}

	internal sealed class Consumer_6<T> : Consumer<T> {
		internal Consumer_6(Logger val_logger, System.Exception val_thrown) {
			this.val_logger = val_logger;
			this.val_thrown = val_thrown;
		}

		public void Accept(T input) {
			if (val_logger.IsTraceEnabled()) {
				string msg = Strings.ValueOf(input);
				if (val_thrown == null) {
					val_logger.Trace(msg);
				}
				else {
					val_logger.Trace(msg, val_thrown);
				}
			}
		}

		public override string ToString() {
			return "TRACE";
		}

		internal readonly Logger val_logger;

		internal readonly System.Exception val_thrown;
	}

	/// <typeparam name="T">Generic message type consumer</typeparam>
	/// <param name="logger">The <c>Logger</c> instance to use</param>
	/// <param name="thrown">A <c>Throwable</c> to attach to the message - ignored if <c>null</c></param>
	/// <returns>
	/// A consumer whose <c>Consumer.accept(Object)</c> method logs the <c>String.valueOf(Object)</c>
	///                value of its argument if <c>Logger.isTraceEnabled()</c>
	/// </returns>
	public static Consumer<T> TraceClosure<T>(Logger logger, System.Exception thrown) {
		Objects.RequireNonNull<Logger>(logger, "No logger provided");
		return new Consumer_6<T>(logger, thrown);
	}

	/// <summary>
	/// Formats an <c>slf4j</c> message using its formatting structure - mainly the usage of positional arguments
	/// - e.g., &quot;Value1={}, Value2={}, ...&quot;
	/// </summary>
	/// <param name="format">The formatting instructions - ignored if <c>null</c>/empty</param>
	/// <param name="arguments">The formatting arguments - ignored if <c>null</c>/empty</param>
	/// <returns>The formatted message - or the format itself if no arguments or no format string</returns>
	public static string FormatMessage(string format, params object[] arguments) {
		if (GenericUtils.IsEmpty(Strings.Chars(format)) || GenericUtils.IsEmpty<object>(arguments)) {
			return format;
		}
		FormattingTuple tuple = MessageFormatter.ArrayFormat(format, arguments, null);
		return tuple.GetMessage();
	}

	public static void Debug(Logger log, string message, object o1, object o2, System.Exception t) {
		if (log.IsTraceEnabled() && (t != null)) {
			log.Debug(message, o1, o2, t);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug(message, o1, o2);
		}
	}

	public static void Debug(Logger log, string message, object o1, object o2, object o3, System.Exception t) {
		if (log.IsTraceEnabled() && (t != null)) {
			log.Debug(message, o1, o2, o3, t);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug(message, o1, o2, o3);
		}
	}

	public static void Debug(Logger log, string message, object o1, object o2, object o3, object o4, System.Exception t) {
		if (log.IsTraceEnabled() && (t != null)) {
			log.Debug(message, o1, o2, o3, o4, t);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug(message, o1, o2, o3, o4);
		}
	}

	public static void Debug(Logger log, string message, object o1, object o2, object o3, object o4, object o5, System.Exception t) {
		if (log.IsTraceEnabled() && (t != null)) {
			log.Debug(message, o1, o2, o3, o4, o5, t);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug(message, o1, o2, o3, o4, o5);
		}
	}

	public static void Debug(Logger log, string message, object o1, object o2, object o3, object o4, object o5, object o6, System.Exception t) {
		if (log.IsTraceEnabled() && (t != null)) {
			log.Debug(message, o1, o2, o3, o4, o5, o6, t);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug(message, o1, o2, o3, o4, o5, o6);
		}
	}

	public static void Info(Logger log, string message, object o1, object o2, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Info(message, o1, o2, t);
		}
		else {
			log.Info(message, o1, o2);
		}
	}

	public static void Info(Logger log, string message, object o1, object o2, object o3, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Info(message, o1, o2, o3, t);
		}
		else {
			log.Info(message, o1, o2, o3);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, t);
		}
		else {
			log.Warn(message, o1, o2);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, object o3, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, o3, t);
		}
		else {
			log.Warn(message, o1, o2, o3);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, object o3, object o4, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, o3, o4, t);
		}
		else {
			log.Warn(message, o1, o2, o3, o4);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, object o3, object o4, object o5, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, o3, o4, o5, t);
		}
		else {
			log.Warn(message, o1, o2, o3, o4, o5);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, object o3, object o4, object o5, object o6, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, o3, o4, o5, o6, t);
		}
		else {
			log.Warn(message, o1, o2, o3, o4, o5, o6);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, object o3, object o4, object o5, object o6, object o7, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, o3, o4, o5, o6, o7, t);
		}
		else {
			log.Warn(message, o1, o2, o3, o4, o5, o6, o7);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, object o3, object o4, object o5, object o6, object o7, object o8, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, o3, o4, o5, o6, o7, o8, t);
		}
		else {
			log.Warn(message, o1, o2, o3, o4, o5, o6, o7, o8);
		}
	}

	public static void Warn(Logger log, string message, object o1, object o2, object o3, object o4, object o5, object o6, object o7, object o8, object o9, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Warn(message, o1, o2, o3, o4, o5, o6, o7, o8, o9, t);
		}
		else {
			log.Warn(message, o1, o2, o3, o4, o5, o6, o7, o8, o9);
		}
	}

	public static void Error(Logger log, string message, object o1, object o2, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Error(message, o1, o2, t);
		}
		else {
			log.Error(message, o1, o2);
		}
	}

	public static void Error(Logger log, string message, object o1, object o2, object o3, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Error(message, o1, o2, o3, t);
		}
		else {
			log.Error(message, o1, o2, o3);
		}
	}

	public static void Error(Logger log, string message, object o1, object o2, object o3, object o4, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Error(message, o1, o2, o3, o4, t);
		}
		else {
			log.Error(message, o1, o2, o3, o4);
		}
	}

	public static void Error(Logger log, string message, object o1, object o2, object o3, object o4, object o5, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Error(message, o1, o2, o3, o4, o5, t);
		}
		else {
			log.Error(message, o1, o2, o3, o4, o5);
		}
	}

	public static void Error(Logger log, string message, object o1, object o2, object o3, object o4, object o5, object o6, System.Exception t) {
		if (log.IsDebugEnabled() && (t != null)) {
			log.Error(message, o1, o2, o3, o4, o5, o6, t);
		}
		else {
			log.Error(message, o1, o2, o3, o4, o5, o6);
		}
	}
}
