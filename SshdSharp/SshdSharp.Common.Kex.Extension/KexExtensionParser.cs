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
namespace SshdSharp.Common.Kex.Extension;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using NamedResource = SshdSharp.Common.NamedResource;

/*
 * Parses a known KEX extension
 *
 * @param  <T> Extension generic type
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KexExtensionParser<out T> : NamedResource {
	T ParseExtension(byte[] data) {
		return ParseExtension(data, 0, data.Length);
	}

	T ParseExtension(byte[] data, int off, int len) {
		return ParseExtension(new ByteArrayBuffer(data, off, len));
	}

	T ParseExtension(Buffer buffer);

	/*
	 * Adds the name + value to the buffer
	 *
	 * @param  value       The value of the extension
	 * @param  buffer      The target {@link Buffer}
	 * @throws IOException If failed to encode
	 */
	void PutExtension(object value, Buffer buffer);
}
