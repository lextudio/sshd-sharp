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

/*
 * An OpenSSH certificate key as specified by OpenSSH.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href= "https://cvsweb.openbsd.org/src/usr.bin/ssh/PROTOCOL.certkeys?annotate=HEAD">PROTOCOL.certkeys</a>
 */
public interface OpenSshCertificate : SshPublicKey, PrivateKey {
	/*
	 * {@link OpenSshCertificate}s have a type indicating whether the certificate if for a host key (certifying a host
	 * identity) or for a user key (certifying a user identity). <B>Note:</B> values order is significant
	 */
	public class Type : Sharpen.Enum {
		/* User key certificate. */
		public static readonly Type USER = (Type)new Type().Init("USER", 0);

		/* Host key certificate. */
		public static readonly Type HOST = (Type)new Type().Init("HOST", 1);

		private static readonly Type[] values_ = { USER, HOST };

		public static Type[] Values() {
			return (Type[])values_.Clone();
		}

		public static Type ValueOf(string name) {
			return (Type)Sharpen.Enum.ValueOf(typeof(Type), name);
		}

		public static readonly List<OpenSshCertificate.Type> VALUES = Collections.UnmodifiableList<OpenSshCertificate.Type>(Arrays.AsList<OpenSshCertificate.Type>(Values()));

		public virtual int GetCode() {
			return Ordinal() + 1;
		}

		public static OpenSshCertificate.Type FromCode(int code) {
			ValidateUtils.CheckTrue((code > 0) && (code <= VALUES.Size()), "Invalid type code: %d", code);
			return VALUES.Get(code - 1);
		}
	}

	/*
	 * The minimal {@link #getValidAfter()} or {@link #getValidBefore()} value, corresponding to {@code Instant#EPOCH}.
	 */
	public const long MIN_EPOCH = 0L;

	/*
	 * The maximum {@link #getValidAfter()} or {@link #getValidBefore()} value.
	 * <p>
	 * Note that timestamps in OpenSSH certificates are <em>unsigned</em> 64-bit values.
	 * </p>
	 *
	 * @see #isValidNow(OpenSshCertificate)
	 */
	public const long INFINITY = unchecked((long)0xffff_ffff_ffff_ffffUL);

	/*
	 * Critical option. If present, a signature made with the certified key must include the corresponding assertion.
	 */
	public const string VERIFY_REQUIRED = "verify-required";

	/*
	 * Critical option: if present a string value giving the forced command for "exec" or "shell" channel sessions, or
	 * for subsystems.
	 */
	public const string FORCE_COMMAND = "force-command";

	/*
	 * Critical option. Comma-separated list of CIDRs for allowed peers.
	 */
	public const string SOURCE_ADDRESS = "source-address";

	/*
	 * Retrieves the raw SSH key type of this certificate.
	 *
	 * @return the key type, for instance "ssh-rsa" for a "ssh-rsa-cert-v01@openssh.com" certificate
	 */
	string GetRawKeyType();

	/*
	 * Retrieves the nonce of this certificate.
	 *
	 * @return the nonce.
	 */
	byte[] GetNonce();

	/*
	 * Retrieves the certified public key.
	 *
	 * @return the {@link PublicKey}
	 */
	PublicKey GetCertPubKey();

	/*
	 * Retrieves the serial number of this certificate.
	 *
	 * @return the serial number
	 */
	long GetSerial();

	/*
	 * Retrieves the type of certificate.
	 *
	 * @return the {@link Type}
	 */
	OpenSshCertificate.Type GetType();

	/*
	 * Retrieves a free-form text set by the CA when the certificate was generated; intended to identify the identity
	 * principal in log message.
	 *
	 * @return the id; never {@code null} but may be empty.
	 */
	string GetId();

	/*
	 * Retrieves the principals mentioned in the certificate.
	 *
	 * @return the collection of principals, never {@code null} but possibly empty
	 */
	Collection<string> GetPrincipals();

	/*
	 * Retrieves the time in number of seconds since the {@link java.time.Instant#EPOCH} at which this certificate
	 * becomes or became valid.
	 *
	 * @return the number of seconds since the {@link java.time.Instant#EPOCH} <em>as an unsigned 64bit value</em>
	 * @see    #isValidNow(OpenSshCertificate)
	 */
	long GetValidAfter();

	/*
	 * Retrieves the time in number of seconds since the {@link java.time.Instant#EPOCH} at which this certificate
	 * becomes or became invalid.
	 *
	 * @return the number of seconds since the {@link java.time.Instant#EPOCH} <em>as an unsigned 64bit value</em>
	 * @see    #isValidNow(OpenSshCertificate)
	 */
	long GetValidBefore();

	/*
	 * Retrieves the critical options set in the certificate.
	 *
	 * @return the critical options as an unmodifiable list, never {@code null} but possibly empty
	 * @see    #getCriticalOptionsMap()
	 */
	List<OpenSshCertificate.CertificateOption> GetCriticalOptions();

	/*
	 * Retrieves the critical options set in the certificate.
	 *
	 * @return the critical options as an unmodifiable map, never {@code null} but possibly empty
	 */
	SortedMap<string, string> GetCriticalOptionsMap();

	/*
	 * Retrieves the extensions set in the certificate.
	 *
	 * @return the extensions as an unmodifiable list, never {@code null} but possibly empty
	 * @see    #getExtensionsMap()
	 */
	List<OpenSshCertificate.CertificateOption> GetExtensions();

	/*
	 * Retrieves the extensions set in the certificate.
	 *
	 * @return the extensions as an unmodifiable map, never {@code null} but possibly empty
	 */
	SortedMap<string, string> GetExtensionsMap();

	/*
	 * Retrieves the "reserved" field of the certificate. OpenSSH currently doesn't use it and ignores it.
	 *
	 * @return the "reserved" field.
	 */
	string GetReserved();

	/*
	 * Retrieves the CA public key of this certificate.
	 *
	 * @return the {@link PublicKey}
	 */
	PublicKey GetCaPubKey();

	/*
	 * Retrieves the raw byte content of the certificate, minus the signature. This is the data that was signed.
	 *
	 * @return the part of the certificate raw data that was signed
	 */
	byte[] GetMessage();

	/*
	 * Retrieves the signature of the certificate, including the signature algorithm.
	 *
	 * @return the signature bytes
	 * @see    #getRawSignature()
	 */
	byte[] GetSignature();

	/*
	 * Retrieves the signature algorithm used for the signature.
	 *
	 * @return the signature algorithm as recorded in the certificate
	 */
	string GetSignatureAlgorithm();

	/*
	 * Retrieves the raw signature bytes, without the signature algorithm.
	 *
	 * @return the signature bytes
	 * @see    #getSignature()
	 */
	byte[] GetRawSignature();

	/*
	 * Determines whether the given {@link OpenSshCertificate} is valid at the current local system time.
	 *
	 * @param  cert to check
	 * @return      {@code true} if the certificate is valid according to its timestamps, {@code false} otherwise
	 */
	public static bool IsValidNow(OpenSshCertificate cert) {
		return OpenSshCertificate.IsValidAt(cert, Instant.Now());
	}

	/*
	 * Determines whether the given {@link OpenSshCertificate} is valid at the given {@link Instant}.
	 *
	 * @param  cert to check
	 * @return      {@code true} if the certificate is valid according to its timestamps, {@code false} otherwise
	 */
	public static bool IsValidAt(OpenSshCertificate cert, Instant time) {
		long at = time.GetEpochSecond();
		if (at < 0) {
			return false;
		}
		return Long.CompareUnsigned(cert.GetValidAfter(), at) <= 0 && Long.CompareUnsigned(at, cert.GetValidBefore()) < 0;
	}

	/*
	 * Certificate Options are a set of bytes that is
	 *
	 * <pre>
	 * [overall length][name(string)][[length of buffer][[length of string][data(string)]]]...
	 * </pre>
	 * <p>
	 * Where each Certificate Option is encoded as a name (string) and data (string packed in a buffer). The entire name
	 * (string) + data (buffer) are added as bytes (which will get a length prefix).
	 * </p>
	 *
	 * @see <a href=
	 *      "https://github.com/openssh/openssh-portable/blob/master/PROTOCOL.certkeys#L221-L319">PROTOCOL.certkeys</a>
	 */
	public class CertificateOption {
		internal readonly string name;

		internal readonly string data;

		/*
		 * Creates a new {@link CertificateOption} with the given name and data.
		 *
		 * @param name of the option; must be neither {@code null} nor empty
		 * @param data for the option; may be {@code null} or empty
		 */
		public CertificateOption(string name, string data) {
			this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "CertificateOption name must be set");
			this.data = data;
		}

		/*
		 * Creates a new {@link CertificateOption} with a name without data.
		 *
		 * @param name of the option; must be neither {@code null} nor empty
		 */
		public CertificateOption(string name) : this(name, null) {
		}

		/*
		 * Retrieves the name.
		 *
		 * @return the name, never {@code null}
		 */
		public string GetName() {
			return name;
		}

		/*
		 * Retrieves the data.
		 *
		 * @return the data, may be{@code null} or empty
		 */
		public string GetData() {
			return data;
		}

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
			OpenSshCertificate.CertificateOption other = (OpenSshCertificate.CertificateOption)obj;
			return Objects.Equals(name, other.name) && Objects.Equals(data, other.data);
		}

		public override int GetHashCode() {
			return Objects.Hash(name, data);
		}
	}
}
