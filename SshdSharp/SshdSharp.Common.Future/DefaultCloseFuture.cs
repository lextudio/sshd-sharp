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
namespace SshdSharp.Common.Future;

using Sharpen;

/// <summary>A default implementation of <see cref="ICloseFuture"/>.</summary>
public class DefaultCloseFuture : DefaultSshFuture<ICloseFuture>, ICloseFuture {
	/// <summary>Create a new instance</summary>
	/// <param name="id">Some identifier useful as <c>toString()</c> value</param>
	/// <param name="lock">
	/// A synchronization object for locking access - if <c>null</c> then synchronization occurs on
	///             <c>this</c> instance
	/// </param>
	public DefaultCloseFuture(object id, object @lock) : base(id, @lock) {
	}

	public virtual bool IsClosed {
		get {
			if (IsDone) {
				return ((bool?)Value).Value;
			}
			else {
				return false;
			}
		}
	}

	public virtual void SetClosed() {
		Value = Boolean.TRUE;
	}
}
