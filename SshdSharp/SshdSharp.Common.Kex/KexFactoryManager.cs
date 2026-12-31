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
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using BuiltinCompressions = SshdSharp.Common.Compression.BuiltinCompressions;
using BuiltinMacs = SshdSharp.Common.Mac.BuiltinMacs;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICipherFactory = SshdSharp.Common.Cipher.ICipherFactory;
using ICompression = SshdSharp.Common.Compression.ICompression;
using ICompressionFactory = SshdSharp.Common.Compression.ICompressionFactory;
using IKexExtensionHandlerManager = SshdSharp.Common.Kex.Extension.IKexExtensionHandlerManager;
using IMac = SshdSharp.Common.Mac.IMac;
using IMacFactory = SshdSharp.Common.Mac.IMacFactory;
using INamedResource = SshdSharp.Common.INamedResource;
using ISignatureFactoriesManager = SshdSharp.Common.Signature.ISignatureFactoriesManager;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds KEX negotiation stage configuration</summary>
[Sharpen.JavaName("KexFactoryManager")]
public interface IKexFactoryManager : ISignatureFactoriesManager, IKexExtensionHandlerManager {
	/// <summary>Retrieve the list of named factories for <c>KeyExchange</c>.</summary>
	/// <value>a list of named <c>KeyExchange</c> factories, never <c>null</c></value>
	List<IKeyExchangeFactory> KeyExchangeFactories { get; set; }

	/// <summary>Retrieve the list of named factories for <c>Cipher</c>.</summary>
	/// <value>a list of named <c>Cipher</c> factories, never <c>null</c></value>
	List<global::SshdSharp.Common.INamedFactory<ICipher>> CipherFactories { get; set; }

	string CipherFactoriesNameList {
		get {
			return INamedResource.GetNames<global::SshdSharp.Common.INamedFactory<ICipher>>(CipherFactories);
		}
		set {
			SetCipherFactoriesNames(GenericUtils.Split(value, ','));
		}
	}

	List<string> CipherFactoriesNames => INamedResource.GetNameList<global::SshdSharp.Common.INamedFactory<ICipher>>(CipherFactories);

	void SetCipherFactoriesNames(params string[] names) {
		SetCipherFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetCipherFactoriesNames(Collection<string> names) {
		BuiltinCiphers.ParseResult result = BuiltinCiphers.ParseCiphersList(names);
		List<global::SshdSharp.Common.INamedFactory<ICipher>> factories = new ArrayList<global::SshdSharp.Common.INamedFactory<ICipher>>(Collections.ListOf<global::SshdSharp.Common.INamedFactory<ICipher>>(ValidateUtils.CheckNotNullAndNotEmpty<ICipherFactory, List<ICipherFactory>>(result.ParsedFactories, "No supported cipher factories: %s", names)));
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported cipher factories found: %s", unsupported);
		CipherFactories = factories;
	}

	/// <summary>Retrieve the list of named factories for <c>Compression</c>.</summary>
	/// <value>a list of named <c>Compression</c> factories, never <c>null</c></value>
	List<global::SshdSharp.Common.INamedFactory<ICompression>> CompressionFactories { get; set; }

	string CompressionFactoriesNameList {
		get {
			return INamedResource.GetNames<global::SshdSharp.Common.INamedFactory<ICompression>>(CompressionFactories);
		}
		set {
			SetCompressionFactoriesNames(GenericUtils.Split(value, ','));
		}
	}

	List<string> CompressionFactoriesNames => INamedResource.GetNameList<global::SshdSharp.Common.INamedFactory<ICompression>>(CompressionFactories);

	void SetCompressionFactoriesNames(params string[] names) {
		SetCompressionFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetCompressionFactoriesNames(Collection<string> names) {
		BuiltinCompressions.ParseResult result = BuiltinCompressions.ParseCompressionsList(names);
		List<global::SshdSharp.Common.INamedFactory<ICompression>> factories = new ArrayList<global::SshdSharp.Common.INamedFactory<ICompression>>(Collections.ListOf<global::SshdSharp.Common.INamedFactory<ICompression>>(ValidateUtils.CheckNotNullAndNotEmpty<ICompressionFactory, List<ICompressionFactory>>(result.ParsedFactories, "No supported compression factories: %s", names)));
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported compression factories found: %s", unsupported);
		CompressionFactories = factories;
	}

	/// <summary>Retrieve the list of named factories for <c>Mac</c>.</summary>
	/// <value>a list of named <c>Mac</c> factories, never <c>null</c></value>
	List<global::SshdSharp.Common.INamedFactory<IMac>> MacFactories { get; set; }

	string MacFactoriesNameList {
		get {
			return INamedResource.GetNames<global::SshdSharp.Common.INamedFactory<IMac>>(MacFactories);
		}
		set {
			SetMacFactoriesNames(GenericUtils.Split(value, ','));
		}
	}

	List<string> MacFactoriesNames => INamedResource.GetNameList<global::SshdSharp.Common.INamedFactory<IMac>>(MacFactories);

	void SetMacFactoriesNames(params string[] names) {
		SetMacFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetMacFactoriesNames(Collection<string> names) {
		BuiltinMacs.ParseResult result = BuiltinMacs.ParseMacsList(names);
		List<global::SshdSharp.Common.INamedFactory<IMac>> factories = new ArrayList<global::SshdSharp.Common.INamedFactory<IMac>>(Collections.ListOf<global::SshdSharp.Common.INamedFactory<IMac>>(ValidateUtils.CheckNotNullAndNotEmpty<IMacFactory, List<IMacFactory>>(result.ParsedFactories, "No supported MAC factories: %s", names)));
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported MAC factories found: %s", unsupported);
		MacFactories = factories;
	}
}
