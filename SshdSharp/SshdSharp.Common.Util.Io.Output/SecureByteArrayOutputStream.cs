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

/// <summary>
/// A <c>ByteArrayOutputStream</c> that clears its internal buffer after resizing and when it is <see cref="SecureByteArrayOutputStream.Close">closed</see>.
/// </summary>
public sealed class SecureByteArrayOutputStream : ByteArrayOutputStream {
	public SecureByteArrayOutputStream() {
	}

	public SecureByteArrayOutputStream(int initialSize) : base(initialSize) {
	}

	public override void Close() {
		Arrays.Fill(buf, unchecked((byte)(0)));
	}

	public override void Write(int b) {
		byte[] oldBuf = buf;
		base.Write(b);
		if (buf != oldBuf) {
			Arrays.Fill(oldBuf, unchecked((byte)(0)));
		}
	}

	public override void Write(byte[] b, int off, int len) {
		byte[] oldBuf = buf;
		base.Write(b, off, len);
		if (buf != oldBuf) {
			Arrays.Fill(oldBuf, unchecked((byte)(0)));
		}
	}
}
