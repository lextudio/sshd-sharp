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
using INamedResource = SshdSharp.Common.INamedResource;

/// <summary>Provides easy access to the currently implemented digests</summary>
public class BuiltinDigests : Sharpen.Enum, IDigestFactory {
	public static readonly BuiltinDigests md5 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.Md5, "MD5", 16).Init("md5", 0);

	public static readonly BuiltinDigests sha1 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.Sha1, "SHA-1", 20).Init("sha1", 1);

	public static readonly BuiltinDigests sha224 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.Sha224, "SHA-224", 28).Init("sha224", 2);

	public static readonly BuiltinDigests sha256 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.Sha256, "SHA-256", 32).Init("sha256", 3);

	public static readonly BuiltinDigests sha384 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.Sha384, "SHA-384", 48).Init("sha384", 4);

	public static readonly BuiltinDigests sha512 = (BuiltinDigests)new BuiltinDigests(BuiltinDigests.Constants.Sha512, "SHA-512", 64).Init("sha512", 5);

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

	public string Name => factoryName;

	public string Algorithm => algorithm;

	public int BlockSize => blockSize;

	public sealed override string ToString() {
		return Name;
	}

	public IDigest Create() {
		return new BaseDigest(Algorithm, BlockSize);
	}

	public bool IsSupported => supported;

	/// <param name="s">The <c>Enum</c>'s name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinDigests"/> whose <c>Enum.name()</c> matches
	///           (case insensitive) the provided argument - <c>null</c> if no match
	/// </returns>
	public static BuiltinDigests FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinDigests c in VALUES) {
			if (s.EqualsIgnoreCase(((Sharpen.Enum)c).Name())) {
				return c;
			}
		}
		return null;
	}

	/// <param name="factory">
	/// The <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the cipher - ignored if <c>null</c>
	/// </param>
	/// <returns>
	/// The matching <see cref="BuiltinDigests"/> whose factory name matches
	///                 (case insensitive) the digest factory name
	/// </returns>
	/// <seealso cref="BuiltinDigests.FromFactoryName"/>
	public static BuiltinDigests FromFactory<T0_>(global::SshdSharp.Common.INamedFactory<T0_> factory) where T0_ : class, IDigest {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.Name);
		}
	}

	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinDigests"/> whose factory name matches (case
	///              insensitive) the provided name - <c>null</c> if no match
	/// </returns>
	public static BuiltinDigests FromFactoryName(string name) {
		return INamedResource.FindByName<BuiltinDigests>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/// <param name="d">The <see cref="IDigest"/> instance - ignored if <c>null</c></param>
	/// <returns>
	/// The matching <see cref="BuiltinDigests"/> whose algorithm matches (case
	///           insensitive) the digets's algorithm - <c>null</c> if no match
	/// </returns>
	public static BuiltinDigests FromDigest(IDigest d) {
		return FromAlgorithm((d == null) ? null : d.Algorithm);
	}

	/// <param name="algo">The algorithm to find - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinDigests"/> whose algorithm matches (case
	///              insensitive) the provided name - <c>null</c> if no match
	/// </returns>
	public static BuiltinDigests FromAlgorithm(string algo) {
		return DigestUtils.FindFactoryByAlgorithm<BuiltinDigests>(algo, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	public sealed class Constants {
		[Sharpen.JavaName("MD5")] public const string Md5 = "md5";

		[Sharpen.JavaName("SHA1")] public const string Sha1 = "sha1";

		[Sharpen.JavaName("SHA224")] public const string Sha224 = "sha224";

		[Sharpen.JavaName("SHA256")] public const string Sha256 = "sha256";

		[Sharpen.JavaName("SHA384")] public const string Sha384 = "sha384";

		[Sharpen.JavaName("SHA512")] public const string Sha512 = "sha512";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
