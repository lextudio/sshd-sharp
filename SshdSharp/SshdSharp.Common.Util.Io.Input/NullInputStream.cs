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
namespace SshdSharp.Common.Util.Io.Input;

using Sharpen;

/*
 * A {@code /dev/null} input stream
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class NullInputStream : InputStream, Channel {
	private readonly AtomicBoolean open = new AtomicBoolean(true);

	public NullInputStream() {
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public override int Read() {
		if (!IsOpen()) {
			throw new System.IO.EndOfStreamException("Stream is closed for reading one value");
		}
		return -1;
	}

	public override int Read(byte[] b, int off, int len) {
		if (!IsOpen()) {
			throw new System.IO.EndOfStreamException("Stream is closed for reading " + len + " bytes");
		}
		return -1;
	}

	public override long Skip(long n) {
		if (!IsOpen()) {
			throw new System.IO.EndOfStreamException("Stream is closed for skipping " + n + " bytes");
		}
		return 0L;
	}

	public override int Available() {
		if (!IsOpen()) {
			throw new System.IO.EndOfStreamException("Stream is closed for availability query");
		}
		return 0;
	}

	public override void Reset() {
		lock (this) {
			if (!IsOpen()) {
				throw new System.IO.EndOfStreamException("Stream is closed for reset");
			}
		}
	}

	public override void Close() {
		if (open.GetAndSet(false)) {
			// noinspection UnnecessaryReturnStatement
			return;
			// debug breakpoint
		}
	}
}
