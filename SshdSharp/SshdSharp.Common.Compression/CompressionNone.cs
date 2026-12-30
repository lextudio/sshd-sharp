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
namespace SshdSharp.Common.Compression;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CompressionNone : BaseCompression {
	private Compression.Type type;

	private int level;

	public CompressionNone() : base(BuiltinCompressions.Constants.NONE) {
	}

	public override void Init(Compression.Type type, int level) {
		this.type = type;
		this.level = level;
	}

	public override bool IsCompressionExecuted() {
		return false;
	}

	public override void Compress(Buffer buffer) {
		if (!Compression.Type.Deflater.Equals(type)) {
			throw new StreamCorruptedException("Not set up for compression: " + type);
		}
	}

	public override void Uncompress(Buffer from, Buffer to) {
		if (!Compression.Type.Inflater.Equals(type)) {
			throw new StreamCorruptedException("Not set up for de-compression: " + type);
		}
		if (from != to) {
			throw new StreamCorruptedException("Separate de-compression buffers provided");
		}
	}

	public override bool IsDelayed() {
		return false;
	}

	public override string ToString() {
		return base.ToString() + "[" + type + "/" + level + "]";
	}
}
