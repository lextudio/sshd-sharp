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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SftpVersionSelector {
	/*
	 * An {@link SftpVersionSelector} that returns the current version
	 */
	public static readonly SftpVersionSelector.NamedVersionSelector CURRENT = new SftpVersionSelector.NamedVersionSelector("CURRENT", new SftpVersionSelectorLambda((session, initial, current, available) => current));

	/*
	 * An {@link SftpVersionSelector} that returns the maximum available version
	 */
	public static readonly SftpVersionSelector.NamedVersionSelector MAXIMUM = new SftpVersionSelector.NamedVersionSelector("MAXIMUM", new SftpVersionSelectorLambda((session, initial, current, available) => GenericUtils.Stream<int?>(available).MapToInt(new ToIntFunctionLambda<int?>((a0_) => a0_.IntValue())).Max().OrElse(current)));

	/*
	 * An {@link SftpVersionSelector} that returns the minimum available version
	 */
	public static readonly SftpVersionSelector.NamedVersionSelector MINIMUM = new SftpVersionSelector.NamedVersionSelector("MINIMUM", new SftpVersionSelectorLambda((session, initial, current, available) => GenericUtils.Stream<int?>(available).MapToInt(new ToIntFunctionLambda<int?>((a0_) => a0_.IntValue())).Min().OrElse(current)));

	/*
	 * @param  session   The {@link ClientSession} through which the SFTP connection is made
	 * @param  initial   If {@code true} then this is the initial version sent via {@code SSH_FXP_INIT} otherwise it is
	 *                   a re-negotiation.
	 * @param  current   The current version negotiated with the server
	 * @param  available Extra versions available - may be empty and/or contain only the current one
	 * @return           The new requested version - if same as current, then nothing is done
	 */
	int SelectVersion(ClientSession session, bool initial, int current, List<int?> available);

	/*
	 * Creates a selector the always returns the requested (fixed version) regardless of what the current or reported
	 * available versions are. If the requested version is not reported as available then an exception will be
	 * eventually thrown by the client during re-negotiation phase.
	 *
	 * @param  version The requested version
	 * @return         The {@link NamedVersionSelector} wrapping the requested version
	 */
	public static SftpVersionSelector.NamedVersionSelector FixedVersionSelector(int version) {
		return new SftpVersionSelector.NamedVersionSelector(Integer.ToString(version), new SftpVersionSelectorLambda((session, initial, current, available) => version));
	}

	/*
	 * Selects a version in order of preference - if none of the preferred versions is listed as available then an
	 * exception is thrown when the {@link SftpVersionSelector#selectVersion(ClientSession, boolean, int, List)} method
	 * is invoked
	 *
	 * @param  preferred The preferred versions in decreasing order of preference (i.e., most preferred is 1st) - may
	 *                   not be {@code null}/empty
	 * @return           A {@link NamedVersionSelector} that attempts to select the most preferred version that is also
	 *                   listed as available.
	 */
	public static SftpVersionSelector.NamedVersionSelector PreferredVersionSelector(params int[] preferred) {
		return SftpVersionSelector.PreferredVersionSelector(NumberUtils.AsList(preferred));
	}

	/*
	 * Selects a version in order of preference - if none of the preferred versions is listed as available then an
	 * exception is thrown when the {@link SftpVersionSelector#selectVersion(ClientSession, boolean, int, List)} method
	 * is invoked
	 *
	 * @param  preferred The preferred versions in decreasing order of preference (i.e., most preferred is 1st)
	 * @return           A {@link NamedVersionSelector} that attempts to select the most preferred version that is also
	 *                   listed as available.
	 */
	public static SftpVersionSelector.NamedVersionSelector PreferredVersionSelector(Iterable<int?> preferred) {
		ValidateUtils.CheckNotNullAndNotEmpty<object, Collection<object>>((Collection<object>)(object)preferred, "Empty preferred versions");
		return new SftpVersionSelector.NamedVersionSelector(GenericUtils.Join<int?>(preferred, ','), new SftpVersionSelectorLambda((session, initial, current, available) => StreamSupport.Stream<int?>(preferred.Spliterator(), false).MapToInt(new ToIntFunctionLambda<int?>((a0_) => Number.IntValue(a0_))).Filter(new IntPredicateLambda((v) => (v == current) || available.Contains(v))).FindFirst().OrElseThrow<System.InvalidOperationException>(new SupplierLambda<System.InvalidOperationException>(() => new System.InvalidOperationException("Preferred versions (" + preferred + ") not available: " + available)))));
	}

	/*
	 * Parses the input string to see if it matches one of the &quot;known&quot; selectors names (case insensitive). If
	 * not, then checks if it is a single number and uses it as a {@link #fixedVersionSelector(int) fixed} version.
	 * Otherwise, assumes a comma separated list of versions in preferred order.
	 *
	 * @param  selector The selector value - if {@code null}/empty then returns {@link #CURRENT}
	 * @return          Parsed {@link NamedVersionSelector}
	 */
	public static SftpVersionSelector.NamedVersionSelector ResolveVersionSelector(string selector) {
		if (GenericUtils.IsEmpty(Strings.Chars(selector))) {
			return SftpVersionSelector.CURRENT;
		}
		else if (selector.EqualsIgnoreCase(SftpVersionSelector.CURRENT.GetName())) {
			return SftpVersionSelector.CURRENT;
		}
		else if (selector.EqualsIgnoreCase(SftpVersionSelector.MINIMUM.GetName())) {
			return SftpVersionSelector.MINIMUM;
		}
		else if (selector.EqualsIgnoreCase(SftpVersionSelector.MAXIMUM.GetName())) {
			return SftpVersionSelector.MAXIMUM;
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

	/*
	 * Wraps a {@link SftpVersionSelector} and assigns it a name. <B>Note:</B> {@link NamedVersionSelector} are
	 * considered equal if they are assigned the same name - case <U>insensitive</U>
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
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

		public virtual string GetName() {
			return name;
		}

		public override int GetHashCode() {
			return GenericUtils.HashCode(GetName(), Boolean.TRUE);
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
			return GetName();
		}
	}
}

public sealed class SftpVersionSelectorLambda(System.Func<ClientSession, bool, int, List<int?>, int> body) : SftpVersionSelector {
	public int SelectVersion(ClientSession a0, bool a1, int a2, List<int?> a3) {
		return body(a0, a1, a2, a3);
	}
}
