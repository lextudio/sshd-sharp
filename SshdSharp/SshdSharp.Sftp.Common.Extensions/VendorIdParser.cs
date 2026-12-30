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
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class VendorIdParser : AbstractParser<VendorIdParser.VendorId> {
	/*
	 * The &quot;vendor-id&quot; information as per
	 * <A HREF="http://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-09.txt">DRAFT 09 -
	 * section 4.4</A>
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class VendorId {
		// CHECKSTYLE:OFF
		public string vendorName;

		public string productName;

		public string productVersion;

		public long productBuildNumber;

		// CHECKSTYLE:ON
		public VendorId() {
		}

		public override string ToString() {
			return vendorName + "-" + productName + "-" + productVersion + "-" + productBuildNumber;
		}
	}

	public static readonly VendorIdParser INSTANCE = new VendorIdParser();

	public VendorIdParser() : base(SftpConstants.EXT_VENDOR_ID) {
	}

	public override VendorIdParser.VendorId Parse(byte[] input, int offset, int len) {
		return Parse(new ByteArrayBuffer(input, offset, len));
	}

	public virtual VendorIdParser.VendorId Parse(Buffer buffer) {
		VendorIdParser.VendorId id = new VendorIdParser.VendorId();
		id.vendorName = buffer.GetString();
		id.productName = buffer.GetString();
		id.productVersion = buffer.GetString();
		id.productBuildNumber = buffer.GetLong();
		return id;
	}
}
