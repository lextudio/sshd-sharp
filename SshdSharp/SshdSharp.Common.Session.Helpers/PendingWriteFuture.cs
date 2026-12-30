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
namespace SshdSharp.Common.Session.Helpers;

using Sharpen;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;

/*
 * Future holding a packet pending key exchange termination.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PendingWriteFuture : AbstractIoWriteFuture, global::SshdSharp.Common.Future.SshFutureListener<IoWriteFuture> {
	private readonly Buffer buffer;

	public PendingWriteFuture(object id, Buffer buffer) : base(id, null) {
		this.buffer = Objects.RequireNonNull<Buffer>(buffer, "No buffer provided");
	}

	public virtual Buffer GetBuffer() {
		return buffer;
	}

	public virtual void SetWritten() {
		SetValue(Boolean.TRUE);
	}

	public virtual void SetException(System.Exception cause) {
		Objects.RequireNonNull<System.Exception>(cause, "No cause specified");
		SetValue(cause);
	}

	public virtual void OperationComplete(IoWriteFuture future) {
		if (future.IsWritten()) {
			SetWritten();
		}
		else {
			SetException(future.GetException());
		}
	}
}
