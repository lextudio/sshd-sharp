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
namespace SshdSharp.Server.Auth;

using Sharpen;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class AsyncAuthException : RuntimeSshException {
	protected internal object listener;

	protected internal bool? authed;

	public AsyncAuthException() {
	}

	public virtual void SetAuthed(bool authed) {
		object listener;
		lock (this) {
			if (this.authed != null) {
				return;
			}
			this.authed = authed;
			listener = this.listener;
		}
		if (listener != null) {
			if (listener is Consumer<object>) {
				Consumer<bool?> lst = AsListener(listener);
				lst.Accept(authed);
			}
			else {
				int l = ((object[])listener).Length;
				for (int i = 0; i < l; i++) {
					object lstInstance = ((object[])listener)[i];
					Consumer<bool?> lst = AsListener(lstInstance);
					if (lst != null) {
						lst.Accept(authed);
					}
				}
			}
		}
	}

	protected internal virtual Consumer<bool?> AsListener(object listener) {
		return (Consumer<bool?>)(object)listener;
	}

	public virtual void AddListener(Consumer<bool?> listener) {
		bool? result;
		lock (this) {
			if (this.listener == null) {
				this.listener = listener;
			}
			else if (this.listener is Consumer<object>) {
				this.listener = new object[] { this.listener, listener };
			}
			else {
				object[] ol = (object[])this.listener;
				int l = ol.Length;
				object[] nl = new object[l + 1];
				JavaSystem.Arraycopy(ol, 0, nl, 0, l);
				nl[l] = listener;
				this.listener = nl;
			}
			result = this.authed;
		}
		if (result != null) {
			listener.Accept(result);
		}
	}
}
