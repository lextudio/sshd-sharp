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
namespace SshdSharp.Common.Channel.Throttle;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using SshConstants = SshdSharp.Common.SshConstants;

/// <summary>
/// The ChannelStreamWriter is used when writing to the channel data stream. This data is encoded and sent with the
/// <see cref="SshConstants.SshMsgChannelData"/> and
/// <see cref="SshConstants.SshMsgChannelExtendedData"/> commands.
/// </summary>
[Sharpen.JavaName("ChannelStreamWriter")]
public interface IChannelStreamWriter : Channel {
	/// <summary>
	/// Encode and send the given data packet buffer. Note: the buffer has to have 5 bytes free at the beginning
	/// to allow the encoding to take place. Also, the write position of the buffer has to be set to the position of the
	/// last byte to write.
	/// </summary>
	/// <param name="buffer">
	/// the buffer to encode and send. NOTE: the buffer must not be touched until the returned
	///                     write future is completed.
	/// </param>
	/// <returns>An <c>IoWriteFuture</c> that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when encoding or sending the packet</exception>
	IIoWriteFuture WriteData(Buffer buffer);
}
