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
namespace SshdSharp.Common;

using Sharpen;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;

/// <summary>
/// A <c>Closeable</c> is a resource that can be closed. The close method is invoked to release resources that the
/// object is holding. The user can pre-register listeners to be notified when resource close is completed (successfully
/// or otherwise)
/// </summary>
public interface Closeable : global::Sharpen.Channel {
	/// <summary>
	/// Close this resource asynchronously and return a future. Resources support two closing modes: a graceful mode
	/// which will cleanly close the resource and an immediate mode which will close the resources abruptly.
	/// </summary>
	/// <param name="immediately">
	/// <c>true</c> if the resource should be shut down abruptly, <c>false</c> for a
	///                     graceful close
	/// </param>
	/// <returns>a <see cref="CloseFuture"/> representing the close request</returns>
	CloseFuture Close(bool immediately);

	/// <summary>
	/// Pre-register a listener to be informed when resource is closed. If resource is already closed, the listener will
	/// be invoked immediately and not registered for future notification
	/// </summary>
	/// <param name="listener">
	/// The notification <see cref="global::SshdSharp.Common.Future.SshFutureListener{T}"/> - never <c>null</c>
	/// </param>
	void AddCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener);

	/// <summary>Remove a pre-registered close event listener</summary>
	/// <param name="listener">
	/// The register <see cref="global::SshdSharp.Common.Future.SshFutureListener{T}"/> - never <c>null</c>. Ignored if not registered or
	///                 resource already closed
	/// </param>
	void RemoveCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener);

	/// <summary>Returns <c>true</c> if this object has been closed.</summary>
	/// <value><c>true</c> if closing</value>
	bool IsClosed { get; }

	/// <summary>
	/// Returns <c>true</c> if the <see cref="Closeable.Close"/> method has been called. Note that this method will
	/// return <c>true</c> even if this <see cref="Closeable.IsClosed"/> returns <c>true</c>.
	/// </summary>
	/// <value><c>true</c> if closing</value>
	bool IsClosing { get; }

	bool IsOpen() {
		return !(IsClosed || IsClosing);
	}

	void Close() {
		Closeable.Close(this);
	}

	public static Duration GetMaxCloseWaitTime(PropertyResolver resolver) {
		return CommonModuleProperties.CLOSE_WAIT_TIMEOUT.GetRequired(resolver);
	}

	public static void Close(Closeable closeable) {
		if (closeable == null) {
			return;
		}
		if ((!closeable.IsClosed) && (!closeable.IsClosing)) {
			CloseFuture future = closeable.Close(true);
			Duration maxWait = (closeable is PropertyResolver) ? Closeable.GetMaxCloseWaitTime((PropertyResolver)closeable) : CommonModuleProperties.CLOSE_WAIT_TIMEOUT.RequiredDefault;
			bool successful = future.Await(maxWait);
			if (!successful) {
				throw new SocketTimeoutException("Failed to receive closure confirmation within " + maxWait + " millis");
			}
		}
	}

	void AutoCloseable.Close() {
		Close();
	}

	bool global::Sharpen.Channel.IsOpen() {
		return IsOpen();
	}
}
