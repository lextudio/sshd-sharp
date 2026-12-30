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
namespace SshdSharp.Common.Io.Nio2;

using Sharpen;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class Nio2DefaultIoWriteFuture : AbstractIoWriteFuture {
	private readonly ByteBuffer buffer;

	public Nio2DefaultIoWriteFuture(object id, object @lock, ByteBuffer buffer) : base(id, @lock) {
		this.buffer = buffer;
	}

	public virtual ByteBuffer GetBuffer() {
		return buffer;
	}

	public virtual void SetWritten() {
		SetValue(Boolean.TRUE);
	}

	public virtual void SetException(System.Exception exception) {
		SetValue(Objects.RequireNonNull<System.Exception>(exception, "No exception specified"));
	}
}
