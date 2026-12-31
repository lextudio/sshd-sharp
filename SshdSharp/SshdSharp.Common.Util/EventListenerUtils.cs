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
namespace SshdSharp.Common.Util;

using Sharpen;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelListener = SshdSharp.Common.Channel.ChannelListener;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using PortForwardingEventListener = SshdSharp.Common.Forward.PortForwardingEventListener;
using Session = SshdSharp.Common.Session.Session;
using SessionListener = SshdSharp.Common.Session.SessionListener;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

public sealed class EventListenerUtils {
	/// <summary>
	/// A special &quot;comparator&quot; whose only purpose is to ensure there are no same references in a listener's set
	/// - to be used in conjunction with a <c>TreeSet</c> as its comparator
	/// </summary>
	[Sharpen.JavaName("LISTENER_INSTANCE_COMPARATOR")] public static readonly Comparator<EventListener> ListenerInstanceComparator = new ComparatorLambda<EventListener>((l1, l2) => {
		if (l1 == l2) {
			return 0;
		}
		else if (l1 == null) {
			return 1;
		}
		else if (l2 == null) {
			return -1;
		}
		System.Type c1 = l1.GetType();
		System.Type c2 = l2.GetType();
		int nRes = Integer.Compare(l1.GetHashCode(), l2.GetHashCode());
		if (nRes != 0) {
			return nRes;
		}
		nRes = Integer.Compare(JavaSystem.IdentityHashCode(l1), JavaSystem.IdentityHashCode(l2));
		if (nRes != 0) {
			return nRes;
		}
		if (c1 != c2) {
			return c1.GetName().CompareToOrdinal(c2.GetName());
		}
		string s1 = Objects.ToString(l1.ToString(), "");
		string s2 = Objects.ToString(l2.ToString(), "");
		nRes = s1.CompareToOrdinal(s2);
		if (nRes != 0) {
			return nRes;
		}
		throw new System.NotSupportedException("Ran out of options to compare instance of " + s1 + " vs. " + s2);
	});

	private EventListenerUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <typeparam name="L">Type of <see cref="SshdEventListener"/> contained in the set</typeparam>
	/// <param name="listeners">The listeners to pre-add to the create set - ignored if (@code null}/empty</param>
	/// <returns>
	/// A (synchronized) <c>Set</c> for containing the listeners ensuring that if same listener
	///                   instance is added repeatedly only one instance is actually contained
	/// </returns>
	public static Set<L> SynchronizedListenersSet<L>(Collection<L> listeners) where L : SshdEventListener {
		Set<L> s = SynchronizedListenersSet<L>();
		if (GenericUtils.Size(listeners) > 0) {
			s.AddAll(listeners);
		}
		return s;
	}

	/// <typeparam name="L">Type of <see cref="SshdEventListener"/> contained in the set</typeparam>
	/// <returns>
	/// A (synchronized) <c>Set</c> for containing the listeners ensuring that if same listener instance is
	///             added repeatedly only one instance is actually contained
	/// </returns>
	/// <seealso cref="EventListenerUtils.ListenerInstanceComparator"/>
	public static Set<L> SynchronizedListenersSet<L>() where L : SshdEventListener {
		return Collections.SynchronizedSet<L>(new TreeSet<L>(new ComparatorLambda<L>((l1, l2) => ListenerInstanceComparator.Compare(l1, l2))));
	}

	/// <summary>The body of one call of a listener.</summary>
	internal interface Call<T> {
		void On(T listener);
	}

	internal sealed class CallLambda<T>(System.Action<T> body) : Call<T> {
		public void On(T a0) {
			body(a0);
		}
	}

	/* Tells each of several listeners, in their order, and then throws what went wrong. */
	/// <summary>What every <see cref="EventListenerUtils.Fan{T}"/> is, whatever it fans out to.</summary>
	internal interface FanOut {
	}

	internal abstract class Fan<T> : EventListenerUtils.FanOut where T : SshdEventListener {
		internal readonly Iterable<T> listeners;

		internal Fan(Iterable<T> listeners) {
			this.listeners = Objects.RequireNonNull<Iterable<T>>(listeners, "No listeners container provided");
		}

		internal void Each(EventListenerUtils.Call<T> call) {
			System.Exception err = null;
			foreach (T l in listeners) {
				try {
					call.On(l);
				}
				catch (System.Exception t) {
					err = ExceptionUtils.AccumulateException<System.Exception>(err, ExceptionUtils.PeelException(t));
				}
			}
			if (err != null) {
				EventListenerUtils.Fan.Sneak<System.Exception>(err);
			}
		}
	}

	internal static class Fan {
		internal static void Sneak<E>(System.Exception e) where E : System.Exception {
			throw (E)(object)e;
		}
	}

	internal sealed class ChannelListenerFan : EventListenerUtils.Fan<ChannelListener>, ChannelListener {
		internal ChannelListenerFan(Iterable<ChannelListener> listeners) : base(listeners) {
		}

		public void ChannelInitialized(Channel channel) {
			Each(new EventListenerUtils.CallLambda<ChannelListener>((l) => l.ChannelInitialized(channel)));
		}

		public void ChannelOpenSuccess(Channel channel) {
			Each(new EventListenerUtils.CallLambda<ChannelListener>((l) => l.ChannelOpenSuccess(channel)));
		}

		public void ChannelOpenFailure(Channel channel, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<ChannelListener>((l) => l.ChannelOpenFailure(channel, reason)));
		}

		public void ChannelStateChanged(Channel channel, string hint) {
			Each(new EventListenerUtils.CallLambda<ChannelListener>((l) => l.ChannelStateChanged(channel, hint)));
		}

		public void ChannelClosed(Channel channel, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<ChannelListener>((l) => l.ChannelClosed(channel, reason)));
		}
	}

	internal sealed class SessionListenerFan : EventListenerUtils.Fan<SessionListener>, SessionListener {
		internal SessionListenerFan(Iterable<SessionListener> listeners) : base(listeners) {
		}

		public void SessionEstablished(Session session) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionEstablished(session)));
		}

		public void SessionCreated(Session session) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionCreated(session)));
		}

		public void SessionPeerIdentificationSend(Session session, string version, List<string> extraLines) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionPeerIdentificationSend(session, version, extraLines)));
		}

		public void SessionPeerIdentificationLine(Session session, string line, List<string> extraLines) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionPeerIdentificationLine(session, line, extraLines)));
		}

		public void SessionPeerIdentificationReceived(Session session, string version, List<string> extraLines) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionPeerIdentificationReceived(session, version, extraLines)));
		}

		public void SessionNegotiationOptionsCreated(Session session, Map<KexProposalOption, string> proposal) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionNegotiationOptionsCreated(session, proposal)));
		}

		public void SessionNegotiationStart(Session session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionNegotiationStart(session, clientProposal, serverProposal)));
		}

		public void SessionNegotiationEnd(Session session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal, Map<KexProposalOption, string> negotiatedOptions, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionNegotiationEnd(session, clientProposal, serverProposal, negotiatedOptions, reason)));
		}

		public void SessionEvent(Session session, SessionListener.Event @event) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionEvent(session, @event)));
		}

		public void SessionException(Session session, System.Exception t) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionException(session, t)));
		}

		public void SessionDisconnect(Session session, int reason, string msg, string language, bool initiator) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionDisconnect(session, reason, msg, language, initiator)));
		}

		public void SessionClosed(Session session) {
			Each(new EventListenerUtils.CallLambda<SessionListener>((l) => l.SessionClosed(session)));
		}
	}

	internal sealed class PortForwardingEventListenerFan : EventListenerUtils.Fan<PortForwardingEventListener>, PortForwardingEventListener {
		internal PortForwardingEventListenerFan(Iterable<PortForwardingEventListener> listeners) : base(listeners) {
		}

		public void EstablishingExplicitTunnel(Session session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.EstablishingExplicitTunnel(session, local, remote, localForwarding)));
		}

		public void EstablishedExplicitTunnel(Session session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding, SshdSocketAddress boundAddress, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.EstablishedExplicitTunnel(session, local, remote, localForwarding, boundAddress, reason)));
		}

		public void TearingDownExplicitTunnel(Session session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.TearingDownExplicitTunnel(session, address, localForwarding, remoteAddress)));
		}

		public void TornDownExplicitTunnel(Session session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.TornDownExplicitTunnel(session, address, localForwarding, remoteAddress, reason)));
		}

		public void EstablishingDynamicTunnel(Session session, SshdSocketAddress local) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.EstablishingDynamicTunnel(session, local)));
		}

		public void EstablishedDynamicTunnel(Session session, SshdSocketAddress local, SshdSocketAddress boundAddress, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.EstablishedDynamicTunnel(session, local, boundAddress, reason)));
		}

		public void TearingDownDynamicTunnel(Session session, SshdSocketAddress address) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.TearingDownDynamicTunnel(session, address)));
		}

		public void TornDownDynamicTunnel(Session session, SshdSocketAddress address, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<PortForwardingEventListener>((l) => l.TornDownDynamicTunnel(session, address, reason)));
		}
	}

	/// <summary>Without a proxy that is made while the program runs: not every system allows that.</summary>
	public static ChannelListener Channels(Iterable<ChannelListener> listeners) {
		return new EventListenerUtils.ChannelListenerFan(listeners);
	}

	public static SessionListener Sessions(Iterable<SessionListener> listeners) {
		return new EventListenerUtils.SessionListenerFan(listeners);
	}

	public static PortForwardingEventListener Tunnels(Iterable<PortForwardingEventListener> listeners) {
		return new EventListenerUtils.PortForwardingEventListenerFan(listeners);
	}

	public static bool IsFan(object listener) {
		return listener is EventListenerUtils.FanOut;
	}
}
