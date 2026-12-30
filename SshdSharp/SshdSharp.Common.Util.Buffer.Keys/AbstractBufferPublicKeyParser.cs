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
namespace SshdSharp.Common.Util.Buffer.Keys;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @param  <PUB> Type of {@link PublicKey} being extracted
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractBufferPublicKeyParser<PUB> : BufferPublicKeyParser<PUB> where PUB : PublicKey {
	internal readonly System.Type keyClass;

	internal readonly Collection<string> supported;

	protected internal AbstractBufferPublicKeyParser(System.Type keyClass, params string[] supported) : this(keyClass, GenericUtils.IsEmpty<string>(supported) ? Collections.EmptyList<string>() : Arrays.AsList<string>(supported)) {
	}

	protected internal AbstractBufferPublicKeyParser(System.Type keyClass, Collection<string> supported) {
		this.keyClass = Objects.RequireNonNull<System.Type>(keyClass, "No key class");
		this.supported = ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(supported, "No supported types for %s", keyClass.GetSimpleName());
	}

	public virtual Collection<string> GetSupportedKeyTypes() {
		return supported;
	}

	public System.Type GetKeyClass() {
		return keyClass;
	}

	public virtual bool IsKeyTypeSupported(string keyType) {
		Collection<string> keys = GetSupportedKeyTypes();
		return (GenericUtils.Length(Strings.Chars(keyType)) > 0) && (GenericUtils.Size(keys) > 0) && keys.Contains(keyType);
	}

	protected internal virtual PUB GeneratePublicKey<S>(string algorithm, S keySpec) where S : KeySpec {
		KeyFactory keyFactory = GetKeyFactory(algorithm);
		PublicKey key = keyFactory.GeneratePublic(keySpec);
		System.Type kc = GetKeyClass();
		if (!kc.IsInstance(key)) {
			throw new InvalidKeySpecException("Mismatched generated key types: expected=" + kc.GetSimpleName() + ", actual=" + key);
		}
		return ((PUB)kc.Cast(key));
	}

	protected internal virtual KeyFactory GetKeyFactory(string algorithm) {
		return SecurityUtils.GetKeyFactory(algorithm);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + " - supported=" + GetSupportedKeyTypes();
	}

	public abstract PUB GetRawPublicKey(string a0, Buffer a1);
}
