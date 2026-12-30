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
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;

/*
 * A representation of a written SFTP message.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SftpMessage {
	private readonly int id;

	private readonly IoWriteFuture future;

	private readonly Duration timeout;

	/*
	 * Creates a new instance.
	 *
	 * @param id      SFTP message id
	 * @param future  {@link IoWriteFuture} of the SFTP message; can be used to wait until the message has been actually
	 *                sent
	 * @param timeout the configured SFTP write timeout
	 */
	public SftpMessage(int id, IoWriteFuture future, Duration timeout) {
		this.id = id;
		this.future = Objects.RequireNonNull<IoWriteFuture>(future);
		this.timeout = Objects.RequireNonNull<Duration>(timeout);
	}

	/*
	 * Retrieves the SFTP message id.
	 *
	 * @return the SFTP message id
	 */
	public virtual int GetId() {
		return id;
	}

	/*
	 * Retrieves the {@link IoWriteFuture} of the message; can be used to wait until the message has been actually sent.
	 *
	 * @return the {@link IoWriteFuture}, never {@code null}
	 */
	public virtual IoWriteFuture GetFuture() {
		return future;
	}

	/*
	 * Retrieves the write timeout configured when the message was sent.
	 *
	 * @return the timeout, never {@code null}
	 */
	public virtual Duration GetTimeout() {
		return timeout;
	}

	/*
	 * Waits with the configured timeout until the message has been sent.
	 *
	 * @throws IOException if the message could not be sent, or waiting is interrupted.
	 */
	public virtual void WaitUntilSent() {
		GetFuture().Verify(GetTimeout());
	}
}
