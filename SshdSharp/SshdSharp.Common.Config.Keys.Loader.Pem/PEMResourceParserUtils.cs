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
namespace SshdSharp.Common.Config.Keys.Loader.Pem;

using Sharpen;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.KeyPairResourceParser;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public sealed class PEMResourceParserUtils {
	internal sealed class KeyPairResourceParser_1 : KeyPairResourceParser {
		internal KeyPairResourceParser_1() {
		}

		public Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines) {
			KeyPairResourceParser proxy = ProxyHolder.Get();
			return (proxy == null) ? Collections.EmptyList<KeyPair>() : proxy.LoadKeyPairs(session, resourceKey, passwordProvider, lines);
		}

		public bool CanExtractKeyPairs(NamedResource resourceKey, List<string> lines) {
			KeyPairResourceParser proxy = ProxyHolder.Get();
			return (proxy != null) && proxy.CanExtractKeyPairs(resourceKey, lines);
		}
	}

	[Sharpen.JavaName("PROXY")] public static readonly KeyPairResourceParser Proxy;

	[Sharpen.JavaName("BY_OID_MAP")] private static readonly Map<string, KeyPairPEMResourceParser> ByOidMap;

	[Sharpen.JavaName("BY_ALGORITHM_MAP")] private static readonly Map<string, KeyPairPEMResourceParser> ByAlgorithmMap;

	[Sharpen.JavaName("PROXY_HOLDER")] private static readonly AtomicReference<KeyPairResourceParser> ProxyHolder;

	private PEMResourceParserUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static void RegisterPEMResourceParser(KeyPairPEMResourceParser parser) {
		Objects.RequireNonNull<KeyPairPEMResourceParser>(parser, "No parser to register");
		lock (ByOidMap) {
			ByOidMap.Put(ValidateUtils.CheckNotNullAndNotEmpty(parser.AlgorithmIdentifier, "No OID value"), parser);
		}
		lock (ByAlgorithmMap) {
			ByAlgorithmMap.Put(ValidateUtils.CheckNotNullAndNotEmpty(parser.Algorithm, "No algorithm value"), parser);
			// Use a copy in order to avoid concurrent modifications
			ProxyHolder.Set(KeyPairResourceParser.Aggregate(new ArrayList<KeyPairResourceParser>(Collections.ListOf<KeyPairResourceParser>(ByAlgorithmMap.Values()))));
		}
	}

	public static KeyPairPEMResourceParser GetPEMResourceParserByOidValues<N>(Collection<N> oid) {
		return GetPEMResourceParserByOid(GenericUtils.Join<N>(oid, '.'));
	}

	public static KeyPairPEMResourceParser GetPEMResourceParserByOid(string oid) {
		if (GenericUtils.IsEmpty(Strings.Chars(oid))) {
			return null;
		}
		lock (ByOidMap) {
			return ByOidMap.Get(oid);
		}
	}

	public static KeyPairPEMResourceParser GetPEMResourceParserByAlgorithm(string algorithm) {
		if (GenericUtils.IsEmpty(Strings.Chars(algorithm))) {
			return null;
		}
		lock (ByAlgorithmMap) {
			return ByAlgorithmMap.Get(algorithm);
		}
	}

	static PEMResourceParserUtils() {
		Proxy = new KeyPairResourceParser_1();
		ByOidMap = new TreeMap<string, KeyPairPEMResourceParser>(Strings.CASE_INSENSITIVE_ORDER);
		ByAlgorithmMap = new TreeMap<string, KeyPairPEMResourceParser>(Strings.CASE_INSENSITIVE_ORDER);
		ProxyHolder = new AtomicReference<KeyPairResourceParser>(KeyPairResourceParser.EMPTY);
		{
			RegisterPEMResourceParser(RSAPEMResourceKeyPairParser.Instance);
			RegisterPEMResourceParser(DSSPEMResourceKeyPairParser.Instance);
			RegisterPEMResourceParser(ECDSAPEMResourceKeyPairParser.Instance);
			RegisterPEMResourceParser(PKCS8PEMResourceKeyPairParser.Instance);
		}
	}
}
