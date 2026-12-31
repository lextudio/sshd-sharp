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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>An OpenSSH certificate key as specified by OpenSSH.</summary>
/// <seealso href="https://cvsweb.openbsd.org/src/usr.bin/ssh/PROTOCOL.certkeys?annotate=HEAD"/>
[Sharpen.JavaName("OpenSshCertificate")]
public interface IOpenSshCertificate : ISshPublicKey, PrivateKey {
	/// <summary>
	/// <see cref="IOpenSshCertificate"/>s have a type indicating whether the certificate if for a host key (certifying a host
	/// identity) or for a user key (certifying a user identity). Note: values order is significant
	/// </summary>
	public class Type : Sharpen.Enum {
		/// <summary>User key certificate.</summary>
		[Sharpen.JavaName("USER")] public static readonly Type User = (Type)new Type().Init("USER", 0);

		/// <summary>Host key certificate.</summary>
		[Sharpen.JavaName("HOST")] public static readonly Type Host = (Type)new Type().Init("HOST", 1);

		private static readonly Type[] values_ = { User, Host };

		public static Type[] Values() {
			return (Type[])values_.Clone();
		}

		public static Type ValueOf(string name) {
			return (Type)Sharpen.Enum.ValueOf(typeof(Type), name);
		}

		public static readonly List<IOpenSshCertificate.Type> VALUES = Collections.UnmodifiableList<IOpenSshCertificate.Type>(Arrays.AsList<IOpenSshCertificate.Type>(Values()));

		public virtual int Code => Ordinal() + 1;

		public static IOpenSshCertificate.Type FromCode(int code) {
			ValidateUtils.CheckTrue((code > 0) && (code <= VALUES.Size()), "Invalid type code: %d", code);
			return VALUES.Get(code - 1);
		}
	}

	/// <summary>
	/// The minimal <see cref="IOpenSshCertificate.ValidAfter"/> or <see cref="IOpenSshCertificate.ValidBefore"/> value, corresponding to <c>Instant#EPOCH</c>.
	/// </summary>
	[Sharpen.JavaName("MIN_EPOCH")] public const long MinEpoch = 0L;

	/// <summary>
	/// The maximum <see cref="IOpenSshCertificate.ValidAfter"/> or <see cref="IOpenSshCertificate.ValidBefore"/> value.
	/// </summary>
	/// <seealso cref="IOpenSshCertificate.IsValidNow"/>
	/// <remarks>Note that timestamps in OpenSSH certificates are unsigned 64-bit values.</remarks>
	[Sharpen.JavaName("INFINITY")] public const long Infinity = unchecked((long)0xffff_ffff_ffff_ffffUL);

	/// <summary>
	/// Critical option. If present, a signature made with the certified key must include the corresponding assertion.
	/// </summary>
	[Sharpen.JavaName("VERIFY_REQUIRED")] public const string VerifyRequired = "verify-required";

	/// <summary>
	/// Critical option: if present a string value giving the forced command for "exec" or "shell" channel sessions, or
	/// for subsystems.
	/// </summary>
	[Sharpen.JavaName("FORCE_COMMAND")] public const string ForceCommand = "force-command";

	/// <summary>Critical option. Comma-separated list of CIDRs for allowed peers.</summary>
	[Sharpen.JavaName("SOURCE_ADDRESS")] public const string SourceAddress = "source-address";

	/// <summary>Retrieves the raw SSH key type of this certificate.</summary>
	/// <value>the key type, for instance "ssh-rsa" for a "ssh-rsa-cert-v01@openssh.com" certificate</value>
	string RawKeyType { get; }

	/// <summary>Retrieves the nonce of this certificate.</summary>
	/// <value>the nonce.</value>
	byte[] Nonce { get; }

	/// <summary>Retrieves the certified public key.</summary>
	/// <value>the <c>PublicKey</c></value>
	PublicKey CertPubKey { get; }

	/// <summary>Retrieves the serial number of this certificate.</summary>
	/// <value>the serial number</value>
	long Serial { get; }

	/// <summary>Retrieves the type of certificate.</summary>
	/// <returns>the <see cref="IOpenSshCertificate.Type"/></returns>
	IOpenSshCertificate.Type GetType();

	/// <summary>
	/// Retrieves a free-form text set by the CA when the certificate was generated; intended to identify the identity
	/// principal in log message.
	/// </summary>
	/// <value>the id; never <c>null</c> but may be empty.</value>
	string Id { get; }

	/// <summary>Retrieves the principals mentioned in the certificate.</summary>
	/// <value>the collection of principals, never <c>null</c> but possibly empty</value>
	Collection<string> Principals { get; }

	/// <summary>
	/// Retrieves the time in number of seconds since the <c>java.time.Instant.EPOCH</c> at which this certificate
	/// becomes or became valid.
	/// </summary>
	/// <value>the number of seconds since the <c>java.time.Instant.EPOCH</c> as an unsigned 64bit value</value>
	/// <seealso cref="IOpenSshCertificate.IsValidNow"/>
	long ValidAfter { get; }

	/// <summary>
	/// Retrieves the time in number of seconds since the <c>java.time.Instant.EPOCH</c> at which this certificate
	/// becomes or became invalid.
	/// </summary>
	/// <value>the number of seconds since the <c>java.time.Instant.EPOCH</c> as an unsigned 64bit value</value>
	/// <seealso cref="IOpenSshCertificate.IsValidNow"/>
	long ValidBefore { get; }

	/// <summary>Retrieves the critical options set in the certificate.</summary>
	/// <value>the critical options as an unmodifiable list, never <c>null</c> but possibly empty</value>
	/// <seealso cref="IOpenSshCertificate.CriticalOptionsMap"/>
	List<IOpenSshCertificate.CertificateOption> CriticalOptions { get; }

	/// <summary>Retrieves the critical options set in the certificate.</summary>
	/// <value>the critical options as an unmodifiable map, never <c>null</c> but possibly empty</value>
	SortedMap<string, string> CriticalOptionsMap { get; }

	/// <summary>Retrieves the extensions set in the certificate.</summary>
	/// <value>the extensions as an unmodifiable list, never <c>null</c> but possibly empty</value>
	/// <seealso cref="IOpenSshCertificate.ExtensionsMap"/>
	List<IOpenSshCertificate.CertificateOption> Extensions { get; }

	/// <summary>Retrieves the extensions set in the certificate.</summary>
	/// <value>the extensions as an unmodifiable map, never <c>null</c> but possibly empty</value>
	SortedMap<string, string> ExtensionsMap { get; }

	/// <summary>
	/// Retrieves the "reserved" field of the certificate. OpenSSH currently doesn't use it and ignores it.
	/// </summary>
	/// <value>the "reserved" field.</value>
	string Reserved { get; }

	/// <summary>Retrieves the CA public key of this certificate.</summary>
	/// <value>the <c>PublicKey</c></value>
	PublicKey CaPubKey { get; }

	/// <summary>
	/// Retrieves the raw byte content of the certificate, minus the signature. This is the data that was signed.
	/// </summary>
	/// <value>the part of the certificate raw data that was signed</value>
	byte[] Message { get; }

	/// <summary>Retrieves the signature of the certificate, including the signature algorithm.</summary>
	/// <value>the signature bytes</value>
	/// <seealso cref="IOpenSshCertificate.RawSignature"/>
	byte[] Signature { get; }

	/// <summary>Retrieves the signature algorithm used for the signature.</summary>
	/// <value>the signature algorithm as recorded in the certificate</value>
	string SignatureAlgorithm { get; }

	/// <summary>Retrieves the raw signature bytes, without the signature algorithm.</summary>
	/// <value>the signature bytes</value>
	/// <seealso cref="IOpenSshCertificate.Signature"/>
	byte[] RawSignature { get; }

	/// <summary>
	/// Determines whether the given <see cref="IOpenSshCertificate"/> is valid at the current local system time.
	/// </summary>
	/// <param name="cert">to check</param>
	/// <returns><c>true</c> if the certificate is valid according to its timestamps, <c>false</c> otherwise</returns>
	public static bool IsValidNow(IOpenSshCertificate cert) {
		return IOpenSshCertificate.IsValidAt(cert, Instant.Now());
	}

	/// <summary>
	/// Determines whether the given <see cref="IOpenSshCertificate"/> is valid at the given <c>Instant</c>.
	/// </summary>
	/// <param name="cert">to check</param>
	/// <returns><c>true</c> if the certificate is valid according to its timestamps, <c>false</c> otherwise</returns>
	public static bool IsValidAt(IOpenSshCertificate cert, Instant time) {
		long at = time.GetEpochSecond();
		if (at < 0) {
			return false;
		}
		return Long.CompareUnsigned(cert.ValidAfter, at) <= 0 && Long.CompareUnsigned(at, cert.ValidBefore) < 0;
	}

	/// <summary>Certificate Options are a set of bytes that is</summary>
	/// <seealso href="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL.certkeys#L221-L319"/>
	/// <remarks>
	/// <code>
	/// [overall length][name(string)][[length of buffer][[length of string][data(string)]]]...
	/// </code>
	/// <para>
	/// Where each Certificate Option is encoded as a name (string) and data (string packed in a buffer). The entire name
	/// (string) + data (buffer) are added as bytes (which will get a length prefix).
	/// </para>
	/// </remarks>
	public class CertificateOption {
		internal readonly string name;

		internal readonly string data;

		/// <summary>
		/// Creates a new <see cref="IOpenSshCertificate.CertificateOption"/> with the given name and data.
		/// </summary>
		/// <param name="name">of the option; must be neither <c>null</c> nor empty</param>
		/// <param name="data">for the option; may be <c>null</c> or empty</param>
		public CertificateOption(string name, string data) {
			this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "CertificateOption name must be set");
			this.data = data;
		}

		/// <summary>Creates a new <see cref="IOpenSshCertificate.CertificateOption"/> with a name without data.</summary>
		/// <param name="name">of the option; must be neither <c>null</c> nor empty</param>
		public CertificateOption(string name) : this(name, null) {
		}

		/// <summary>Retrieves the name.</summary>
		/// <value>the name, never <c>null</c></value>
		public string Name => name;

		/// <summary>Retrieves the data.</summary>
		/// <value>the data, may be<c>null</c> or empty</value>
		public string Data => data;

		public override string ToString() {
			return "CertificateOption{name='" + name + "', data='" + data + "'}";
		}

		public override bool Equals(object obj) {
			if (obj == null) {
				return false;
			}
			if ((object)obj == (object)this) {
				return true;
			}
			if (this.GetType() != obj.GetType()) {
				return false;
			}
			IOpenSshCertificate.CertificateOption other = (IOpenSshCertificate.CertificateOption)obj;
			return Objects.Equals(name, other.name) && Objects.Equals(data, other.data);
		}

		public override int GetHashCode() {
			return Objects.Hash(name, data);
		}
	}
}
