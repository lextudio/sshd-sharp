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

/// <summary>
/// Serves as a common base class for the vast majority of classes that require some kind of logging. Facilitates quick
/// and easy replacement of the actual used logger from one framework to another
/// </summary>
public abstract class AbstractLoggingBean {
	protected internal readonly Logger log;

	private readonly AtomicReference<ISimplifiedLog> simplifiedLog = new AtomicReference<ISimplifiedLog>();

	/// <summary>Default constructor - creates a logger using the full class name</summary>
	/// <seealso cref="AbstractLoggingBean"/>
	protected internal AbstractLoggingBean() : this((Logger)(null)) {
	}

	/// <summary>
	/// Create a logger for instances of the same class for which we might want to have a &quot;discriminator&quot; for
	/// them
	/// </summary>
	/// <param name="discriminator">The discriminator value - ignored if <c>null</c> or empty</param>
	protected internal AbstractLoggingBean(string discriminator) {
		string name = this.GetType().GetName();
		if (GenericUtils.IsNotEmpty(Strings.Chars(discriminator))) {
			name += "[" + discriminator + "]";
		}
		log = LoggerFactory.GetLogger(name);
	}

	/// <param name="logger">
	/// The <c>Logger</c> instance to use - if <c>null</c> then one is retrieved using the full class
	///               name
	/// </param>
	protected internal AbstractLoggingBean(Logger logger) {
		log = (logger == null) ? LoggerFactory.GetLogger(this.GetType()) : logger;
	}

	protected internal virtual ISimplifiedLog SimplifiedLogger {
		get {
			ISimplifiedLog logger;
			lock (simplifiedLog) {
				logger = simplifiedLog.Get();
				if (logger == null) {
					logger = LoggingUtils.Wrap(log);
				}
			}
			return logger;
		}
	}

	protected internal virtual void Debug(string message, object o1, object o2, System.Exception t) {
		LoggingUtils.Debug(log, message, o1, o2, t);
	}

	protected internal virtual void Debug(string message, object o1, object o2, object o3, System.Exception t) {
		LoggingUtils.Debug(log, message, o1, o2, o3, t);
	}

	protected internal virtual void Debug(string message, object o1, object o2, object o3, object o4, System.Exception t) {
		LoggingUtils.Debug(log, message, o1, o2, o3, o4, t);
	}

	protected internal virtual void Debug(string message, object o1, object o2, object o3, object o4, object o5, System.Exception t) {
		LoggingUtils.Debug(log, message, o1, o2, o3, o4, o5, t);
	}

	protected internal virtual void Debug(string message, object o1, object o2, object o3, object o4, object o5, object o6, System.Exception t) {
		LoggingUtils.Debug(log, message, o1, o2, o3, o4, o5, o6, t);
	}

	protected internal virtual void Info(string message, object o1, object o2, System.Exception t) {
		LoggingUtils.Info(log, message, o1, o2, t);
	}

	protected internal virtual void Info(string message, object o1, object o2, object o3, System.Exception t) {
		LoggingUtils.Info(log, message, o1, o2, o3, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, object o3, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, o3, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, object o3, object o4, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, o3, o4, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, object o3, object o4, object o5, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, o3, o4, o5, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, object o3, object o4, object o5, object o6, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, o3, o4, o5, o6, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, object o3, object o4, object o5, object o6, object o7, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, o3, o4, o5, o6, o7, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, object o3, object o4, object o5, object o6, object o7, object o8, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, o3, o4, o5, o6, o7, o8, t);
	}

	protected internal virtual void Warn(string message, object o1, object o2, object o3, object o4, object o5, object o6, object o7, object o8, object o9, System.Exception t) {
		LoggingUtils.Warn(log, message, o1, o2, o3, o4, o5, o6, o7, o8, o9, t);
	}

	protected internal virtual void Error(string message, object o1, object o2, System.Exception t) {
		LoggingUtils.Error(log, message, o1, o2, t);
	}

	protected internal virtual void Error(string message, object o1, object o2, object o3, System.Exception t) {
		LoggingUtils.Error(log, message, o1, o2, o3, t);
	}

	protected internal virtual void Error(string message, object o1, object o2, object o3, object o4, System.Exception t) {
		LoggingUtils.Error(log, message, o1, o2, o3, o4, t);
	}

	protected internal virtual void Error(string message, object o1, object o2, object o3, object o4, object o5, System.Exception t) {
		LoggingUtils.Error(log, message, o1, o2, o3, o4, o5, t);
	}

	protected internal virtual void Error(string message, object o1, object o2, object o3, object o4, object o5, object o6, System.Exception t) {
		LoggingUtils.Error(log, message, o1, o2, o3, o4, o5, o6, t);
	}
}
