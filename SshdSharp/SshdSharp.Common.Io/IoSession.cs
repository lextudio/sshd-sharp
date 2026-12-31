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
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using ConnectionEndpointsIndicator = SshdSharp.Common.Util.Net.ConnectionEndpointsIndicator;

public interface IoSession : ConnectionEndpointsIndicator, Closeable {
	/*
	 * @return a unique identifier for this session. Every session has its own ID which is different from any other.
	 */
	long Id { get; }

	/*
	 * @return The service address through which this session was accepted - {@code null} if session was initiated by
	 *         this peer instead of being accepted
	 */
	SocketAddress AcceptanceAddress { get; }

	/*
	 * Returns the value of the user-defined attribute of this session.
	 *
	 * @param  key the key of the attribute
	 * @return     {@code null} if there is no attribute with the specified key
	 */
	object GetAttribute(object key);

	/*
	 * Sets a user-defined attribute.
	 *
	 * @param  key   the key of the attribute
	 * @param  value the value of the attribute
	 * @return       The old value of the attribute - {@code null} if it is new.
	 */
	object SetAttribute(object key, object value);

	/*
	 * Sets a user defined attribute if the attribute with the specified key is not set yet. This method is same with
	 * the following code except that the operation is performed atomically.
	 *
	 * <pre>
	 * <code>
	 * if (containsAttribute(key)) {
	 *     return getAttribute(key);
	 * } else {
	 *     return setAttribute(key, value);
	 * }
	 * </code>
	 * </pre>
	 *
	 * @param  key   The key of the attribute we want to set
	 * @param  value The value we want to set
	 * @return       The old value of the attribute - {@code null} if not found.
	 */
	object SetAttributeIfAbsent(object key, object value);

	/*
	 * Removes a user-defined attribute with the specified key.
	 *
	 * @param  key The key of the attribute we want to remove
	 * @return     The old value of the attribute - {@code null} if not found.
	 */
	object RemoveAttribute(object key);

	/*
	 * Write a packet on the socket. Multiple writes can be issued concurrently and will be queued.
	 *
	 * @param  buffer      the buffer send. <B>NOTE:</B> the buffer must not be touched until the returned write future
	 *                     is completed.
	 * @return             An {@code IoWriteFuture} that can be used to check when the packet has actually been sent
	 * @throws IOException if an error occurred when sending the packet
	 */
	IoWriteFuture WriteBuffer(Buffer buffer);

	/*
	 * @return the {@link IoService} that created this session.
	 */
	IoService Service { get; }

	/*
	 * Handle received EOF.
	 *
	 * @throws IOException If failed to shutdown the stream
	 */
	void ShutdownOutputStream();

	/*
	 * Suspend read operations on this session.
	 *
	 * If the session usage includes a graceful shutdown with messages being exchanged, the caller needs to take care of
	 * resuming reading the input in order to actually be able to carry on the conversation with the peer.
	 */
	void SuspendRead();

	/*
	 * Resume read operations on this session.
	 */
	void ResumeRead();
}
