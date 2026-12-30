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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class NewlineParser : AbstractParser<NewlineParser.Newline> {
	/*
	 * The &quot;newline&quot; extension information as per
	 * <A HREF="http://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-09.txt">DRAFT 09
	 * Section 4.3</A>
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class Newline {
		internal string newline;

		public Newline() : this(null) {
		}

		public Newline(string newline) {
			this.newline = newline;
		}

		public virtual string GetNewline() {
			return newline;
		}

		public virtual void SetNewline(string newline) {
			this.newline = newline;
		}

		public override int GetHashCode() {
			return Objects.HashCode(GetNewline());
		}

		public override bool Equals(object obj) {
			if (obj == null) {
				return false;
			}
			if ((object)obj == (object)this) {
				return true;
			}
			if (obj.GetType() != this.GetType()) {
				return false;
			}
			return Objects.Equals(((NewlineParser.Newline)obj).GetNewline(), GetNewline());
		}

		public virtual NewlineParser.Newline Clone() {
			try {
				return ((NewlineParser.Newline)this.GetType().Cast(MemberwiseClone()));
			}
			catch (System.NotSupportedException e) {
				throw new System.NotSupportedException("Failed to clone " + ToString() + ": " + e.Message, e);
			}
		}

		public override string ToString() {
			string nl = GetNewline();
			if (GenericUtils.IsEmpty(Strings.Chars(nl))) {
				return nl;
			}
			else {
				return BufferUtils.ToHex(':', nl.GetBytes(StandardCharsets.UTF_8));
			}
		}
	}

	public static readonly NewlineParser INSTANCE = new NewlineParser();

	public NewlineParser() : base(SftpConstants.EXT_NEWLINE) {
	}

	public override NewlineParser.Newline Parse(byte[] input, int offset, int len) {
		return Parse(Strings.New(input, offset, len, StandardCharsets.UTF_8));
	}

	public virtual NewlineParser.Newline Parse(string value) {
		return new NewlineParser.Newline(value);
	}
}
