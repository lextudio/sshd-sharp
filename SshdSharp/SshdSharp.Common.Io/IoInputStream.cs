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
 * Represents a stream that can be read asynchronously.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface IoInputStream : Closeable {
	/*
	 * NOTE: the buffer must not be touched until the returned read future is completed.
	 *
	 * @param  buffer the {@link Buffer} to use
	 * @return        The {@link IoReadFuture} for the operation
	 */
	IoReadFuture Read(Buffer buffer);
}
