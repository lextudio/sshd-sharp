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
namespace SshdSharp.Common.Util.Io.Output;

using Sharpen;

/*
 * A {code /dev/null} output stream
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class NullOutputStream : OutputStream, Channel {
	private readonly AtomicBoolean open = new AtomicBoolean(true);

	public NullOutputStream() {
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public override void Write(int b) {
		if (!IsOpen()) {
			throw new System.IO.EndOfStreamException("Stream is closed for writing one byte");
		}
	}

	public override void Write(byte[] b, int off, int len) {
		if (!IsOpen()) {
			throw new System.IO.EndOfStreamException("Stream is closed for writing " + len + " bytes");
		}
	}

	public override void Flush() {
		if (!IsOpen()) {
			throw new System.IO.EndOfStreamException("Stream is closed for flushing");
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
