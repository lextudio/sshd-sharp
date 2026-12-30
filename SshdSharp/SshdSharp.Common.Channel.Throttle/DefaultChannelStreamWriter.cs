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
using Channel = SshdSharp.Common.Channel.Channel;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;

/*
 * A ChannelStreamWriter that simply calls the {@link Channel#writePacket(Buffer)} method.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultChannelStreamWriter : ChannelStreamWriter {
	protected internal readonly Channel channel;

	protected internal volatile bool closed;

	public DefaultChannelStreamWriter(Channel channel) {
		this.channel = channel;
	}

	public virtual IoWriteFuture WriteData(Buffer buffer) {
		if (closed) {
			throw new System.IO.IOException("ChannelStreamPacketWriter has been closed");
		}
		return channel.WritePacket(buffer);
	}

	public virtual bool IsOpen() {
		return !closed;
	}

	public virtual void Close() {
		closed = true;
	}
}
