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
using IChannel = SshdSharp.Common.Channel.IChannel;
using IChannelListener = SshdSharp.Common.Channel.IChannelListener;
using IPortForwardingEventListener = SshdSharp.Common.Forward.IPortForwardingEventListener;
using ISession = SshdSharp.Common.Session.ISession;
using ISessionListener = SshdSharp.Common.Session.ISessionListener;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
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

	/// <typeparam name="L">Type of <see cref="ISshdEventListener"/> contained in the set</typeparam>
	/// <param name="listeners">The listeners to pre-add to the create set - ignored if (@code null}/empty</param>
	/// <returns>
	/// A (synchronized) <c>Set</c> for containing the listeners ensuring that if same listener
	///                   instance is added repeatedly only one instance is actually contained
	/// </returns>
	public static Set<L> SynchronizedListenersSet<L>(Collection<L> listeners) where L : ISshdEventListener {
		Set<L> s = SynchronizedListenersSet<L>();
		if (GenericUtils.Size(listeners) > 0) {
			s.AddAll(listeners);
		}
		return s;
	}

	/// <typeparam name="L">Type of <see cref="ISshdEventListener"/> contained in the set</typeparam>
	/// <returns>
	/// A (synchronized) <c>Set</c> for containing the listeners ensuring that if same listener instance is
	///             added repeatedly only one instance is actually contained
	/// </returns>
	/// <seealso cref="EventListenerUtils.ListenerInstanceComparator"/>
	public static Set<L> SynchronizedListenersSet<L>() where L : ISshdEventListener {
		return Collections.SynchronizedSet<L>(new TreeSet<L>(new ComparatorLambda<L>((l1, l2) => ListenerInstanceComparator.Compare(l1, l2))));
	}

	/// <summary>The body of one call of a listener.</summary>
	[Sharpen.JavaName("Call")]
	internal interface ICall<T> {
		void On(T listener);
	}

	internal sealed class CallLambda<T>(System.Action<T> body) : ICall<T> {
		public void On(T a0) {
			body(a0);
		}
	}

	/* Tells each of several listeners, in their order, and then throws what went wrong. */
	/// <summary>What every <see cref="EventListenerUtils.Fan{T}"/> is, whatever it fans out to.</summary>
	[Sharpen.JavaName("FanOut")]
	internal interface IFanOut {
	}

	internal abstract class Fan<T> : EventListenerUtils.IFanOut where T : ISshdEventListener {
		internal readonly Iterable<T> listeners;

		internal Fan(Iterable<T> listeners) {
			this.listeners = Objects.RequireNonNull<Iterable<T>>(listeners, "No listeners container provided");
		}

		internal void Each(EventListenerUtils.ICall<T> call) {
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

	internal sealed class ChannelListenerFan : EventListenerUtils.Fan<IChannelListener>, IChannelListener {
		internal ChannelListenerFan(Iterable<IChannelListener> listeners) : base(listeners) {
		}

		public void ChannelInitialized(IChannel channel) {
			Each(new EventListenerUtils.CallLambda<IChannelListener>((l) => l.ChannelInitialized(channel)));
		}

		public void ChannelOpenSuccess(IChannel channel) {
			Each(new EventListenerUtils.CallLambda<IChannelListener>((l) => l.ChannelOpenSuccess(channel)));
		}

		public void ChannelOpenFailure(IChannel channel, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<IChannelListener>((l) => l.ChannelOpenFailure(channel, reason)));
		}

		public void ChannelStateChanged(IChannel channel, string hint) {
			Each(new EventListenerUtils.CallLambda<IChannelListener>((l) => l.ChannelStateChanged(channel, hint)));
		}

		public void ChannelClosed(IChannel channel, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<IChannelListener>((l) => l.ChannelClosed(channel, reason)));
		}
	}

	internal sealed class SessionListenerFan : EventListenerUtils.Fan<ISessionListener>, ISessionListener {
		internal SessionListenerFan(Iterable<ISessionListener> listeners) : base(listeners) {
		}

		public void SessionEstablished(ISession session) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionEstablished(session)));
		}

		public void SessionCreated(ISession session) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionCreated(session)));
		}

		public void SessionPeerIdentificationSend(ISession session, string version, List<string> extraLines) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionPeerIdentificationSend(session, version, extraLines)));
		}

		public void SessionPeerIdentificationLine(ISession session, string line, List<string> extraLines) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionPeerIdentificationLine(session, line, extraLines)));
		}

		public void SessionPeerIdentificationReceived(ISession session, string version, List<string> extraLines) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionPeerIdentificationReceived(session, version, extraLines)));
		}

		public void SessionNegotiationOptionsCreated(ISession session, Map<KexProposalOption, string> proposal) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionNegotiationOptionsCreated(session, proposal)));
		}

		public void SessionNegotiationStart(ISession session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionNegotiationStart(session, clientProposal, serverProposal)));
		}

		public void SessionNegotiationEnd(ISession session, Map<KexProposalOption, string> clientProposal, Map<KexProposalOption, string> serverProposal, Map<KexProposalOption, string> negotiatedOptions, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionNegotiationEnd(session, clientProposal, serverProposal, negotiatedOptions, reason)));
		}

		public void SessionEvent(ISession session, ISessionListener.Event @event) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionEvent(session, @event)));
		}

		public void SessionException(ISession session, System.Exception t) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionException(session, t)));
		}

		public void SessionDisconnect(ISession session, int reason, string msg, string language, bool initiator) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionDisconnect(session, reason, msg, language, initiator)));
		}

		public void SessionClosed(ISession session) {
			Each(new EventListenerUtils.CallLambda<ISessionListener>((l) => l.SessionClosed(session)));
		}
	}

	internal sealed class PortForwardingEventListenerFan : EventListenerUtils.Fan<IPortForwardingEventListener>, IPortForwardingEventListener {
		internal PortForwardingEventListenerFan(Iterable<IPortForwardingEventListener> listeners) : base(listeners) {
		}

		public void EstablishingExplicitTunnel(ISession session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.EstablishingExplicitTunnel(session, local, remote, localForwarding)));
		}

		public void EstablishedExplicitTunnel(ISession session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding, SshdSocketAddress boundAddress, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.EstablishedExplicitTunnel(session, local, remote, localForwarding, boundAddress, reason)));
		}

		public void TearingDownExplicitTunnel(ISession session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.TearingDownExplicitTunnel(session, address, localForwarding, remoteAddress)));
		}

		public void TornDownExplicitTunnel(ISession session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.TornDownExplicitTunnel(session, address, localForwarding, remoteAddress, reason)));
		}

		public void EstablishingDynamicTunnel(ISession session, SshdSocketAddress local) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.EstablishingDynamicTunnel(session, local)));
		}

		public void EstablishedDynamicTunnel(ISession session, SshdSocketAddress local, SshdSocketAddress boundAddress, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.EstablishedDynamicTunnel(session, local, boundAddress, reason)));
		}

		public void TearingDownDynamicTunnel(ISession session, SshdSocketAddress address) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.TearingDownDynamicTunnel(session, address)));
		}

		public void TornDownDynamicTunnel(ISession session, SshdSocketAddress address, System.Exception reason) {
			Each(new EventListenerUtils.CallLambda<IPortForwardingEventListener>((l) => l.TornDownDynamicTunnel(session, address, reason)));
		}
	}

	/// <summary>Without a proxy that is made while the program runs: not every system allows that.</summary>
	public static IChannelListener Channels(Iterable<IChannelListener> listeners) {
		return new EventListenerUtils.ChannelListenerFan(listeners);
	}

	public static ISessionListener Sessions(Iterable<ISessionListener> listeners) {
		return new EventListenerUtils.SessionListenerFan(listeners);
	}

	public static IPortForwardingEventListener Tunnels(Iterable<IPortForwardingEventListener> listeners) {
		return new EventListenerUtils.PortForwardingEventListenerFan(listeners);
	}

	public static bool IsFan(object listener) {
		return listener is EventListenerUtils.IFanOut;
	}
}
