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
 * A {@code /dev/null} implementation - always open
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class EmptyInputStream : InputStream {
	public static readonly EmptyInputStream DEV_NULL = new EmptyInputStream();

	public EmptyInputStream() {
	}

	public override int Read() {
		return -1;
	}

	public override int Read(byte[] b, int off, int len) {
		return -1;
	}

	public override long Skip(long n) {
		return 0L;
	}

	public override int Available() {
		return 0;
	}

	public override void Mark(int readlimit) {
		lock (this) {
			throw new System.NotSupportedException("mark(" + readlimit + ") called despite the fact that markSupported=" + Strings.Of(MarkSupported()));
		}
	}

	public override void Reset() {
		lock (this) {
			// ignored
		}
	}
}
