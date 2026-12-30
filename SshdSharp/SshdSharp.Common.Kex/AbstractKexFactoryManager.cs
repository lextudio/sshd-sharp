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
namespace SshdSharp.Common.Kex;

using Sharpen;
using AbstractInnerCloseable = SshdSharp.Common.Util.Closeable.AbstractInnerCloseable;
using Cipher = SshdSharp.Common.Cipher.Cipher;
using Compression = SshdSharp.Common.Compression.Compression;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KexExtensionHandler = SshdSharp.Common.Kex.Extension.KexExtensionHandler;
using Mac = SshdSharp.Common.Mac.Mac;
using Signature = SshdSharp.Common.Signature.Signature;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractKexFactoryManager : AbstractInnerCloseable, KexFactoryManager {
	private readonly KexFactoryManager @delegate;

	private List<KeyExchangeFactory> keyExchangeFactories;

	private List<global::SshdSharp.Common.NamedFactory<Cipher>> cipherFactories;

	private List<global::SshdSharp.Common.NamedFactory<Compression>> compressionFactories;

	private List<global::SshdSharp.Common.NamedFactory<Mac>> macFactories;

	private List<global::SshdSharp.Common.NamedFactory<Signature>> signatureFactories;

	private KexExtensionHandler kexExtensionHandler;

	protected internal AbstractKexFactoryManager() : this(null) {
	}

	protected internal AbstractKexFactoryManager(KexFactoryManager @delegate) {
		this.@delegate = @delegate;
	}

	protected internal virtual KexFactoryManager GetDelegate() {
		return @delegate;
	}

	public virtual List<KeyExchangeFactory> GetKeyExchangeFactories() {
		KexFactoryManager parent = GetDelegate();
		return ResolveEffectiveFactories<KeyExchangeFactory, List<KeyExchangeFactory>>(keyExchangeFactories, (parent == null) ? Collections.EmptyList<KeyExchangeFactory>() : parent.GetKeyExchangeFactories());
	}

	public virtual void SetKeyExchangeFactories(List<KeyExchangeFactory> keyExchangeFactories) {
		this.keyExchangeFactories = keyExchangeFactories;
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Cipher>> GetCipherFactories() {
		KexFactoryManager parent = GetDelegate();
		return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Cipher>, List<global::SshdSharp.Common.NamedFactory<Cipher>>>(cipherFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Cipher>>() : parent.GetCipherFactories());
	}

	public virtual void SetCipherFactories(List<global::SshdSharp.Common.NamedFactory<Cipher>> cipherFactories) {
		this.cipherFactories = cipherFactories;
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Compression>> GetCompressionFactories() {
		KexFactoryManager parent = GetDelegate();
		return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Compression>, List<global::SshdSharp.Common.NamedFactory<Compression>>>(compressionFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Compression>>() : parent.GetCompressionFactories());
	}

	public virtual void SetCompressionFactories(List<global::SshdSharp.Common.NamedFactory<Compression>> compressionFactories) {
		this.compressionFactories = compressionFactories;
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Mac>> GetMacFactories() {
		KexFactoryManager parent = GetDelegate();
		return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Mac>, List<global::SshdSharp.Common.NamedFactory<Mac>>>(macFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Mac>>() : parent.GetMacFactories());
	}

	public virtual void SetMacFactories(List<global::SshdSharp.Common.NamedFactory<Mac>> macFactories) {
		this.macFactories = macFactories;
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
		KexFactoryManager parent = GetDelegate();
		return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(signatureFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Signature>>() : parent.GetSignatureFactories());
	}

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> signatureFactories) {
		this.signatureFactories = signatureFactories;
	}

	public virtual KexExtensionHandler GetKexExtensionHandler() {
		KexFactoryManager parent = GetDelegate();
		return ResolveEffectiveProvider<KexExtensionHandler>(typeof(KexExtensionHandler), kexExtensionHandler, (parent == null) ? null : parent.GetKexExtensionHandler());
	}

	public virtual void SetKexExtensionHandler(KexExtensionHandler kexExtensionHandler) {
		this.kexExtensionHandler = kexExtensionHandler;
	}

	protected internal virtual C ResolveEffectiveFactories<V, C>(C local, C inherited) where C : Collection<V> {
		if (GenericUtils.IsEmpty(local)) {
			return inherited;
		}
		else {
			return local;
		}
	}

	protected internal virtual V ResolveEffectiveProvider<V>(System.Type providerType, V local, V inherited) {
		if (local == null) {
			return inherited;
		}
		else {
			return local;
		}
	}
}
