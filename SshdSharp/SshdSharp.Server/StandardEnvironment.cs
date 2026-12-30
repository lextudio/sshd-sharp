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
namespace SshdSharp.Server;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class StandardEnvironment : AbstractLoggingBean, Environment {
	private readonly Map<global::SshdSharp.Server.Signal, Collection<SignalListener>> listeners;

	private readonly Map<string, string> env;

	private readonly Map<PtyMode, int?> ptyModes;

	public StandardEnvironment() {
		listeners = new ConcurrentHashMap<global::SshdSharp.Server.Signal, Collection<SignalListener>>(global::SshdSharp.Server.Signal.SIGNALS.Size());
		env = new ConcurrentHashMap<string, string>();
		ptyModes = new ConcurrentHashMap<PtyMode, int?>(PtyMode.MODES.Size());
	}

	/*
	 * NOTE: we don't care if the collection is a Set or not - after all, we hold the listeners inside a Set, so even if
	 * we add several times the same listener to the same signal set, it is harmless
	 */
	public virtual void AddSignalListener(SignalListener listener, Collection<global::SshdSharp.Server.Signal> signals) {
		SignalListener.ValidateListener<SignalListener>(listener);
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Server.Signal, Collection<global::SshdSharp.Server.Signal>>(signals, "No signals");
		foreach (global::SshdSharp.Server.Signal s in signals) {
			Collection<SignalListener> list = GetSignalListeners(s, true);
			list.Add(listener);
		}
	}

	public virtual Map<string, string> GetEnv() {
		return env;
	}

	public virtual Map<PtyMode, int?> GetPtyModes() {
		return ptyModes;
	}

	public virtual void RemoveSignalListener(SignalListener listener) {
		if (listener == null) {
			return;
		}
		SignalListener.ValidateListener<SignalListener>(listener);
		foreach (global::SshdSharp.Server.Signal s in global::SshdSharp.Server.Signal.SIGNALS) {
			Collection<SignalListener> ls = GetSignalListeners(s, false);
			if (ls != null) {
				ls.Remove(listener);
			}
		}
	}

	public virtual void Signal(global::SshdSharp.Common.Channel.Channel channel, global::SshdSharp.Server.Signal signal) {
		Collection<SignalListener> ls = GetSignalListeners(signal, false);
		if (log.IsDebugEnabled()) {
			log.Debug("signal({})[{}] - listeners={}", channel, signal, ls);
		}
		if (GenericUtils.IsEmpty(ls)) {
			return;
		}
		bool traceEnabled = log.IsTraceEnabled();
		foreach (SignalListener l in ls) {
			try {
				l.Signal(channel, signal);
				if (traceEnabled) {
					log.Trace("signal({}) Signal {} to {}", channel, signal, l);
				}
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				log.Warn("signal({}) Failed ({}) to signal {} to listener={}: {}", channel, e.GetType().GetSimpleName(), signal, l, e.Message);
			}
		}
	}

	/*
	 * Adds a variable to the environment. This method is called <code>set</code> according to the name of the
	 * appropriate posix command <code>set</code>
	 *
	 * @param key   environment variable name - never {@code null}/empty
	 * @param value environment variable value
	 */
	public virtual void Set(string key, string value) {
		// TODO: listening for property changes would be nice too.
		Map<string, string> environ = GetEnv();
		environ.Put(ValidateUtils.CheckNotNullAndNotEmpty(key, "Empty environment variable name"), value);
	}

	/*
	 * Retrieves the set of listeners registered for a signal
	 *
	 * @param  signal The specified {@link Signal}
	 * @param  create If {@code true} and no current listeners are mapped then creates a new {@link Collection}
	 * @return        The {@link Collection} of listeners registered for the signal - may be {@code null} in case
	 *                <tt>create</tt> is {@code false}
	 */
	protected internal virtual Collection<SignalListener> GetSignalListeners(global::SshdSharp.Server.Signal signal, bool create) {
		Collection<SignalListener> ls = listeners.Get(signal);
		if ((ls == null) && create) {
			lock (listeners) {
				ls = listeners.Get(signal);
				if (ls == null) {
					ls = new CopyOnWriteArraySet<SignalListener>();
					listeners.Put(signal, ls);
				}
			}
		}
		return ls;
	}

	public override string ToString() {
		return "env=" + GetEnv() + ", modes=" + GetPtyModes();
	}
}
