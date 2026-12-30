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
namespace SshdSharp.Common.Digest;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;

/*
 * Provides easy access to the currently implemented digests
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BuiltinDigests : Sharpen.Enum, DigestFactory {
	public static readonly BuiltinDigests md5 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.MD5, "MD5", 16).Init("md5", 0);

	public static readonly BuiltinDigests sha1 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.SHA1, "SHA-1", 20).Init("sha1", 1);

	public static readonly BuiltinDigests sha224 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.SHA224, "SHA-224", 28).Init("sha224", 2);

	public static readonly BuiltinDigests sha256 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.SHA256, "SHA-256", 32).Init("sha256", 3);

	public static readonly BuiltinDigests sha384 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.SHA384, "SHA-384", 48).Init("sha384", 4);

	public static readonly BuiltinDigests sha512 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.SHA512, "SHA-512", 64).Init("sha512", 5);

	private static readonly BuiltinDigests[] values_ = { md5, sha1, sha224, sha256, sha384, sha512 };

	public static BuiltinDigests[] Values() {
		return (BuiltinDigests[])values_.Clone();
	}

	public static BuiltinDigests ValueOf(string name) {
		return (BuiltinDigests)Sharpen.Enum.ValueOf(typeof(BuiltinDigests), name);
	}

	public static readonly Set<BuiltinDigests> VALUES = Collections.UnmodifiableSet<BuiltinDigests>(EnumSet.AllOf<BuiltinDigests>(typeof(BuiltinDigests)));

	private readonly string algorithm;

	private readonly int blockSize;

	private readonly string factoryName;

	private readonly bool supported;

	internal BuiltinDigests(string factoryName, string algorithm, int blockSize) {
		this.factoryName = factoryName;
		this.algorithm = algorithm;
		this.blockSize = blockSize;
		/*
		 * This can be done once since in order to change the support the JVM needs to be stopped, some
		 * unlimited-strength files need be installed and then the JVM re-started. Therefore, the answer is not going to
		 * change while the JVM is running
		 */
		this.supported = DigestUtils.CheckSupported(algorithm);
	}

	public string GetName() {
		return factoryName;
	}

	public string GetAlgorithm() {
		return algorithm;
	}

	public int GetBlockSize() {
		return blockSize;
	}

	public sealed override string ToString() {
		return GetName();
	}

	public Digest Create() {
		return new BaseDigest(GetAlgorithm(), GetBlockSize());
	}

	public bool IsSupported() {
		return supported;
	}

	/*
	 * @param  s The {@link Enum}'s name - ignored if {@code null}/empty
	 * @return   The matching {@link org.apache.sshd.common.digest.BuiltinDigests} whose {@link Enum#name()} matches
	 *           (case <U>insensitive</U>) the provided argument - {@code null} if no match
	 */
	public static BuiltinDigests FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinDigests c in VALUES) {
			if (s.EqualsIgnoreCase(c.Name())) {
				return c;
			}
		}
		return null;
	}

	/*
	 * @param  factory The {@link org.apache.sshd.common.NamedFactory} for the cipher - ignored if {@code null}
	 * @return         The matching {@link org.apache.sshd.common.digest.BuiltinDigests} whose factory name matches
	 *                 (case <U>insensitive</U>) the digest factory name
	 * @see            #fromFactoryName(String)
	 */
	public static BuiltinDigests FromFactory<T0_>(global::SshdSharp.Common.NamedFactory<T0_> factory) where T0_ : class, Digest {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.GetName());
		}
	}

	/*
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The matching {@link org.apache.sshd.common.digest.BuiltinDigests} whose factory name matches (case
	 *              <U>insensitive</U>) the provided name - {@code null} if no match
	 */
	public static BuiltinDigests FromFactoryName(string name) {
		return NamedResource.FindByName<BuiltinDigests>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/*
	 * @param  d The {@link Digest} instance - ignored if {@code null}
	 * @return   The matching {@link org.apache.sshd.common.digest.BuiltinDigests} whose algorithm matches (case
	 *           <U>insensitive</U>) the digets's algorithm - {@code null} if no match
	 */
	public static BuiltinDigests FromDigest(Digest d) {
		return FromAlgorithm((d == null) ? null : d.GetAlgorithm());
	}

	/*
	 * @param  algo The algorithm to find - ignored if {@code null}/empty
	 * @return      The matching {@link org.apache.sshd.common.digest.BuiltinDigests} whose algorithm matches (case
	 *              <U>insensitive</U>) the provided name - {@code null} if no match
	 */
	public static BuiltinDigests FromAlgorithm(string algo) {
		return DigestUtils.FindFactoryByAlgorithm<BuiltinDigests>(algo, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	public sealed class Constants {
		public const string MD5 = "md5";

		public const string SHA1 = "sha1";

		public const string SHA224 = "sha224";

		public const string SHA256 = "sha256";

		public const string SHA384 = "sha384";

		public const string SHA512 = "sha512";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
