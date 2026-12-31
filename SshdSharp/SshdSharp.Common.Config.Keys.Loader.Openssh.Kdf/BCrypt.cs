/*
 * Copyright (c) 2006 Damien Miller <djm@mindrot.org>
 *
 * Permission to use, copy, modify, and distribute this software for any
 * purpose with or without fee is hereby granted, provided that the above
 * copyright notice and this permission notice appear in all copies.
 *
 * THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES
 * WITH REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF
 * MERCHANTABILITY AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR
 * ANY SPECIAL, DIRECT, INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES
 * WHATSOEVER RESULTING FROM LOSS OF USE, DATA OR PROFITS, WHETHER IN AN
 * ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF
 * OR IN CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.
 */
// CHECKSTYLE:OFF
namespace SshdSharp.Common.Config.Keys.Loader.Openssh.Kdf;

using Sharpen;

/// <summary>
/// BCrypt implements OpenBSD-style Blowfish password hashing using
/// the scheme described in "A Future-Adaptable Password Scheme" by
/// Niels Provos and David Mazieres.
/// </summary>
/// <remarks>
/// <para>
/// This password hashing system tries to thwart off-line password
/// cracking using a computationally-intensive hashing algorithm,
/// based on Bruce Schneier's Blowfish cipher. The work factor of
/// the algorithm is parameterised, so it can be increased as
/// computers get faster.
/// </para><para>
/// Usage is really simple. To hash a password for the first time,
/// call the hashpw method with a random salt, like this:
/// </para><para>
/// <c>
/// String pw_hash = BCrypt.hashpw(plain_password, BCrypt.gensalt());
/// </c>
/// </para><para>
/// To check whether a plaintext password matches one that has been
/// hashed previously, use the checkpw method:
/// </para><para>
/// <c>
/// if (BCrypt.checkpw(candidate_password, stored_hash))
///     System.out.println("It matches");
/// else
///     System.out.println("It does not match");
/// </c>
/// </para><para>
/// The gensalt() method takes an optional parameter (log_rounds)
/// that determines the computational complexity of the hashing:
/// </para><para>
/// <c>
/// String strong_salt = BCrypt.gensalt(10)
/// String stronger_salt = BCrypt.gensalt(12)
/// </c>
/// </para><para>
/// The amount of work increases exponentially (2**log_rounds), so
/// each increment is twice as much work. The default log_rounds is
/// 10, and the valid range is 4 to 30.</para>
/// </remarks>
public class BCrypt {
	// BCrypt parameters
	[Sharpen.JavaName("GENSALT_DEFAULT_LOG2_ROUNDS")] private const int GensaltDefaultLog2Rounds = 10;

	[Sharpen.JavaName("BCRYPT_SALT_LEN")] private const int BcryptSaltLen = 16;

	// Blowfish parameters
	[Sharpen.JavaName("BLOWFISH_NUM_ROUNDS")] private const int BlowfishNumRounds = 16;

	// Initial contents of key schedule
	private static readonly int[] P_orig = new int[] { 0x243f6a88, unchecked((int)0x85a308d3), 0x13198a2e, 0x03707344, unchecked((int)0xa4093822), 0x299f31d0, 0x082efa98, unchecked((int)0xec4e6c89), 0x452821e6, 0x38d01377, unchecked((int)0xbe5466cf), 0x34e90c6c, unchecked((int)0xc0ac29b7), unchecked((int)0xc97c50dd), 0x3f84d5b5, unchecked((int)0xb5470917), unchecked((int)0x9216d5d9), unchecked((int)0x8979fb1b) };

	private static readonly int[] S_orig = new int[] { unchecked((int)0xd1310ba6), unchecked((int)0x98dfb5ac), 0x2ffd72db, unchecked((int)0xd01adfb7), unchecked((int)0xb8e1afed), 0x6a267e96, unchecked((int)0xba7c9045), unchecked((int)0xf12c7f99), 0x24a19947, unchecked((int)0xb3916cf7), 0x0801f2e2, unchecked((int)0x858efc16), 0x636920d8, 0x71574e69, unchecked((int)0xa458fea3), unchecked((int)0xf4933d7e), 0x0d95748f, 0x728eb658, 0x718bcd58, unchecked((int)0x82154aee), 0x7b54a41d, unchecked((int)0xc25a59b5), unchecked((int)0x9c30d539), 0x2af26013, unchecked((int)0xc5d1b023), 0x286085f0, unchecked((int)0xca417918), unchecked((int)0xb8db38ef), unchecked((int)0x8e79dcb0), 0x603a180e, 0x6c9e0e8b, unchecked((int)0xb01e8a3e), unchecked((int)0xd71577c1), unchecked((int)0xbd314b27), 0x78af2fda, 0x55605c60, unchecked((int)0xe65525f3), unchecked((int)0xaa55ab94), 0x57489862, 0x63e81440, 0x55ca396a, 0x2aab10b6, unchecked((int)0xb4cc5c34), 0x1141e8ce, unchecked((int)0xa15486af), 0x7c72e993, unchecked((int)0xb3ee1411), 0x636fbc2a, 0x2ba9c55d, 0x741831f6, unchecked((int)0xce5c3e16), unchecked((int)0x9b87931e), unchecked((int)0xafd6ba33), 0x6c24cf5c, 0x7a325381, 0x28958677, 0x3b8f4898, 0x6b4bb9af, unchecked((int)0xc4bfe81b), 0x66282193, 0x61d809cc, unchecked((int)0xfb21a991), 0x487cac60, 0x5dec8032, unchecked((int)0xef845d5d), unchecked((int)0xe98575b1), unchecked((int)0xdc262302), unchecked((int)0xeb651b88), 0x23893e81, unchecked((int)0xd396acc5), 0x0f6d6ff3, unchecked((int)0x83f44239), 0x2e0b4482, unchecked((int)0xa4842004), 0x69c8f04a, unchecked((int)0x9e1f9b5e), 0x21c66842, unchecked((int)0xf6e96c9a), 0x670c9c61, unchecked((int)0xabd388f0), 0x6a51a0d2, unchecked((int)0xd8542f68), unchecked((int)0x960fa728), unchecked((int)0xab5133a3), 0x6eef0b6c, 0x137a3be4, unchecked((int)0xba3bf050), 0x7efb2a98, unchecked((int)0xa1f1651d), 0x39af0176, 0x66ca593e, unchecked((int)0x82430e88), unchecked((int)0x8cee8619), 0x456f9fb4, 0x7d84a5c3, 0x3b8b5ebe, unchecked((int)0xe06f75d8), unchecked((int)0x85c12073), 0x401a449f, 0x56c16aa6, 0x4ed3aa62, 0x363f7706, 0x1bfedf72, 0x429b023d, 0x37d0d724, unchecked((int)0xd00a1248), unchecked((int)0xdb0fead3), 0x49f1c09b, 0x075372c9, unchecked((int)0x80991b7b), 0x25d479d8, unchecked((int)0xf6e8def7), unchecked((int)0xe3fe501a), unchecked((int)0xb6794c3b), unchecked((int)0x976ce0bd), 0x04c006ba, unchecked((int)0xc1a94fb6), 0x409f60c4, 0x5e5c9ec2, 0x196a2463, 0x68fb6faf, 0x3e6c53b5, 0x1339b2eb, 0x3b52ec6f, 0x6dfc511f, unchecked((int)0x9b30952c), unchecked((int)0xcc814544), unchecked((int)0xaf5ebd09), unchecked((int)0xbee3d004), unchecked((int)0xde334afd), 0x660f2807, 0x192e4bb3, unchecked((int)0xc0cba857), 0x45c8740f, unchecked((int)0xd20b5f39), unchecked((int)0xb9d3fbdb), 0x5579c0bd, 0x1a60320a, unchecked((int)0xd6a100c6), 0x402c7279, 0x679f25fe, unchecked((int)0xfb1fa3cc), unchecked((int)0x8ea5e9f8), unchecked((int)0xdb3222f8), 0x3c7516df, unchecked((int)0xfd616b15), 0x2f501ec8, unchecked((int)0xad0552ab), 0x323db5fa, unchecked((int)0xfd238760), 0x53317b48, 0x3e00df82, unchecked((int)0x9e5c57bb), unchecked((int)0xca6f8ca0), 0x1a87562e, unchecked((int)0xdf1769db), unchecked((int)0xd542a8f6), 0x287effc3, unchecked((int)0xac6732c6), unchecked((int)0x8c4f5573), 0x695b27b0, unchecked((int)0xbbca58c8), unchecked((int)0xe1ffa35d), unchecked((int)0xb8f011a0), 0x10fa3d98, unchecked((int)0xfd2183b8), 0x4afcb56c, 0x2dd1d35b, unchecked((int)0x9a53e479), unchecked((int)0xb6f84565), unchecked((int)0xd28e49bc), 0x4bfb9790, unchecked((int)0xe1ddf2da), unchecked((int)0xa4cb7e33), 0x62fb1341, unchecked((int)0xcee4c6e8), unchecked((int)0xef20cada), 0x36774c01, unchecked((int)0xd07e9efe), 0x2bf11fb4, unchecked((int)0x95dbda4d), unchecked((int)0xae909198), unchecked((int)0xeaad8e71), 0x6b93d5a0, unchecked((int)0xd08ed1d0), unchecked((int)0xafc725e0), unchecked((int)0x8e3c5b2f), unchecked((int)0x8e7594b7), unchecked((int)0x8ff6e2fb), unchecked((int)0xf2122b64), unchecked((int)0x8888b812), unchecked((int)0x900df01c), 0x4fad5ea0, 0x688fc31c, unchecked((int)0xd1cff191), unchecked((int)0xb3a8c1ad), 0x2f2f2218, unchecked((int)0xbe0e1777), unchecked((int)0xea752dfe), unchecked((int)0x8b021fa1), unchecked((int)0xe5a0cc0f), unchecked((int)0xb56f74e8), 0x18acf3d6, unchecked((int)0xce89e299), unchecked((int)0xb4a84fe0), unchecked((int)0xfd13e0b7), 0x7cc43b81, unchecked((int)0xd2ada8d9), 0x165fa266, unchecked((int)0x80957705), unchecked((int)0x93cc7314), 0x211a1477, unchecked((int)0xe6ad2065), 0x77b5fa86, unchecked((int)0xc75442f5), unchecked((int)0xfb9d35cf), unchecked((int)0xebcdaf0c), 0x7b3e89a0, unchecked((int)0xd6411bd3), unchecked((int)0xae1e7e49), 0x00250e2d, 0x2071b35e, 0x226800bb, 0x57b8e0af, 0x2464369b, unchecked((int)0xf009b91e), 0x5563911d, 0x59dfa6aa, 0x78c14389, unchecked((int)0xd95a537f), 0x207d5ba2, 0x02e5b9c5, unchecked((int)0x83260376), 0x6295cfa9, 0x11c81968, 0x4e734a41, unchecked((int)0xb3472dca), 0x7b14a94a, 0x1b510052, unchecked((int)0x9a532915), unchecked((int)0xd60f573f), unchecked((int)0xbc9bc6e4), 0x2b60a476, unchecked((int)0x81e67400), 0x08ba6fb5, 0x571be91f, unchecked((int)0xf296ec6b), 0x2a0dd915, unchecked((int)0xb6636521), unchecked((int)0xe7b9f9b6), unchecked((int)0xff34052e), unchecked((int)0xc5855664), 0x53b02d5d, unchecked((int)0xa99f8fa1), 0x08ba4799, 0x6e85076a, 0x4b7a70e9, unchecked((int)0xb5b32944), unchecked((int)0xdb75092e), unchecked((int)0xc4192623), unchecked((int)0xad6ea6b0), 0x49a7df7d, unchecked((int)0x9cee60b8), unchecked((int)0x8fedb266), unchecked((int)0xecaa8c71), 0x699a17ff, 0x5664526c, unchecked((int)0xc2b19ee1), 0x193602a5, 0x75094c29, unchecked((int)0xa0591340), unchecked((int)0xe4183a3e), 0x3f54989a, 0x5b429d65, 0x6b8fe4d6, unchecked((int)0x99f73fd6), unchecked((int)0xa1d29c07), unchecked((int)0xefe830f5), 0x4d2d38e6, unchecked((int)0xf0255dc1), 0x4cdd2086, unchecked((int)0x8470eb26), 0x6382e9c6, 0x021ecc5e, 0x09686b3f, 0x3ebaefc9, 0x3c971814, 0x6b6a70a1, 0x687f3584, 0x52a0e286, unchecked((int)0xb79c5305), unchecked((int)0xaa500737), 0x3e07841c, 0x7fdeae5c, unchecked((int)0x8e7d44ec), 0x5716f2b8, unchecked((int)0xb03ada37), unchecked((int)0xf0500c0d), unchecked((int)0xf01c1f04), 0x0200b3ff, unchecked((int)0xae0cf51a), 0x3cb574b2, 0x25837a58, unchecked((int)0xdc0921bd), unchecked((int)0xd19113f9), 0x7ca92ff6, unchecked((int)0x94324773), 0x22f54701, 0x3ae5e581, 0x37c2dadc, unchecked((int)0xc8b57634), unchecked((int)0x9af3dda7), unchecked((int)0xa9446146), 0x0fd0030e, unchecked((int)0xecc8c73e), unchecked((int)0xa4751e41), unchecked((int)0xe238cd99), 0x3bea0e2f, 0x3280bba1, 0x183eb331, 0x4e548b38, 0x4f6db908, 0x6f420d03, unchecked((int)0xf60a04bf), 0x2cb81290, 0x24977c79, 0x5679b072, unchecked((int)0xbcaf89af), unchecked((int)0xde9a771f), unchecked((int)0xd9930810), unchecked((int)0xb38bae12), unchecked((int)0xdccf3f2e), 0x5512721f, 0x2e6b7124, 0x501adde6, unchecked((int)0x9f84cd87), 0x7a584718, 0x7408da17, unchecked((int)0xbc9f9abc), unchecked((int)0xe94b7d8c), unchecked((int)0xec7aec3a), unchecked((int)0xdb851dfa), 0x63094366, unchecked((int)0xc464c3d2), unchecked((int)0xef1c1847), 0x3215d908, unchecked((int)0xdd433b37), 0x24c2ba16, 0x12a14d43, 0x2a65c451, 0x50940002, 0x133ae4dd, 0x71dff89e, 0x10314e55, unchecked((int)0x81ac77d6), 0x5f11199b, 0x043556f1, unchecked((int)0xd7a3c76b), 0x3c11183b, 0x5924a509, unchecked((int)0xf28fe6ed), unchecked((int)0x97f1fbfa), unchecked((int)0x9ebabf2c), 0x1e153c6e, unchecked((int)0x86e34570), unchecked((int)0xeae96fb1), unchecked((int)0x860e5e0a), 0x5a3e2ab3, 0x771fe71c, 0x4e3d06fa, 0x2965dcb9, unchecked((int)0x99e71d0f), unchecked((int)0x803e89d6), 0x5266c825, 0x2e4cc978, unchecked((int)0x9c10b36a), unchecked((int)0xc6150eba), unchecked((int)0x94e2ea78), unchecked((int)0xa5fc3c53), 0x1e0a2df4, unchecked((int)0xf2f74ea7), 0x361d2b3d, 0x1939260f, 0x19c27960, 0x5223a708, unchecked((int)0xf71312b6), unchecked((int)0xebadfe6e), unchecked((int)0xeac31f66), unchecked((int)0xe3bc4595), unchecked((int)0xa67bc883), unchecked((int)0xb17f37d1), 0x018cff28, unchecked((int)0xc332ddef), unchecked((int)0xbe6c5aa5), 0x65582185, 0x68ab9802, unchecked((int)0xeecea50f), unchecked((int)0xdb2f953b), 0x2aef7dad, 0x5b6e2f84, 0x1521b628, 0x29076170, unchecked((int)0xecdd4775), 0x619f1510, 0x13cca830, unchecked((int)0xeb61bd96), 0x0334fe1e, unchecked((int)0xaa0363cf), unchecked((int)0xb5735c90), 0x4c70a239, unchecked((int)0xd59e9e0b), unchecked((int)0xcbaade14), unchecked((int)0xeecc86bc), 0x60622ca7, unchecked((int)0x9cab5cab), unchecked((int)0xb2f3846e), 0x648b1eaf, 0x19bdf0ca, unchecked((int)0xa02369b9), 0x655abb50, 0x40685a32, 0x3c2ab4b3, 0x319ee9d5, unchecked((int)0xc021b8f7), unchecked((int)0x9b540b19), unchecked((int)0x875fa099), unchecked((int)0x95f7997e), 0x623d7da8, unchecked((int)0xf837889a), unchecked((int)0x97e32d77), 0x11ed935f, 0x16681281, 0x0e358829, unchecked((int)0xc7e61fd6), unchecked((int)0x96dedfa1), 0x7858ba99, 0x57f584a5, 0x1b227263, unchecked((int)0x9b83c3ff), 0x1ac24696, unchecked((int)0xcdb30aeb), 0x532e3054, unchecked((int)0x8fd948e4), 0x6dbc3128, 0x58ebf2ef, 0x34c6ffea, unchecked((int)0xfe28ed61), unchecked((int)0xee7c3c73), 0x5d4a14d9, unchecked((int)0xe864b7e3), 0x42105d14, 0x203e13e0, 0x45eee2b6, unchecked((int)0xa3aaabea), unchecked((int)0xdb6c4f15), unchecked((int)0xfacb4fd0), unchecked((int)0xc742f442), unchecked((int)0xef6abbb5), 0x654f3b1d, 0x41cd2105, unchecked((int)0xd81e799e), unchecked((int)0x86854dc7), unchecked((int)0xe44b476a), 0x3d816250, unchecked((int)0xcf62a1f2), 0x5b8d2646, unchecked((int)0xfc8883a0), unchecked((int)0xc1c7b6a3), 0x7f1524c3, 0x69cb7492, 0x47848a0b, 0x5692b285, 0x095bbf00, unchecked((int)0xad19489d), 0x1462b174, 0x23820e00, 0x58428d2a, 0x0c55f5ea, 0x1dadf43e, 0x233f7061, 0x3372f092, unchecked((int)0x8d937e41), unchecked((int)0xd65fecf1), 0x6c223bdb, 0x7cde3759, unchecked((int)0xcbee7460), 0x4085f2a7, unchecked((int)0xce77326e), unchecked((int)0xa6078084), 0x19f8509e, unchecked((int)0xe8efd855), 0x61d99735, unchecked((int)0xa969a7aa), unchecked((int)0xc50c06c2), 0x5a04abfc, unchecked((int)0x800bcadc), unchecked((int)0x9e447a2e), unchecked((int)0xc3453484), unchecked((int)0xfdd56705), 0x0e1e9ec9, unchecked((int)0xdb73dbd3), 0x105588cd, 0x675fda79, unchecked((int)0xe3674340), unchecked((int)0xc5c43465), 0x713e38d8, 0x3d28f89e, unchecked((int)0xf16dff20), 0x153e21e7, unchecked((int)0x8fb03d4a), unchecked((int)0xe6e39f2b), unchecked((int)0xdb83adf7), unchecked((int)0xe93d5a68), unchecked((int)0x948140f7), unchecked((int)0xf64c261c), unchecked((int)0x94692934), 0x411520f7, 0x7602d4f7, unchecked((int)0xbcf46b2e), unchecked((int)0xd4a20068), unchecked((int)0xd4082471), 0x3320f46a, 0x43b7d4b7, 0x500061af, 0x1e39f62e, unchecked((int)0x97244546), 0x14214f74, unchecked((int)0xbf8b8840), 0x4d95fc1d, unchecked((int)0x96b591af), 0x70f4ddd3, 0x66a02f45, unchecked((int)0xbfbc09ec), 0x03bd9785, 0x7fac6dd0, 0x31cb8504, unchecked((int)0x96eb27b3), 0x55fd3941, unchecked((int)0xda2547e6), unchecked((int)0xabca0a9a), 0x28507825, 0x530429f4, 0x0a2c86da, unchecked((int)0xe9b66dfb), 0x68dc1462, unchecked((int)0xd7486900), 0x680ec0a4, 0x27a18dee, 0x4f3ffea2, unchecked((int)0xe887ad8c), unchecked((int)0xb58ce006), 0x7af4d6b6, unchecked((int)0xaace1e7c), unchecked((int)0xd3375fec), unchecked((int)0xce78a399), 0x406b2a42, 0x20fe9e35, unchecked((int)0xd9f385b9), unchecked((int)0xee39d7ab), 0x3b124e8b, 0x1dc9faf7, 0x4b6d1856, 0x26a36631, unchecked((int)0xeae397b2), 0x3a6efa74, unchecked((int)0xdd5b4332), 0x6841e7f7, unchecked((int)0xca7820fb), unchecked((int)0xfb0af54e), unchecked((int)0xd8feb397), 0x454056ac, unchecked((int)0xba489527), 0x55533a3a, 0x20838d87, unchecked((int)0xfe6ba9b7), unchecked((int)0xd096954b), 0x55a867bc, unchecked((int)0xa1159a58), unchecked((int)0xcca92963), unchecked((int)0x99e1db33), unchecked((int)0xa62a4a56), 0x3f3125f9, 0x5ef47e1c, unchecked((int)0x9029317c), unchecked((int)0xfdf8e802), 0x04272f70, unchecked((int)0x80bb155c), 0x05282ce3, unchecked((int)0x95c11548), unchecked((int)0xe4c66d22), 0x48c1133f, unchecked((int)0xc70f86dc), 0x07f9c9ee, 0x41041f0f, 0x404779a4, 0x5d886e17, 0x325f51eb, unchecked((int)0xd59bc0d1), unchecked((int)0xf2bcc18f), 0x41113564, 0x257b7834, 0x602a9c60, unchecked((int)0xdff8e8a3), 0x1f636c1b, 0x0e12b4c2, 0x02e1329e, unchecked((int)0xaf664fd1), unchecked((int)0xcad18115), 0x6b2395e0, 0x333e92e1, 0x3b240b62, unchecked((int)0xeebeb922), unchecked((int)0x85b2a20e), unchecked((int)0xe6ba0d99), unchecked((int)0xde720c8c), 0x2da2f728, unchecked((int)0xd0127845), unchecked((int)0x95b794fd), 0x647d0862, unchecked((int)0xe7ccf5f0), 0x5449a36f, unchecked((int)0x877d48fa), unchecked((int)0xc39dfd27), unchecked((int)0xf33e8d1e), 0x0a476341, unchecked((int)0x992eff74), 0x3a6f6eab, unchecked((int)0xf4f8fd37), unchecked((int)0xa812dc60), unchecked((int)0xa1ebddf8), unchecked((int)0x991be14c), unchecked((int)0xdb6e6b0d), unchecked((int)0xc67b5510), 0x6d672c37, 0x2765d43b, unchecked((int)0xdcd0e804), unchecked((int)0xf1290dc7), unchecked((int)0xcc00ffa3), unchecked((int)0xb5390f92), 0x690fed0b, 0x667b9ffb, unchecked((int)0xcedb7d9c), unchecked((int)0xa091cf0b), unchecked((int)0xd9155ea3), unchecked((int)0xbb132f88), 0x515bad24, 0x7b9479bf, 0x763bd6eb, 0x37392eb3, unchecked((int)0xcc115979), unchecked((int)0x8026e297), unchecked((int)0xf42e312d), 0x6842ada7, unchecked((int)0xc66a2b3b), 0x12754ccc, 0x782ef11c, 0x6a124237, unchecked((int)0xb79251e7), 0x06a1bbe6, 0x4bfb6350, 0x1a6b1018, 0x11caedfa, 0x3d25bdd8, unchecked((int)0xe2e1c3c9), 0x44421659, 0x0a121386, unchecked((int)0xd90cec6e), unchecked((int)0xd5abea2a), 0x64af674e, unchecked((int)0xda86a85f), unchecked((int)0xbebfe988), 0x64e4c3fe, unchecked((int)0x9dbc8057), unchecked((int)0xf0f7c086), 0x60787bf8, 0x6003604d, unchecked((int)0xd1fd8346), unchecked((int)0xf6381fb0), 0x7745ae04, unchecked((int)0xd736fccc), unchecked((int)0x83426b33), unchecked((int)0xf01eab71), unchecked((int)0xb0804187), 0x3c005e5f, 0x77a057be, unchecked((int)0xbde8ae24), 0x55464299, unchecked((int)0xbf582e61), 0x4e58f48f, unchecked((int)0xf2ddfda2), unchecked((int)0xf474ef38), unchecked((int)0x8789bdc2), 0x5366f9c3, unchecked((int)0xc8b38e74), unchecked((int)0xb475f255), 0x46fcd9b9, 0x7aeb2661, unchecked((int)0x8b1ddf84), unchecked((int)0x846a0e79), unchecked((int)0x915f95e2), 0x466e598e, 0x20b45770, unchecked((int)0x8cd55591), unchecked((int)0xc902de4c), unchecked((int)0xb90bace1), unchecked((int)0xbb8205d0), 0x11a86248, 0x7574a99e, unchecked((int)0xb77f19b6), unchecked((int)0xe0a9dc09), 0x662d09a1, unchecked((int)0xc4324633), unchecked((int)0xe85a1f02), 0x09f0be8c, 0x4a99a025, 0x1d6efe10, 0x1ab93d1d, 0x0ba5a4df, unchecked((int)0xa186f20f), 0x2868f169, unchecked((int)0xdcb7da83), 0x573906fe, unchecked((int)0xa1e2ce9b), 0x4fcd7f52, 0x50115e01, unchecked((int)0xa70683fa), unchecked((int)0xa002b5c4), 0x0de6d027, unchecked((int)0x9af88c27), 0x773f8641, unchecked((int)0xc3604c06), 0x61a806b5, unchecked((int)0xf0177a28), unchecked((int)0xc0f586e0), 0x006058aa, 0x30dc7d62, 0x11e69ed7, 0x2338ea63, 0x53c2dd94, unchecked((int)0xc2c21634), unchecked((int)0xbbcbee56), unchecked((int)0x90bcb6de), unchecked((int)0xebfc7da1), unchecked((int)0xce591d76), 0x6f05e409, 0x4b7c0188, 0x39720a3d, 0x7c927c24, unchecked((int)0x86e3725f), 0x724d9db9, 0x1ac15bb4, unchecked((int)0xd39eb8fc), unchecked((int)0xed545578), 0x08fca5b5, unchecked((int)0xd83d7cd3), 0x4dad0fc4, 0x1e50ef5e, unchecked((int)0xb161e6f8), unchecked((int)0xa28514d9), 0x6c51133c, 0x6fd5c7e7, 0x56e14ec4, 0x362abfce, unchecked((int)0xddc6c837), unchecked((int)0xd79a3234), unchecked((int)0x92638212), 0x670efa8e, 0x406000e0, 0x3a39ce37, unchecked((int)0xd3faf5cf), unchecked((int)0xabc27737), 0x5ac52d1b, 0x5cb0679e, 0x4fa33742, unchecked((int)0xd3822740), unchecked((int)0x99bc9bbe), unchecked((int)0xd5118e9d), unchecked((int)0xbf0f7315), unchecked((int)0xd62d1c7e), unchecked((int)0xc700c47b), unchecked((int)0xb78c1b6b), 0x21a19045, unchecked((int)0xb26eb1be), 0x6a366eb4, 0x5748ab2f, unchecked((int)0xbc946e79), unchecked((int)0xc6a376d2), 0x6549c2c8, 0x530ff8ee, 0x468dde7d, unchecked((int)0xd5730a1d), 0x4cd04dc6, 0x2939bbdb, unchecked((int)0xa9ba4650), unchecked((int)0xac9526e8), unchecked((int)0xbe5ee304), unchecked((int)0xa1fad5f0), 0x6a2d519a, 0x63ef8ce2, unchecked((int)0x9a86ee22), unchecked((int)0xc089c2b8), 0x43242ef6, unchecked((int)0xa51e03aa), unchecked((int)0x9cf2d0a4), unchecked((int)0x83c061ba), unchecked((int)0x9be96a4d), unchecked((int)0x8fe51550), unchecked((int)0xba645bd6), 0x2826a2f9, unchecked((int)0xa73a3ae1), 0x4ba99586, unchecked((int)0xef5562e9), unchecked((int)0xc72fefd3), unchecked((int)0xf752f7da), 0x3f046f69, 0x77fa0a59, unchecked((int)0x80e4a915), unchecked((int)0x87b08601), unchecked((int)0x9b09e6ad), 0x3b3ee593, unchecked((int)0xe990fd5a), unchecked((int)0x9e34d797), 0x2cf0b7d9, 0x022b8b51, unchecked((int)0x96d5ac3a), 0x017da67d, unchecked((int)0xd1cf3ed6), 0x7c7d2d28, 0x1f9f25cf, unchecked((int)0xadf2b89b), 0x5ad6b472, 0x5a88f54c, unchecked((int)0xe029ac71), unchecked((int)0xe019a5e6), 0x47b0acfd, unchecked((int)0xed93fa9b), unchecked((int)0xe8d3c48d), 0x283b57cc, unchecked((int)0xf8d56629), 0x79132e28, 0x785f0191, unchecked((int)0xed756055), unchecked((int)0xf7960e44), unchecked((int)0xe3d35e8c), 0x15056dd4, unchecked((int)0x88f46dba), 0x03a16125, 0x0564f0bd, unchecked((int)0xc3eb9e15), 0x3c9057a2, unchecked((int)0x97271aec), unchecked((int)0xa93a072a), 0x1b3f6d9b, 0x1e6321f5, unchecked((int)0xf59c66fb), 0x26dcf319, 0x7533d928, unchecked((int)0xb155fdf5), 0x03563482, unchecked((int)0x8aba3cbb), 0x28517711, unchecked((int)0xc20ad9f8), unchecked((int)0xabcc5167), unchecked((int)0xccad925f), 0x4de81751, 0x3830dc8e, 0x379d5862, unchecked((int)0x9320f991), unchecked((int)0xea7a90c2), unchecked((int)0xfb3e7bce), 0x5121ce64, 0x774fbe32, unchecked((int)0xa8b6e37e), unchecked((int)0xc3293d46), 0x48de5369, 0x6413e680, unchecked((int)0xa2ae0810), unchecked((int)0xdd6db224), 0x69852dfd, 0x09072166, unchecked((int)0xb39a460a), 0x6445c0dd, 0x586cdecf, 0x1c20c8ae, 0x5bbef7dd, 0x1b588d40, unchecked((int)0xccd2017f), 0x6bb4e3bb, unchecked((int)0xdda26a7e), 0x3a59ff45, 0x3e350a44, unchecked((int)0xbcb4cdd5), 0x72eacea8, unchecked((int)0xfa6484bb), unchecked((int)0x8d6612ae), unchecked((int)0xbf3c6f47), unchecked((int)0xd29be463), 0x542f5d9e, unchecked((int)0xaec2771b), unchecked((int)0xf64e6370), 0x740e0d8d, unchecked((int)0xe75b1357), unchecked((int)0xf8721671), unchecked((int)0xaf537d5d), 0x4040cb08, 0x4eb4e2cc, 0x34d2466a, 0x0115af84, unchecked((int)0xe1b00428), unchecked((int)0x95983a1d), 0x06b89fb4, unchecked((int)0xce6ea048), 0x6f3f3b82, 0x3520ab82, 0x011a1d4b, 0x277227f8, 0x611560b1, unchecked((int)0xe7933fdc), unchecked((int)0xbb3a792b), 0x344525bd, unchecked((int)0xa08839e1), 0x51ce794b, 0x2f32c9b7, unchecked((int)0xa01fbac9), unchecked((int)0xe01cc87e), unchecked((int)0xbcc7d1f6), unchecked((int)0xcf0111c3), unchecked((int)0xa1e8aac7), 0x1a908749, unchecked((int)0xd44fbd9a), unchecked((int)0xd0dadecb), unchecked((int)0xd50ada38), 0x0339c32a, unchecked((int)0xc6913667), unchecked((int)0x8df9317c), unchecked((int)0xe0b12b4f), unchecked((int)0xf79e59b7), 0x43f5bb3a, unchecked((int)0xf2d519ff), 0x27d9459c, unchecked((int)0xbf97222c), 0x15e6fc2a, 0x0f91fc71, unchecked((int)0x9b941525), unchecked((int)0xfae59361), unchecked((int)0xceb69ceb), unchecked((int)0xc2a86459), 0x12baa8d1, unchecked((int)0xb6c1075e), unchecked((int)0xe3056a0c), 0x10d25065, unchecked((int)0xcb03a442), unchecked((int)0xe0ec6e0e), 0x1698db3b, 0x4c98a0be, 0x3278e964, unchecked((int)0x9f1f9532), unchecked((int)0xe0d392df), unchecked((int)0xd3a0342b), unchecked((int)0x8971f21e), 0x1b0a7441, 0x4ba3348c, unchecked((int)0xc5be7120), unchecked((int)0xc37632d8), unchecked((int)0xdf359f8d), unchecked((int)0x9b992f2e), unchecked((int)0xe60b6f47), 0x0fe3f11d, unchecked((int)0xe54cda54), 0x1edad891, unchecked((int)0xce6279cf), unchecked((int)0xcd3e7e6f), 0x1618b166, unchecked((int)0xfd2c1d05), unchecked((int)0x848fd2c5), unchecked((int)0xf6fb2299), unchecked((int)0xf523f357), unchecked((int)0xa6327623), unchecked((int)0x93a83531), 0x56cccd02, unchecked((int)0xacf08162), 0x5a75ebb5, 0x6e163697, unchecked((int)0x88d273cc), unchecked((int)0xde966292), unchecked((int)0x81b949d0), 0x4c50901b, 0x71c65614, unchecked((int)0xe6c6c7bd), 0x327a140a, 0x45e1d006, unchecked((int)0xc3f27b9a), unchecked((int)0xc9aa53fd), 0x62a80f00, unchecked((int)0xbb25bfe2), 0x35bdd2f6, 0x71126905, unchecked((int)0xb2040222), unchecked((int)0xb6cbcf7c), unchecked((int)0xcd769c2b), 0x53113ec0, 0x1640e3d3, 0x38abbd60, 0x2547adf0, unchecked((int)0xba38209c), unchecked((int)0xf746ce76), 0x77afa1c5, 0x20756060, unchecked((int)0x85cbfe4e), unchecked((int)0x8ae88dd8), 0x7aaaf9b0, 0x4cf9aa7e, 0x1948c25c, 0x02fb8a8c, 0x01c36ae4, unchecked((int)0xd6ebe1f9), unchecked((int)0x90d4f869), unchecked((int)0xa65cdea0), 0x3f09252d, unchecked((int)0xc208e69f), unchecked((int)0xb74e6132), unchecked((int)0xce77e25b), 0x578fdfe3, 0x3ac372e6 };

	// OpenBSD IV: "OxychromaticBlowfishSwatDynamite" in big endian
	private static readonly int[] openbsd_iv = new int[] { 0x4f787963, 0x68726f6d, 0x61746963, 0x426c6f77, 0x66697368, 0x53776174, 0x44796e61, 0x6d697465 };

	// bcrypt IV: "OrpheanBeholderScryDoubt". The C implementation calls
	// this "ciphertext", but it is really plaintext or an IV. We keep
	// the name to make code comparison easier.
	private static readonly int[] bf_crypt_ciphertext = new int[] { 0x4f727068, 0x65616e42, 0x65686f6c, 0x64657253, 0x63727944, 0x6f756274 };

	// Table for Base64 encoding
	private static readonly char[] base64_code = new char[] { '.', '/', 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z', 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

	// Table for Base64 decoding
	private static readonly byte[] index_64 = new byte[] { unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), 0, 1, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)), unchecked((byte)(-1)) };

	// Expanded Blowfish key
	private int[] P;

	private int[] S;

	/// <summary>
	/// Encode a byte array using bcrypt's slightly-modified base64
	/// encoding scheme. Note that this is *not* compatible with
	/// the standard MIME-base64 encoding.
	/// </summary>
	/// <param name="d">the byte array to encode</param>
	/// <param name="len">the number of bytes to encode</param>
	/// <returns>base64-encoded string</returns>
	/// <exception cref="System.ArgumentException">if the length is invalid</exception>
	private static string Encode_base64(byte[] d, int len) {
		int off = 0;
		StringBuilder rs = new StringBuilder();
		int c1;
		int c2;
		if (len <= 0 || len > d.Length) {
			throw new System.ArgumentException("Invalid len");
		}
		while (off < len) {
			c1 = d[off++] & 0xff;
			rs.Append(base64_code[(c1 >> 2) & 0x3f]);
			c1 = (c1 & 0x03) << 4;
			if (off >= len) {
				rs.Append(base64_code[c1 & 0x3f]);
				break;
			}
			c2 = d[off++] & 0xff;
			c1 |= (c2 >> 4) & 0x0f;
			rs.Append(base64_code[c1 & 0x3f]);
			c1 = (c2 & 0x0f) << 2;
			if (off >= len) {
				rs.Append(base64_code[c1 & 0x3f]);
				break;
			}
			c2 = d[off++] & 0xff;
			c1 |= (c2 >> 6) & 0x03;
			rs.Append(base64_code[c1 & 0x3f]);
			rs.Append(base64_code[c2 & 0x3f]);
		}
		return rs.ToString();
	}

	/// <summary>
	/// Look up the 3 bits base64-encoded by the specified character,
	/// range-checking againt conversion table
	/// </summary>
	/// <param name="x">the base64-encoded value</param>
	/// <returns>the decoded value of x</returns>
	private static byte Char64(char x) {
		if (x < 0 || x > index_64.Length) {
			return unchecked((byte)(-1));
		}
		return index_64[x];
	}

	/// <summary>
	/// Decode a string encoded using bcrypt's base64 scheme to a
	/// byte array. Note that this is *not* compatible with
	/// the standard MIME-base64 encoding.
	/// </summary>
	/// <param name="s">the string to decode</param>
	/// <param name="maxolen">the maximum number of bytes to decode</param>
	/// <returns>an array containing the decoded bytes</returns>
	/// <exception cref="System.ArgumentException">if maxolen is invalid</exception>
	private static byte[] Decode_base64(string s, int maxolen) {
		StringBuilder rs = new StringBuilder();
		int off = 0;
		int slen = s.Length;
		int olen = 0;
		byte[] ret;
		byte c1;
		byte c2;
		byte c3;
		byte c4;
		byte o;
		if (maxolen <= 0) {
			throw new System.ArgumentException("Invalid maxolen");
		}
		while (off < slen - 1 && olen < maxolen) {
			c1 = Char64(s[off++]);
			c2 = Char64(s[off++]);
			if ((sbyte)c1 == -1 || (sbyte)c2 == -1) {
				break;
			}
			o = (byte)((sbyte)c1 << 2);
			o = unchecked((byte)(o | ((c2 & 0x30) >> 4)));
			rs.Append(unchecked((char)(sbyte)o));
			if (++olen >= maxolen || off >= slen) {
				break;
			}
			c3 = Char64(s[off++]);
			if ((sbyte)c3 == -1) {
				break;
			}
			o = (byte)((c2 & 0x0f) << 4);
			o = unchecked((byte)(o | ((c3 & 0x3c) >> 2)));
			rs.Append(unchecked((char)(sbyte)o));
			if (++olen >= maxolen || off >= slen) {
				break;
			}
			c4 = Char64(s[off++]);
			o = (byte)((c3 & 0x03) << 6);
			o |= c4;
			rs.Append(unchecked((char)(sbyte)o));
			++olen;
		}
		ret = new byte[olen];
		for (off = 0; off < olen; off++) {
			ret[off] = (byte)rs.CharAt(off);
		}
		return ret;
	}

	/// <summary>
	/// Blowfish encipher a single 64-bit block encoded as
	/// two 32-bit halves
	/// </summary>
	/// <param name="lr">an array containing the two 32-bit half blocks</param>
	/// <param name="off">the position in the array of the blocks</param>
	private void Encipher(int[] lr, int off) {
		int i;
		int n;
		int l = lr[off];
		int r = lr[off + 1];
		l ^= P[0];
		for (i = 0; i <= BlowfishNumRounds - 2; ) {
			// Feistel substitution on left word
			n = S[(l >> 24) & 0xff];
			n += S[0x100 | ((l >> 16) & 0xff)];
			n ^= S[0x200 | ((l >> 8) & 0xff)];
			n += S[0x300 | (l & 0xff)];
			r ^= n ^ P[++i];
			// Feistel substitution on right word
			n = S[(r >> 24) & 0xff];
			n += S[0x100 | ((r >> 16) & 0xff)];
			n ^= S[0x200 | ((r >> 8) & 0xff)];
			n += S[0x300 | (r & 0xff)];
			l ^= n ^ P[++i];
		}
		lr[off] = r ^ P[BlowfishNumRounds + 1];
		lr[off + 1] = l;
	}

	/// <summary>Cycically extract a word of key material</summary>
	/// <param name="data">the string to extract the data from</param>
	/// <param name="offp">
	/// a "pointer" (as a one-entry array) to the
	/// current offset into data
	/// </param>
	/// <returns>the next word of material from data</returns>
	private static int Streamtoword(byte[] data, int[] offp) {
		int i;
		int word = 0;
		int off = offp[0];
		for (i = 0; i < 4; i++) {
			word = (word << 8) | (data[off] & 0xff);
			off = (off + 1) % data.Length;
		}
		offp[0] = off;
		return word;
	}

	/// <summary>Initialise the Blowfish key schedule</summary>
	private void Init_key() {
		P = ((int[])P_orig.Clone());
		S = ((int[])S_orig.Clone());
	}

	/// <summary>Key the Blowfish cipher</summary>
	/// <param name="key">an array containing the key</param>
	private void Key(byte[] key) {
		int i;
		int[] koffp = new int[] { 0 };
		int[] lr = new int[] { 0, 0 };
		int plen = P.Length;
		int slen = S.Length;
		for (i = 0; i < plen; i++) {
			P[i] = P[i] ^ Streamtoword(key, koffp);
		}
		for (i = 0; i < plen; i += 2) {
			Encipher(lr, 0);
			P[i] = lr[0];
			P[i + 1] = lr[1];
		}
		for (i = 0; i < slen; i += 2) {
			Encipher(lr, 0);
			S[i] = lr[0];
			S[i + 1] = lr[1];
		}
	}

	/// <summary>
	/// Perform the "enhanced key schedule" step described by
	/// Provos and Mazieres in "A Future-Adaptable Password Scheme"
	/// http://www.openbsd.org/papers/bcrypt-paper.ps
	/// </summary>
	/// <param name="data">salt information</param>
	/// <param name="key">password information</param>
	private void Ekskey(byte[] data, byte[] key) {
		int i;
		int[] koffp = new int[] { 0 };
		int[] doffp = new int[] { 0 };
		int[] lr = new int[] { 0, 0 };
		int plen = P.Length;
		int slen = S.Length;
		for (i = 0; i < plen; i++) {
			P[i] = P[i] ^ Streamtoword(key, koffp);
		}
		for (i = 0; i < plen; i += 2) {
			lr[0] ^= Streamtoword(data, doffp);
			lr[1] ^= Streamtoword(data, doffp);
			Encipher(lr, 0);
			P[i] = lr[0];
			P[i + 1] = lr[1];
		}
		for (i = 0; i < slen; i += 2) {
			lr[0] ^= Streamtoword(data, doffp);
			lr[1] ^= Streamtoword(data, doffp);
			Encipher(lr, 0);
			S[i] = lr[0];
			S[i + 1] = lr[1];
		}
	}

	/// <summary>Compatibility with new OpenBSD function.</summary>
	/// <param name="hpass">The hash password bytes</param>
	/// <param name="hsalt">The hash salt bytes</param>
	/// <param name="output">Target hash output buffer</param>
	public virtual void Hash(byte[] hpass, byte[] hsalt, byte[] output) {
		Init_key();
		Ekskey(hsalt, hpass);
		for (int i = 0; i < 64; i++) {
			Key(hsalt);
			Key(hpass);
		}
		int[] buf = new int[openbsd_iv.Length];
		JavaSystem.Arraycopy(openbsd_iv, 0, buf, 0, openbsd_iv.Length);
		for (int i = 0; i < 8; i += 2) {
			for (int j = 0; j < 64; j++) {
				Encipher(buf, i);
			}
		}
		for (int i = 0, j = 0; i < buf.Length; i++) {
			// Output of this is little endian
			output[j++] = (byte)(buf[i] & 0xff);
			output[j++] = (byte)((buf[i] >> 8) & 0xff);
			output[j++] = (byte)((buf[i] >> 16) & 0xff);
			output[j++] = (byte)((buf[i] >> 24) & 0xff);
		}
	}

	/// <summary>Compatibility with new OpenBSD function.</summary>
	/// <param name="password">The password bytes</param>
	/// <param name="salt">The salt bytes</param>
	/// <param name="rounds">Number of hash rounds</param>
	/// <param name="output">Hash output buffer</param>
	public virtual void Pbkdf(byte[] password, byte[] salt, int rounds, byte[] output) {
		try {
			MessageDigest sha512 = MessageDigest.GetInstance("SHA-512");
			int nblocks = (output.Length + 31) / 32;
			byte[] hpass = sha512.Digest(password);
			byte[] hsalt = new byte[64];
			byte[] block_b = new byte[4];
			byte[] @out = new byte[32];
			byte[] tmp = new byte[32];
			for (int block = 1; block <= nblocks; block++) {
				// Block count is in big endian
				block_b[0] = (byte)((block >> 24) & 0xFF);
				block_b[1] = (byte)((block >> 16) & 0xFF);
				block_b[2] = (byte)((block >> 8) & 0xFF);
				block_b[3] = (byte)(block & 0xFF);
				sha512.Reset();
				sha512.Update(salt);
				sha512.Update(block_b);
				sha512.Digest(hsalt, 0, hsalt.Length);
				Hash(hpass, hsalt, @out);
				JavaSystem.Arraycopy(@out, 0, tmp, 0, @out.Length);
				for (int round = 1; round < rounds; round++) {
					sha512.Reset();
					sha512.Update(tmp);
					sha512.Digest(hsalt, 0, hsalt.Length);
					Hash(hpass, hsalt, tmp);
					for (int i = 0; i < tmp.Length; i++) {
						@out[i] ^= tmp[i];
					}
				}
				for (int i = 0; i < @out.Length; i++) {
					int idx = i * nblocks + (block - 1);
					if (idx < output.Length) {
						output[idx] = @out[i];
					}
				}
			}
		}
		catch (DigestException e) {
			throw new System.ArgumentException(Throwables.TextOf(e), e);
		}
		catch (NoSuchAlgorithmException e) {
			throw new System.ArgumentException(Throwables.TextOf(e), e);
		}
	}

	/// <summary>
	/// Perform the central password hashing step in the
	/// bcrypt scheme
	/// </summary>
	/// <param name="password">the password to hash</param>
	/// <param name="salt">the binary salt to hash with the password</param>
	/// <param name="log_rounds">
	/// the binary logarithm of the number
	/// of rounds of hashing to apply
	/// </param>
	/// <param name="cdata">the plaintext to encrypt</param>
	/// <returns>an array containing the binary hashed password</returns>
	public virtual byte[] Crypt_raw(byte[] password, byte[] salt, int log_rounds, int[] cdata) {
		int rounds;
		int i;
		int j;
		int clen = cdata.Length;
		byte[] ret;
		if (log_rounds < 4 || log_rounds > 30) {
			throw new System.ArgumentException("Bad number of rounds");
		}
		rounds = 1 << log_rounds;
		if (salt.Length != BcryptSaltLen) {
			throw new System.ArgumentException("Bad salt length");
		}
		Init_key();
		Ekskey(salt, password);
		for (i = 0; i != rounds; i++) {
			Key(password);
			Key(salt);
		}
		for (i = 0; i < 64; i++) {
			for (j = 0; j < (clen >> 1); j++) {
				Encipher(cdata, j << 1);
			}
		}
		ret = new byte[clen * 4];
		for (i = 0, j = 0; i < clen; i++) {
			ret[j++] = (byte)((cdata[i] >> 24) & 0xff);
			ret[j++] = (byte)((cdata[i] >> 16) & 0xff);
			ret[j++] = (byte)((cdata[i] >> 8) & 0xff);
			ret[j++] = (byte)(cdata[i] & 0xff);
		}
		return ret;
	}

	/// <summary>Hash a password using the OpenBSD bcrypt scheme</summary>
	/// <param name="password">the password to hash</param>
	/// <param name="salt">
	/// the salt to hash with (perhaps generated
	/// using BCrypt.gensalt)
	/// </param>
	/// <returns>the hashed password</returns>
	public static string Hashpw(string password, string salt) {
		BCrypt B;
		string real_salt;
		byte[] passwordb;
		byte[] saltb;
		byte[] hashed;
		char minor = unchecked((char)(0));
		int rounds;
		int off = 0;
		StringBuilder rs = new StringBuilder();
		if (salt[0] != '$' || salt[1] != '2') {
			throw new System.ArgumentException("Invalid salt version");
		}
		if (salt[2] == '$') {
			off = 3;
		}
		else {
			minor = salt[2];
			if (minor != 'a' || salt[3] != '$') {
				throw new System.ArgumentException("Invalid salt revision");
			}
			off = 4;
		}
		// Extract number of rounds
		if (salt[off + 2] > '$') {
			throw new System.ArgumentException("Missing salt rounds");
		}
		rounds = Integer.ParseInt(salt.SubstringTo(off, off + 2));
		real_salt = salt.SubstringTo(off + 3, off + 25);
		try {
			passwordb = (password + (minor >= 'a' ? "\u0000" : "")).GetBytes("UTF-8");
		}
		catch (UnsupportedEncodingException uee) {
			throw new AssertionError("UTF-8 is not supported");
		}
		saltb = Decode_base64(real_salt, BcryptSaltLen);
		B = new BCrypt();
		hashed = B.Crypt_raw(passwordb, saltb, rounds, ((int[])bf_crypt_ciphertext.Clone()));
		rs.Append("$2");
		if (minor >= 'a') {
			rs.Append(minor);
		}
		rs.Append("$");
		if (rounds < 10) {
			rs.Append("0");
		}
		if (rounds > 30) {
			throw new System.ArgumentException("rounds exceeds maximum (30)");
		}
		rs.Append(Integer.ToString(rounds));
		rs.Append("$");
		rs.Append(Encode_base64(saltb, saltb.Length));
		rs.Append(Encode_base64(hashed, bf_crypt_ciphertext.Length * 4 - 1));
		return rs.ToString();
	}

	/// <summary>Generate a salt for use with the BCrypt.hashpw() method</summary>
	/// <param name="log_rounds">
	/// the log2 of the number of rounds of
	/// hashing to apply - the work factor therefore increases as
	/// 2**log_rounds.
	/// </param>
	/// <param name="random">an instance of SecureRandom to use</param>
	/// <returns>an encoded salt value</returns>
	public static string Gensalt(int log_rounds, SecureRandom random) {
		StringBuilder rs = new StringBuilder();
		byte[] rnd = new byte[BcryptSaltLen];
		random.NextBytes(rnd);
		rs.Append("$2a$");
		if (log_rounds < 10) {
			rs.Append("0");
		}
		if (log_rounds > 30) {
			throw new System.ArgumentException("log_rounds exceeds maximum (30)");
		}
		rs.Append(Integer.ToString(log_rounds));
		rs.Append("$");
		rs.Append(Encode_base64(rnd, rnd.Length));
		return rs.ToString();
	}

	/// <summary>Generate a salt for use with the BCrypt.hashpw() method</summary>
	/// <param name="log_rounds">
	/// the log2 of the number of rounds of
	/// hashing to apply - the work factor therefore increases as
	/// 2**log_rounds.
	/// </param>
	/// <returns>an encoded salt value</returns>
	public static string Gensalt(int log_rounds) {
		return Gensalt(log_rounds, new SecureRandom());
	}

	/// <summary>
	/// Generate a salt for use with the BCrypt.hashpw() method,
	/// selecting a reasonable default for the number of hashing
	/// rounds to apply
	/// </summary>
	/// <returns>an encoded salt value</returns>
	public static string Gensalt() {
		return Gensalt(GensaltDefaultLog2Rounds);
	}

	/// <summary>
	/// Check that a plaintext password matches a previously hashed
	/// one
	/// </summary>
	/// <param name="plaintext">the plaintext password to verify</param>
	/// <param name="hashed">the previously-hashed password</param>
	/// <returns>true if the passwords match, false otherwise</returns>
	public static bool Checkpw(string plaintext, string hashed) {
		byte[] hashed_bytes;
		byte[] try_bytes;
		string try_pw = Hashpw(plaintext, hashed);
		hashed_bytes = hashed.GetBytes(StandardCharsets.UTF_8);
		try_bytes = try_pw.GetBytes(StandardCharsets.UTF_8);
		if (hashed_bytes.Length != try_bytes.Length) {
			return false;
		}
		byte ret = 0;
		for (int i = 0; i < try_bytes.Length; i++) {
			ret = unchecked((byte)(ret | ((sbyte)hashed_bytes[i] ^ (sbyte)try_bytes[i])));
		}
		return ret == 0;
	}
}
