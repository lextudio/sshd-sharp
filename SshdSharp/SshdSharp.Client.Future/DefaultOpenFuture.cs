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
namespace SshdSharp.Client.Future;

using Sharpen;
using CancelOption = SshdSharp.Common.Future.CancelOption;
using SshException = SshdSharp.Common.SshException;

/*
 * A default implementation of {@link OpenFuture}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultOpenFuture : global::SshdSharp.Common.Future.DefaultCancellableSshFuture<OpenFuture>, OpenFuture {
	public DefaultOpenFuture(object id, object @lock) : base(id, @lock) {
	}

	public override OpenFuture Verify(long timeoutMillis, params CancelOption[] options) {
		bool? result = VerifyResult<bool?>(typeof(bool), timeoutMillis, options);
		if (!result.Value) {
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((a0_) => new SshException(a0_)), "Channel opening failed while waiting %d msec.", timeoutMillis);
		}
		return this;
	}

	public virtual bool IsOpened {
		get {
			object value = Value;
			return (value is bool) && ((bool?)value).Value;
		}
	}

	public virtual void SetOpened() {
		Value = Boolean.TRUE;
	}
}
