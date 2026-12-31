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
using IAlgorithmNameProvider = SshdSharp.Common.IAlgorithmNameProvider;
using IDigest = SshdSharp.Common.Digest.IDigest;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using IKeySizeIndicator = SshdSharp.Common.Keyprovider.IKeySizeIndicator;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Draw an ASCII-Art representing the fingerprint so human brain can profit from its built-in pattern recognition
/// ability. This technique is called "random art" and can be found in some scientific publications like this original
/// paper:
///
/// &quot;Hash Visualization: a New Technique to improve Real-World Security&quot;, Perrig A. and Song D., 1999,
/// International Workshop on Cryptographic Techniques and E-Commerce (CrypTEC '99)
/// </summary>
/// <seealso href="http://sparrow.ece.cmu.edu/~adrian/projects/validation/validation.pdf"/>
/// <seealso href="http://opensource.apple.com/source/OpenSSH/OpenSSH-175/openssh/key.c"/>
public class KeyRandomArt : IAlgorithmNameProvider, IKeySizeIndicator {
	[Sharpen.JavaName("FLDBASE")] public const int Fldbase = 8;

	[Sharpen.JavaName("FLDSIZE_Y")] public const int FldsizeY = Fldbase + 1;

	[Sharpen.JavaName("FLDSIZE_X")] public const int FldsizeX = Fldbase * 2 + 1;

	[Sharpen.JavaName("AUGMENTATION_STRING")] public const string AugmentationString = " .o+=*BOX@%&#/^SE";

	private readonly string algorithm;

	private readonly int keySize;

	private readonly char[][] field = Arrays.New<char>(FldsizeX, FldsizeY);

	public KeyRandomArt(PublicKey key) : this(key, KeyUtils.GetDefaultFingerPrintFactory()) {
	}

	public KeyRandomArt(PublicKey key, global::SshdSharp.Common.IFactory<IDigest> f) : this(key, Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IDigest>>(f, "No digest factory").Create()) {
	}

	public KeyRandomArt(PublicKey key, IDigest d) : this(Objects.RequireNonNull<PublicKey>(key, "No key provided").GetAlgorithm(), KeyUtils.GetKeySize(key), KeyUtils.GetRawFingerprint(Objects.RequireNonNull<IDigest>(d, "No key digest"), key)) {
	}

	/// <param name="algorithm">The key algorithm</param>
	/// <param name="keySize">The key size in bits</param>
	/// <param name="digest">The key digest</param>
	public KeyRandomArt(string algorithm, int keySize, byte[] digest) {
		this.algorithm = ValidateUtils.CheckNotNullAndNotEmpty(algorithm, "No algorithm provided");
		ValidateUtils.CheckTrue(keySize > 0, "Invalid key size: %d", keySize);
		this.keySize = keySize;
		Objects.RequireNonNull<byte[]>(digest, "No key digest provided");
		int x = FldsizeX / 2;
		int y = FldsizeY / 2;
		int len = AugmentationString.Length - 1;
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
				x = JavaMath.Min(x, FldsizeX - 1);
				y = JavaMath.Min(y, FldsizeY - 1);
				/* augment the field */
				if (field[x][y] < (len - 2)) {
					field[x][y]++;
				}
				input = input >> 2;
			}
		}
		/* mark starting point and end point */
		field[FldsizeX / 2][FldsizeY / 2] = (char)(len - 1);
		field[x][y] = (char)len;
	}

	/// <summary>
	/// The algorithm that was used to generate the key - e.g., &quot;RSA&quot;, &quot;DSA&quot;, &quot;EC&quot;.
	/// </summary>
	/// <value>
	/// The algorithm that was used to generate the key - e.g., &quot;RSA&quot;, &quot;DSA&quot;, &quot;EC&quot;.
	/// </value>
	public virtual string Algorithm => algorithm;

	public virtual int KeySize => keySize;

	/// <summary>Outputs the generated random art</summary>
	/// <typeparam name="A">The <c>Appendable</c> output writer</typeparam>
	/// <param name="sb">The writer</param>
	/// <returns>The updated writer instance</returns>
	/// <exception cref="System.IO.IOException">If failed to write the combined result</exception>
	public virtual A Append<A>(A sb) where A : Appendable {
		// Upper border
		string s = Strings.Format("+--[%4s %4d]", Algorithm, KeySize);
		sb.Append(Strings.Chars(s));
		for (int index = s.Length; index <= FldsizeX; index++) {
			sb.Append('-');
		}
		sb.Append('+');
		sb.Append('\n');
		// contents
		int len = AugmentationString.Length - 1;
		for (int y = 0; y < FldsizeY; y++) {
			sb.Append('|');
			for (int x = 0; x < FldsizeX; x++) {
				char ch = field[x][y];
				sb.Append(AugmentationString[JavaMath.Min(ch, len)]);
			}
			sb.Append('|');
			sb.Append('\n');
		}
		// lower border
		sb.Append('+');
		for (int index = 0; index < FldsizeX; index++) {
			sb.Append('-');
		}
		sb.Append('+');
		sb.Append('\n');
		return sb;
	}

	public override string ToString() {
		try {
			return Append<StringBuilder>(new StringBuilder((FldsizeX + 4) * (FldsizeY + 3))).ToString();
		}
		catch (System.IO.IOException e) {
			return e.GetType().GetSimpleName();
			// unexpected
		}
	}

	/// <summary>Combines the arts in a user-friendly way so they are aligned with each other</summary>
	/// <param name="separator">The separator to use between the arts - if empty char ('\0') then no separation is done</param>
	/// <param name="arts">The <see cref="KeyRandomArt"/>s to combine - ignored if <c>null</c>/empty</param>
	/// <returns>The combined result</returns>
	public static string Combine<T0_>(char separator, Collection<T0_> arts) where T0_ : KeyRandomArt {
		if (GenericUtils.IsEmpty(arts)) {
			return "";
		}
		try {
			return Combine(new StringBuilder(arts.Size() * (FldsizeX + 4) * (FldsizeY + 3)), separator, arts).ToString();
		}
		catch (System.IO.IOException e) {
			return e.GetType().GetSimpleName();
			// unexpected
		}
	}

	/// <summary>Creates the combined representation of the random art entries for the provided keys</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                   within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="separator">The separator to use between the arts - if empty char ('\0') then no separation is done</param>
	/// <param name="provider">The <see cref="IKeyIdentityProvider"/> - ignored if <c>null</c> or has no keys to provide</param>
	/// <returns>The combined representation</returns>
	/// <exception cref="System.Exception">If failed to extract or combine the entries</exception>
	/// <seealso cref="KeyRandomArt.Combine"/>
	public static string Combine(ISessionContext session, char separator, IKeyIdentityProvider provider) {
		return Combine<StringBuilder>(session, new StringBuilder(4 * (FldsizeX + 4) * (FldsizeY + 3)), separator, provider).ToString();
	}

	/// <summary>Appends the combined random art entries for the provided keys</summary>
	/// <typeparam name="A">The <c>Appendable</c> output writer</typeparam>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                   within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="sb">The writer</param>
	/// <param name="separator">The separator to use between the arts - if empty char ('\0') then no separation is done</param>
	/// <param name="provider">The <see cref="IKeyIdentityProvider"/> - ignored if <c>null</c> or has no keys to provide</param>
	/// <returns>The updated writer instance</returns>
	/// <exception cref="System.Exception">If failed to extract or write the entries</exception>
	/// <seealso cref="KeyRandomArt.Generate"/>
	/// <seealso cref="KeyRandomArt.Combine"/>
	public static A Combine<A>(ISessionContext session, A sb, char separator, IKeyIdentityProvider provider) where A : Appendable {
		return Combine(sb, separator, Generate(session, provider));
	}

	/// <summary>Extracts and generates random art entries for all key in the provider</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                   within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="provider">The <see cref="IKeyIdentityProvider"/> - ignored if <c>null</c> or has no keys to provide</param>
	/// <returns>The extracted <see cref="KeyRandomArt"/>s</returns>
	/// <exception cref="System.Exception">If failed to extract the entries</exception>
	/// <seealso cref="IKeyIdentityProvider.LoadKeys"/>
	public static Collection<KeyRandomArt> Generate(ISessionContext session, IKeyIdentityProvider provider) {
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

	/// <summary>Combines the arts in a user-friendly way so they are aligned with each other</summary>
	/// <typeparam name="A">The <c>Appendable</c> output writer</typeparam>
	/// <param name="sb">The writer</param>
	/// <param name="separator">The separator to use between the arts - if empty char ('\0') then no separation is done</param>
	/// <param name="arts">The <see cref="KeyRandomArt"/>s to combine - ignored if <c>null</c>/empty</param>
	/// <returns>The updated writer instance</returns>
	/// <exception cref="System.IO.IOException">If failed to write the combined result</exception>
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
