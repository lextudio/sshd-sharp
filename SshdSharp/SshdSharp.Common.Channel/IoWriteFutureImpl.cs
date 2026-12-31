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
namespace SshdSharp.Common.Channel;

using Sharpen;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class IoWriteFutureImpl : AbstractIoWriteFuture {
	private readonly global::SshdSharp.Common.Util.Buffer.Buffer buffer;

	public IoWriteFutureImpl(object id, global::SshdSharp.Common.Util.Buffer.Buffer buffer) : base(id, null) {
		this.buffer = Objects.RequireNonNull<global::SshdSharp.Common.Util.Buffer.Buffer>(buffer, "No buffer provided");
	}

	public virtual global::SshdSharp.Common.Util.Buffer.Buffer Buffer => buffer;
}
