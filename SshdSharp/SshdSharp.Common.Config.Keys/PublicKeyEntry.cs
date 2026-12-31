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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IKeyTypeIndicator = SshdSharp.Common.Keyprovider.IKeyTypeIndicator;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using PathUtils = SshdSharp.Common.Util.Io.PathUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Represents a <c>PublicKey</c> whose data is formatted according to the
/// OpenSSH format:
/// </summary>
/// <remarks>
/// <code>
/// &lt;key-type&gt; &lt;base64-encoded-public-key-data&gt;
/// </code>
/// </remarks>
public class PublicKeyEntry : IKeyTypeIndicator {
	/// <summary>Character used to denote a comment line in the keys file</summary>
	[Sharpen.JavaName("COMMENT_CHAR")] public const char CommentChar = '#';

	/// <summary>Standard folder name used by OpenSSH to hold key files</summary>
	[Sharpen.JavaName("STD_KEYFILE_FOLDER_NAME")] public const string StdKeyfileFolderName = ".ssh";

	/// <summary>Standard suffix for SSH public key files</summary>
	[Sharpen.JavaName("PUBKEY_FILE_SUFFIX")] public const string PubkeyFileSuffix = ".pub";

	[Sharpen.JavaName("KEY_DATA_RESOLVERS")] private static readonly NavigableMap<string, IPublicKeyEntryDataResolver> KeyDataResolvers = new TreeMap<string, IPublicKeyEntryDataResolver>(Strings.CASE_INSENSITIVE_ORDER);

	private string keyType;

	private byte[] keyData;

	private IPublicKeyEntryDataResolver keyDataResolver = IPublicKeyEntryDataResolver.Default;

	public PublicKeyEntry() {
	}

	public PublicKeyEntry(string keyType, params byte[] keyData) {
		this.keyType = keyType;
		this.keyData = keyData;
	}

	public virtual string KeyType => keyType;

	public virtual void SetKeyType(string value) {
		this.keyType = value;
	}

	public virtual byte[] KeyData {
		get {
			return keyData;
		}
		set {
			this.keyData = value;
		}
	}

	public virtual IPublicKeyEntryDataResolver KeyDataResolver {
		get {
			return keyDataResolver;
		}
		set {
			this.keyDataResolver = value;
		}
	}

	/// <summary>
	/// If a <see cref="IPublicKeyEntryDataResolver"/> has been set, then uses it - otherwise uses the
	/// <see cref="IPublicKeyEntryDataResolver.Default">default one</see>.
	/// </summary>
	/// <returns>The resolved instance</returns>
	public virtual IPublicKeyEntryDataResolver ResolvePublicKeyEntryDataResolver() {
		IPublicKeyEntryDataResolver resolver = KeyDataResolver;
		return (resolver == null) ? IPublicKeyEntryDataResolver.Default : resolver;
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="headers">Any headers that may have been available when data was read</param>
	/// <param name="fallbackResolver">
	/// The <see cref="IPublicKeyEntryResolver"/> to consult if none of the built-in ones can
	///                                  be used. If <c>null</c> and no built-in resolver can be used then an
	///                                  <c>InvalidKeySpecException</c> is thrown.
	/// </param>
	/// <returns>
	/// The resolved <c>PublicKey</c> - or <c>null</c> if could not be resolved.
	///                                  Note: may be called only after key type and data bytes have been set or
	///                                  exception(s) may be thrown
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to decode the key</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	public virtual PublicKey ResolvePublicKey(ISessionContext session, Map<string, string> headers, IPublicKeyEntryResolver fallbackResolver) {
		string kt = KeyType;
		IPublicKeyEntryResolver decoder = KeyUtils.GetPublicKeyEntryDecoder(kt);
		if (decoder == null) {
			decoder = fallbackResolver;
		}
		if (decoder == null) {
			throw new InvalidKeySpecException("No decoder available for key type=" + kt);
		}
		return decoder.Resolve(session, kt, KeyData, headers);
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this command - may be <c>null</c> if
	///                                  not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="sb">The <c>Appendable</c> instance to encode the data into</param>
	/// <param name="fallbackResolver">
	/// The <see cref="IPublicKeyEntryResolver"/> to consult if none of the built-in ones can
	///                                  be used. If <c>null</c> and no built-in resolver can be used then an
	///                                  <c>InvalidKeySpecException</c> is thrown.
	/// </param>
	/// <returns>The <c>PublicKey</c> or <c>null</c> if could not resolve it</returns>
	/// <exception cref="System.IO.IOException">If failed to decode/encode the key</exception>
	/// <seealso cref="PublicKeyEntry.ResolvePublicKey"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	public virtual PublicKey AppendPublicKey(ISessionContext session, Appendable sb, IPublicKeyEntryResolver fallbackResolver) {
		PublicKey key = ResolvePublicKey(session, Collections.EmptyMap<string, string>(), fallbackResolver);
		if (key != null) {
			AppendPublicKeyEntry<Appendable>(sb, key, ResolvePublicKeyEntryDataResolver());
		}
		return key;
	}

	public override int GetHashCode() {
		return Objects.HashCode(KeyType) + Arrays.HashCode(KeyData);
	}

	/*
	 * In case some derived class wants to define some "extended" equality without having to repeat this code
	 */
	protected internal virtual bool IsEquivalent(PublicKeyEntry e) {
		if (this == e) {
			return true;
		}
		return Objects.Equals(KeyType, e.KeyType) && Arrays.Equals(KeyData, e.KeyData);
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		return IsEquivalent((PublicKeyEntry)obj);
	}

	public override string ToString() {
		IPublicKeyEntryDataResolver resolver = ResolvePublicKeyEntryDataResolver();
		string encData = resolver.EncodeEntryKeyData(KeyData);
		return KeyType + " " + (GenericUtils.IsEmpty(Strings.Chars(encData)) ? "<no-key>" : encData);
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this command - may be <c>null</c> if
	///                                  not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="entries">The entries to convert - ignored if <c>null</c>/empty</param>
	/// <param name="fallbackResolver">
	/// The <see cref="IPublicKeyEntryResolver"/> to consult if none of the built-in ones can
	///                                  be used. If <c>null</c> and no built-in resolver can be used then an
	///                                  <c>InvalidKeySpecException</c> is thrown.
	/// </param>
	/// <returns>The <c>List</c> of all <c>PublicKey</c>-s that have been resolved</returns>
	/// <exception cref="System.IO.IOException">If failed to decode the key data</exception>
	/// <seealso cref="PublicKeyEntry.ResolvePublicKey"/>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> If failed to generate the <c>PublicKey</c> from the decoded data
	/// </remarks>
	public static List<PublicKey> ResolvePublicKeyEntries<T0_>(ISessionContext session, Collection<T0_> entries, IPublicKeyEntryResolver fallbackResolver) where T0_ : PublicKeyEntry {
		int numEntries = GenericUtils.Size(entries);
		if (numEntries <= 0) {
			return Collections.EmptyList<PublicKey>();
		}
		List<PublicKey> keys = new ArrayList<PublicKey>(numEntries);
		foreach (PublicKeyEntry e in entries) {
			Map<string, string> headers = (e is AuthorizedKeyEntry) ? ((AuthorizedKeyEntry)e).LoginOptions : Collections.EmptyMap<string, string>();
			PublicKey k = e.ResolvePublicKey(session, headers, fallbackResolver);
			if (k != null) {
				keys.Add(k);
			}
		}
		return keys;
	}

	/// <summary>
	/// Registers a specialized decoder for the public key entry data bytes instead of the
	/// <see cref="IPublicKeyEntryDataResolver.Default">default</see> one.
	/// </summary>
	/// <param name="keyType">
	/// The key-type value (case insensitive) that will trigger the usage of this decoder - e.g.,
	///                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	/// </param>
	/// <param name="resolver">The decoder to use</param>
	public static void RegisterKeyDataEntryResolver(string keyType, IPublicKeyEntryDataResolver resolver) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		Objects.RequireNonNull<IPublicKeyEntryDataResolver>(resolver, "No resolver provided");
		lock (KeyDataResolvers) {
			KeyDataResolvers.Put(keyType, resolver);
		}
	}

	/// <param name="keyType">
	/// The key-type value (case insensitive) that may have been previously
	///                 <see cref="PublicKeyEntry.RegisterKeyDataEntryResolver">registered</see> - e.g.,
	///                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	/// </param>
	/// <returns>The registered resolver instance - <c>null</c> if none was registered</returns>
	public static IPublicKeyEntryDataResolver GetKeyDataEntryResolver(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		lock (KeyDataResolvers) {
			return KeyDataResolvers.Get(keyType);
		}
	}

	/// <param name="keyType">
	/// The key-type value (case insensitive) that may have been previously
	///                 <see cref="PublicKeyEntry.RegisterKeyDataEntryResolver">registered</see> - e.g.,
	///                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	/// </param>
	/// <returns>The un-registered resolver instance - <c>null</c> if none was registered</returns>
	public static IPublicKeyEntryDataResolver UnregisterKeyDataEntryResolver(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		lock (KeyDataResolvers) {
			return KeyDataResolvers.Remove(keyType);
		}
	}

	/// <param name="keyType">
	/// keyType The key-type value (case insensitive) whose data is to be resolved - e.g.,
	///                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	/// </param>
	/// <returns>
	/// If a specific resolver has been previously
	///                 <see cref="PublicKeyEntry.RegisterKeyDataEntryResolver">registered</see> then uses
	///                 it, otherwise the <see cref="IPublicKeyEntryDataResolver.Default">default</see> one.
	/// </returns>
	public static IPublicKeyEntryDataResolver ResolveKeyDataEntryResolver(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		IPublicKeyEntryDataResolver resolver = GetKeyDataEntryResolver(keyType);
		if (resolver != null) {
			return resolver;
			// debug breakpoint
		}
		return IPublicKeyEntryDataResolver.Default;
	}

	/// <returns>
	/// A snapshot of the currently registered specialized <see cref="IPublicKeyEntryDataResolver"/>-s, where key=the
	///         key-type value (case insensitive) - e.g., &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.,
	///         value=the associated <see cref="IPublicKeyEntryDataResolver"/> for the key type
	/// </returns>
	public static NavigableMap<string, IPublicKeyEntryDataResolver> GetRegisteredKeyDataEntryResolvers() {
		NavigableMap<string, IPublicKeyEntryDataResolver> decoders;
		lock (KeyDataResolvers) {
			if (KeyDataResolvers.IsEmpty()) {
				return Collections.EmptyNavigableMap<string, IPublicKeyEntryDataResolver>();
			}
			decoders = new TreeMap<string, IPublicKeyEntryDataResolver>(KeyDataResolvers.Comparator());
			decoders.PutAll(KeyDataResolvers);
		}
		return decoders;
	}

	/// <param name="encData">
	/// Assumed to contain at least <c>key-type base64-data</c> (anything beyond the
	///                                  BASE64 data is ignored) - ignored if <c>null</c>/empty
	/// </param>
	/// <returns>A <see cref="PublicKeyEntry"/> or <c>null</c> if no data</returns>
	/// <exception cref="System.ArgumentException">if bad format found</exception>
	/// <seealso cref="PublicKeyEntry.ParsePublicKeyEntry"/>
	public static PublicKeyEntry ParsePublicKeyEntry(string encData) {
		return ParsePublicKeyEntry(encData, (IPublicKeyEntryDataResolver)(null));
	}

	/// <param name="encData">
	/// Assumed to contain at least <c>key-type base64-data</c> (anything beyond the
	///                                  BASE64 data is ignored) - ignored if <c>null</c>/empty
	/// </param>
	/// <param name="decoder">
	/// The <see cref="IPublicKeyEntryDataResolver"/> to use in order to decode the key data
	///                                  string into its bytes - if <c>null</c> then one is automatically
	///                                  <see cref="PublicKeyEntry.ResolveKeyDataEntryResolver">resolved</see>
	/// </param>
	/// <returns>A <see cref="PublicKeyEntry"/> or <c>null</c> if no data</returns>
	/// <exception cref="System.ArgumentException">if bad format found</exception>
	/// <seealso cref="PublicKeyEntry.ParsePublicKeyEntry"/>
	public static PublicKeyEntry ParsePublicKeyEntry(string encData, IPublicKeyEntryDataResolver decoder) {
		string data = GenericUtils.ReplaceWhitespaceAndTrim(encData);
		if (GenericUtils.IsEmpty(Strings.Chars(data))) {
			return null;
		}
		else {
			return ParsePublicKeyEntry<PublicKeyEntry>(new PublicKeyEntry(), data, decoder);
		}
	}

	/// <typeparam name="E">The generic entry type</typeparam>
	/// <param name="entry">
	/// The <see cref="PublicKeyEntry"/> whose contents are to be updated - ignored if
	///                                  <c>null</c>
	/// </param>
	/// <param name="encData">
	/// Assumed to contain at least <c>key-type base64-data</c> (anything beyond the
	///                                  BASE64 data is ignored) - ignored if <c>null</c>/empty
	/// </param>
	/// <returns>The updated entry instance</returns>
	/// <exception cref="System.ArgumentException">if bad format found</exception>
	/// <seealso cref="PublicKeyEntry.ParsePublicKeyEntry"/>
	public static E ParsePublicKeyEntry<E>(E entry, string encData) where E : PublicKeyEntry {
		return ParsePublicKeyEntry<E>(entry, encData, null);
	}

	/// <typeparam name="E">The generic entry type</typeparam>
	/// <param name="entry">
	/// The <see cref="PublicKeyEntry"/> whose contents are to be updated - ignored if
	///                                  <c>null</c>
	/// </param>
	/// <param name="encData">
	/// Assumed to contain at least <c>key-type base64-data</c> (anything beyond the
	///                                  BASE64 data is ignored) - ignored if <c>null</c>/empty
	/// </param>
	/// <param name="decoder">
	/// The <see cref="IPublicKeyEntryDataResolver"/> to use in order to decode the key data
	///                                  string into its bytes - if <c>null</c> then one is automatically
	///                                  <see cref="PublicKeyEntry.ResolveKeyDataEntryResolver">resolved</see>
	/// </param>
	/// <returns>The updated entry instance</returns>
	/// <exception cref="System.ArgumentException">if bad format found</exception>
	public static E ParsePublicKeyEntry<E>(E entry, string encData, IPublicKeyEntryDataResolver decoder) where E : PublicKeyEntry {
		string data = GenericUtils.ReplaceWhitespaceAndTrim(encData);
		if (GenericUtils.IsEmpty(Strings.Chars(data)) || (entry == null)) {
			return entry;
		}
		int startPos = data.IndexOfOrdinal(' ');
		if (startPos <= 0) {
			throw new System.ArgumentException("Bad format (no key data delimiter): " + data);
		}
		int endPos = data.IndexOfOrdinal(' ', startPos + 1);
		if (endPos <= startPos) {
			// OK if no continuation beyond the encoded key data
			endPos = data.Length;
		}
		string keyType = data.SubstringTo(0, startPos);
		if (decoder == null) {
			decoder = ResolveKeyDataEntryResolver(keyType);
		}
		string b64Data = data.SubstringTo(startPos + 1, endPos).TrimAscii();
		byte[] keyData = decoder.DecodeEntryKeyData(b64Data);
		if (NumberUtils.IsEmpty(keyData)) {
			throw new System.ArgumentException("Bad format (no BASE64 key data): " + data);
		}
		entry.SetKeyType(keyType);
		entry.KeyDataResolver = decoder;
		entry.KeyData = keyData;
		return entry;
	}

	/// <param name="key">The <c>PublicKey</c></param>
	/// <returns>The <c>OpenSSH</c> encoded data</returns>
	/// <exception cref="System.ArgumentException">If failed to encode</exception>
	/// <seealso cref="PublicKeyEntry.ToString"/>
	public static string ToString(PublicKey key) {
		return ToString(key, null);
	}

	/// <param name="key">The <c>PublicKey</c></param>
	/// <param name="encoder">
	/// The <see cref="IPublicKeyEntryDataResolver"/> to use in order to encode the key data
	///                                  bytes into a string representation - if <c>null</c> then one is automatically
	///                                  <see cref="PublicKeyEntry.ResolveKeyDataEntryResolver">resolved</see>
	/// </param>
	/// <returns>The <c>OpenSSH</c> encoded data</returns>
	/// <exception cref="System.ArgumentException">If failed to encode</exception>
	/// <seealso cref="PublicKeyEntry.AppendPublicKeyEntry"/>
	public static string ToString(PublicKey key, IPublicKeyEntryDataResolver encoder) {
		try {
			return AppendPublicKeyEntry<StringBuilder>(new StringBuilder((sbyte)Byte.MAX_VALUE), key, encoder).ToString();
		}
		catch (System.IO.IOException e) {
			throw new System.ArgumentException("Failed (" + e.GetType().GetSimpleName() + ") to encode: " + e.Message, e);
		}
	}

	/// <summary>
	/// Encodes a public key data the same way as the <see cref="PublicKeyEntry.ParsePublicKeyEntry"/> expects it
	/// </summary>
	/// <typeparam name="A">The generic appendable class</typeparam>
	/// <param name="sb">The <c>Appendable</c> instance to encode the data into</param>
	/// <param name="key">The <c>PublicKey</c> - ignored if <c>null</c></param>
	/// <returns>The updated appendable instance</returns>
	/// <exception cref="System.IO.IOException">If failed to append the data</exception>
	/// <seealso cref="PublicKeyEntry.AppendPublicKeyEntry"/>
	public static A AppendPublicKeyEntry<A>(A sb, PublicKey key) where A : Appendable {
		return AppendPublicKeyEntry<A>(sb, key, null);
	}

	/// <typeparam name="A">The generic appendable class</typeparam>
	/// <param name="sb">The <c>Appendable</c> instance to encode the data into</param>
	/// <param name="key">The <c>PublicKey</c> - ignored if <c>null</c></param>
	/// <param name="encoder">
	/// The <see cref="IPublicKeyEntryDataResolver"/> to use in order to encode the key data bytes into a
	///                     string representation - if <c>null</c> then one is automatically
	///                     <see cref="PublicKeyEntry.ResolveKeyDataEntryResolver">resolved</see>
	/// </param>
	/// <returns>The updated appendable instance</returns>
	/// <exception cref="System.IO.IOException">If failed to append the data</exception>
	public static A AppendPublicKeyEntry<A>(A sb, PublicKey key, IPublicKeyEntryDataResolver encoder) where A : Appendable {
		if (key == null) {
			return sb;
		}
		string keyType;
		byte[] bytes;
		if (key is UnsupportedSshPublicKey) {
			UnsupportedSshPublicKey unsupported = (UnsupportedSshPublicKey)key;
			keyType = unsupported.KeyType;
			bytes = unsupported.KeyData;
		}
		else {
			IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = (IPublicKeyEntryDecoder<PublicKey, PrivateKey>)(object)KeyUtils.GetPublicKeyEntryDecoder(key);
			if (decoder == null) {
				throw new StreamCorruptedException("Cannot retrieve decoder for key=" + key.GetAlgorithm());
			}
			using (ByteArrayOutputStream s = new ByteArrayOutputStream((sbyte)Byte.MAX_VALUE))
			{
				keyType = decoder.EncodePublicKey(s, key);
				bytes = s.ToByteArray();
			}
		}
		if (encoder == null) {
			encoder = ResolveKeyDataEntryResolver(keyType);
		}
		string encData = encoder.EncodeEntryKeyData(bytes);
		sb.Append(Strings.Chars(keyType)).Append(' ').Append(Strings.Chars(encData));
		return sb;
	}

	internal sealed class LazyDefaultKeysFolderHolder {
		[Sharpen.JavaName("PATH")] internal static readonly global::Sharpen.Path Path = PathUtils.GetUserHomeFolder().Resolve(StdKeyfileFolderName);

		internal LazyDefaultKeysFolderHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <returns>
	/// The default OpenSSH folder used to hold key files - e.g., <c>known_hosts</c>, <c>authorized_keys</c>,
	///         etc.
	/// </returns>
	public static Path GetDefaultKeysFolderPath() {
		return PublicKeyEntry.LazyDefaultKeysFolderHolder.Path;
	}
}
