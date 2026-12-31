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
using ClientFactoryManager = SshdSharp.Client.ClientFactoryManager;
using FactoryManager = SshdSharp.Common.FactoryManager;
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using SshAgent = SshdSharp.Agent.SshAgent;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthPublicKeyIterator : AbstractKeyPairIterator<PublicKeyIdentity>, Channel {
	private readonly AtomicBoolean open = new AtomicBoolean(true);

	private Iterator<PublicKeyIdentity> current;

	private SshAgent agent;

	public UserAuthPublicKeyIterator(global::SshdSharp.Client.Session.ClientSession session, SignatureFactoriesManager signatureFactories) : base(session) {
		try {
			Collection<Iterable<PublicKeyIdentity>> identities = new ArrayList<Iterable<PublicKeyIdentity>>(2);
			Iterable<PublicKeyIdentity> agentIds = InitializeAgentIdentities(session);
			if (agentIds != null) {
				identities.Add(agentIds);
			}
			Iterable<PublicKeyIdentity> sessionIds = InitializeSessionIdentities(session, signatureFactories);
			if (sessionIds != null) {
				identities.Add(sessionIds);
			}
			if (identities.IsEmpty()) {
				current = Collections.EmptyIterator<PublicKeyIdentity>();
			}
			else {
				Iterable<PublicKeyIdentity> keys = global::SshdSharp.Common.Util.Helper.LazyIterablesConcatenator.LazyConcatenateIterables<PublicKeyIdentity>(identities);
				current = global::SshdSharp.Common.Util.Helper.LazyMatchingTypeIterator.LazySelectMatchingTypes<PublicKeyIdentity>(keys.Iterator(), typeof(PublicKeyIdentity));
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
		internal Iterable_1(UserAuthPublicKeyIterator outer_, global::SshdSharp.Client.Session.ClientSession val_session, SignatureFactoriesManager val_signatureFactories) {
			this.outer_ = outer_;
			this.val_session = val_session;
			this.val_signatureFactories = val_signatureFactories;
			Init_();
		}

		internal string sessionId;

		internal readonly AtomicReference<Iterable<KeyPair>> keysHolder = new AtomicReference<Iterable<KeyPair>>();

		internal sealed class Iterator_2 : global::Sharpen.Iterator<KeyPairIdentity> {
			internal Iterator_2(Iterable_1 outer_, SignatureFactoriesManager val_signatureFactories, global::SshdSharp.Client.Session.ClientSession val_session) {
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

			internal readonly SignatureFactoriesManager val_signatureFactories;

			internal readonly global::SshdSharp.Client.Session.ClientSession val_session;

			internal readonly Iterable_1 outer_;
		}

		public global::Sharpen.Iterator<KeyPairIdentity> Iterator() {
			// Lazy load the keys the 1st time the iterator is called
			if (keysHolder.Get() == null) {
				try {
					KeyIdentityProvider sessionKeysProvider = global::SshdSharp.Client.Session.ClientSession.ProviderOf(val_session);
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

		internal readonly global::SshdSharp.Client.Session.ClientSession val_session;

		internal readonly SignatureFactoriesManager val_signatureFactories;

		internal readonly UserAuthPublicKeyIterator outer_;
	}

	protected internal virtual Iterable<KeyPairIdentity> InitializeSessionIdentities(global::SshdSharp.Client.Session.ClientSession session, SignatureFactoriesManager signatureFactories) {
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

	protected internal virtual Iterable<KeyAgentIdentity> InitializeAgentIdentities(global::SshdSharp.Client.Session.ClientSession session) {
		FactoryManager manager = Objects.RequireNonNull<ClientFactoryManager>(session.FactoryManager, "No session factory manager");
		SshAgentFactory factory = manager.AgentFactory;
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

	public override PublicKeyIdentity Next() {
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
