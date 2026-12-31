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
namespace SshdSharp.Common.Util.Closeable;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class IoBaseCloseable : AbstractLoggingBean, Closeable {
	protected internal IoBaseCloseable() : this("") {
	}

	protected internal IoBaseCloseable(string discriminator) : base(discriminator) {
	}

	public abstract void AddCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> a0);

	public abstract CloseFuture Close(bool a0);

	public abstract bool IsClosed { get; }

	public abstract bool IsClosing { get; }

	public abstract void RemoveCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> a0);
}
