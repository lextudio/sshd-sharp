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
using ICloseable = SshdSharp.Common.ICloseable;

/// <summary>Represents a stream that can be written asynchronously.</summary>
[Sharpen.JavaName("IoOutputStream")]
public interface IIoOutputStream : ICloseable {
	/// <summary>Write the given buffer.</summary>
	/// <param name="buffer">
	/// the data to write. NOTE: the buffer must not be touched until the returned write
	///                     future is completed.
	/// </param>
	/// <returns>An <c>IoWriteFuture</c> that can be used to check when the data has actually been written.</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when writing the data</exception>
	IIoWriteFuture WriteBuffer(Buffer buffer);
}
