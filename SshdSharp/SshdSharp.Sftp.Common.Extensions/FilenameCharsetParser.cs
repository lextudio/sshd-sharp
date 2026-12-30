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
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * Parses the &quot;filename-charset&quot; extension
 *
 * @see    <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#page-16">DRAFT 13 - page-16</A>
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class FilenameCharsetParser : AbstractParser<FilenameCharsetParser.FilenameCharset> {
	/*
	 * Encapsulates the &quot;filename-charset&quot; extension information
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class FilenameCharset {
		internal string charset;

		public FilenameCharset() : this(null) {
		}

		public FilenameCharset(string charset) {
			this.charset = charset;
		}

		public virtual string GetCharset() {
			return charset;
		}

		public virtual void SetCharset(string charset) {
			this.charset = charset;
		}

		public virtual FilenameCharsetParser.FilenameCharset Clone() {
			try {
				return ((FilenameCharsetParser.FilenameCharset)this.GetType().Cast(MemberwiseClone()));
			}
			catch (System.NotSupportedException e) {
				throw new System.NotSupportedException("Failed to clone " + ToString() + ": " + e.Message, e);
			}
		}

		public override int GetHashCode() {
			return GenericUtils.HashCode(GetCharset(), Boolean.TRUE);
		}

		public override bool Equals(object o) {
			if ((object)o == (object)this) {
				return true;
			}
			if ((o == null) || (o.GetType() != this.GetType())) {
				return false;
			}
			return GenericUtils.SafeCompare(this.GetCharset(), ((FilenameCharsetParser.FilenameCharset)o).GetCharset(), false) == 0;
		}

		public override string ToString() {
			return GetCharset();
		}
	}

	public static readonly FilenameCharsetParser INSTANCE = new FilenameCharsetParser();

	public FilenameCharsetParser() : base(SftpConstants.EXT_FILENAME_CHARSET) {
	}

	public override FilenameCharsetParser.FilenameCharset Parse(byte[] input, int offset, int len) {
		return Parse(Strings.New(input, offset, len, StandardCharsets.UTF_8));
	}

	public virtual FilenameCharsetParser.FilenameCharset Parse(string s) {
		return new FilenameCharsetParser.FilenameCharset(s);
	}
}
