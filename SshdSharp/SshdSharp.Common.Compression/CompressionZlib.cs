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
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;

/*
 * ZLib based Compression.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CompressionZlib : BaseCompression {
	private const int MAX_UNCOMPRESSED_SIZE = 8 * SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT;

	// 256kB
	private const int BUF_SIZE = 4096;

	private byte[] tmpbuf = new byte[BUF_SIZE];

	private Deflater compressor;

	private Inflater decompressor;

	/*
	 * Create a new instance of a ZLib base compression
	 */
	public CompressionZlib() : this(BuiltinCompressions.Constants.ZLIB) {
	}

	protected internal CompressionZlib(string name) : base(name) {
	}

	public override bool IsDelayed() {
		return false;
	}

	public override void Init(Compression.Type type, int level) {
		compressor = new Deflater(level);
		decompressor = new Inflater();
	}

	public override void Compress(Buffer buffer) {
		compressor.SetInput(buffer.Array(), buffer.Rpos(), buffer.Available());
		buffer.Wpos(buffer.Rpos());
		for (int len = compressor.Deflate(tmpbuf, 0, tmpbuf.Length, Deflater.SYNC_FLUSH); len > 0; len = compressor.Deflate(tmpbuf, 0, tmpbuf.Length, Deflater.SYNC_FLUSH)) {
			buffer.PutRawBytes(tmpbuf, 0, len);
		}
	}

	public override void Uncompress(Buffer from, Buffer to) {
		decompressor.SetInput(from.Array(), from.Rpos(), from.Available());
		int start = to.Wpos();
		try {
			for (int len = decompressor.Inflate(tmpbuf); len > 0; len = decompressor.Inflate(tmpbuf)) {
				if (to.Wpos() + len - start > MAX_UNCOMPRESSED_SIZE) {
					throw new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR, "Compressed SSH packet inflated to more than 256kB");
				}
				to.PutRawBytes(tmpbuf, 0, len);
			}
		}
		catch (DataFormatException e) {
			throw new System.IO.IOException("Error decompressing data", e);
		}
	}
}
