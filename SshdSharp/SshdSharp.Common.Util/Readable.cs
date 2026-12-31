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
namespace SshdSharp.Common.Util;

using Sharpen;

[Sharpen.JavaName("Readable")]
public interface IReadable {
	int Available();

	void GetRawBytes(byte[] data, int offset, int len);

	internal sealed class Readable_1 : IReadable {
		internal Readable_1(ByteBuffer val_buffer) {
			this.val_buffer = val_buffer;
		}

		public int Available() {
			return val_buffer.Remaining();
		}

		public void GetRawBytes(byte[] data, int offset, int len) {
			val_buffer.Get(data, offset, len);
		}

		internal readonly ByteBuffer val_buffer;
	}

	/// <summary>Wrap a <c>ByteBuffer</c> as a <see cref="IReadable"/> instance</summary>
	/// <param name="buffer">The <c>ByteBuffer</c> to wrap - never <c>null</c></param>
	/// <returns>The <see cref="IReadable"/> wrapper</returns>
	public static IReadable Readable(ByteBuffer buffer) {
		Objects.RequireNonNull<ByteBuffer>(buffer, "No buffer to wrap");
		return new Readable_1(buffer);
	}
}
