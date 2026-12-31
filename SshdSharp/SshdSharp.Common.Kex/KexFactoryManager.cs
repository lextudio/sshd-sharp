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
using Cipher = SshdSharp.Common.Cipher.Cipher;
using CipherFactory = SshdSharp.Common.Cipher.CipherFactory;
using Compression = SshdSharp.Common.Compression.Compression;
using CompressionFactory = SshdSharp.Common.Compression.CompressionFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KexExtensionHandlerManager = SshdSharp.Common.Kex.Extension.KexExtensionHandlerManager;
using Mac = SshdSharp.Common.Mac.Mac;
using MacFactory = SshdSharp.Common.Mac.MacFactory;
using NamedResource = SshdSharp.Common.NamedResource;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds KEX negotiation stage configuration</summary>
public interface KexFactoryManager : SignatureFactoriesManager, KexExtensionHandlerManager {
	/// <summary>Retrieve the list of named factories for <c>KeyExchange</c>.</summary>
	/// <value>a list of named <c>KeyExchange</c> factories, never <c>null</c></value>
	List<KeyExchangeFactory> KeyExchangeFactories { get; set; }

	/// <summary>Retrieve the list of named factories for <c>Cipher</c>.</summary>
	/// <value>a list of named <c>Cipher</c> factories, never <c>null</c></value>
	List<global::SshdSharp.Common.NamedFactory<Cipher>> CipherFactories { get; set; }

	string CipherFactoriesNameList {
		get {
			return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Cipher>>(CipherFactories);
		}
		set {
			SetCipherFactoriesNames(GenericUtils.Split(value, ','));
		}
	}

	List<string> CipherFactoriesNames => NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Cipher>>(CipherFactories);

	void SetCipherFactoriesNames(params string[] names) {
		SetCipherFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetCipherFactoriesNames(Collection<string> names) {
		BuiltinCiphers.ParseResult result = BuiltinCiphers.ParseCiphersList(names);
		List<global::SshdSharp.Common.NamedFactory<Cipher>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Cipher>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Cipher>>(ValidateUtils.CheckNotNullAndNotEmpty<CipherFactory, List<CipherFactory>>(result.ParsedFactories, "No supported cipher factories: %s", names)));
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported cipher factories found: %s", unsupported);
		CipherFactories = factories;
	}

	/// <summary>Retrieve the list of named factories for <c>Compression</c>.</summary>
	/// <value>a list of named <c>Compression</c> factories, never <c>null</c></value>
	List<global::SshdSharp.Common.NamedFactory<Compression>> CompressionFactories { get; set; }

	string CompressionFactoriesNameList {
		get {
			return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Compression>>(CompressionFactories);
		}
		set {
			SetCompressionFactoriesNames(GenericUtils.Split(value, ','));
		}
	}

	List<string> CompressionFactoriesNames => NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Compression>>(CompressionFactories);

	void SetCompressionFactoriesNames(params string[] names) {
		SetCompressionFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetCompressionFactoriesNames(Collection<string> names) {
		BuiltinCompressions.ParseResult result = BuiltinCompressions.ParseCompressionsList(names);
		List<global::SshdSharp.Common.NamedFactory<Compression>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Compression>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Compression>>(ValidateUtils.CheckNotNullAndNotEmpty<CompressionFactory, List<CompressionFactory>>(result.ParsedFactories, "No supported compression factories: %s", names)));
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported compression factories found: %s", unsupported);
		CompressionFactories = factories;
	}

	/// <summary>Retrieve the list of named factories for <c>Mac</c>.</summary>
	/// <value>a list of named <c>Mac</c> factories, never <c>null</c></value>
	List<global::SshdSharp.Common.NamedFactory<Mac>> MacFactories { get; set; }

	string MacFactoriesNameList {
		get {
			return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Mac>>(MacFactories);
		}
		set {
			SetMacFactoriesNames(GenericUtils.Split(value, ','));
		}
	}

	List<string> MacFactoriesNames => NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Mac>>(MacFactories);

	void SetMacFactoriesNames(params string[] names) {
		SetMacFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetMacFactoriesNames(Collection<string> names) {
		BuiltinMacs.ParseResult result = BuiltinMacs.ParseMacsList(names);
		List<global::SshdSharp.Common.NamedFactory<Mac>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Mac>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Mac>>(ValidateUtils.CheckNotNullAndNotEmpty<MacFactory, List<MacFactory>>(result.ParsedFactories, "No supported MAC factories: %s", names)));
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported MAC factories found: %s", unsupported);
		MacFactories = factories;
	}
}
