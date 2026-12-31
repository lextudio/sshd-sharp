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
namespace SshdSharp.Agent.Local;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ISignatureFactory = SshdSharp.Common.Signature.ISignatureFactory;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SshAgentKeyConstraint = SshdSharp.Agent.SshAgentKeyConstraint;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>A local SSH agent implementation</summary>
public class AgentImpl : ISshAgent {
	[Sharpen.JavaName("LOG")] private static readonly Logger Log = LoggerFactory.GetLogger(typeof(AgentImpl));

	private readonly List<Map.Entry<KeyPair, string>> keys = new ArrayList<Map.Entry<KeyPair, string>>();

	private readonly AtomicBoolean open = new AtomicBoolean(true);

	public AgentImpl() {
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public virtual Iterable<Map.Entry<PublicKey, string>> GetIdentities() {
		if (!IsOpen()) {
			throw new SshException("Agent closed");
		}
		return GenericUtils.Map<Map.Entry<KeyPair, string>, AbstractMap.SimpleImmutableEntry<PublicKey, string>>(keys, new FunctionLambda<Map.Entry<KeyPair, string>, AbstractMap.SimpleImmutableEntry<PublicKey, string>>((kp) => new AbstractMap.SimpleImmutableEntry<PublicKey, string>(kp.GetKey().GetPublic(), kp.GetValue())));
	}

	public virtual Map.Entry<string, byte[]> Sign(ISessionContext session, PublicKey key, string algo, byte[] data) {
		if (!IsOpen()) {
			throw new SshException("Agent closed");
		}
		try {
			Map.Entry<KeyPair, string> pp = Objects.RequireNonNull<Map.Entry<KeyPair, string>>(GetKeyPair(keys, key), "Key not found");
			string agentName = pp.GetValue();
			KeyPair kp = ValidateUtils.CheckNotNull<KeyPair>(pp.GetKey(), "No key pair for agent=%s", agentName);
			PublicKey pubKey = ValidateUtils.CheckNotNull<PublicKey>(kp.GetPublic(), "No public key for agent=%s", agentName);
			global::SshdSharp.Common.INamedFactory<ISignature> factory = ISignatureFactory.ResolveSignatureFactoryByPublicKey(pubKey, algo);
			ISignature verif = (factory == null) ? null : factory.Create();
			if (verif == null) {
				throw new InvalidKeySpecException("No signer found for " + pubKey.GetType().GetSimpleName() + " when algorithm=" + algo + " requested for " + KeyUtils.GetKeyType(pubKey));
			}
			verif.InitSigner(session, kp.GetPrivate());
			verif.Update(session, data);
			byte[] signature = verif.Sign(session);
			return new AbstractMap.SimpleImmutableEntry<string, byte[]>(factory.Name, signature);
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			throw new SshException(e);
		}
	}

	public virtual void AddIdentity(KeyPair key, string comment, params SshAgentKeyConstraint[] constraints) {
		if (!IsOpen()) {
			throw new SshException("Agent closed");
		}
		if (!GenericUtils.IsEmpty<SshAgentKeyConstraint>(constraints) && Log.IsDebugEnabled()) {
			Log.Debug("addIdentity({})[{}] {}: local agent does not implement key constraints; ignoring", KeyUtils.GetKeyType(key), comment, KeyUtils.GetFingerPrint(key.GetPublic()));
		}
		keys.Add(new AbstractMap.SimpleImmutableEntry<KeyPair, string>(Objects.RequireNonNull<KeyPair>(key, "No key"), comment));
	}

	public virtual KeyPair ResolveLocalIdentity(PublicKey key) {
		Map.Entry<KeyPair, string> pp = GetKeyPair(keys, key);
		return (pp == null) ? null : pp.GetKey();
	}

	public virtual void RemoveIdentity(PublicKey key) {
		if (!IsOpen()) {
			throw new SshException("Agent closed");
		}
		Map.Entry<KeyPair, string> kp = GetKeyPair(keys, key);
		if (kp == null) {
			throw new SshException("Key not found");
		}
		keys.Remove(kp);
	}

	public virtual void RemoveAllIdentities() {
		if (!IsOpen()) {
			throw new SshException("Agent closed");
		}
		keys.Clear();
	}

	public virtual void Close() {
		if (open.GetAndSet(false)) {
			keys.Clear();
		}
	}

	protected internal static Map.Entry<KeyPair, string> GetKeyPair<T0_>(Collection<T0_> keys, PublicKey key) where T0_ : class, Map.Entry<KeyPair, string> {
		if (GenericUtils.IsEmpty(keys) || (key == null)) {
			return null;
		}
		foreach (Map.Entry<KeyPair, string> k in keys) {
			KeyPair kp = k.GetKey();
			if (KeyUtils.CompareKeys(key, kp.GetPublic())) {
				return k;
			}
		}
		return null;
	}
}
