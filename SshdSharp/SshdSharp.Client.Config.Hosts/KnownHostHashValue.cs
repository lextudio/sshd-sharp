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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using Mac = SshdSharp.Common.Mac.Mac;
using NamedResource = SshdSharp.Common.NamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class KnownHostHashValue {
	/*
	 * Character used to indicate a hashed host pattern
	 */
	public const char HASHED_HOST_DELIMITER = '|';

	public static readonly global::SshdSharp.Common.NamedFactory<Mac> DEFAULT_DIGEST = KnownHostDigest.SHA1;

	private global::SshdSharp.Common.NamedFactory<Mac> digester = DEFAULT_DIGEST;

	private byte[] saltValue;

	private byte[] digestValue;

	public KnownHostHashValue() {
	}

	public virtual global::SshdSharp.Common.NamedFactory<Mac> GetDigester() {
		return digester;
	}

	public virtual void SetDigester(global::SshdSharp.Common.NamedFactory<Mac> digester) {
		this.digester = digester;
	}

	public virtual byte[] GetSaltValue() {
		return saltValue;
	}

	public virtual void SetSaltValue(byte[] saltValue) {
		this.saltValue = saltValue;
	}

	public virtual byte[] GetDigestValue() {
		return digestValue;
	}

	public virtual void SetDigestValue(byte[] digestValue) {
		this.digestValue = digestValue;
	}

	/*
	 * Checks if the host matches the hash
	 *
	 * @param  host             The host name/address - ignored if {@code null}/empty
	 * @param  port             The access port - ignored if non-positive or SSH default
	 * @return                  {@code true} if host matches the hash
	 * @throws RuntimeException If entry not properly initialized
	 */
	public virtual bool IsHostMatch(string host, int port) {
		if (GenericUtils.IsEmpty(Strings.Chars(host))) {
			return false;
		}
		try {
			byte[] expected = GetDigestValue();
			byte[] actual = CalculateHashValue(host, port, GetDigester(), GetSaltValue());
			return Arrays.Equals(expected, actual);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.Exception t) {
			throw new RuntimeSshException("Failed (" + t.GetType().GetSimpleName() + ")" + " to calculate hash value: " + t.Message, t);
		}
	}

	public override string ToString() {
		if ((GetDigester() == null) || NumberUtils.IsEmpty(GetSaltValue()) || NumberUtils.IsEmpty(GetDigestValue())) {
			return Objects.ToString(GetDigester(), null) + "-" + BufferUtils.ToHex(':', GetSaltValue()) + "-" + BufferUtils.ToHex(':', GetDigestValue());
		}
		try {
			return Append<StringBuilder>(new StringBuilder((sbyte)Byte.MAX_VALUE), this).ToString();
		}
		catch (System.IO.IOException e) {
			// unexpected
			return e.GetType().GetSimpleName() + ": " + e.Message;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			// unexpected
			return e.GetType().GetSimpleName() + ": " + e.Message;
		}
	}

	// see http://nms.lcs.mit.edu/projects/ssh/README.hashed-hosts
	public static byte[] CalculateHashValue(string host, int port, global::SshdSharp.Common.Factory<Mac> factory, byte[] salt) {
		return CalculateHashValue(host, port, factory.Create(), salt);
	}

	public static byte[] CalculateHashValue(string host, int port, Mac mac, byte[] salt) {
		mac.Init(salt);
		string hostPattern = CreateHostPattern(host, port);
		byte[] hostBytes = hostPattern.GetBytes(StandardCharsets.UTF_8);
		mac.Update(hostBytes);
		return mac.DoFinal();
	}

	public static string CreateHostPattern(string host, int port) {
		if (SshConstants.TO_EFFECTIVE_PORT.ApplyAsInt(port) == SshConstants.DEFAULT_PORT) {
			return host;
		}
		try {
			return AppendHostPattern<StringBuilder>(new StringBuilder(host.Length + 8), host, port).ToString();
		}
		catch (System.IO.IOException e) {
			// StringBuilder does not throw IOException so this can't happen
			throw new UncheckedIOException("Unexpected (" + e.GetType().GetSimpleName() + ") failure" + " to generate host pattern of " + host + ":" + port + ": " + e.Message, e);
		}
	}

	public static A AppendHostPattern<A>(A sb, string host, int port) where A : Appendable {
		bool nonDefaultPort = SshConstants.TO_EFFECTIVE_PORT.ApplyAsInt(port) != SshConstants.DEFAULT_PORT;
		if (nonDefaultPort) {
			sb.Append(HostPatternsHolder.NON_STANDARD_PORT_PATTERN_ENCLOSURE_START_DELIM);
		}
		sb.Append(Strings.Chars(host));
		if (nonDefaultPort) {
			sb.Append(HostPatternsHolder.NON_STANDARD_PORT_PATTERN_ENCLOSURE_END_DELIM);
			sb.Append(HostPatternsHolder.PORT_VALUE_DELIMITER);
			sb.Append(Strings.Chars(Integer.ToString(port)));
		}
		return sb;
	}

	public static A Append<A>(A sb, KnownHostHashValue hashValue) where A : Appendable {
		return (hashValue == null) ? sb : Append<A>(sb, hashValue.GetDigester(), hashValue.GetSaltValue(), hashValue.GetDigestValue());
	}

	public static A Append<A>(A sb, NamedResource factory, byte[] salt, byte[] digest) where A : Appendable {
		Base64.Encoder encoder = Base64.GetEncoder();
		sb.Append(HASHED_HOST_DELIMITER).Append(Strings.Chars(factory.GetName()));
		sb.Append(HASHED_HOST_DELIMITER).Append(Strings.Chars(encoder.EncodeToString(salt)));
		sb.Append(HASHED_HOST_DELIMITER).Append(Strings.Chars(encoder.EncodeToString(digest)));
		return sb;
	}

	public static KnownHostHashValue Parse(string patternString) {
		string pattern = GenericUtils.ReplaceWhitespaceAndTrim(patternString);
		return Parse<KnownHostHashValue>(pattern, GenericUtils.IsEmpty(Strings.Chars(pattern)) ? null : new KnownHostHashValue());
	}

	public static V Parse<V>(string patternString, V value) where V : KnownHostHashValue {
		string pattern = GenericUtils.ReplaceWhitespaceAndTrim(patternString);
		if (GenericUtils.IsEmpty(Strings.Chars(pattern))) {
			return value;
		}
		string[] components = GenericUtils.Split(pattern, HASHED_HOST_DELIMITER);
		ValidateUtils.CheckTrue(components.Length == 4, "Invalid hash pattern (insufficient data): %s", pattern);
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(Strings.Chars(components[0])), "Invalid hash pattern (unexpected extra data): %s", pattern);
		global::SshdSharp.Common.NamedFactory<Mac> factory = ValidateUtils.CheckNotNull<KnownHostDigest>(KnownHostDigest.FromName(components[1]), "Invalid hash pattern (unknown digest): %s", pattern);
		Base64.Decoder decoder = Base64.GetDecoder();
		value.SetDigester(factory);
		value.SetSaltValue(decoder.Decode(components[2]));
		value.SetDigestValue(decoder.Decode(components[3]));
		return value;
	}
}
