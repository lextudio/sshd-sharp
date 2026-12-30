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
namespace SshdSharp.Common.Io;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Closeable = SshdSharp.Common.Closeable;

/*
 * Represents a stream that can be written asynchronously.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface IoOutputStream : Closeable {
	/*
	 * Write the given buffer.
	 *
	 * @param  buffer      the data to write. <B>NOTE:</B> the buffer must not be touched until the returned write
	 *                     future is completed.
	 * @return             An {@code IoWriteFuture} that can be used to check when the data has actually been written.
	 * @throws IOException if an error occurred when writing the data
	 */
	IoWriteFuture WriteBuffer(Buffer buffer);
}
