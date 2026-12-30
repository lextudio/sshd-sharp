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

/*
 * Holds KEX negotiation stage configuration
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KexFactoryManager : SignatureFactoriesManager, KexExtensionHandlerManager {
	/*
	 * Retrieve the list of named factories for <code>KeyExchange</code>.
	 *
	 * @return a list of named <code>KeyExchange</code> factories, never {@code null}
	 */
	List<KeyExchangeFactory> GetKeyExchangeFactories();

	void SetKeyExchangeFactories(List<KeyExchangeFactory> keyExchangeFactories);

	/*
	 * Retrieve the list of named factories for <code>Cipher</code>.
	 *
	 * @return a list of named <code>Cipher</code> factories, never {@code null}
	 */
	List<global::SshdSharp.Common.NamedFactory<Cipher>> GetCipherFactories();

	string GetCipherFactoriesNameList() {
		return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Cipher>>(GetCipherFactories());
	}

	List<string> GetCipherFactoriesNames() {
		return NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Cipher>>(GetCipherFactories());
	}

	void SetCipherFactories(List<global::SshdSharp.Common.NamedFactory<Cipher>> cipherFactories);

	void SetCipherFactoriesNameList(string names) {
		SetCipherFactoriesNames(GenericUtils.Split(names, ','));
	}

	void SetCipherFactoriesNames(params string[] names) {
		SetCipherFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetCipherFactoriesNames(Collection<string> names) {
		BuiltinCiphers.ParseResult result = BuiltinCiphers.ParseCiphersList(names);
		List<global::SshdSharp.Common.NamedFactory<Cipher>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Cipher>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Cipher>>(ValidateUtils.CheckNotNullAndNotEmpty<CipherFactory, List<CipherFactory>>(result.GetParsedFactories(), "No supported cipher factories: %s", names)));
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported cipher factories found: %s", unsupported);
		SetCipherFactories(factories);
	}

	/*
	 * Retrieve the list of named factories for <code>Compression</code>.
	 *
	 * @return a list of named <code>Compression</code> factories, never {@code null}
	 */
	List<global::SshdSharp.Common.NamedFactory<Compression>> GetCompressionFactories();

	string GetCompressionFactoriesNameList() {
		return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Compression>>(GetCompressionFactories());
	}

	List<string> GetCompressionFactoriesNames() {
		return NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Compression>>(GetCompressionFactories());
	}

	void SetCompressionFactories(List<global::SshdSharp.Common.NamedFactory<Compression>> compressionFactories);

	void SetCompressionFactoriesNameList(string names) {
		SetCompressionFactoriesNames(GenericUtils.Split(names, ','));
	}

	void SetCompressionFactoriesNames(params string[] names) {
		SetCompressionFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetCompressionFactoriesNames(Collection<string> names) {
		BuiltinCompressions.ParseResult result = BuiltinCompressions.ParseCompressionsList(names);
		List<global::SshdSharp.Common.NamedFactory<Compression>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Compression>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Compression>>(ValidateUtils.CheckNotNullAndNotEmpty<CompressionFactory, List<CompressionFactory>>(result.GetParsedFactories(), "No supported compression factories: %s", names)));
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported compression factories found: %s", unsupported);
		SetCompressionFactories(factories);
	}

	/*
	 * Retrieve the list of named factories for <code>Mac</code>.
	 *
	 * @return a list of named <code>Mac</code> factories, never {@code null}
	 */
	List<global::SshdSharp.Common.NamedFactory<Mac>> GetMacFactories();

	string GetMacFactoriesNameList() {
		return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Mac>>(GetMacFactories());
	}

	List<string> GetMacFactoriesNames() {
		return NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Mac>>(GetMacFactories());
	}

	void SetMacFactories(List<global::SshdSharp.Common.NamedFactory<Mac>> macFactories);

	void SetMacFactoriesNameList(string names) {
		SetMacFactoriesNames(GenericUtils.Split(names, ','));
	}

	void SetMacFactoriesNames(params string[] names) {
		SetMacFactoriesNames(GenericUtils.IsEmpty<object>((object[])names) ? Collections.EmptyList<string>() : Arrays.AsList<string>(names));
	}

	void SetMacFactoriesNames(Collection<string> names) {
		BuiltinMacs.ParseResult result = BuiltinMacs.ParseMacsList(names);
		List<global::SshdSharp.Common.NamedFactory<Mac>> factories = new ArrayList<global::SshdSharp.Common.NamedFactory<Mac>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Mac>>(ValidateUtils.CheckNotNullAndNotEmpty<MacFactory, List<MacFactory>>(result.GetParsedFactories(), "No supported MAC factories: %s", names)));
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported MAC factories found: %s", unsupported);
		SetMacFactories(factories);
	}
}
