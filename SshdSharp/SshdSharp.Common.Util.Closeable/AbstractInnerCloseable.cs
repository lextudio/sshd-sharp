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
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractInnerCloseable : AbstractCloseable {
	protected internal AbstractInnerCloseable() : this("") {
	}

	protected internal AbstractInnerCloseable(string discriminator) : base(discriminator) {
	}

	protected internal abstract Closeable GetInnerCloseable();

	protected internal sealed override CloseFuture DoCloseGracefully() {
		Closeable innerCloser = GetInnerCloseable();
		return innerCloser.Close(false);
	}

	protected internal sealed override void DoCloseImmediately() {
		Closeable innerCloser = GetInnerCloseable();
		innerCloser.Close(true).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((future) => base.DoCloseImmediately()));
	}
}
