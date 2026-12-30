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
namespace SshdSharp.Common.Config.Keys.Impl;

using Sharpen;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * Useful base class implementation for a decoder of an {@code OpenSSH} encoded key data
 *
 * @param  <PUB> Type of {@link PublicKey}
 * @param  <PRV> Type of {@link PrivateKey}
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractPublicKeyEntryDecoder<PUB, PRV> : AbstractKeyEntryResolver<PUB, PRV>, global::SshdSharp.Common.Config.Keys.PublicKeyEntryDecoder<PUB, PRV> where PUB : PublicKey where PRV : PrivateKey {
	protected internal AbstractPublicKeyEntryDecoder(System.Type pubType, System.Type prvType, Collection<string> names) : base(pubType, prvType, names) {
	}

	protected internal bool ParseBooleanHeader(Map<string, string> headers, string propertyKey, bool defaultVal) {
		if (MapEntryUtils.IsEmpty(headers) || !headers.ContainsKey(propertyKey)) {
			return defaultVal;
		}
		string stringVal = headers.Get(propertyKey);
		bool? boolVal;
		try {
			boolVal = PropertyResolverUtils.ParseBoolean(stringVal);
		}
		catch (System.ArgumentException e) {
			log.Warn("Ignoring non-boolean property value for \"{}\": {}", propertyKey, stringVal);
			boolVal = null;
		}
		if (boolVal == null) {
			return defaultVal;
		}
		return boolVal.Value;
	}

	public abstract string EncodePublicKey(OutputStream a0, PublicKey a1);

	public abstract PUB DecodePublicKey(SessionContext a0, string a1, InputStream a2, Map<string, string> a3);
}
