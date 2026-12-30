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
namespace SshdSharp.Sftp.Common.Extensions;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class VersionsParser : AbstractParser<VersionsParser.Versions> {
	/*
	 * The &quot;versions&quot; extension data as per
	 * <A HREF="http://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-09.txt">DRAFT 09
	 * Section 4.6</A>
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class Versions {
		public const char SEP = ',';

		internal List<string> versions;

		public Versions() : this(null) {
		}

		public Versions(List<string> versions) {
			this.versions = versions;
		}

		public virtual List<string> GetVersions() {
			return versions;
		}

		public virtual void SetVersions(List<string> versions) {
			this.versions = versions;
		}

		public virtual List<int?> ResolveAvailableVersions(int current) {
			List<int?> currentlyAvailable = Collections.SingletonList<int?>(current);
			Collection<string> reported = GetVersions();
			if (GenericUtils.IsEmpty(reported)) {
				return currentlyAvailable;
			}
			Set<int?> available = GenericUtils.AsSortedSet<int?>(currentlyAvailable);
			foreach (string v in reported) {
				/*
				 * According to https://tools.ietf.org/html/draft-ietf-secsh-filexfer-11#section-5.5 versions may
				 * contain not only numbers
				 */
				if (!NumberUtils.IsIntegerNumber(Strings.Chars(v))) {
					continue;
				}
				if (!available.Add(Integer.ValueOf(v))) {
					continue;
					// debug breakpoint
				}
			}
			return (available.Size() == 1) ? currentlyAvailable : new ArrayList<int?>(available);
		}

		public override string ToString() {
			return GenericUtils.Join<string>(GetVersions(), ',');
		}
	}

	public static readonly VersionsParser INSTANCE = new VersionsParser();

	public VersionsParser() : base(SftpConstants.EXT_VERSIONS) {
	}

	public override VersionsParser.Versions Parse(byte[] input, int offset, int len) {
		return Parse(Strings.New(input, offset, len, StandardCharsets.UTF_8));
	}

	public virtual VersionsParser.Versions Parse(string value) {
		string[] comps = GenericUtils.Split(value, VersionsParser.Versions.SEP);
		return new VersionsParser.Versions(GenericUtils.IsEmpty<string>(comps) ? Collections.EmptyList<string>() : Arrays.AsList<string>(comps));
	}
}
