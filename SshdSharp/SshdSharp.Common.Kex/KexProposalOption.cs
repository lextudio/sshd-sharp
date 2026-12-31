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
	public static readonly KexProposalOption ALGORITHMS = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_KEX_ALGS, "kex algorithms").Init("ALGORITHMS", 0);

	public static readonly KexProposalOption SERVERKEYS = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_SERVER_HOST_KEY_ALGS, "server host key algorithms").Init("SERVERKEYS", 1);

	public static readonly KexProposalOption C2SENC = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_ENC_ALGS_CTOS, "encryption algorithms (client to server)").Init("C2SENC", 2);

	public static readonly KexProposalOption S2CENC = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_ENC_ALGS_STOC, "encryption algorithms (server to client)").Init("S2CENC", 3);

	public static readonly KexProposalOption C2SMAC = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_MAC_ALGS_CTOS, "mac algorithms (client to server)").Init("C2SMAC", 4);

	public static readonly KexProposalOption S2CMAC = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_MAC_ALGS_STOC, "mac algorithms (server to client)").Init("S2CMAC", 5);

	public static readonly KexProposalOption C2SCOMP = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_COMP_ALGS_CTOS, "compression algorithms (client to server)").Init("C2SCOMP", 6);

	public static readonly KexProposalOption S2CCOMP = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_COMP_ALGS_STOC, "compression algorithms (server to client)").Init("S2CCOMP", 7);

	public static readonly KexProposalOption C2SLANG = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_LANG_CTOS, "languages (client to server)").Init("C2SLANG", 8);

	public static readonly KexProposalOption S2CLANG = (KexProposalOption)new KexProposalOption(KexProposalOption.Constants.PROPOSAL_LANG_STOC, "languages (server to client)").Init("S2CLANG", 9);

	private static readonly KexProposalOption[] values_ = { ALGORITHMS, SERVERKEYS, C2SENC, S2CENC, C2SMAC, S2CMAC, C2SCOMP, S2CCOMP, C2SLANG, S2CLANG };

	public static KexProposalOption[] Values() {
		return (KexProposalOption[])values_.Clone();
	}

	public static KexProposalOption ValueOf(string name) {
		return (KexProposalOption)Sharpen.Enum.ValueOf(typeof(KexProposalOption), name);
	}

	public static readonly Set<KexProposalOption> CIPHER_PROPOSALS = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2SENC, S2CENC));

	public static readonly Set<KexProposalOption> MAC_PROPOSALS = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2SMAC, S2CMAC));

	public static readonly Set<KexProposalOption> COMPRESSION_PROPOSALS = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2SCOMP, S2CCOMP));

	public static readonly Set<KexProposalOption> LANGUAGE_PROPOSALS = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(C2SLANG, S2CLANG));

	public static readonly Set<KexProposalOption> FIRST_KEX_PACKET_GUESS_MATCHES = Collections.UnmodifiableSet<KexProposalOption>(EnumSet.Of<KexProposalOption>(ALGORITHMS, SERVERKEYS));

	/// <summary>Compares values according to <see cref="KexProposalOption.ProposalIndex"/></summary>
	public static readonly Comparator<KexProposalOption> BY_PROPOSAL_INDEX = Comparator.ComparingInt<KexProposalOption>(new ToIntFunctionLambda<KexProposalOption>((a0_) => a0_.ProposalIndex));

	/// <summary>
	/// A <c>List</c> of all the options sorted according to <see cref="KexProposalOption.ProposalIndex"/>
	/// </summary>
	/// <seealso cref="KexProposalOption.BY_PROPOSAL_INDEX"/>
	public static readonly List<KexProposalOption> VALUES = Collections.UnmodifiableList<KexProposalOption>(((Collection<KexProposalOption>)EnumSet.AllOf<KexProposalOption>(typeof(KexProposalOption))).Stream().Sorted(BY_PROPOSAL_INDEX).Collect<List<KexProposalOption>, object>(Collectors.ToList<KexProposalOption>()));

	public static readonly int PROPOSAL_MAX = VALUES.Size();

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
		public const int PROPOSAL_KEX_ALGS = 0;

		public const int PROPOSAL_SERVER_HOST_KEY_ALGS = 1;

		public const int PROPOSAL_ENC_ALGS_CTOS = 2;

		public const int PROPOSAL_ENC_ALGS_STOC = 3;

		public const int PROPOSAL_MAC_ALGS_CTOS = 4;

		public const int PROPOSAL_MAC_ALGS_STOC = 5;

		public const int PROPOSAL_COMP_ALGS_CTOS = 6;

		public const int PROPOSAL_COMP_ALGS_STOC = 7;

		public const int PROPOSAL_LANG_CTOS = 8;

		public const int PROPOSAL_LANG_STOC = 9;

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
