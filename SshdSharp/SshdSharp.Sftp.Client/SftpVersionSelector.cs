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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using INamedResource = SshdSharp.Common.INamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

[Sharpen.JavaName("SftpVersionSelector")]
public interface ISftpVersionSelector {
	/// <summary>An <see cref="ISftpVersionSelector"/> that returns the current version</summary>
	[Sharpen.JavaName("CURRENT")] public static readonly ISftpVersionSelector.NamedVersionSelector Current = new ISftpVersionSelector.NamedVersionSelector("CURRENT", new SftpVersionSelectorLambda((session, initial, current, available) => current));

	/// <summary>An <see cref="ISftpVersionSelector"/> that returns the maximum available version</summary>
	[Sharpen.JavaName("MAXIMUM")] public static readonly ISftpVersionSelector.NamedVersionSelector Maximum = new ISftpVersionSelector.NamedVersionSelector("MAXIMUM", new SftpVersionSelectorLambda((session, initial, current, available) => GenericUtils.Stream<int?>(available).MapToInt(new ToIntFunctionLambda<int?>((a0_) => a0_.IntValue())).Max().OrElse(current)));

	/// <summary>An <see cref="ISftpVersionSelector"/> that returns the minimum available version</summary>
	[Sharpen.JavaName("MINIMUM")] public static readonly ISftpVersionSelector.NamedVersionSelector Minimum = new ISftpVersionSelector.NamedVersionSelector("MINIMUM", new SftpVersionSelectorLambda((session, initial, current, available) => GenericUtils.Stream<int?>(available).MapToInt(new ToIntFunctionLambda<int?>((a0_) => a0_.IntValue())).Min().OrElse(current)));

	/// <param name="session">The <see cref="IClientSession"/> through which the SFTP connection is made</param>
	/// <param name="initial">
	/// If <c>true</c> then this is the initial version sent via <c>SSH_FXP_INIT</c> otherwise it is
	///                   a re-negotiation.
	/// </param>
	/// <param name="current">The current version negotiated with the server</param>
	/// <param name="available">Extra versions available - may be empty and/or contain only the current one</param>
	/// <returns>The new requested version - if same as current, then nothing is done</returns>
	int SelectVersion(IClientSession session, bool initial, int current, List<int?> available);

	/// <summary>
	/// Creates a selector the always returns the requested (fixed version) regardless of what the current or reported
	/// available versions are. If the requested version is not reported as available then an exception will be
	/// eventually thrown by the client during re-negotiation phase.
	/// </summary>
	/// <param name="version">The requested version</param>
	/// <returns>The <see cref="ISftpVersionSelector.NamedVersionSelector"/> wrapping the requested version</returns>
	public static ISftpVersionSelector.NamedVersionSelector FixedVersionSelector(int version) {
		return new ISftpVersionSelector.NamedVersionSelector(Integer.ToString(version), new SftpVersionSelectorLambda((session, initial, current, available) => version));
	}

	/// <summary>
	/// Selects a version in order of preference - if none of the preferred versions is listed as available then an
	/// exception is thrown when the <see cref="ISftpVersionSelector.SelectVersion"/> method
	/// is invoked
	/// </summary>
	/// <param name="preferred">
	/// The preferred versions in decreasing order of preference (i.e., most preferred is 1st) - may
	///                   not be <c>null</c>/empty
	/// </param>
	/// <returns>
	/// A <see cref="ISftpVersionSelector.NamedVersionSelector"/> that attempts to select the most preferred version that is also
	///                   listed as available.
	/// </returns>
	public static ISftpVersionSelector.NamedVersionSelector PreferredVersionSelector(params int[] preferred) {
		return ISftpVersionSelector.PreferredVersionSelector(NumberUtils.AsList(preferred));
	}

	/// <summary>
	/// Selects a version in order of preference - if none of the preferred versions is listed as available then an
	/// exception is thrown when the <see cref="ISftpVersionSelector.SelectVersion"/> method
	/// is invoked
	/// </summary>
	/// <param name="preferred">The preferred versions in decreasing order of preference (i.e., most preferred is 1st)</param>
	/// <returns>
	/// A <see cref="ISftpVersionSelector.NamedVersionSelector"/> that attempts to select the most preferred version that is also
	///                   listed as available.
	/// </returns>
	public static ISftpVersionSelector.NamedVersionSelector PreferredVersionSelector(Iterable<int?> preferred) {
		ValidateUtils.CheckNotNullAndNotEmpty<int?, Collection<int?>>((Collection<int?>)(object)preferred, "Empty preferred versions");
		return new ISftpVersionSelector.NamedVersionSelector(GenericUtils.Join<int?>(preferred, ','), new SftpVersionSelectorLambda((session, initial, current, available) => StreamSupport.Stream<int?>(preferred.Spliterator(), false).MapToInt(new ToIntFunctionLambda<int?>((a0_) => Number.IntValue(a0_))).Filter(new IntPredicateLambda((v) => (v == current) || available.Contains(v))).FindFirst().OrElseThrow<System.InvalidOperationException>(new SupplierLambda<System.InvalidOperationException>(() => new System.InvalidOperationException("Preferred versions (" + preferred + ") not available: " + available)))));
	}

	/// <summary>
	/// Parses the input string to see if it matches one of the &quot;known&quot; selectors names (case insensitive). If
	/// not, then checks if it is a single number and uses it as a <see cref="ISftpVersionSelector.FixedVersionSelector">fixed</see> version.
	/// Otherwise, assumes a comma separated list of versions in preferred order.
	/// </summary>
	/// <param name="selector">
	/// The selector value - if <c>null</c>/empty then returns <see cref="ISftpVersionSelector.Current"/>
	/// </param>
	/// <returns>Parsed <see cref="ISftpVersionSelector.NamedVersionSelector"/></returns>
	public static ISftpVersionSelector.NamedVersionSelector ResolveVersionSelector(string selector) {
		if (GenericUtils.IsEmpty(Strings.Chars(selector))) {
			return ISftpVersionSelector.Current;
		}
		else if (selector.EqualsIgnoreCase(ISftpVersionSelector.Current.Name)) {
			return ISftpVersionSelector.Current;
		}
		else if (selector.EqualsIgnoreCase(ISftpVersionSelector.Minimum.Name)) {
			return ISftpVersionSelector.Minimum;
		}
		else if (selector.EqualsIgnoreCase(ISftpVersionSelector.Maximum.Name)) {
			return ISftpVersionSelector.Maximum;
		}
		else if (NumberUtils.IsIntegerNumber(Strings.Chars(selector))) {
			return ISftpVersionSelector.FixedVersionSelector(Integer.ParseInt(selector));
		}
		else {
			string[] preferred = GenericUtils.Split(selector, ',');
			int[] prefs = Stream.Of<string>(preferred).MapToInt(new ToIntFunctionLambda<string>((a0_) => Integer.ParseInt(a0_))).ToArray();
			return ISftpVersionSelector.PreferredVersionSelector(prefs);
		}
	}

	/// <summary>
	/// Wraps a <see cref="ISftpVersionSelector"/> and assigns it a name. Note: <see cref="ISftpVersionSelector.NamedVersionSelector"/> are
	/// considered equal if they are assigned the same name - case insensitive
	/// </summary>
	public class NamedVersionSelector : ISftpVersionSelector, INamedResource {
		protected internal readonly ISftpVersionSelector selector;

		internal readonly string name;

		public NamedVersionSelector(string name, ISftpVersionSelector selector) {
			this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name provided");
			this.selector = Objects.RequireNonNull<ISftpVersionSelector>(selector, "No delegate selector provided");
		}

		public virtual int SelectVersion(IClientSession session, bool initial, int current, List<int?> available) {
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
			return INamedResource.SafeCompareByName(this, (ISftpVersionSelector.NamedVersionSelector)obj, false) == 0;
		}

		public override string ToString() {
			return Name;
		}
	}
}

public sealed class SftpVersionSelectorLambda(System.Func<IClientSession, bool, int, List<int?>, int> body) : ISftpVersionSelector {
	public int SelectVersion(IClientSession a0, bool a1, int a2, List<int?> a3) {
		return body(a0, a1, a2, a3);
	}
}
