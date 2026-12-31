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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICompression = SshdSharp.Common.Compression.ICompression;
using IKexExtensionHandler = SshdSharp.Common.Kex.Extension.IKexExtensionHandler;
using IMac = SshdSharp.Common.Mac.IMac;
using ISignature = SshdSharp.Common.Signature.ISignature;

public abstract class AbstractKexFactoryManager : AbstractInnerCloseable, IKexFactoryManager {
	private readonly IKexFactoryManager @delegate;

	private List<IKeyExchangeFactory> keyExchangeFactories;

	private List<global::SshdSharp.Common.INamedFactory<ICipher>> cipherFactories;

	private List<global::SshdSharp.Common.INamedFactory<ICompression>> compressionFactories;

	private List<global::SshdSharp.Common.INamedFactory<IMac>> macFactories;

	private List<global::SshdSharp.Common.INamedFactory<ISignature>> signatureFactories;

	private IKexExtensionHandler kexExtensionHandler;

	protected internal AbstractKexFactoryManager() : this(null) {
	}

	protected internal AbstractKexFactoryManager(IKexFactoryManager @delegate) {
		this.@delegate = @delegate;
	}

	protected internal virtual IKexFactoryManager Delegate => @delegate;

	public virtual List<IKeyExchangeFactory> KeyExchangeFactories {
		get {
			IKexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<IKeyExchangeFactory, List<IKeyExchangeFactory>>(keyExchangeFactories, (parent == null) ? Collections.EmptyList<IKeyExchangeFactory>() : parent.KeyExchangeFactories);
		}
		set {
			this.keyExchangeFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.INamedFactory<ICipher>> CipherFactories {
		get {
			IKexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.INamedFactory<ICipher>, List<global::SshdSharp.Common.INamedFactory<ICipher>>>(cipherFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.INamedFactory<ICipher>>() : parent.CipherFactories);
		}
		set {
			this.cipherFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.INamedFactory<ICompression>> CompressionFactories {
		get {
			IKexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.INamedFactory<ICompression>, List<global::SshdSharp.Common.INamedFactory<ICompression>>>(compressionFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.INamedFactory<ICompression>>() : parent.CompressionFactories);
		}
		set {
			this.compressionFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.INamedFactory<IMac>> MacFactories {
		get {
			IKexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.INamedFactory<IMac>, List<global::SshdSharp.Common.INamedFactory<IMac>>>(macFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.INamedFactory<IMac>>() : parent.MacFactories);
		}
		set {
			this.macFactories = value;
		}
	}

	public virtual List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories {
		get {
			IKexFactoryManager parent = Delegate;
			return ResolveEffectiveFactories<global::SshdSharp.Common.INamedFactory<ISignature>, List<global::SshdSharp.Common.INamedFactory<ISignature>>>(signatureFactories, (parent == null) ? Collections.EmptyList<global::SshdSharp.Common.INamedFactory<ISignature>>() : parent.SignatureFactories);
		}
	}

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.INamedFactory<ISignature>> signatureFactories) {
		this.signatureFactories = signatureFactories;
	}

	public virtual IKexExtensionHandler KexExtensionHandler {
		get {
			IKexFactoryManager parent = Delegate;
			return ResolveEffectiveProvider<IKexExtensionHandler>(typeof(IKexExtensionHandler), kexExtensionHandler, (parent == null) ? null : parent.KexExtensionHandler);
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
