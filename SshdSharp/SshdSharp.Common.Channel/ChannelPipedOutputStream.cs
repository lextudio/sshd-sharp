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
namespace SshdSharp.Common.Channel;

using Sharpen;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelPipedOutputStream : OutputStream, global::Sharpen.Channel {
	private readonly ChannelPipedSink sink;

	private readonly byte[] b = new byte[1];

	private bool closed;

	public ChannelPipedOutputStream(ChannelPipedSink sink) {
		this.sink = sink;
	}

	public override void Write(int i) {
		lock (b) {
			b[0] = (byte)i;
			Write(b, 0, 1);
		}
	}

	public override void Write(byte[] b, int off, int len) {
		if (!IsOpen()) {
			throw new System.IO.IOException("write(len=" + len + ") Stream has been closed");
		}
		sink.Receive(b, off, len);
	}

	public virtual bool IsOpen() {
		return !closed;
	}

	public override void Flush() {
		// Nothing to do since we hand off all data immediately to the sink. Do not throw an exception if we're already
		// closed; see https://github.com/apache/mina-sshd/issues/266
	}

	public override void Close() {
		if (IsOpen()) {
			try {
				sink.Eof();
			}
			finally {
				closed = true;
			}
		}
	}
}
