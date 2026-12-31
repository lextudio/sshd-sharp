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

/// <summary>
/// Parses the &quot;supported&quot; extension as defined in
/// DRAFT 05 - section 4.4
/// </summary>
public class SupportedParser : AbstractParser<SupportedParser.Supported> {
	public class Supported {
		// CHECKSTYLE:OFF
		public int supportedAttributeMask;

		public int supportedAttributeBits;

		public int supportedOpenFlags;

		public int supportedAccessMask;

		// Actually UINT32
		public long maxReadSize;

		public Collection<string> extensionNames;

		// CHECKSTYLE:ON
		public Supported() {
		}

		public override string ToString() {
			return "attrsMask=0x" + Integer.ToHexString(supportedAttributeMask) + ",attrsBits=0x" + Integer.ToHexString(supportedAttributeBits) + ",openFlags=0x" + Integer.ToHexString(supportedOpenFlags) + ",accessMask=0x" + Integer.ToHexString(supportedAccessMask) + ",maxReadSize=" + maxReadSize + ",extensions=" + extensionNames;
		}
	}

	[Sharpen.JavaName("INSTANCE")] public static readonly SupportedParser Instance = new SupportedParser();

	public SupportedParser() : base(SftpConstants.ExtSupported) {
	}

	public override SupportedParser.Supported Parse(byte[] input, int offset, int len) {
		return Parse(new ByteArrayBuffer(input, offset, len));
	}

	public virtual SupportedParser.Supported Parse(Buffer buffer) {
		SupportedParser.Supported sup = new SupportedParser.Supported();
		sup.supportedAttributeMask = buffer.GetInt();
		sup.supportedAttributeBits = buffer.GetInt();
		sup.supportedOpenFlags = buffer.GetInt();
		sup.supportedAccessMask = buffer.GetInt();
		sup.maxReadSize = buffer.GetUInt();
		sup.extensionNames = buffer.GetStringList(false);
		return sup;
	}
}
