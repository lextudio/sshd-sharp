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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using IConnectionEndpointsIndicator = SshdSharp.Common.Util.Net.IConnectionEndpointsIndicator;

[Sharpen.JavaName("IoSession")]
public interface IIoSession : IConnectionEndpointsIndicator, ICloseable {
	/// <summary>
	/// A unique identifier for this session. Every session has its own ID which is different from any other.
	/// </summary>
	/// <value>
	/// a unique identifier for this session. Every session has its own ID which is different from any other.
	/// </value>
	long Id { get; }

	/// <summary>
	/// The service address through which this session was accepted - <c>null</c> if session was initiated by
	///         this peer instead of being accepted
	/// </summary>
	/// <value>
	/// The service address through which this session was accepted - <c>null</c> if session was initiated by
	///         this peer instead of being accepted
	/// </value>
	SocketAddress AcceptanceAddress { get; }

	/// <summary>Returns the value of the user-defined attribute of this session.</summary>
	/// <param name="key">the key of the attribute</param>
	/// <returns><c>null</c> if there is no attribute with the specified key</returns>
	object GetAttribute(object key);

	/// <summary>Sets a user-defined attribute.</summary>
	/// <param name="key">the key of the attribute</param>
	/// <param name="value">the value of the attribute</param>
	/// <returns>The old value of the attribute - <c>null</c> if it is new.</returns>
	object SetAttribute(object key, object value);

	/// <summary>
	/// Sets a user defined attribute if the attribute with the specified key is not set yet. This method is same with
	/// the following code except that the operation is performed atomically.
	/// </summary>
	/// <param name="key">The key of the attribute we want to set</param>
	/// <param name="value">The value we want to set</param>
	/// <returns>The old value of the attribute - <c>null</c> if not found.</returns>
	/// <remarks>
	/// <code>
	/// if (containsAttribute(key)) {
	///     return getAttribute(key);
	/// } else {
	///     return setAttribute(key, value);
	/// }
	/// </code>
	/// </remarks>
	object SetAttributeIfAbsent(object key, object value);

	/// <summary>Removes a user-defined attribute with the specified key.</summary>
	/// <param name="key">The key of the attribute we want to remove</param>
	/// <returns>The old value of the attribute - <c>null</c> if not found.</returns>
	object RemoveAttribute(object key);

	/// <summary>Write a packet on the socket. Multiple writes can be issued concurrently and will be queued.</summary>
	/// <param name="buffer">
	/// the buffer send. NOTE: the buffer must not be touched until the returned write future
	///                     is completed.
	/// </param>
	/// <returns>An <c>IoWriteFuture</c> that can be used to check when the packet has actually been sent</returns>
	/// <exception cref="System.IO.IOException">if an error occurred when sending the packet</exception>
	IIoWriteFuture WriteBuffer(Buffer buffer);

	/// <summary>The <see cref="IIoService"/> that created this session.</summary>
	/// <value>the <see cref="IIoService"/> that created this session.</value>
	IIoService Service { get; }

	/// <summary>Handle received EOF.</summary>
	/// <exception cref="System.IO.IOException">If failed to shutdown the stream</exception>
	void ShutdownOutputStream();

	/// <summary>
	/// Suspend read operations on this session.
	///
	/// If the session usage includes a graceful shutdown with messages being exchanged, the caller needs to take care of
	/// resuming reading the input in order to actually be able to carry on the conversation with the peer.
	/// </summary>
	void SuspendRead();

	/// <summary>Resume read operations on this session.</summary>
	void ResumeRead();
}
