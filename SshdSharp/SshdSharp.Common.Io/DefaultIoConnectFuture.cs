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
using CancelOption = SshdSharp.Common.Future.CancelOption;
using SshException = SshdSharp.Common.SshException;

/*
 * A default implementation of an {@link IoConnectFuture}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultIoConnectFuture : global::SshdSharp.Common.Future.DefaultCancellableSshFuture<IoConnectFuture>, IoConnectFuture {
	public DefaultIoConnectFuture(object id, object @lock) : base(id, @lock) {
	}

	public virtual IoSession Session {
		get {
			object v = Value;
			return (v is IoSession) ? (IoSession)v : null;
		}
		set {
			Value = value;
		}
	}

	public virtual bool IsConnected {
		get {
			object v = Value;
			return v is IoSession;
		}
	}

	public override IoConnectFuture Verify(long timeoutMillis, params CancelOption[] options) {
		IoSession session = VerifyResult<IoSession>(typeof(IoSession), timeoutMillis, options);
		if (session == null) {
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((a0_) => new SshException(a0_)), "No connection established within %d msec.", timeoutMillis);
		}
		return this;
	}
}
