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
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractIoWriteFuture : global::SshdSharp.Common.Future.DefaultVerifiableSshFuture<IoWriteFuture>, IoWriteFuture {
	protected internal AbstractIoWriteFuture(object id, object @lock) : base(id, @lock) {
	}

	public override IoWriteFuture Verify(long timeout, params CancelOption[] options) {
		bool? result = VerifyResult<bool?>(typeof(bool), timeout);
		if (!result.Value) {
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((a0_) => new SshException(a0_)), "Write failed signalled while wait %d msec.", timeout);
		}
		return this;
	}

	public virtual bool IsWritten {
		get {
			object value = Value;
			return (value is bool) && ((bool?)value).Value;
		}
	}

	public virtual System.Exception Exception {
		get {
			object v = Value;
			if (v is System.Exception) {
				return (System.Exception)v;
			}
			else {
				return null;
			}
		}
	}

	internal sealed class AbstractIoWriteFuture_1 : AbstractIoWriteFuture {
		internal AbstractIoWriteFuture_1(object base0_, object base1_) : base(base0_, base1_) {
		}

	}

	public static IoWriteFuture Fulfilled(object id, object value) {
		AbstractIoWriteFuture result = new AbstractIoWriteFuture_1(id, null);
		result.Value = Objects.RequireNonNull<object>(value);
		return result;
	}
}
