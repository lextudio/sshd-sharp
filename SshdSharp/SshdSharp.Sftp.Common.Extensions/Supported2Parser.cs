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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * Parses the &quot;supported2&quot; extension as defined in
 * <A HREF="https://datatracker.ietf.org/doc/html/draft-ietf-secsh-filexfer-13#section-5.4">DRAFT 13 section 5.4</A>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class Supported2Parser : AbstractParser<Supported2Parser.Supported2> {
	/*
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 * @see    <A HREF="https://datatracker.ietf.org/doc/html/draft-ietf-secsh-filexfer-13#section-5.4">DRAFT 13 section
	 *         5.4</A>
	 */
	public class Supported2 {
		// CHECKSTYLE:OFF
		public int supportedAttributeMask;

		public int supportedAttributeBits;

		public int supportedOpenFlags;

		public int supportedAccessMask;

		// Actually UINT32
		public long maxReadSize;

		public short supportedOpenBlockVector;

		public short supportedBlock;

		//        uint32 attrib-extension-count
		public Collection<string> attribExtensionNames;

		//        uint32 extension-count
		public Collection<string> extensionNames;

		// CHECKSTYLE:ON
		public Supported2() {
		}

		public override string ToString() {
			return "attrsMask=0x" + Integer.ToHexString(supportedAttributeMask) + ",attrsBits=0x" + Integer.ToHexString(supportedAttributeBits) + ",openFlags=0x" + Integer.ToHexString(supportedOpenFlags) + ",accessMask=0x" + Integer.ToHexString(supportedAccessMask) + ",maxRead=" + maxReadSize + ",openBlock=0x" + Integer.ToHexString(supportedOpenBlockVector & 0xFFFF) + ",block=" + Integer.ToHexString(supportedBlock & 0xFFFF) + ",attribs=" + attribExtensionNames + ",exts=" + extensionNames;
		}
	}

	public static readonly Supported2Parser INSTANCE = new Supported2Parser();

	public Supported2Parser() : base(SftpConstants.EXT_SUPPORTED2) {
	}

	public override Supported2Parser.Supported2 Parse(byte[] input, int offset, int len) {
		return Parse(new ByteArrayBuffer(input, offset, len));
	}

	public virtual Supported2Parser.Supported2 Parse(Buffer buffer) {
		Supported2Parser.Supported2 sup2 = new Supported2Parser.Supported2();
		sup2.supportedAttributeMask = buffer.GetInt();
		sup2.supportedAttributeBits = buffer.GetInt();
		sup2.supportedOpenFlags = buffer.GetInt();
		sup2.supportedAccessMask = buffer.GetInt();
		sup2.maxReadSize = buffer.GetUInt();
		sup2.supportedOpenBlockVector = buffer.GetShort();
		sup2.supportedBlock = buffer.GetShort();
		sup2.attribExtensionNames = buffer.GetStringList(true);
		sup2.extensionNames = buffer.GetStringList(true);
		return sup2;
	}
}
