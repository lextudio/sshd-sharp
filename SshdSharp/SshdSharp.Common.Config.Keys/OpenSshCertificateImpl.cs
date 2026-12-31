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

public class OpenSshCertificateImpl : IOpenSshCertificate {
	private string keyType;

	private byte[] nonce;

	private PublicKey certificatePublicKey;

	private long serial;

	// Keep storing the raw code here to not break serialization
	private int type;

	private string id;

	private Collection<string> principals;

	// match ssh-keygen behavior where the default is the epoch
	private long validAfter = IOpenSshCertificate.MinEpoch;

	// match ssh-keygen behavior where the default would be forever
	private long validBefore = IOpenSshCertificate.Infinity;

	private SortedMap<string, string> criticalOptions;

	private SortedMap<string, string> extensions;

	private string reserved;

	private PublicKey caPubKey;

	private byte[] message;

	private byte[] signature;

	public OpenSshCertificateImpl() {
	}

	public virtual string RawKeyType => GenericUtils.IsEmpty(Strings.Chars(keyType)) ? null : keyType.SplitRegex("@")[0].SubstringTo(0, keyType.IndexOfOrdinal("-cert"));

	public virtual byte[] Nonce => nonce;

	public virtual string KeyType => keyType;

	public virtual PublicKey CertPubKey => certificatePublicKey;

	public virtual long Serial => serial;

	public virtual IOpenSshCertificate.Type GetType() {
		return IOpenSshCertificate.Type.FromCode(type);
	}

	public virtual string Id => id;

	public virtual Collection<string> Principals => principals == null ? Collections.EmptyList<string>() : principals;

	public virtual long ValidAfter => validAfter;

	public virtual long ValidBefore => validBefore;

	public virtual List<IOpenSshCertificate.CertificateOption> CriticalOptions {
		get {
			if (criticalOptions == null || criticalOptions.IsEmpty()) {
				return Collections.EmptyList<IOpenSshCertificate.CertificateOption>();
			}
			List<IOpenSshCertificate.CertificateOption> list = new ArrayList<IOpenSshCertificate.CertificateOption>(criticalOptions.Size());
			criticalOptions.ForEach(new BiConsumerLambda<string, string>((k, v) => list.Add(new IOpenSshCertificate.CertificateOption(k, v))));
			return Collections.UnmodifiableList<IOpenSshCertificate.CertificateOption>(list);
		}
	}

	public virtual SortedMap<string, string> CriticalOptionsMap => criticalOptions == null ? Collections.EmptySortedMap<string, string>() : Collections.UnmodifiableSortedMap<string, string>(criticalOptions);

	public virtual List<IOpenSshCertificate.CertificateOption> Extensions {
		get {
			if (extensions == null || extensions.IsEmpty()) {
				return Collections.EmptyList<IOpenSshCertificate.CertificateOption>();
			}
			List<IOpenSshCertificate.CertificateOption> list = new ArrayList<IOpenSshCertificate.CertificateOption>(extensions.Size());
			extensions.ForEach(new BiConsumerLambda<string, string>((k, v) => list.Add(new IOpenSshCertificate.CertificateOption(k, v))));
			return Collections.UnmodifiableList<IOpenSshCertificate.CertificateOption>(list);
		}
	}

	public virtual SortedMap<string, string> ExtensionsMap => extensions == null ? Collections.EmptySortedMap<string, string>() : Collections.UnmodifiableSortedMap<string, string>(extensions);

	public virtual string Reserved => reserved;

	public virtual PublicKey CaPubKey => caPubKey;

	public virtual byte[] Message => message;

	public virtual byte[] Signature => signature;

	public virtual byte[] RawSignature {
		get {
			if (signature == null) {
				return null;
			}
			ByteArrayBuffer buffer = new ByteArrayBuffer(signature);
			buffer.GetString();
			return buffer.GetBytes();
		}
	}

	public virtual string SignatureAlgorithm => NumberUtils.IsEmpty(signature) ? null : (new ByteArrayBuffer(signature)).GetString();

	public virtual string GetAlgorithm() {
		return null;
	}

	public virtual string GetFormat() {
		return null;
	}

	public virtual byte[] GetEncoded() {
		return GenericUtils.EmptyByteArray;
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

	public virtual void SetType(IOpenSshCertificate.Type type) {
		this.type = type.Code;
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

	/// <summary>If null, uses <see cref="IOpenSshCertificate.MinEpoch"/></summary>
	/// <param name="validAfter"><c>Instant</c> to use for validAfter</param>
	public virtual void SetValidAfter(Instant validAfter) {
		if (validAfter == null) {
			SetValidAfter(IOpenSshCertificate.MinEpoch);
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

	/// <summary>If null, uses <see cref="IOpenSshCertificate.Infinity"/></summary>
	/// <param name="validBefore"><c>Instant</c> to use for validBefore</param>
	public virtual void SetValidBefore(Instant validBefore) {
		if (validBefore == null) {
			SetValidBefore(IOpenSshCertificate.Infinity);
		}
		else if (Instant.EPOCH.CompareTo(validBefore) <= 0) {
			SetValidBefore(validBefore.GetEpochSecond());
		}
		else {
			throw new System.ArgumentException("Valid-before cannot be < epoch");
		}
	}

	/// <summary>Sets the critical options of the certificate, overriding any options set earlier.</summary>
	/// <param name="criticalOptions">to set; may be <c>null</c> or empty to remove all previously set options</param>
	public virtual void SetCriticalOptions(List<IOpenSshCertificate.CertificateOption> criticalOptions) {
		if (criticalOptions == null || criticalOptions.IsEmpty()) {
			this.criticalOptions = null;
		}
		else {
			this.criticalOptions = new TreeMap<string, string>();
			foreach (IOpenSshCertificate.CertificateOption option in criticalOptions) {
				string data = option.Data;
				this.criticalOptions.Put(option.Name, data == null ? "" : data);
			}
		}
	}

	/// <summary>Sets the critical options of the certificate, overriding any options set earlier.</summary>
	/// <param name="criticalOptions">to set; may be <c>null</c> or empty to remove all previously set options</param>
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

	/// <summary>
	/// Adds a critical option to the certificate, or removes it if <c>value == null</c>. To add an option with an empty
	/// value, use an empty string as value. If the certificate already has an option with the given name it is replaced.
	/// </summary>
	/// <param name="name">of the option to set</param>
	/// <param name="value">of the option</param>
	/// <returns><c>true</c> if the map did not contain the name; <c>false</c> if it did</returns>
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

	/// <summary>Sets the extensions of the certificate, overriding any extensions set earlier.</summary>
	/// <param name="extensions">to set; may be <c>null</c> or empty to remove all previously set extensions</param>
	public virtual void SetExtensions(List<IOpenSshCertificate.CertificateOption> extensions) {
		if (extensions == null || extensions.IsEmpty()) {
			this.extensions = null;
		}
		else {
			this.extensions = new TreeMap<string, string>();
			foreach (IOpenSshCertificate.CertificateOption option in extensions) {
				string data = option.Data;
				this.extensions.Put(option.Name, data == null ? "" : data);
			}
		}
	}

	/// <summary>Sets the extensions of the certificate, overriding any extensions set earlier.</summary>
	/// <param name="extensions">to set; may be <c>null</c> or empty to remove all previously set extensions</param>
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

	/// <summary>
	/// Adds an extension to the certificate, or removes it if <c>value == null</c>. To add an extension with an empty
	/// value, use an empty string as value. If the certificate already has an extension with the given name it is
	/// replaced.
	/// </summary>
	/// <param name="name">of the extension to set</param>
	/// <param name="value">of the extension</param>
	/// <returns><c>true</c> if the map did not contain the name; <c>false</c> if it did</returns>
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
		return KeyType + "[id=" + Id + ", serial=" + Serial + ", type=" + GetType() + ", validAfter=" + ToDate(ValidAfter) + ", validBefore=" + ToDate(ValidBefore) + "]";
	}
}
