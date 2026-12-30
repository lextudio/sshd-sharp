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
 * A {@code /dev/null} stream that can be closed - in which case it will throw {@link IOException}s if invoked after
 * being closed
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CloseableEmptyInputStream : EmptyInputStream, Channel {
	private readonly AtomicBoolean open = new AtomicBoolean(true);

	public CloseableEmptyInputStream() {
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public override int Available() {
		if (IsOpen()) {
			return base.Available();
		}
		else {
			throw new System.IO.IOException("available() stream is closed");
		}
	}

	public override int Read() {
		if (IsOpen()) {
			return base.Read();
		}
		else {
			throw new System.IO.IOException("read() stream is closed");
		}
	}

	public override int Read(byte[] b, int off, int len) {
		if (IsOpen()) {
			return base.Read(b, off, len);
		}
		else {
			throw new System.IO.IOException("read([])[" + off + "," + len + "] stream is closed");
		}
	}

	public override long Skip(long n) {
		if (IsOpen()) {
			return base.Skip(n);
		}
		else {
			throw new System.IO.IOException("skip(" + n + ") stream is closed");
		}
	}

	public override void Reset() {
		lock (this) {
			if (IsOpen()) {
				base.Reset();
			}
			else {
				throw new System.IO.IOException("reset() stream is closed");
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
