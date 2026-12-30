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
namespace SshdSharp.Common.Kex.Extension.Parser;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://tools.ietf.org/html/rfc8308#section-3.2">RFC-8308 - section 3.2</A>
 */
public class DelayCompression : AbstractKexExtensionParser<DelayedCompressionAlgorithms> {
	public const string NAME = "delay-compression";

	public static readonly DelayCompression INSTANCE = new DelayCompression();

	public DelayCompression() : base(NAME) {
	}

	public override DelayedCompressionAlgorithms ParseExtension(Buffer buffer) {
		DelayedCompressionAlgorithms algos = new DelayedCompressionAlgorithms();
		algos.SetClient2Server(buffer.GetNameList());
		algos.SetServer2Client(buffer.GetNameList());
		return algos;
	}

	protected internal override void Encode(DelayedCompressionAlgorithms algos, Buffer buffer) {
		int lenPos = buffer.Wpos();
		buffer.PutUInt(0L);
		// total length placeholder
		buffer.PutNameList(algos.GetClient2Server());
		buffer.PutNameList(algos.GetServer2Client());
		BufferUtils.UpdateLengthPlaceholder(buffer, lenPos);
	}
}
