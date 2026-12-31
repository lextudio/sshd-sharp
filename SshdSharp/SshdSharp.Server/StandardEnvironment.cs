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
using IChannel = SshdSharp.Common.Channel.IChannel;
using PtyMode = SshdSharp.Common.Channel.PtyMode;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class StandardEnvironment : AbstractLoggingBean, IEnvironment {
	private readonly Map<global::SshdSharp.Server.Signal, Collection<ISignalListener>> listeners;

	private readonly Map<string, string> env;

	private readonly Map<PtyMode, int?> ptyModes;

	public StandardEnvironment() {
		listeners = new ConcurrentHashMap<global::SshdSharp.Server.Signal, Collection<ISignalListener>>(global::SshdSharp.Server.Signal.Signals.Size());
		env = new ConcurrentHashMap<string, string>();
		ptyModes = new ConcurrentHashMap<PtyMode, int?>(PtyMode.Modes.Size());
	}

	/*
	 * NOTE: we don't care if the collection is a Set or not - after all, we hold the listeners inside a Set, so even if
	 * we add several times the same listener to the same signal set, it is harmless
	 */
	public virtual void AddSignalListener(ISignalListener listener, Collection<global::SshdSharp.Server.Signal> signals) {
		ISignalListener.ValidateListener<ISignalListener>(listener);
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Server.Signal, Collection<global::SshdSharp.Server.Signal>>(signals, "No signals");
		foreach (global::SshdSharp.Server.Signal s in signals) {
			Collection<ISignalListener> list = GetSignalListeners(s, true);
			list.Add(listener);
		}
	}

	public virtual Map<string, string> Env => env;

	public virtual Map<PtyMode, int?> PtyModes => ptyModes;

	public virtual void RemoveSignalListener(ISignalListener listener) {
		if (listener == null) {
			return;
		}
		ISignalListener.ValidateListener<ISignalListener>(listener);
		foreach (global::SshdSharp.Server.Signal s in global::SshdSharp.Server.Signal.Signals) {
			Collection<ISignalListener> ls = GetSignalListeners(s, false);
			if (ls != null) {
				ls.Remove(listener);
			}
		}
	}

	public virtual void Signal(IChannel channel, global::SshdSharp.Server.Signal signal) {
		Collection<ISignalListener> ls = GetSignalListeners(signal, false);
		if (log.IsDebugEnabled()) {
			log.Debug("signal({})[{}] - listeners={}", channel, signal, ls);
		}
		if (GenericUtils.IsEmpty(ls)) {
			return;
		}
		bool traceEnabled = log.IsTraceEnabled();
		foreach (ISignalListener l in ls) {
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

	/// <summary>
	/// Adds a variable to the environment. This method is called <c>set</c> according to the name of the
	/// appropriate posix command <c>set</c>
	/// </summary>
	/// <param name="key">environment variable name - never <c>null</c>/empty</param>
	/// <param name="value">environment variable value</param>
	public virtual void Set(string key, string value) {
		// TODO: listening for property changes would be nice too.
		Map<string, string> environ = Env;
		environ.Put(ValidateUtils.CheckNotNullAndNotEmpty(key, "Empty environment variable name"), value);
	}

	/// <summary>Retrieves the set of listeners registered for a signal</summary>
	/// <param name="signal">The specified <see cref="global::SshdSharp.Server.Signal"/></param>
	/// <param name="create">If <c>true</c> and no current listeners are mapped then creates a new <c>Collection</c></param>
	/// <returns>
	/// The <c>Collection</c> of listeners registered for the signal - may be <c>null</c> in case
	///                <c>create</c> is <c>false</c>
	/// </returns>
	protected internal virtual Collection<ISignalListener> GetSignalListeners(global::SshdSharp.Server.Signal signal, bool create) {
		Collection<ISignalListener> ls = listeners.Get(signal);
		if ((ls == null) && create) {
			lock (listeners) {
				ls = listeners.Get(signal);
				if (ls == null) {
					ls = new CopyOnWriteArraySet<ISignalListener>();
					listeners.Put(signal, ls);
				}
			}
		}
		return ls;
	}

	public override string ToString() {
		return "env=" + Env + ", modes=" + PtyModes;
	}
}
