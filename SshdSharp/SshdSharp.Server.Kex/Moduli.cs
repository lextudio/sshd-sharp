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
namespace SshdSharp.Server.Kex;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>Helper class to load DH group primes from a file.</summary>
public sealed class Moduli {
	/// <summary>Resource path of internal moduli file</summary>
	[Sharpen.JavaName("INTERNAL_MODULI_RESPATH")] public const string InternalModuliRespath = "/org/apache/sshd/moduli";

	[Sharpen.JavaName("MODULI_TYPE_SAFE")] public const int ModuliTypeSafe = 2;

	[Sharpen.JavaName("MODULI_TESTS_COMPOSITE")] public const int ModuliTestsComposite = 0x01;

	public class DhGroup {
		internal readonly int size;

		internal readonly BigInteger g;

		internal readonly BigInteger p;

		public DhGroup(int size, BigInteger g, BigInteger p) {
			this.size = size;
			this.g = Objects.RequireNonNull<BigInteger>(g, "No G value provided");
			this.p = Objects.RequireNonNull<BigInteger>(p, "No P value provided");
		}

		public virtual int Size => size;

		public virtual BigInteger G => g;

		public virtual BigInteger P => p;

		public override string ToString() {
			return "[size=" + Size + ", G=" + G + ", P=" + P + "]";
		}
	}

	[Sharpen.JavaName("INTERNAL_MODULI_HOLDER")] private static readonly AtomicReference<Map.Entry<string, List<Moduli.DhGroup>>> InternalModuliHolder = new AtomicReference<Map.Entry<string, List<Moduli.DhGroup>>>();

	// Private constructor
	private Moduli() {
		throw new System.NotSupportedException("No instance allowed");
	}

	public static Map.Entry<string, List<Moduli.DhGroup>> ClearInternalModuliCache() {
		return InternalModuliHolder.GetAndSet(null);
	}

	public static List<Moduli.DhGroup> LoadInternalModuli(URL url) {
		if (url == null) {
			throw new System.IO.FileNotFoundException("No internal moduli resource specified");
		}
		string moduliStr = url.ToExternalForm();
		Map.Entry<string, List<Moduli.DhGroup>> lastModuli = InternalModuliHolder.Get();
		string lastResource = (lastModuli == null) ? null : lastModuli.GetKey();
		if (Objects.Equals(lastResource, moduliStr)) {
			return lastModuli.GetValue();
		}
		List<Moduli.DhGroup> groups = ParseModuli(url);
		if (GenericUtils.IsEmpty(groups)) {
			groups = Collections.EmptyList<Moduli.DhGroup>();
		}
		else {
			groups = Collections.UnmodifiableList<Moduli.DhGroup>(groups);
		}
		InternalModuliHolder.Set(new AbstractMap.SimpleImmutableEntry<string, List<Moduli.DhGroup>>(moduliStr, groups));
		return groups;
	}

	public static List<Moduli.DhGroup> ParseModuli(URL url) {
		using (InputStream inputStream = url.OpenStream())
		{
			return ParseModuli(inputStream);
		}
	}

	public static List<Moduli.DhGroup> ParseModuli(InputStream inputStream) {
		using (Reader reader = new InputStreamReader(inputStream, StandardCharsets.UTF_8))
		{
			return ParseModuli(reader);
		}
	}

	public static List<Moduli.DhGroup> ParseModuli(Reader reader) {
		if (reader is BufferedReader) {
			return ParseModuli((BufferedReader)reader);
		}
		using (BufferedReader r = new BufferedReader(reader))
		{
			return ParseModuli(r);
		}
	}

	public static List<Moduli.DhGroup> ParseModuli(BufferedReader r) {
		List<Moduli.DhGroup> groups = new ArrayList<Moduli.DhGroup>();
		for (string line = r.ReadLine(); line != null; line = r.ReadLine()) {
			line = line.TrimAscii();
			if (line.IsEmpty()) {
				continue;
				// skip empty lines
			}
			if (line[0] == '#') {
				continue;
				// skip comments
			}
			string[] parts = line.SplitRegex("\\s+");
			// Ensure valid line
			if (parts.Length != 7) {
				continue;
			}
			// Discard moduli types which are not safe
			int type = Integer.ParseInt(parts[1]);
			if (type != ModuliTypeSafe) {
				continue;
			}
			// Discard untested moduli
			int tests = Integer.ParseInt(parts[2]);
			if (((tests & ModuliTestsComposite) != 0) || ((tests & ~ModuliTestsComposite) == 0)) {
				continue;
			}
			// Discard untried
			int tries = Integer.ParseInt(parts[3]);
			if (tries == 0) {
				continue;
			}
			Moduli.DhGroup group = new Moduli.DhGroup(Integer.ParseInt(parts[4]) + 1, new BigInteger(parts[5], 16), new BigInteger(parts[6], 16));
			groups.Add(group);
		}
		return groups;
	}
}
