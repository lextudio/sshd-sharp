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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class DigestUtils {
	private DigestUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * @param  algorithm The digest algorithm - never {@code null}/empty
	 * @return           {@code true} if this digest algorithm is supported
	 * @see              SecurityUtils#getMessageDigest(String)
	 */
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

	/*
	 * @param  <D>     The generic type of digest factory
	 * @param  algo    The required algorithm name - ignored if {@code null}/empty
	 * @param  comp    The {@link Comparator} to use to compare algorithm names
	 * @param  digests The factories to check - ignored if {@code null}/empty
	 * @return         The first {@link DigestFactory} whose algorithm matches the required one according to the
	 *                 comparator - {@code null} if no match found
	 */
	public static D FindDigestByAlgorithm<D>(string algo, Comparator<string> comp, Collection<D> digests) where D : Digest {
		if (GenericUtils.IsEmpty(Strings.Chars(algo)) || GenericUtils.IsEmpty(digests)) {
			return default;
		}
		foreach (D d in digests) {
			if (comp.Compare(algo, d.GetAlgorithm()) == 0) {
				return d;
			}
		}
		return default;
	}

	/*
	 * @param  <F>       The generic type of digest factory
	 * @param  algo      The required algorithm name - ignored if {@code null}/empty
	 * @param  comp      The {@link Comparator} to use to compare algorithm names
	 * @param  factories The factories to check - ignored if {@code null}/empty
	 * @return           The first {@link DigestFactory} whose algorithm matches the required one according to the
	 *                   comparator - {@code null} if no match found
	 */
	public static F FindFactoryByAlgorithm<F>(string algo, Comparator<string> comp, Collection<F> factories) where F : DigestFactory {
		if (GenericUtils.IsEmpty(Strings.Chars(algo)) || GenericUtils.IsEmpty(factories)) {
			return default;
		}
		foreach (F f in factories) {
			if (comp.Compare(algo, f.GetAlgorithm()) == 0) {
				return f;
			}
		}
		return default;
	}

	/*
	 * @param  f         The {@link Factory} to create the {@link Digest} to use
	 * @param  s         The {@link String} to digest - ignored if {@code null}/empty, otherwise its UTF-8
	 *                   representation is used as input for the fingerprint
	 * @return           The fingerprint - {@code null} if {@code null}/empty input
	 * @throws Exception If failed to calculate the digest
	 * @see              #getFingerPrint(Digest, String, Charset)
	 */
	public static string GetFingerPrint(global::SshdSharp.Common.Factory<Digest> f, string s) {
		return GetFingerPrint(f, s, StandardCharsets.UTF_8);
	}

	/*
	 * @param  f         The {@link Factory} to create the {@link Digest} to use
	 * @param  s         The {@link String} to digest - ignored if {@code null}/empty
	 * @param  charset   The {@link Charset} to use in order to convert the string to its byte representation to use as
	 *                   input for the fingerprint
	 * @return           The fingerprint - {@code null} if {@code null}/empty input
	 * @throws Exception If failed to calculate the digest
	 */
	public static string GetFingerPrint(global::SshdSharp.Common.Factory<Digest> f, string s, Charset charset) {
		return GetFingerPrint(Objects.RequireNonNull<global::SshdSharp.Common.Factory<Digest>>(f, "No factory").Create(), s, charset);
	}

	/*
	 * @param  d         The {@link Digest} to use
	 * @param  s         The {@link String} to digest - ignored if {@code null}/empty, otherwise its UTF-8
	 *                   representation is used as input for the fingerprint
	 * @return           The fingerprint - {@code null} if {@code null}/empty input
	 * @throws Exception If failed to calculate the digest
	 * @see              #getFingerPrint(Digest, String, Charset)
	 */
	public static string GetFingerPrint(Digest d, string s) {
		return GetFingerPrint(d, s, StandardCharsets.UTF_8);
	}

	/*
	 * @param  d         The {@link Digest} to use
	 * @param  s         The {@link String} to digest - ignored if {@code null}/empty
	 * @param  charset   The {@link Charset} to use in order to convert the string to its byte representation to use as
	 *                   input for the fingerprint
	 * @return           The fingerprint - {@code null} if {@code null}/empty input
	 * @throws Exception If failed to calculate the digest
	 */
	public static string GetFingerPrint(Digest d, string s, Charset charset) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		else {
			return GetFingerPrint(d, s.GetBytes(charset));
		}
	}

	/*
	 * @param  f         The {@link Factory} to create the {@link Digest} to use
	 * @param  buf       The data buffer to be fingerprint-ed
	 * @return           The fingerprint - {@code null} if empty data buffer
	 * @throws Exception If failed to calculate the fingerprint
	 * @see              #getFingerPrint(Factory, byte[], int, int)
	 */
	public static string GetFingerPrint(global::SshdSharp.Common.Factory<Digest> f, params byte[] buf) {
		return GetFingerPrint(f, buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * @param  f         The {@link Factory} to create the {@link Digest} to use
	 * @param  buf       The data buffer to be fingerprint-ed
	 * @param  offset    The offset of the data in the buffer
	 * @param  len       The length of data - ignored if non-positive
	 * @return           The fingerprint - {@code null} if non-positive length
	 * @throws Exception If failed to calculate the fingerprint
	 */
	public static string GetFingerPrint(global::SshdSharp.Common.Factory<Digest> f, byte[] buf, int offset, int len) {
		return GetFingerPrint(Objects.RequireNonNull<global::SshdSharp.Common.Factory<Digest>>(f, "No factory").Create(), buf, offset, len);
	}

	/*
	 * @param  d         The {@link Digest} to use
	 * @param  buf       The data buffer to be fingerprint-ed
	 * @return           The fingerprint - {@code null} if empty data buffer
	 * @throws Exception If failed to calculate the fingerprint
	 * @see              #getFingerPrint(Digest, byte[], int, int)
	 */
	public static string GetFingerPrint(Digest d, params byte[] buf) {
		return GetFingerPrint(d, buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * @param  d         The {@link Digest} to use
	 * @param  buf       The data buffer to be fingerprint-ed
	 * @param  offset    The offset of the data in the buffer
	 * @param  len       The length of data - ignored if non-positive
	 * @return           The fingerprint - {@code null} if non-positive length
	 * @throws Exception If failed to calculate the fingerprint
	 * @see              #getRawFingerprint(Digest, byte[], int, int)
	 */
	public static string GetFingerPrint(Digest d, byte[] buf, int offset, int len) {
		if (len <= 0) {
			return null;
		}
		byte[] data = GetRawFingerprint(d, buf, offset, len);
		string algo = d.GetAlgorithm();
		if (BuiltinDigests.md5.GetAlgorithm().Equals(algo)) {
			return algo + ":" + BufferUtils.ToHex(':', data).ToLowerCase();
		}
		Base64.Encoder encoder = Base64.GetEncoder();
		return algo.Replace("-", "").ToUpperCase() + ":" + encoder.EncodeToString(data).ReplaceAll("=", "");
	}

	public static byte[] GetRawFingerprint(Digest d, params byte[] buf) {
		return GetRawFingerprint(d, buf, 0, NumberUtils.Length(buf));
	}

	public static byte[] GetRawFingerprint(Digest d, byte[] buf, int offset, int len) {
		if (len <= 0) {
			return null;
		}
		Objects.RequireNonNull<Digest>(d, "No digest").Init();
		d.Update(buf, offset, len);
		return d.DoDigest();
	}
}
