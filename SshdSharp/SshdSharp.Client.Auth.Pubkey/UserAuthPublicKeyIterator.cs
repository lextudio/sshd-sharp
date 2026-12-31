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
namespace SshdSharp.Client.Auth.Pubkey;

using Sharpen;
using IClientFactoryManager = SshdSharp.Client.IClientFactoryManager;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using ISignatureFactoriesManager = SshdSharp.Common.Signature.ISignatureFactoriesManager;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;

public class UserAuthPublicKeyIterator : AbstractKeyPairIterator<IPublicKeyIdentity>, Channel {
	private readonly AtomicBoolean open = new AtomicBoolean(true);

	private Iterator<IPublicKeyIdentity> current;

	private ISshAgent agent;

	public UserAuthPublicKeyIterator(IClientSession session, ISignatureFactoriesManager signatureFactories) : base(session) {
		try {
			Collection<Iterable<IPublicKeyIdentity>> identities = new ArrayList<Iterable<IPublicKeyIdentity>>(2);
			Iterable<IPublicKeyIdentity> agentIds = InitializeAgentIdentities(session);
			if (agentIds != null) {
				identities.Add(agentIds);
			}
			Iterable<IPublicKeyIdentity> sessionIds = InitializeSessionIdentities(session, signatureFactories);
			if (sessionIds != null) {
				identities.Add(sessionIds);
			}
			if (identities.IsEmpty()) {
				current = Collections.EmptyIterator<IPublicKeyIdentity>();
			}
			else {
				Iterable<IPublicKeyIdentity> keys = global::SshdSharp.Common.Util.Helper.LazyIterablesConcatenator.LazyConcatenateIterables<IPublicKeyIdentity>(identities);
				current = global::SshdSharp.Common.Util.Helper.LazyMatchingTypeIterator.LazySelectMatchingTypes<IPublicKeyIdentity>(keys.Iterator(), typeof(IPublicKeyIdentity));
			}
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			try {
				CloseAgent();
			}
			catch (System.Exception err) when (!Sharpen.Throwables.IsError(err)) {
				e.AddSuppressed(err);
			}
			throw e;
		}
	}

	internal sealed class Iterable_1 : Iterable<KeyPairIdentity> {
		internal Iterable_1(UserAuthPublicKeyIterator outer_, IClientSession val_session, ISignatureFactoriesManager val_signatureFactories) {
			this.outer_ = outer_;
			this.val_session = val_session;
			this.val_signatureFactories = val_signatureFactories;
			Init_();
		}

		internal string sessionId;

		internal readonly AtomicReference<Iterable<KeyPair>> keysHolder = new AtomicReference<Iterable<KeyPair>>();

		internal sealed class Iterator_2 : global::Sharpen.Iterator<KeyPairIdentity> {
			internal Iterator_2(Iterable_1 outer_, ISignatureFactoriesManager val_signatureFactories, IClientSession val_session) {
				this.outer_ = outer_;
				this.val_signatureFactories = val_signatureFactories;
				this.val_session = val_session;
				Init_();
			}

			internal global::Sharpen.Iterator<KeyPair> keys;

			public bool HasNext() {
				return keys.HasNext();
			}

			public KeyPairIdentity Next() {
				KeyPair kp = keys.Next();
				return new KeyPairIdentity(val_signatureFactories, val_session, kp);
			}

			public override string ToString() {
				return (typeof(KeyPairIdentity)).GetSimpleName() + "[iterator][" + outer_.sessionId + "]";
			}

			private void Init_() {
				{
					Iterable<KeyPair> sessionKeys = Objects.RequireNonNull<Iterable<KeyPair>>(outer_.keysHolder.Get(), "No session keys available");
					keys = sessionKeys.Iterator();
				}
			}

			internal readonly ISignatureFactoriesManager val_signatureFactories;

			internal readonly IClientSession val_session;

			internal readonly Iterable_1 outer_;
		}

		public global::Sharpen.Iterator<KeyPairIdentity> Iterator() {
			// Lazy load the keys the 1st time the iterator is called
			if (keysHolder.Get() == null) {
				try {
					IKeyIdentityProvider sessionKeysProvider = IClientSession.ProviderOf(val_session);
					keysHolder.Set(sessionKeysProvider.LoadKeys(val_session));
				}
				catch (System.IO.IOException e) {
					throw new System.ArgumentException("Unexpected " + e.GetType().GetSimpleName() + ")" + " keys loading exception: " + e.Message, e);
				}
				catch (GeneralSecurityException e) {
					throw new System.ArgumentException("Unexpected " + e.GetType().GetSimpleName() + ")" + " keys loading exception: " + e.Message, e);
				}
			}
			return new Iterator_2(this, val_signatureFactories, val_session);
		}

		public override string ToString() {
			return (typeof(KeyPairIdentity)).GetSimpleName() + "[iterable][" + sessionId + "]";
		}

		private void Init_() {
			sessionId = val_session.ToString();
		}

		internal readonly IClientSession val_session;

		internal readonly ISignatureFactoriesManager val_signatureFactories;

		internal readonly UserAuthPublicKeyIterator outer_;
	}

	protected internal virtual Iterable<KeyPairIdentity> InitializeSessionIdentities(IClientSession session, ISignatureFactoriesManager signatureFactories) {
		return new Iterable_1(this, session, signatureFactories);
	}

	internal sealed class Iterable_3 : Iterable<KeyAgentIdentity> {
		internal Iterable_3(UserAuthPublicKeyIterator outer_) {
			this.outer_ = outer_;
			Init_();
		}

		internal Iterable<Map.Entry<PublicKey, string>> agentIds;

		internal string agentId;

		internal sealed class Iterator_4 : global::Sharpen.Iterator<KeyAgentIdentity> {
			internal Iterator_4(Iterable_3 outer_) {
				this.outer_ = outer_;
				Init_();
			}

			internal global::Sharpen.Iterator<Map.Entry<PublicKey, string>> iter;

			public bool HasNext() {
				return iter.HasNext();
			}

			public KeyAgentIdentity Next() {
				Map.Entry<PublicKey, string> kp = iter.Next();
				return new KeyAgentIdentity(outer_.outer_.agent, kp.GetKey(), kp.GetValue());
			}

			public override string ToString() {
				return (typeof(KeyAgentIdentity)).GetSimpleName() + "[iterator][" + outer_.agentId + "]";
			}

			private void Init_() {
				iter = outer_.agentIds.Iterator();
			}

			internal readonly Iterable_3 outer_;
		}

		public global::Sharpen.Iterator<KeyAgentIdentity> Iterator() {
			return new Iterator_4(this);
		}

		public override string ToString() {
			return (typeof(KeyAgentIdentity)).GetSimpleName() + "[iterable][" + agentId + "]";
		}

		private void Init_() {
			agentIds = outer_.agent.GetIdentities();
			agentId = outer_.agent.ToString();
		}

		internal readonly UserAuthPublicKeyIterator outer_;
	}

	protected internal virtual Iterable<KeyAgentIdentity> InitializeAgentIdentities(IClientSession session) {
		IFactoryManager manager = Objects.RequireNonNull<IClientFactoryManager>(session.FactoryManager, "No session factory manager");
		ISshAgentFactory factory = manager.AgentFactory;
		if (factory == null) {
			return null;
		}
		agent = factory.CreateClient(session, manager);
		if (agent == null) {
			return null;
		}
		return new Iterable_3(this);
	}

	public override bool HasNext() {
		if (!IsOpen()) {
			return false;
		}
		return current.HasNext();
	}

	public override IPublicKeyIdentity Next() {
		if (!IsOpen()) {
			throw new NoSuchElementException("Iterator is closed");
		}
		return current.Next();
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public virtual void Close() {
		if (open.GetAndSet(false)) {
			CloseAgent();
		}
	}

	protected internal virtual void CloseAgent() {
		if (agent != null) {
			try {
				agent.Close();
			}
			finally {
				agent = null;
			}
		}
	}
}
