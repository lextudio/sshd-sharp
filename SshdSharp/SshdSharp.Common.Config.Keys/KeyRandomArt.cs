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
using AlgorithmNameProvider = SshdSharp.Common.AlgorithmNameProvider;
using Digest = SshdSharp.Common.Digest.Digest;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;
using KeySizeIndicator = SshdSharp.Common.Keyprovider.KeySizeIndicator;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Draw an ASCII-Art representing the fingerprint so human brain can profit from its built-in pattern recognition
 * ability. This technique is called "random art" and can be found in some scientific publications like this original
 * paper:
 *
 * &quot;Hash Visualization: a New Technique to improve Real-World Security&quot;, Perrig A. and Song D., 1999,
 * International Workshop on Cryptographic Techniques and E-Commerce (CrypTEC '99)
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="http://sparrow.ece.cmu.edu/~adrian/projects/validation/validation.pdf">Original article</a>
 * @see    <a href="http://opensource.apple.com/source/OpenSSH/OpenSSH-175/openssh/key.c">C implementation</a>
 */
public class KeyRandomArt : AlgorithmNameProvider, KeySizeIndicator {
	public const int FLDBASE = 8;

	public const int FLDSIZE_Y = FLDBASE + 1;

	public const int FLDSIZE_X = FLDBASE * 2 + 1;

	public const string AUGMENTATION_STRING = " .o+=*BOX@%&#/^SE";

	private readonly string algorithm;

	private readonly int keySize;

	private readonly char[][] field = Arrays.New<char>(FLDSIZE_X, FLDSIZE_Y);

	public KeyRandomArt(PublicKey key) : this(key, KeyUtils.GetDefaultFingerPrintFactory()) {
	}

	public KeyRandomArt(PublicKey key, global::SshdSharp.Common.Factory<Digest> f) : this(key, Objects.RequireNonNull<global::SshdSharp.Common.Factory<Digest>>(f, "No digest factory").Create()) {
	}

	public KeyRandomArt(PublicKey key, Digest d) : this(Objects.RequireNonNull<PublicKey>(key, "No key provided").GetAlgorithm(), KeyUtils.GetKeySize(key), KeyUtils.GetRawFingerprint(Objects.RequireNonNull<Digest>(d, "No key digest"), key)) {
	}

	/*
	 * @param algorithm The key algorithm
	 * @param keySize   The key size in bits
	 * @param digest    The key digest
	 */
	public KeyRandomArt(string algorithm, int keySize, byte[] digest) {
		this.algorithm = ValidateUtils.CheckNotNullAndNotEmpty(algorithm, "No algorithm provided");
		ValidateUtils.CheckTrue(keySize > 0, "Invalid key size: %d", keySize);
		this.keySize = keySize;
		Objects.RequireNonNull<byte[]>(digest, "No key digest provided");
		int x = FLDSIZE_X / 2;
		int y = FLDSIZE_Y / 2;
		int len = AUGMENTATION_STRING.Length - 1;
		for (int i = 0; i < digest.Length; i++) {
			/* each byte conveys four 2-bit move commands */
			int input = digest[i] & 0xFF;
			for (int b = 0; b < 4; b++) {
				/* evaluate 2 bit, rest is shifted later */
				x += ((input & 0x1) != 0) ? 1 : -1;
				y += ((input & 0x2) != 0) ? 1 : -1;
				/* assure we are still in bounds */
				x = JavaMath.Max(x, 0);
				y = JavaMath.Max(y, 0);
				x = JavaMath.Min(x, FLDSIZE_X - 1);
				y = JavaMath.Min(y, FLDSIZE_Y - 1);
				/* augment the field */
				if (field[x][y] < (len - 2)) {
					field[x][y]++;
				}
				input = input >> 2;
			}
		}
		/* mark starting point and end point */
		field[FLDSIZE_X / 2][FLDSIZE_Y / 2] = (char)(len - 1);
		field[x][y] = (char)len;
	}

	/*
	 * @return The algorithm that was used to generate the key - e.g., &quot;RSA&quot;, &quot;DSA&quot;, &quot;EC&quot;.
	 */
	public virtual string GetAlgorithm() {
		return algorithm;
	}

	public virtual int GetKeySize() {
		return keySize;
	}

	/*
	 * Outputs the generated random art
	 *
	 * @param  <A>         The {@link Appendable} output writer
	 * @param  sb          The writer
	 * @return             The updated writer instance
	 * @throws IOException If failed to write the combined result
	 */
	public virtual A Append<A>(A sb) where A : Appendable {
		// Upper border
		string s = Strings.Format("+--[%4s %4d]", GetAlgorithm(), GetKeySize());
		sb.Append(Strings.Chars(s));
		for (int index = s.Length; index <= FLDSIZE_X; index++) {
			sb.Append('-');
		}
		sb.Append('+');
		sb.Append('\n');
		// contents
		int len = AUGMENTATION_STRING.Length - 1;
		for (int y = 0; y < FLDSIZE_Y; y++) {
			sb.Append('|');
			for (int x = 0; x < FLDSIZE_X; x++) {
				char ch = field[x][y];
				sb.Append(AUGMENTATION_STRING[JavaMath.Min(ch, len)]);
			}
			sb.Append('|');
			sb.Append('\n');
		}
		// lower border
		sb.Append('+');
		for (int index = 0; index < FLDSIZE_X; index++) {
			sb.Append('-');
		}
		sb.Append('+');
		sb.Append('\n');
		return sb;
	}

	public override string ToString() {
		try {
			return Append<StringBuilder>(new StringBuilder((FLDSIZE_X + 4) * (FLDSIZE_Y + 3))).ToString();
		}
		catch (System.IO.IOException e) {
			return e.GetType().GetSimpleName();
			// unexpected
		}
	}

	/*
	 * Combines the arts in a user-friendly way so they are aligned with each other
	 *
	 * @param  separator The separator to use between the arts - if empty char ('\0') then no separation is done
	 * @param  arts      The {@link KeyRandomArt}s to combine - ignored if {@code null}/empty
	 * @return           The combined result
	 */
	public static string Combine<T0_>(char separator, Collection<T0_> arts) where T0_ : KeyRandomArt {
		if (GenericUtils.IsEmpty(arts)) {
			return "";
		}
		try {
			return Combine(new StringBuilder(arts.Size() * (FLDSIZE_X + 4) * (FLDSIZE_Y + 3)), separator, arts).ToString();
		}
		catch (System.IO.IOException e) {
			return e.GetType().GetSimpleName();
			// unexpected
		}
	}

	/*
	 * Creates the combined representation of the random art entries for the provided keys
	 *
	 * @param  session   The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                   within a session context (e.g., offline tool or session unknown).
	 * @param  separator The separator to use between the arts - if empty char ('\0') then no separation is done
	 * @param  provider  The {@link KeyIdentityProvider} - ignored if {@code null} or has no keys to provide
	 * @return           The combined representation
	 * @throws Exception If failed to extract or combine the entries
	 * @see              #combine(SessionContext, Appendable, char, KeyIdentityProvider)
	 */
	public static string Combine(SessionContext session, char separator, KeyIdentityProvider provider) {
		return Combine<StringBuilder>(session, new StringBuilder(4 * (FLDSIZE_X + 4) * (FLDSIZE_Y + 3)), separator, provider).ToString();
	}

	/*
	 * Appends the combined random art entries for the provided keys
	 *
	 * @param  <A>       The {@link Appendable} output writer
	 * @param  session   The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                   within a session context (e.g., offline tool or session unknown).
	 * @param  sb        The writer
	 * @param  separator The separator to use between the arts - if empty char ('\0') then no separation is done
	 * @param  provider  The {@link KeyIdentityProvider} - ignored if {@code null} or has no keys to provide
	 * @return           The updated writer instance
	 * @throws Exception If failed to extract or write the entries
	 * @see              #generate(SessionContext, KeyIdentityProvider)
	 * @see              #combine(Appendable, char, Collection)
	 */
	public static A Combine<A>(SessionContext session, A sb, char separator, KeyIdentityProvider provider) where A : Appendable {
		return Combine(sb, separator, Generate(session, provider));
	}

	/*
	 * Extracts and generates random art entries for all key in the provider
	 *
	 * @param  session   The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                   within a session context (e.g., offline tool or session unknown).
	 * @param  provider  The {@link KeyIdentityProvider} - ignored if {@code null} or has no keys to provide
	 * @return           The extracted {@link KeyRandomArt}s
	 * @throws Exception If failed to extract the entries
	 * @see              KeyIdentityProvider#loadKeys(SessionContext)
	 */
	public static Collection<KeyRandomArt> Generate(SessionContext session, KeyIdentityProvider provider) {
		Iterable<KeyPair> keys = (provider == null) ? null : provider.LoadKeys(session);
		Iterator<KeyPair> iter = (keys == null) ? null : keys.Iterator();
		if ((iter == null) || (!iter.HasNext())) {
			return Collections.EmptyList<KeyRandomArt>();
		}
		Collection<KeyRandomArt> arts = new LinkedList<KeyRandomArt>();
		do {
			KeyPair kp = iter.Next();
			KeyRandomArt a = new KeyRandomArt(kp.GetPublic());
			arts.Add(a);
		} while (iter.HasNext());
		return arts;
	}

	/*
	 * Combines the arts in a user-friendly way so they are aligned with each other
	 *
	 * @param  <A>         The {@link Appendable} output writer
	 * @param  sb          The writer
	 * @param  separator   The separator to use between the arts - if empty char ('\0') then no separation is done
	 * @param  arts        The {@link KeyRandomArt}s to combine - ignored if {@code null}/empty
	 * @return             The updated writer instance
	 * @throws IOException If failed to write the combined result
	 */
	public static A Combine<A, T0_>(A sb, char separator, Collection<T0_> arts) where A : Appendable where T0_ : KeyRandomArt {
		if (GenericUtils.IsEmpty(arts)) {
			return sb;
		}
		List<string[]> allLines = new ArrayList<string[]>(arts.Size());
		int numLines = -1;
		foreach (KeyRandomArt a in arts) {
			string s = a.ToString();
			string[] lines = GenericUtils.Split(s, '\n');
			if (numLines <= 0) {
				numLines = lines.Length;
			}
			else {
				if (numLines != lines.Length) {
					throw new StreamCorruptedException("Mismatched lines count: expected=" + numLines + ", actual=" + lines.Length);
				}
			}
			for (int index = 0; index < lines.Length; index++) {
				string l = lines[index];
				if ((l.Length > 0) && (l[l.Length - 1] == '\r')) {
					l = l.SubstringTo(0, l.Length - 1);
					lines[index] = l;
				}
			}
			allLines.Add(lines);
		}
		for (int row = 0; row < numLines; row++) {
			for (int index = 0; index < allLines.Size(); index++) {
				string[] lines = allLines.Get(index);
				string l = lines[row];
				sb.Append(Strings.Chars(l));
				if ((index > 0) && (separator != '\u0000')) {
					sb.Append(separator);
				}
			}
			sb.Append('\n');
		}
		return sb;
	}
}
