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
using KeyTypeIndicator = SshdSharp.Common.Keyprovider.KeyTypeIndicator;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using PathUtils = SshdSharp.Common.Util.Io.PathUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * <P>
 * Represents a {@link PublicKey} whose data is formatted according to the
 * <A HREF="http://en.wikibooks.org/wiki/OpenSSH">OpenSSH</A> format:
 * </P>
 *
 * <PRE>
 * &lt;key-type&gt; &lt;base64-encoded-public-key-data&gt;
 * </PRE>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PublicKeyEntry : KeyTypeIndicator {
	/*
	 * Character used to denote a comment line in the keys file
	 */
	public const char COMMENT_CHAR = '#';

	/*
	 * Standard folder name used by OpenSSH to hold key files
	 */
	public const string STD_KEYFILE_FOLDER_NAME = ".ssh";

	/*
	 * Standard suffix for SSH public key files
	 */
	public const string PUBKEY_FILE_SUFFIX = ".pub";

	private static readonly NavigableMap<string, PublicKeyEntryDataResolver> KEY_DATA_RESOLVERS = new TreeMap<string, PublicKeyEntryDataResolver>(Strings.CASE_INSENSITIVE_ORDER);

	private string keyType;

	private byte[] keyData;

	private PublicKeyEntryDataResolver keyDataResolver = PublicKeyEntryDataResolver.DEFAULT;

	public PublicKeyEntry() {
	}

	public PublicKeyEntry(string keyType, params byte[] keyData) {
		this.keyType = keyType;
		this.keyData = keyData;
	}

	public virtual string GetKeyType() {
		return keyType;
	}

	public virtual void SetKeyType(string value) {
		this.keyType = value;
	}

	public virtual byte[] GetKeyData() {
		return keyData;
	}

	public virtual void SetKeyData(byte[] value) {
		this.keyData = value;
	}

	public virtual PublicKeyEntryDataResolver GetKeyDataResolver() {
		return keyDataResolver;
	}

	public virtual void SetKeyDataResolver(PublicKeyEntryDataResolver keyDataResolver) {
		this.keyDataResolver = keyDataResolver;
	}

	/*
	 * If a {@link PublicKeyEntryDataResolver} has been set, then uses it - otherwise uses the
	 * {@link PublicKeyEntryDataResolver#DEFAULT default one}.
	 *
	 * @return The resolved instance
	 */
	public virtual PublicKeyEntryDataResolver ResolvePublicKeyEntryDataResolver() {
		PublicKeyEntryDataResolver resolver = GetKeyDataResolver();
		return (resolver == null) ? PublicKeyEntryDataResolver.DEFAULT : resolver;
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  headers                  Any headers that may have been available when data was read
	 * @param  fallbackResolver         The {@link PublicKeyEntryResolver} to consult if none of the built-in ones can
	 *                                  be used. If {@code null} and no built-in resolver can be used then an
	 *                                  {@link InvalidKeySpecException} is thrown.
	 * @return                          The resolved {@link PublicKey} - or {@code null} if could not be resolved.
	 *                                  <B>Note:</B> may be called only after key type and data bytes have been set or
	 *                                  exception(s) may be thrown
	 * @throws IOException              If failed to decode the key
	 * @throws GeneralSecurityException If failed to generate the key
	 */
	public virtual PublicKey ResolvePublicKey(SessionContext session, Map<string, string> headers, PublicKeyEntryResolver fallbackResolver) {
		string kt = GetKeyType();
		PublicKeyEntryResolver decoder = KeyUtils.GetPublicKeyEntryDecoder(kt);
		if (decoder == null) {
			decoder = fallbackResolver;
		}
		if (decoder == null) {
			throw new InvalidKeySpecException("No decoder available for key type=" + kt);
		}
		return decoder.Resolve(session, kt, GetKeyData(), headers);
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this command - may be {@code null} if
	 *                                  not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  sb                       The {@link Appendable} instance to encode the data into
	 * @param  fallbackResolver         The {@link PublicKeyEntryResolver} to consult if none of the built-in ones can
	 *                                  be used. If {@code null} and no built-in resolver can be used then an
	 *                                  {@link InvalidKeySpecException} is thrown.
	 * @return                          The {@link PublicKey} or {@code null} if could not resolve it
	 * @throws IOException              If failed to decode/encode the key
	 * @throws GeneralSecurityException If failed to generate the key
	 * @see                             #resolvePublicKey(SessionContext, Map, PublicKeyEntryResolver)
	 */
	public virtual PublicKey AppendPublicKey(SessionContext session, Appendable sb, PublicKeyEntryResolver fallbackResolver) {
		PublicKey key = ResolvePublicKey(session, Collections.EmptyMap<string, string>(), fallbackResolver);
		if (key != null) {
			AppendPublicKeyEntry<Appendable>(sb, key, ResolvePublicKeyEntryDataResolver());
		}
		return key;
	}

	public override int GetHashCode() {
		return Objects.HashCode(GetKeyType()) + Arrays.HashCode(GetKeyData());
	}

	/*
	 * In case some derived class wants to define some "extended" equality without having to repeat this code
	 */
	protected internal virtual bool IsEquivalent(PublicKeyEntry e) {
		if (this == e) {
			return true;
		}
		return Objects.Equals(GetKeyType(), e.GetKeyType()) && Arrays.Equals(GetKeyData(), e.GetKeyData());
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
		PublicKeyEntryDataResolver resolver = ResolvePublicKeyEntryDataResolver();
		string encData = resolver.EncodeEntryKeyData(GetKeyData());
		return GetKeyType() + " " + (GenericUtils.IsEmpty(Strings.Chars(encData)) ? "<no-key>" : encData);
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this command - may be {@code null} if
	 *                                  not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  entries                  The entries to convert - ignored if {@code null}/empty
	 * @param  fallbackResolver         The {@link PublicKeyEntryResolver} to consult if none of the built-in ones can
	 *                                  be used. If {@code null} and no built-in resolver can be used then an
	 *                                  {@link InvalidKeySpecException} is thrown.
	 * @return                          The {@link List} of all {@link PublicKey}-s that have been resolved
	 * @throws IOException              If failed to decode the key data
	 * @throws GeneralSecurityException If failed to generate the {@link PublicKey} from the decoded data
	 * @see                             #resolvePublicKey(SessionContext, Map, PublicKeyEntryResolver)
	 */
	public static List<PublicKey> ResolvePublicKeyEntries<T0_>(SessionContext session, Collection<T0_> entries, PublicKeyEntryResolver fallbackResolver) where T0_ : PublicKeyEntry {
		int numEntries = GenericUtils.Size(entries);
		if (numEntries <= 0) {
			return Collections.EmptyList<PublicKey>();
		}
		List<PublicKey> keys = new ArrayList<PublicKey>(numEntries);
		foreach (PublicKeyEntry e in entries) {
			Map<string, string> headers = (e is AuthorizedKeyEntry) ? ((AuthorizedKeyEntry)e).GetLoginOptions() : Collections.EmptyMap<string, string>();
			PublicKey k = e.ResolvePublicKey(session, headers, fallbackResolver);
			if (k != null) {
				keys.Add(k);
			}
		}
		return keys;
	}

	/*
	 * Registers a specialized decoder for the public key entry data bytes instead of the
	 * {@link PublicKeyEntryDataResolver#DEFAULT default} one.
	 *
	 * @param keyType  The key-type value (case <U>insensitive</U>) that will trigger the usage of this decoder - e.g.,
	 *                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	 * @param resolver The decoder to use
	 */
	public static void RegisterKeyDataEntryResolver(string keyType, PublicKeyEntryDataResolver resolver) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		Objects.RequireNonNull<PublicKeyEntryDataResolver>(resolver, "No resolver provided");
		lock (KEY_DATA_RESOLVERS) {
			KEY_DATA_RESOLVERS.Put(keyType, resolver);
		}
	}

	/*
	 * @param  keyType The key-type value (case <U>insensitive</U>) that may have been previously
	 *                 {@link #registerKeyDataEntryResolver(String, PublicKeyEntryDataResolver) registered} - e.g.,
	 *                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	 * @return         The registered resolver instance - {@code null} if none was registered
	 */
	public static PublicKeyEntryDataResolver GetKeyDataEntryResolver(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		lock (KEY_DATA_RESOLVERS) {
			return KEY_DATA_RESOLVERS.Get(keyType);
		}
	}

	/*
	 * @param  keyType The key-type value (case <U>insensitive</U>) that may have been previously
	 *                 {@link #registerKeyDataEntryResolver(String, PublicKeyEntryDataResolver) registered} - e.g.,
	 *                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	 * @return         The un-registered resolver instance - {@code null} if none was registered
	 */
	public static PublicKeyEntryDataResolver UnregisterKeyDataEntryResolver(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		lock (KEY_DATA_RESOLVERS) {
			return KEY_DATA_RESOLVERS.Remove(keyType);
		}
	}

	/*
	 * @param  keyType keyType The key-type value (case <U>insensitive</U>) whose data is to be resolved - e.g.,
	 *                 &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.
	 * @return         If a specific resolver has been previously
	 *                 {@link #registerKeyDataEntryResolver(String, PublicKeyEntryDataResolver) registered} then uses
	 *                 it, otherwise the {@link PublicKeyEntryDataResolver#DEFAULT default} one.
	 */
	public static PublicKeyEntryDataResolver ResolveKeyDataEntryResolver(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		PublicKeyEntryDataResolver resolver = GetKeyDataEntryResolver(keyType);
		if (resolver != null) {
			return resolver;
			// debug breakpoint
		}
		return PublicKeyEntryDataResolver.DEFAULT;
	}

	/*
	 * @return A snapshot of the currently registered specialized {@link PublicKeyEntryDataResolver}-s, where key=the
	 *         key-type value (case <U>insensitive</U>) - e.g., &quot;ssh-rsa&quot;, &quot;pgp-sign-dss&quot;, etc.,
	 *         value=the associated {@link PublicKeyEntryDataResolver} for the key type
	 */
	public static NavigableMap<string, PublicKeyEntryDataResolver> GetRegisteredKeyDataEntryResolvers() {
		NavigableMap<string, PublicKeyEntryDataResolver> decoders;
		lock (KEY_DATA_RESOLVERS) {
			if (KEY_DATA_RESOLVERS.IsEmpty()) {
				return Collections.EmptyNavigableMap<string, PublicKeyEntryDataResolver>();
			}
			decoders = new TreeMap<string, PublicKeyEntryDataResolver>(KEY_DATA_RESOLVERS.Comparator());
			decoders.PutAll(KEY_DATA_RESOLVERS);
		}
		return decoders;
	}

	/*
	 * @param  encData                  Assumed to contain at least {@code key-type base64-data} (anything beyond the
	 *                                  BASE64 data is ignored) - ignored if {@code null}/empty
	 * @return                          A {@link PublicKeyEntry} or {@code null} if no data
	 * @throws IllegalArgumentException if bad format found
	 * @see                             #parsePublicKeyEntry(String, PublicKeyEntryDataResolver)
	 */
	public static PublicKeyEntry ParsePublicKeyEntry(string encData) {
		return ParsePublicKeyEntry(encData, (PublicKeyEntryDataResolver)(null));
	}

	/*
	 * @param  encData                  Assumed to contain at least {@code key-type base64-data} (anything beyond the
	 *                                  BASE64 data is ignored) - ignored if {@code null}/empty
	 * @param  decoder                  The {@link PublicKeyEntryDataResolver} to use in order to decode the key data
	 *                                  string into its bytes - if {@code null} then one is automatically
	 *                                  {@link #resolveKeyDataEntryResolver(String) resolved}
	 * @return                          A {@link PublicKeyEntry} or {@code null} if no data
	 * @throws IllegalArgumentException if bad format found
	 * @see                             #parsePublicKeyEntry(PublicKeyEntry, String, PublicKeyEntryDataResolver)
	 */
	public static PublicKeyEntry ParsePublicKeyEntry(string encData, PublicKeyEntryDataResolver decoder) {
		string data = GenericUtils.ReplaceWhitespaceAndTrim(encData);
		if (GenericUtils.IsEmpty(Strings.Chars(data))) {
			return null;
		}
		else {
			return ParsePublicKeyEntry<PublicKeyEntry>(new PublicKeyEntry(), data, decoder);
		}
	}

	/*
	 * @param  <E>                      The generic entry type
	 * @param  entry                    The {@link PublicKeyEntry} whose contents are to be updated - ignored if
	 *                                  {@code null}
	 * @param  encData                  Assumed to contain at least {@code key-type base64-data} (anything beyond the
	 *                                  BASE64 data is ignored) - ignored if {@code null}/empty
	 * @return                          The updated entry instance
	 * @throws IllegalArgumentException if bad format found
	 * @see                             #parsePublicKeyEntry(PublicKeyEntry, String, PublicKeyEntryDataResolver)
	 */
	public static E ParsePublicKeyEntry<E>(E entry, string encData) where E : PublicKeyEntry {
		return ParsePublicKeyEntry<E>(entry, encData, null);
	}

	/*
	 * @param  <E>                      The generic entry type
	 * @param  entry                    The {@link PublicKeyEntry} whose contents are to be updated - ignored if
	 *                                  {@code null}
	 * @param  encData                  Assumed to contain at least {@code key-type base64-data} (anything beyond the
	 *                                  BASE64 data is ignored) - ignored if {@code null}/empty
	 * @param  decoder                  The {@link PublicKeyEntryDataResolver} to use in order to decode the key data
	 *                                  string into its bytes - if {@code null} then one is automatically
	 *                                  {@link #resolveKeyDataEntryResolver(String) resolved}
	 * @return                          The updated entry instance
	 * @throws IllegalArgumentException if bad format found
	 */
	public static E ParsePublicKeyEntry<E>(E entry, string encData, PublicKeyEntryDataResolver decoder) where E : PublicKeyEntry {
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
		entry.SetKeyDataResolver(decoder);
		entry.SetKeyData(keyData);
		return entry;
	}

	/*
	 * @param  key                      The {@link PublicKey}
	 * @return                          The {@code OpenSSH} encoded data
	 * @throws IllegalArgumentException If failed to encode
	 * @see                             #toString(PublicKey, PublicKeyEntryDataResolver)
	 */
	public static string ToString(PublicKey key) {
		return ToString(key, null);
	}

	/*
	 * @param  key                      The {@link PublicKey}
	 * @param  encoder                  The {@link PublicKeyEntryDataResolver} to use in order to encode the key data
	 *                                  bytes into a string representation - if {@code null} then one is automatically
	 *                                  {@link #resolveKeyDataEntryResolver(String) resolved}
	 * @return                          The {@code OpenSSH} encoded data
	 * @throws IllegalArgumentException If failed to encode
	 * @see                             #appendPublicKeyEntry(Appendable, PublicKey, PublicKeyEntryDataResolver)
	 */
	public static string ToString(PublicKey key, PublicKeyEntryDataResolver encoder) {
		try {
			return AppendPublicKeyEntry<StringBuilder>(new StringBuilder((sbyte)Byte.MAX_VALUE), key, encoder).ToString();
		}
		catch (System.IO.IOException e) {
			throw new System.ArgumentException("Failed (" + e.GetType().GetSimpleName() + ") to encode: " + e.Message, e);
		}
	}

	/*
	 * Encodes a public key data the same way as the {@link #parsePublicKeyEntry(String)} expects it
	 *
	 * @param  <A>         The generic appendable class
	 * @param  sb          The {@link Appendable} instance to encode the data into
	 * @param  key         The {@link PublicKey} - ignored if {@code null}
	 * @return             The updated appendable instance
	 * @throws IOException If failed to append the data
	 * @see                #appendPublicKeyEntry(Appendable, PublicKey, PublicKeyEntryDataResolver)
	 */
	public static A AppendPublicKeyEntry<A>(A sb, PublicKey key) where A : Appendable {
		return AppendPublicKeyEntry<A>(sb, key, null);
	}

	/*
	 * @param  <A>         The generic appendable class
	 * @param  sb          The {@link Appendable} instance to encode the data into
	 * @param  key         The {@link PublicKey} - ignored if {@code null}
	 * @param  encoder     The {@link PublicKeyEntryDataResolver} to use in order to encode the key data bytes into a
	 *                     string representation - if {@code null} then one is automatically
	 *                     {@link #resolveKeyDataEntryResolver(String) resolved}
	 * @return             The updated appendable instance
	 * @throws IOException If failed to append the data
	 */
	public static A AppendPublicKeyEntry<A>(A sb, PublicKey key, PublicKeyEntryDataResolver encoder) where A : Appendable {
		if (key == null) {
			return sb;
		}
		string keyType;
		byte[] bytes;
		if (key is UnsupportedSshPublicKey) {
			UnsupportedSshPublicKey unsupported = (UnsupportedSshPublicKey)key;
			keyType = unsupported.GetKeyType();
			bytes = unsupported.GetKeyData();
		}
		else {
			PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = (PublicKeyEntryDecoder<PublicKey, PrivateKey>)(object)KeyUtils.GetPublicKeyEntryDecoder(key);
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
		internal static readonly Path PATH = PathUtils.GetUserHomeFolder().Resolve(STD_KEYFILE_FOLDER_NAME);

		internal LazyDefaultKeysFolderHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/*
	 * @return The default OpenSSH folder used to hold key files - e.g., {@code known_hosts}, {@code authorized_keys},
	 *         etc.
	 */
	public static Path GetDefaultKeysFolderPath() {
		return PublicKeyEntry.LazyDefaultKeysFolderHolder.PATH;
	}
}
