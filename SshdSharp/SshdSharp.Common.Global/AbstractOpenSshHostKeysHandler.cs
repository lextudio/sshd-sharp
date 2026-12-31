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
namespace SshdSharp.Common.Global;

using Sharpen;
using AbstractConnectionServiceRequestHandler = SshdSharp.Common.Session.Helpers.AbstractConnectionServiceRequestHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using ISession = SshdSharp.Common.Session.ISession;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractOpenSshHostKeysHandler : AbstractConnectionServiceRequestHandler {
	private readonly string request;

	private readonly global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> parser;

	private bool ignoreInvalidKeys;

	protected internal AbstractOpenSshHostKeysHandler(string request) : this(request, global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser.Default) {
	}

	protected internal AbstractOpenSshHostKeysHandler(string request, global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> parser) {
		this.request = ValidateUtils.CheckNotNullAndNotEmpty(request, "No request identifier");
		this.parser = Objects.RequireNonNull<global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey>>(parser, "No public keys extractor");
	}

	public string RequestName => request;

	public virtual global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> PublicKeysParser => parser;

	public override global::SshdSharp.Common.Channel.IRequestHandler.Result Process(IConnectionService connectionService, string request, bool wantReply, Buffer buffer) {
		string expected = RequestName;
		if (!expected.Equals(request)) {
			return base.Process(connectionService, request, wantReply, buffer);
		}
		Collection<PublicKey> keys = new LinkedList<PublicKey>();
		global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> p = PublicKeysParser;
		if (p != null) {
			bool debugEnabled = log.IsDebugEnabled();
			while (buffer.Available() > 0) {
				PublicKey key = null;
				try {
					key = buffer.GetPublicKey(p);
				}
				catch (SshException e) {
					if (!IgnoreInvalidKeys) {
						throw e;
					}
					if (log.IsTraceEnabled()) {
						log.Trace("process({})[{}] received an unsupported key", connectionService, request, e);
					}
				}
				if (key != null) {
					if (debugEnabled) {
						log.Debug("process({})[{}] key type={}, fingerprint={}", connectionService, request, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
					}
					keys.Add(key);
				}
			}
		}
		return HandleHostKeys(connectionService.Session, keys, wantReply, buffer);
	}

	protected internal virtual bool IgnoreInvalidKeys {
		get {
			return ignoreInvalidKeys;
		}
		set {
			ignoreInvalidKeys = value;
		}
	}

	protected internal abstract global::SshdSharp.Common.Channel.IRequestHandler.Result HandleHostKeys<T0_>(ISession session, Collection<T0_> keys, bool wantReply, Buffer buffer) where T0_ : class, PublicKey;

	public override string ToString() {
		return RequestName;
	}
}
