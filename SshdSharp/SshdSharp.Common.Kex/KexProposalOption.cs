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
namespace SshdSharp.Common.Kex;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

public class KexProposalOption : Sharpen.Enum {
	[Sharpen.JavaName("ALGORITHMS")] public static readonly KexProposalOption Algorithms = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalKexAlgs, "kex algorithms").Init("ALGORITHMS", 0);

	[Sharpen.JavaName("SERVERKEYS")] public static readonly KexProposalOption Serverkeys = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalServerHostKeyAlgs, "server host key algorithms").Init("SERVERKEYS", 1);

	[Sharpen.JavaName("C2SENC")] public static readonly KexProposalOption C2senc = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalEncAlgsCtos, "encryption algorithms (client to server)").Init("C2SENC", 2);

	[Sharpen.JavaName("S2CENC")] public static readonly KexProposalOption S2cenc = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalEncAlgsStoc, "encryption algorithms (server to client)").Init("S2CENC", 3);

	[Sharpen.JavaName("C2SMAC")] public static readonly KexProposalOption C2smac = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalMacAlgsCtos, "mac algorithms (client to server)").Init("C2SMAC", 4);

	[Sharpen.JavaName("S2CMAC")] public static readonly KexProposalOption S2cmac = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalMacAlgsStoc, "mac algorithms (server to client)").Init("S2CMAC", 5);

	[Sharpen.JavaName("C2SCOMP")] public static readonly KexProposalOption C2scomp = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalCompAlgsCtos, "compression algorithms (client to server)").Init("C2SCOMP", 6);

	[Sharpen.JavaName("S2CCOMP")] public static readonly KexProposalOption S2ccomp = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalCompAlgsStoc, "compression algorithms (server to client)").Init("S2CCOMP", 7);

	[Sharpen.JavaName("C2SLANG")] public static readonly KexProposalOption C2slang = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalLangCtos, "languages (client to server)").Init("C2SLANG", 8);

	[Sharpen.JavaName("S2CLANG")] public static readonly KexProposalOption S2clang = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.ProposalLangStoc, "languages (server to client)").Init("S2CLANG", 9);

	private static readonly KexProposalOption[] values_ = { Algorithms, Serverkeys, C2senc, S2cenc, C2smac, S2cmac, C2scomp, S2ccomp, C2slang, S2clang };

	public static KexProposalOption[] Values() {
		return (KexProposalOption[])values_.Clone();
	}

	public static KexProposalOption ValueOf(string name) {
		return (KexProposalOption)Sharpen.Enum.ValueOf(typeof(KexProposalOption), name);
	}

	[Sharpen.JavaName("CIPHER_PROPOSALS")] public static readonly Set<KexProposalOption> CipherProposals = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2senc, S2cenc));

	[Sharpen.JavaName("MAC_PROPOSALS")] public static readonly Set<KexProposalOption> MacProposals = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2smac, S2cmac));

	[Sharpen.JavaName("COMPRESSION_PROPOSALS")] public static readonly Set<KexProposalOption> CompressionProposals = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2scomp, S2ccomp));

	[Sharpen.JavaName("LANGUAGE_PROPOSALS")] public static readonly Set<KexProposalOption> LanguageProposals = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2slang, S2clang));

	[Sharpen.JavaName("FIRST_KEX_PACKET_GUESS_MATCHES")] public static readonly Set<KexProposalOption> FirstKexPacketGuessMatches = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(Algorithms, Serverkeys));

	/// <summary>Compares values according to <see cref="KexProposalOption.ProposalIndex"/></summary>
	[Sharpen.JavaName("BY_PROPOSAL_INDEX")] public static readonly Comparator<KexProposalOption> ByProposalIndex = Comparator.ComparingInt<KexProposalOption>(new ToIntFunctionLambda<KexProposalOption>((a0_) => a0_.ProposalIndex));

	/// <summary>
	/// A <c>List</c> of all the options sorted according to <see cref="KexProposalOption.ProposalIndex"/>
	/// </summary>
	/// <seealso cref="KexProposalOption.ByProposalIndex"/>
	public static readonly List<KexProposalOption> VALUES = Collections.UnmodifiableList<KexProposalOption>(((Collection<KexProposalOption>)EnumSet.AllOf<KexProposalOption>(typeof(KexProposalOption))).Stream().Sorted(ByProposalIndex).Collect<List<KexProposalOption>, object>(Collectors.ToList<KexProposalOption>()));

	[Sharpen.JavaName("PROPOSAL_MAX")] public static readonly int ProposalMax = VALUES.Size();

	private readonly int proposalIndex;

	private readonly string description;

	internal KexProposalOption(int index, string desc) {
		proposalIndex = index;
		description = desc;
	}

	/// <summary>The proposal option location in the KEX array</summary>
	/// <value>The proposal option location in the KEX array</value>
	public int ProposalIndex => proposalIndex;

	/// <summary>User-friendly name for the KEX negotiation item</summary>
	/// <value>User-friendly name for the KEX negotiation item</value>
	public string Description => description;

	/// <param name="n">The option name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <c>KexProposalOption.name()</c> - case insensitive or <c>null</c> if no match
	///           found
	/// </returns>
	public static KexProposalOption FromName(string n) {
		if (GenericUtils.IsEmpty(Strings.Chars(n))) {
			return null;
		}
		foreach (KexProposalOption o in VALUES) {
			if (n.EqualsIgnoreCase(o.Name())) {
				return o;
			}
		}
		return null;
	}

	public static KexProposalOption FromProposalIndex(int index) {
		if ((index < 0) || (index >= VALUES.Size())) {
			return null;
		}
		else {
			return VALUES.Get(index);
		}
	}

	public sealed class Constants {
		[Sharpen.JavaName("PROPOSAL_KEX_ALGS")] public const int ProposalKexAlgs = 0;

		[Sharpen.JavaName("PROPOSAL_SERVER_HOST_KEY_ALGS")] public const int ProposalServerHostKeyAlgs = 1;

		[Sharpen.JavaName("PROPOSAL_ENC_ALGS_CTOS")] public const int ProposalEncAlgsCtos = 2;

		[Sharpen.JavaName("PROPOSAL_ENC_ALGS_STOC")] public const int ProposalEncAlgsStoc = 3;

		[Sharpen.JavaName("PROPOSAL_MAC_ALGS_CTOS")] public const int ProposalMacAlgsCtos = 4;

		[Sharpen.JavaName("PROPOSAL_MAC_ALGS_STOC")] public const int ProposalMacAlgsStoc = 5;

		[Sharpen.JavaName("PROPOSAL_COMP_ALGS_CTOS")] public const int ProposalCompAlgsCtos = 6;

		[Sharpen.JavaName("PROPOSAL_COMP_ALGS_STOC")] public const int ProposalCompAlgsStoc = 7;

		[Sharpen.JavaName("PROPOSAL_LANG_CTOS")] public const int ProposalLangCtos = 8;

		[Sharpen.JavaName("PROPOSAL_LANG_STOC")] public const int ProposalLangStoc = 9;

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
