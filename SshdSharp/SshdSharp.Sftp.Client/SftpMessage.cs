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
namespace SshdSharp.Sftp.Client;

using Sharpen;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;

/// <summary>A representation of a written SFTP message.</summary>
public class SftpMessage {
	private readonly int id;

	private readonly IIoWriteFuture future;

	private readonly Duration timeout;

	/// <summary>Creates a new instance.</summary>
	/// <param name="id">SFTP message id</param>
	/// <param name="future">
	/// <see cref="IIoWriteFuture"/> of the SFTP message; can be used to wait until the message has been actually
	///                sent
	/// </param>
	/// <param name="timeout">the configured SFTP write timeout</param>
	public SftpMessage(int id, IIoWriteFuture future, Duration timeout) {
		this.id = id;
		this.future = Objects.RequireNonNull<IIoWriteFuture>(future);
		this.timeout = Objects.RequireNonNull<Duration>(timeout);
	}

	/// <summary>Retrieves the SFTP message id.</summary>
	/// <value>the SFTP message id</value>
	public virtual int Id => id;

	/// <summary>
	/// Retrieves the <see cref="IIoWriteFuture"/> of the message; can be used to wait until the message has been actually sent.
	/// </summary>
	/// <value>the <see cref="IIoWriteFuture"/>, never <c>null</c></value>
	public virtual IIoWriteFuture Future => future;

	/// <summary>Retrieves the write timeout configured when the message was sent.</summary>
	/// <value>the timeout, never <c>null</c></value>
	public virtual Duration Timeout => timeout;

	/// <summary>Waits with the configured timeout until the message has been sent.</summary>
	/// <exception cref="System.IO.IOException">if the message could not be sent, or waiting is interrupted.</exception>
	public virtual void WaitUntilSent() {
		Future.Verify(Timeout);
	}
}
