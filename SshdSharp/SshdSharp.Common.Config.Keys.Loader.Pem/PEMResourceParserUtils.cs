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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IKeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.IKeyPairResourceParser;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public sealed class PEMResourceParserUtils {
	internal sealed class KeyPairResourceParser_1 : IKeyPairResourceParser {
		internal KeyPairResourceParser_1() {
		}

		public Collection<KeyPair> LoadKeyPairs(ISessionContext session, INamedResource resourceKey, IFilePasswordProvider passwordProvider, List<string> lines) {
			IKeyPairResourceParser proxy = ProxyHolder.Get();
			return (proxy == null) ? Collections.EmptyList<KeyPair>() : proxy.LoadKeyPairs(session, resourceKey, passwordProvider, lines);
		}

		public bool CanExtractKeyPairs(INamedResource resourceKey, List<string> lines) {
			IKeyPairResourceParser proxy = ProxyHolder.Get();
			return (proxy != null) && proxy.CanExtractKeyPairs(resourceKey, lines);
		}
	}

	[Sharpen.JavaName("PROXY")] public static readonly IKeyPairResourceParser Proxy;

	[Sharpen.JavaName("BY_OID_MAP")] private static readonly Map<string, IKeyPairPEMResourceParser> ByOidMap;

	[Sharpen.JavaName("BY_ALGORITHM_MAP")] private static readonly Map<string, IKeyPairPEMResourceParser> ByAlgorithmMap;

	[Sharpen.JavaName("PROXY_HOLDER")] private static readonly AtomicReference<IKeyPairResourceParser> ProxyHolder;

	private PEMResourceParserUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static void RegisterPEMResourceParser(IKeyPairPEMResourceParser parser) {
		Objects.RequireNonNull<IKeyPairPEMResourceParser>(parser, "No parser to register");
		lock (ByOidMap) {
			ByOidMap.Put(ValidateUtils.CheckNotNullAndNotEmpty(parser.AlgorithmIdentifier, "No OID value"), parser);
		}
		lock (ByAlgorithmMap) {
			ByAlgorithmMap.Put(ValidateUtils.CheckNotNullAndNotEmpty(parser.Algorithm, "No algorithm value"), parser);
			// Use a copy in order to avoid concurrent modifications
			ProxyHolder.Set(IKeyPairResourceParser.Aggregate(new ArrayList<IKeyPairResourceParser>(Collections.ListOf<IKeyPairResourceParser>(ByAlgorithmMap.Values()))));
		}
	}

	public static IKeyPairPEMResourceParser GetPEMResourceParserByOidValues<N>(Collection<N> oid) {
		return GetPEMResourceParserByOid(GenericUtils.Join<N>(oid, '.'));
	}

	public static IKeyPairPEMResourceParser GetPEMResourceParserByOid(string oid) {
		if (GenericUtils.IsEmpty(Strings.Chars(oid))) {
			return null;
		}
		lock (ByOidMap) {
			return ByOidMap.Get(oid);
		}
	}

	public static IKeyPairPEMResourceParser GetPEMResourceParserByAlgorithm(string algorithm) {
		if (GenericUtils.IsEmpty(Strings.Chars(algorithm))) {
			return null;
		}
		lock (ByAlgorithmMap) {
			return ByAlgorithmMap.Get(algorithm);
		}
	}

	static PEMResourceParserUtils() {
		Proxy = new KeyPairResourceParser_1();
		ByOidMap = new TreeMap<string, IKeyPairPEMResourceParser>(Strings.CASE_INSENSITIVE_ORDER);
		ByAlgorithmMap = new TreeMap<string, IKeyPairPEMResourceParser>(Strings.CASE_INSENSITIVE_ORDER);
		ProxyHolder = new AtomicReference<IKeyPairResourceParser>(IKeyPairResourceParser.EMPTY);
		{
			RegisterPEMResourceParser(RSAPEMResourceKeyPairParser.Instance);
			RegisterPEMResourceParser(DSSPEMResourceKeyPairParser.Instance);
			RegisterPEMResourceParser(ECDSAPEMResourceKeyPairParser.Instance);
			RegisterPEMResourceParser(PKCS8PEMResourceKeyPairParser.Instance);
		}
	}
}
