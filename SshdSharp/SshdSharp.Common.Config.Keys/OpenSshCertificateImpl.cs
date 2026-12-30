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
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class OpenSshCertificateImpl : OpenSshCertificate {
	private string keyType;

	private byte[] nonce;

	private PublicKey certificatePublicKey;

	private long serial;

	// Keep storing the raw code here to not break serialization
	private int type;

	private string id;

	private Collection<string> principals;

	// match ssh-keygen behavior where the default is the epoch
	private long validAfter = OpenSshCertificate.MIN_EPOCH;

	// match ssh-keygen behavior where the default would be forever
	private long validBefore = OpenSshCertificate.INFINITY;

	private SortedMap<string, string> criticalOptions;

	private SortedMap<string, string> extensions;

	private string reserved;

	private PublicKey caPubKey;

	private byte[] message;

	private byte[] signature;

	public OpenSshCertificateImpl() {
	}

	public virtual string GetRawKeyType() {
		return GenericUtils.IsEmpty(Strings.Chars(keyType)) ? null : keyType.SplitRegex("@")[0].SubstringTo(0, keyType.IndexOfOrdinal("-cert"));
	}

	public virtual byte[] GetNonce() {
		return nonce;
	}

	public virtual string GetKeyType() {
		return keyType;
	}

	public virtual PublicKey GetCertPubKey() {
		return certificatePublicKey;
	}

	public virtual long GetSerial() {
		return serial;
	}

	public virtual OpenSshCertificate.Type GetType() {
		return OpenSshCertificate.Type.FromCode(type);
	}

	public virtual string GetId() {
		return id;
	}

	public virtual Collection<string> GetPrincipals() {
		return principals == null ? Collections.EmptyList<string>() : principals;
	}

	public virtual long GetValidAfter() {
		return validAfter;
	}

	public virtual long GetValidBefore() {
		return validBefore;
	}

	public virtual List<OpenSshCertificate.CertificateOption> GetCriticalOptions() {
		if (criticalOptions == null || criticalOptions.IsEmpty()) {
			return Collections.EmptyList<OpenSshCertificate.CertificateOption>();
		}
		List<OpenSshCertificate.CertificateOption> list = new ArrayList<OpenSshCertificate.CertificateOption>(criticalOptions.Size());
		criticalOptions.ForEach(new BiConsumerLambda<string, string>((k, v) => list.Add(new OpenSshCertificate.CertificateOption(k, v))));
		return Collections.UnmodifiableList<OpenSshCertificate.CertificateOption>(list);
	}

	public virtual SortedMap<string, string> GetCriticalOptionsMap() {
		return criticalOptions == null ? Collections.EmptySortedMap<string, string>() : Collections.UnmodifiableSortedMap<string, string>(criticalOptions);
	}

	public virtual List<OpenSshCertificate.CertificateOption> GetExtensions() {
		if (extensions == null || extensions.IsEmpty()) {
			return Collections.EmptyList<OpenSshCertificate.CertificateOption>();
		}
		List<OpenSshCertificate.CertificateOption> list = new ArrayList<OpenSshCertificate.CertificateOption>(extensions.Size());
		extensions.ForEach(new BiConsumerLambda<string, string>((k, v) => list.Add(new OpenSshCertificate.CertificateOption(k, v))));
		return Collections.UnmodifiableList<OpenSshCertificate.CertificateOption>(list);
	}

	public virtual SortedMap<string, string> GetExtensionsMap() {
		return extensions == null ? Collections.EmptySortedMap<string, string>() : Collections.UnmodifiableSortedMap<string, string>(extensions);
	}

	public virtual string GetReserved() {
		return reserved;
	}

	public virtual PublicKey GetCaPubKey() {
		return caPubKey;
	}

	public virtual byte[] GetMessage() {
		return message;
	}

	public virtual byte[] GetSignature() {
		return signature;
	}

	public virtual byte[] GetRawSignature() {
		if (signature == null) {
			return null;
		}
		ByteArrayBuffer buffer = new ByteArrayBuffer(signature);
		buffer.GetString();
		return buffer.GetBytes();
	}

	public virtual string GetSignatureAlgorithm() {
		return NumberUtils.IsEmpty(signature) ? null : (new ByteArrayBuffer(signature)).GetString();
	}

	public virtual string GetAlgorithm() {
		return null;
	}

	public virtual string GetFormat() {
		return null;
	}

	public virtual byte[] GetEncoded() {
		return GenericUtils.EMPTY_BYTE_ARRAY;
	}

	public virtual void SetKeyType(string keyType) {
		this.keyType = keyType;
	}

	public virtual void SetNonce(byte[] nonce) {
		this.nonce = nonce;
	}

	public virtual void SetCertPubKey(PublicKey certificatePublicKey) {
		this.certificatePublicKey = certificatePublicKey;
	}

	public virtual void SetSerial(long serial) {
		this.serial = serial;
	}

	public virtual void SetType(OpenSshCertificate.Type type) {
		this.type = type.GetCode();
	}

	public virtual void SetId(string id) {
		this.id = id;
	}

	public virtual void SetPrincipals(Collection<string> principals) {
		this.principals = principals;
	}

	public virtual void SetValidAfter(long validAfter) {
		this.validAfter = validAfter;
	}

	/*
	 * If null, uses {@link OpenSshCertificate#MIN_EPOCH}
	 *
	 * @param validAfter {@link Instant} to use for validAfter
	 */
	public virtual void SetValidAfter(Instant validAfter) {
		if (validAfter == null) {
			SetValidAfter(OpenSshCertificate.MIN_EPOCH);
		}
		else if (Instant.EPOCH.CompareTo(validAfter) <= 0) {
			SetValidAfter(validAfter.GetEpochSecond());
		}
		else {
			throw new System.ArgumentException("Valid-after cannot be < epoch");
		}
	}

	public virtual void SetValidBefore(long validBefore) {
		this.validBefore = validBefore;
	}

	/*
	 * If null, uses {@link OpenSshCertificate#INFINITY}
	 *
	 * @param validBefore {@link Instant} to use for validBefore
	 */
	public virtual void SetValidBefore(Instant validBefore) {
		if (validBefore == null) {
			SetValidBefore(OpenSshCertificate.INFINITY);
		}
		else if (Instant.EPOCH.CompareTo(validBefore) <= 0) {
			SetValidBefore(validBefore.GetEpochSecond());
		}
		else {
			throw new System.ArgumentException("Valid-before cannot be < epoch");
		}
	}

	/*
	 * Sets the critical options of the certificate, overriding any options set earlier.
	 *
	 * @param criticalOptions to set; may be {@code null} or empty to remove all previously set options
	 */
	public virtual void SetCriticalOptions(List<OpenSshCertificate.CertificateOption> criticalOptions) {
		if (criticalOptions == null || criticalOptions.IsEmpty()) {
			this.criticalOptions = null;
		}
		else {
			this.criticalOptions = new TreeMap<string, string>();
			foreach (OpenSshCertificate.CertificateOption option in criticalOptions) {
				string data = option.GetData();
				this.criticalOptions.Put(option.GetName(), data == null ? "" : data);
			}
		}
	}

	/*
	 * Sets the critical options of the certificate, overriding any options set earlier.
	 *
	 * @param criticalOptions to set; may be {@code null} or empty to remove all previously set options
	 */
	public virtual void SetCriticalOptions(Map<string, string> criticalOptions) {
		if (criticalOptions == null || criticalOptions.IsEmpty()) {
			this.criticalOptions = null;
		}
		else {
			this.criticalOptions = new TreeMap<string, string>();
			criticalOptions.ForEach(new BiConsumerLambda<string, string>((k, v) => {
				string data = v == null ? "" : v;
				this.criticalOptions.Put(k, data);
			}));
		}
	}

	/*
	 * Adds a critical option to the certificate, or removes it if {@code value == null}. To add an option with an empty
	 * value, use an empty string as value. If the certificate already has an option with the given name it is replaced.
	 *
	 * @param  name  of the option to set
	 * @param  value of the option
	 * @return       {@code true} if the map did not contain the name; {@code false} if it did
	 */
	public virtual bool AddCriticalOption(string name, string value) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "Critical option name must be set");
		if (value == null) {
			if (criticalOptions == null) {
				return true;
			}
			return criticalOptions.Remove(key) == null;
		}
		if (criticalOptions == null) {
			criticalOptions = new TreeMap<string, string>();
		}
		return criticalOptions.Put(key, value) == null;
	}

	/*
	 * Sets the extensions of the certificate, overriding any extensions set earlier.
	 *
	 * @param extensions to set; may be {@code null} or empty to remove all previously set extensions
	 */
	public virtual void SetExtensions(List<OpenSshCertificate.CertificateOption> extensions) {
		if (extensions == null || extensions.IsEmpty()) {
			this.extensions = null;
		}
		else {
			this.extensions = new TreeMap<string, string>();
			foreach (OpenSshCertificate.CertificateOption option in extensions) {
				string data = option.GetData();
				this.extensions.Put(option.GetName(), data == null ? "" : data);
			}
		}
	}

	/*
	 * Sets the extensions of the certificate, overriding any extensions set earlier.
	 *
	 * @param extensions to set; may be {@code null} or empty to remove all previously set extensions
	 */
	public virtual void SetExtensions(Map<string, string> extensions) {
		if (extensions == null || extensions.IsEmpty()) {
			this.extensions = null;
		}
		else {
			this.extensions = new TreeMap<string, string>();
			extensions.ForEach(new BiConsumerLambda<string, string>((k, v) => {
				string data = v == null ? "" : v;
				this.extensions.Put(k, data);
			}));
		}
	}

	/*
	 * Adds an extension to the certificate, or removes it if {@code value == null}. To add an extension with an empty
	 * value, use an empty string as value. If the certificate already has an extension with the given name it is
	 * replaced.
	 *
	 * @param  name  of the extension to set
	 * @param  value of the extension
	 * @return       {@code true} if the map did not contain the name; {@code false} if it did
	 */
	public virtual bool AddExtension(string name, string value) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "Extension name must be set");
		if (value == null) {
			if (extensions == null) {
				return true;
			}
			return extensions.Remove(key) == null;
		}
		if (extensions == null) {
			extensions = new TreeMap<string, string>();
		}
		return extensions.Put(key, value) == null;
	}

	public virtual void SetReserved(string reserved) {
		this.reserved = reserved;
	}

	public virtual void SetCaPubKey(PublicKey caPubKey) {
		this.caPubKey = caPubKey;
	}

	public virtual void SetMessage(byte[] message) {
		this.message = message;
	}

	public virtual void SetSignature(byte[] signature) {
		this.signature = signature;
	}

	private static string ToDate(long timestamp) {
		if (timestamp < 0) {
			return "infinity";
		}
		Date date = new Date(TimeUnit.SECONDS.ToMillis(timestamp));
		return date.ToString();
	}

	public override string ToString() {
		return GetKeyType() + "[id=" + GetId() + ", serial=" + GetSerial() + ", type=" + GetType() + ", validAfter=" + ToDate(GetValidAfter()) + ", validBefore=" + ToDate(GetValidBefore()) + "]";
	}
}
