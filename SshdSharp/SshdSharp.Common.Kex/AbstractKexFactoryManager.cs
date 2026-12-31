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

	private global::SshdSharp.Common.Kex.Extension.KexExtensionHandler kexExtensionHandler;

	protected internal AbstractKexFactoryManager() : this(null) {
	}

	protected internal AbstractKexFactoryManager(KexFactoryManager @delegate) {
		this.@delegate = @delegate;
	}

	protected internal virtual KexFactoryManager Delegate => @delegate;

	public virtual List<KeyExchangeFactory> KeyExchangeFactories {
		get {
			KexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<KeyExchangeFactory, List<KeyExchangeFactory>>(keyExchangeFactories, (parent == null) ? Collections.EmptyList<KeyExchangeFactory>() : parent.KeyExchangeFactories);
		}
		set {
			this.keyExchangeFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Cipher>> CipherFactories {
		get {
			KexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Cipher>, List<global::SshdSharp.Common.NamedFactory<Cipher>>>(cipherFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Cipher>>() : parent.CipherFactories);
		}
		set {
			this.cipherFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Compression>> CompressionFactories {
		get {
			KexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Compression>, List<global::SshdSharp.Common.NamedFactory<Compression>>>(compressionFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Compression>>() : parent.CompressionFactories);
		}
		set {
			this.compressionFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Mac>> MacFactories {
		get {
			KexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Mac>, List<global::SshdSharp.Common.NamedFactory<Mac>>>(macFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Mac>>() : parent.MacFactories);
		}
		set {
			this.macFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> SignatureFactories {
		get {
			KexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(signatureFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.NamedFactory<Signature>>() : parent.SignatureFactories);
		}
	}

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> signatureFactories) {
		this.signatureFactories = signatureFactories;
	}

	public virtual global::SshdSharp.Common.Kex.Extension.KexExtensionHandler KexExtensionHandler {
		get {
			KexFactoryManager parent = Delegate;
			return ResolveEffectiveProvider<global::SshdSharp.Common.Kex.Extension.KexExtensionHandler>(typeof(global::SshdSharp.Common.Kex.Extension.KexExtensionHandler), kexExtensionHandler, (parent == null) ? null : parent.KexExtensionHandler);
		}
		set {
			this.kexExtensionHandler = value;
		}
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
