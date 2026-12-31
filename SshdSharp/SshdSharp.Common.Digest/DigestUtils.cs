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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public sealed class DigestUtils {
	private DigestUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <param name="algorithm">The digest algorithm - never <c>null</c>/empty</param>
	/// <returns><c>true</c> if this digest algorithm is supported</returns>
	/// <seealso cref="SecurityUtils.GetMessageDigest"/>
	public static bool CheckSupported(string algorithm) {
		ValidateUtils.CheckNotNullAndNotEmpty(algorithm, "No algorithm");
		try {
			MessageDigest digest = SecurityUtils.GetMessageDigest(algorithm);
			return digest != null;
			// just in case
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			return false;
		}
	}

	/// <typeparam name="D">The generic type of digest factory</typeparam>
	/// <param name="algo">The required algorithm name - ignored if <c>null</c>/empty</param>
	/// <param name="comp">The <c>Comparator</c> to use to compare algorithm names</param>
	/// <param name="digests">The factories to check - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The first <see cref="IDigestFactory"/> whose algorithm matches the required one according to the
	///                 comparator - <c>null</c> if no match found
	/// </returns>
	public static D FindDigestByAlgorithm<D>(string algo, Comparator<string> comp, Collection<D> digests) where D : IDigest {
		if (GenericUtils.IsEmpty(Strings.Chars(algo)) || GenericUtils.IsEmpty(digests)) {
			return default;
		}
		foreach (D d in digests) {
			if (comp.Compare(algo, d.Algorithm) == 0) {
				return d;
			}
		}
		return default;
	}

	/// <typeparam name="F">The generic type of digest factory</typeparam>
	/// <param name="algo">The required algorithm name - ignored if <c>null</c>/empty</param>
	/// <param name="comp">The <c>Comparator</c> to use to compare algorithm names</param>
	/// <param name="factories">The factories to check - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The first <see cref="IDigestFactory"/> whose algorithm matches the required one according to the
	///                   comparator - <c>null</c> if no match found
	/// </returns>
	public static F FindFactoryByAlgorithm<F>(string algo, Comparator<string> comp, Collection<F> factories) where F : IDigestFactory {
		if (GenericUtils.IsEmpty(Strings.Chars(algo)) || GenericUtils.IsEmpty(factories)) {
			return default;
		}
		foreach (F f in factories) {
			if (comp.Compare(algo, f.Algorithm) == 0) {
				return f;
			}
		}
		return default;
	}

	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to create the <see cref="IDigest"/> to use
	/// </param>
	/// <param name="s">
	/// The <c>String</c> to digest - ignored if <c>null</c>/empty, otherwise its UTF-8
	///                   representation is used as input for the fingerprint
	/// </param>
	/// <returns>The fingerprint - <c>null</c> if <c>null</c>/empty input</returns>
	/// <exception cref="System.Exception">If failed to calculate the digest</exception>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(global::SshdSharp.Common.IFactory<IDigest> f, string s) {
		return GetFingerPrint(f, s, StandardCharsets.UTF_8);
	}

	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to create the <see cref="IDigest"/> to use
	/// </param>
	/// <param name="s">The <c>String</c> to digest - ignored if <c>null</c>/empty</param>
	/// <param name="charset">
	/// The <c>Charset</c> to use in order to convert the string to its byte representation to use as
	///                   input for the fingerprint
	/// </param>
	/// <returns>The fingerprint - <c>null</c> if <c>null</c>/empty input</returns>
	/// <exception cref="System.Exception">If failed to calculate the digest</exception>
	public static string GetFingerPrint(global::SshdSharp.Common.IFactory<IDigest> f, string s, Charset charset) {
		return GetFingerPrint(Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IDigest>>(f, "No factory").Create(), s, charset);
	}

	/// <param name="d">The <see cref="IDigest"/> to use</param>
	/// <param name="s">
	/// The <c>String</c> to digest - ignored if <c>null</c>/empty, otherwise its UTF-8
	///                   representation is used as input for the fingerprint
	/// </param>
	/// <returns>The fingerprint - <c>null</c> if <c>null</c>/empty input</returns>
	/// <exception cref="System.Exception">If failed to calculate the digest</exception>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(IDigest d, string s) {
		return GetFingerPrint(d, s, StandardCharsets.UTF_8);
	}

	/// <param name="d">The <see cref="IDigest"/> to use</param>
	/// <param name="s">The <c>String</c> to digest - ignored if <c>null</c>/empty</param>
	/// <param name="charset">
	/// The <c>Charset</c> to use in order to convert the string to its byte representation to use as
	///                   input for the fingerprint
	/// </param>
	/// <returns>The fingerprint - <c>null</c> if <c>null</c>/empty input</returns>
	/// <exception cref="System.Exception">If failed to calculate the digest</exception>
	public static string GetFingerPrint(IDigest d, string s, Charset charset) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		else {
			return GetFingerPrint(d, s.GetBytes(charset));
		}
	}

	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to create the <see cref="IDigest"/> to use
	/// </param>
	/// <param name="buf">The data buffer to be fingerprint-ed</param>
	/// <returns>The fingerprint - <c>null</c> if empty data buffer</returns>
	/// <exception cref="System.Exception">If failed to calculate the fingerprint</exception>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(global::SshdSharp.Common.IFactory<IDigest> f, params byte[] buf) {
		return GetFingerPrint(f, buf, 0, NumberUtils.Length(buf));
	}

	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to create the <see cref="IDigest"/> to use
	/// </param>
	/// <param name="buf">The data buffer to be fingerprint-ed</param>
	/// <param name="offset">The offset of the data in the buffer</param>
	/// <param name="len">The length of data - ignored if non-positive</param>
	/// <returns>The fingerprint - <c>null</c> if non-positive length</returns>
	/// <exception cref="System.Exception">If failed to calculate the fingerprint</exception>
	public static string GetFingerPrint(global::SshdSharp.Common.IFactory<IDigest> f, byte[] buf, int offset, int len) {
		return GetFingerPrint(Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IDigest>>(f, "No factory").Create(), buf, offset, len);
	}

	/// <param name="d">The <see cref="IDigest"/> to use</param>
	/// <param name="buf">The data buffer to be fingerprint-ed</param>
	/// <returns>The fingerprint - <c>null</c> if empty data buffer</returns>
	/// <exception cref="System.Exception">If failed to calculate the fingerprint</exception>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(IDigest d, params byte[] buf) {
		return GetFingerPrint(d, buf, 0, NumberUtils.Length(buf));
	}

	/// <param name="d">The <see cref="IDigest"/> to use</param>
	/// <param name="buf">The data buffer to be fingerprint-ed</param>
	/// <param name="offset">The offset of the data in the buffer</param>
	/// <param name="len">The length of data - ignored if non-positive</param>
	/// <returns>The fingerprint - <c>null</c> if non-positive length</returns>
	/// <exception cref="System.Exception">If failed to calculate the fingerprint</exception>
	/// <seealso cref="DigestUtils.GetRawFingerprint"/>
	public static string GetFingerPrint(IDigest d, byte[] buf, int offset, int len) {
		if (len <= 0) {
			return null;
		}
		byte[] data = GetRawFingerprint(d, buf, offset, len);
		string algo = d.Algorithm;
		if (BuiltinDigests.md5.Algorithm.Equals(algo)) {
			return algo + ":" + BufferUtils.ToHex(':', data).ToLowerCase();
		}
		Base64.Encoder encoder = Base64.GetEncoder();
		return algo.Replace("-", "").ToUpperCase() + ":" + encoder.EncodeToString(data).ReplaceAll("=", "");
	}

	public static byte[] GetRawFingerprint(IDigest d, params byte[] buf) {
		return GetRawFingerprint(d, buf, 0, NumberUtils.Length(buf));
	}

	public static byte[] GetRawFingerprint(IDigest d, byte[] buf, int offset, int len) {
		if (len <= 0) {
			return null;
		}
		Objects.RequireNonNull<IDigest>(d, "No digest").Init();
		d.Update(buf, offset, len);
		return d.Digest();
	}
}
