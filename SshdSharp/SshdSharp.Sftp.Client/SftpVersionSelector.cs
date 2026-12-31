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
namespace SshdSharp.Sftp.Client;

using Sharpen;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public interface SftpVersionSelector {
	/// <summary>An <see cref="SftpVersionSelector"/> that returns the current version</summary>
	[Sharpen.JavaName("CURRENT")] public static readonly SftpVersionSelector.NamedVersionSelector Current = new SftpVersionSelector.NamedVersionSelector("CURRENT", new SftpVersionSelectorLambda((session, initial, current, available) => current));

	/// <summary>An <see cref="SftpVersionSelector"/> that returns the maximum available version</summary>
	[Sharpen.JavaName("MAXIMUM")] public static readonly SftpVersionSelector.NamedVersionSelector Maximum = new SftpVersionSelector.NamedVersionSelector("MAXIMUM", new SftpVersionSelectorLambda((session, initial, current, available) => GenericUtils.Stream<int?>(available).MapToInt(new ToIntFunctionLambda<int?>((a0_) => a0_.IntValue())).Max().OrElse(current)));

	/// <summary>An <see cref="SftpVersionSelector"/> that returns the minimum available version</summary>
	[Sharpen.JavaName("MINIMUM")] public static readonly SftpVersionSelector.NamedVersionSelector Minimum = new SftpVersionSelector.NamedVersionSelector("MINIMUM", new SftpVersionSelectorLambda((session, initial, current, available) => GenericUtils.Stream<int?>(available).MapToInt(new ToIntFunctionLambda<int?>((a0_) => a0_.IntValue())).Min().OrElse(current)));

	/// <param name="session">The <see cref="ClientSession"/> through which the SFTP connection is made</param>
	/// <param name="initial">
	/// If <c>true</c> then this is the initial version sent via <c>SSH_FXP_INIT</c> otherwise it is
	///                   a re-negotiation.
	/// </param>
	/// <param name="current">The current version negotiated with the server</param>
	/// <param name="available">Extra versions available - may be empty and/or contain only the current one</param>
	/// <returns>The new requested version - if same as current, then nothing is done</returns>
	int SelectVersion(ClientSession session, bool initial, int current, List<int?> available);

	/// <summary>
	/// Creates a selector the always returns the requested (fixed version) regardless of what the current or reported
	/// available versions are. If the requested version is not reported as available then an exception will be
	/// eventually thrown by the client during re-negotiation phase.
	/// </summary>
	/// <param name="version">The requested version</param>
	/// <returns>The <see cref="SftpVersionSelector.NamedVersionSelector"/> wrapping the requested version</returns>
	public static SftpVersionSelector.NamedVersionSelector FixedVersionSelector(int version) {
		return new SftpVersionSelector.NamedVersionSelector(Integer.ToString(version), new SftpVersionSelectorLambda((session, initial, current, available) => version));
	}

	/// <summary>
	/// Selects a version in order of preference - if none of the preferred versions is listed as available then an
	/// exception is thrown when the <see cref="SftpVersionSelector.SelectVersion"/> method
	/// is invoked
	/// </summary>
	/// <param name="preferred">
	/// The preferred versions in decreasing order of preference (i.e., most preferred is 1st) - may
	///                   not be <c>null</c>/empty
	/// </param>
	/// <returns>
	/// A <see cref="SftpVersionSelector.NamedVersionSelector"/> that attempts to select the most preferred version that is also
	///                   listed as available.
	/// </returns>
	public static SftpVersionSelector.NamedVersionSelector PreferredVersionSelector(params int[] preferred) {
		return SftpVersionSelector.PreferredVersionSelector(NumberUtils.AsList(preferred));
	}

	/// <summary>
	/// Selects a version in order of preference - if none of the preferred versions is listed as available then an
	/// exception is thrown when the <see cref="SftpVersionSelector.SelectVersion"/> method
	/// is invoked
	/// </summary>
	/// <param name="preferred">The preferred versions in decreasing order of preference (i.e., most preferred is 1st)</param>
	/// <returns>
	/// A <see cref="SftpVersionSelector.NamedVersionSelector"/> that attempts to select the most preferred version that is also
	///                   listed as available.
	/// </returns>
	public static SftpVersionSelector.NamedVersionSelector PreferredVersionSelector(Iterable<int?> preferred) {
		ValidateUtils.CheckNotNullAndNotEmpty<int?, Collection<int?>>((Collection<int?>)(object)preferred, "Empty preferred versions");
		return new SftpVersionSelector.NamedVersionSelector(GenericUtils.Join<int?>(preferred, ','), new SftpVersionSelectorLambda((session, initial, current, available) => StreamSupport.Stream<int?>(preferred.Spliterator(), false).MapToInt(new ToIntFunctionLambda<int?>((a0_) => Number.IntValue(a0_))).Filter(new IntPredicateLambda((v) => (v == current) || available.Contains(v))).FindFirst().OrElseThrow<System.InvalidOperationException>(new SupplierLambda<System.InvalidOperationException>(() => new System.InvalidOperationException("Preferred versions (" + preferred + ") not available: " + available)))));
	}

	/// <summary>
	/// Parses the input string to see if it matches one of the &quot;known&quot; selectors names (case insensitive). If
	/// not, then checks if it is a single number and uses it as a <see cref="SftpVersionSelector.FixedVersionSelector">fixed</see> version.
	/// Otherwise, assumes a comma separated list of versions in preferred order.
	/// </summary>
	/// <param name="selector">
	/// The selector value - if <c>null</c>/empty then returns <see cref="SftpVersionSelector.Current"/>
	/// </param>
	/// <returns>Parsed <see cref="SftpVersionSelector.NamedVersionSelector"/></returns>
	public static SftpVersionSelector.NamedVersionSelector ResolveVersionSelector(string selector) {
		if (GenericUtils.IsEmpty(Strings.Chars(selector))) {
			return SftpVersionSelector.Current;
		}
		else if (selector.EqualsIgnoreCase(SftpVersionSelector.Current.Name)) {
			return SftpVersionSelector.Current;
		}
		else if (selector.EqualsIgnoreCase(SftpVersionSelector.Minimum.Name)) {
			return SftpVersionSelector.Minimum;
		}
		else if (selector.EqualsIgnoreCase(SftpVersionSelector.Maximum.Name)) {
			return SftpVersionSelector.Maximum;
		}
		else if (NumberUtils.IsIntegerNumber(Strings.Chars(selector))) {
			return SftpVersionSelector.FixedVersionSelector(Integer.ParseInt(selector));
		}
		else {
			string[] preferred = GenericUtils.Split(selector, ',');
			int[] prefs = Stream.Of<string>(preferred).MapToInt(new ToIntFunctionLambda<string>((a0_) => Integer.ParseInt(a0_))).ToArray();
			return SftpVersionSelector.PreferredVersionSelector(prefs);
		}
	}

	/// <summary>
	/// Wraps a <see cref="SftpVersionSelector"/> and assigns it a name. Note: <see cref="SftpVersionSelector.NamedVersionSelector"/> are
	/// considered equal if they are assigned the same name - case insensitive
	/// </summary>
	public class NamedVersionSelector : SftpVersionSelector, NamedResource {
		protected internal readonly SftpVersionSelector selector;

		internal readonly string name;

		public NamedVersionSelector(string name, SftpVersionSelector selector) {
			this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name provided");
			this.selector = Objects.RequireNonNull<SftpVersionSelector>(selector, "No delegate selector provided");
		}

		public virtual int SelectVersion(ClientSession session, bool initial, int current, List<int?> available) {
			return selector.SelectVersion(session, initial, current, available);
		}

		public virtual string Name => name;

		public override int GetHashCode() {
			return GenericUtils.HashCode(Name, Boolean.TRUE);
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
			return NamedResource.SafeCompareByName(this, (SftpVersionSelector.NamedVersionSelector)obj, false) == 0;
		}

		public override string ToString() {
			return Name;
		}
	}
}

public sealed class SftpVersionSelectorLambda(System.Func<ClientSession, bool, int, List<int?>, int> body) : SftpVersionSelector {
	public int SelectVersion(ClientSession a0, bool a1, int a2, List<int?> a3) {
		return body(a0, a1, a2, a3);
	}
}
