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
namespace SshdSharp.Common.Session;

using Sharpen;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;

/// <summary>
/// Marker interface for classes that allow to add/remove session listeners. Note: if adding/removing listeners
/// while connections are being established and/or torn down there are no guarantees as to the order of the calls to the
/// recently added/removed listener's methods in the interim. The correct order is guaranteed only as of the next
/// session after the listener has been added/removed.
/// </summary>
[Sharpen.JavaName("SessionListenerManager")]
public interface ISessionListenerManager {
	/// <summary>Add a session listener.</summary>
	/// <param name="listener">The <see cref="ISessionListener"/> to add - not <c>null</c></param>
	void AddSessionListener(ISessionListener listener);

	/// <summary>Remove a session listener.</summary>
	/// <param name="listener">The <see cref="ISessionListener"/> to remove</param>
	void RemoveSessionListener(ISessionListener listener);

	/// <summary>
	/// A (never <c>null</c> proxy <see cref="ISessionListener"/> that represents all the currently registered
	///         listeners. Any method invocation on the proxy is replicated to the currently registered listeners
	/// </summary>
	/// <value>
	/// A (never <c>null</c> proxy <see cref="ISessionListener"/> that represents all the currently registered
	///         listeners. Any method invocation on the proxy is replicated to the currently registered listeners
	/// </value>
	ISessionListener SessionListenerProxy { get; }

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession> SessionClosed {
		add => Sharpen.Events.Add(this, "SessionClosed", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionClosed = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionClosed", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession> SessionCreated {
		add => Sharpen.Events.Add(this, "SessionCreated", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionCreated = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionCreated", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, int, string, string, bool> SessionDisconnect {
		add => Sharpen.Events.Add(this, "SessionDisconnect", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionDisconnect = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionDisconnect", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession> SessionEstablished {
		add => Sharpen.Events.Add(this, "SessionEstablished", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionEstablished = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionEstablished", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, ISessionListener.Event> SessionEvent {
		add => Sharpen.Events.Add(this, "SessionEvent", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionEvent = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionEvent", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, System.Exception> SessionException {
		add => Sharpen.Events.Add(this, "SessionException", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionException = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionException", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, Map<KexProposalOption, string>, Map<KexProposalOption, string>, Map<KexProposalOption, string>, System.Exception> SessionNegotiationEnd {
		add => Sharpen.Events.Add(this, "SessionNegotiationEnd", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationEnd = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationEnd", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, Map<KexProposalOption, string>> SessionNegotiationOptionsCreated {
		add => Sharpen.Events.Add(this, "SessionNegotiationOptionsCreated", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationOptionsCreated = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationOptionsCreated", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, Map<KexProposalOption, string>, Map<KexProposalOption, string>> SessionNegotiationStart {
		add => Sharpen.Events.Add(this, "SessionNegotiationStart", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationStart = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationStart", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, string, List<string>> SessionPeerIdentificationLine {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationLine", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationLine = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationLine", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, string, List<string>> SessionPeerIdentificationReceived {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationReceived", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationReceived = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationReceived", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	event System.Action<ISession, string, List<string>> SessionPeerIdentificationSend {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationSend", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationSend = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationSend", value);
	}
}
