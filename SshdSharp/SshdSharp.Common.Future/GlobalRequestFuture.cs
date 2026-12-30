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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using SshException = SshdSharp.Common.SshException;

/*
 * A {@link DefaultSshFuture} that can be used to wait for the reply of an SSH_MSG_GLOBAL_REQUEST sent with
 * {@code want-reply = true}.
 *
 * @see org.apache.sshd.common.session.Session#request(Buffer, String, ReplyHandler)
 */
public class GlobalRequestFuture : DefaultSshFuture<GlobalRequestFuture>, HasException, SshFutureListener<IoWriteFuture> {
	/*
	 * A {@code ReplyHandler} is invoked asynchronously when the reply for a request with {@code want-reply = true} is
	 * received. It is <em>not</em> invoked if the request could not be sent; to catch such cases
	 * {@link DefaultSshFuture#await(CancelOption[])} the {@link GlobalRequestFuture} and check
	 * {@link GlobalRequestFuture#getException()}.
	 */
	public interface ReplyHandler {
		/*
		 * Invoked by the framework upon reception of the reply. If the global request was sent with
		 * {@code want-reply = false}, it is invoked with {@link SshConstants#SSH_MSG_REQUEST_SUCCESS} and an empty
		 * buffer after the request was successfully sent.
		 *
		 * @param cmd    the command received, can be one of {@link SshConstants#SSH_MSG_REQUEST_SUCCESS},
		 *               {@link SshConstants#SSH_MSG_UNIMPLEMENTED}, or {@link SshConstants#SSH_MSG_REQUEST_FAILURE}
		 * @param buffer the {@link Buffer} received
		 */
		void Accept(int cmd, Buffer buffer);
	}

	public sealed class ReplyHandlerLambda(System.Action<int, Buffer> body) : ReplyHandler {
		public void Accept(int a0, Buffer a1) {
			body(a0, a1);
		}
	}

	private readonly GlobalRequestFuture.ReplyHandler handler;

	private long sequenceNumber;

	/*
	 * Creates a new {@link GlobalRequestFuture} for a global request. Synchronization occurs on the future itself. The
	 * future will be fulfilled once the reply has been received or an error occurred.
	 *
	 * @param request the request identifier
	 */
	public GlobalRequestFuture(string request) : this(request, null) {
	}

	/*
	 * Creates a new {@link GlobalRequestFuture} for a global request. Synchronization occurs on the future itself. The
	 * future will be fulfilled once the request has been sent, or an error occurred during sending. The framework will
	 * invoke the handler once the reply has been received. For global requests with {@code want-reply = false}, the
	 * handler will be invoked with an empty buffer if the request was successfully sent.
	 *
	 * @param request the request identifier
	 * @param handler the {@link ReplyHandler}, or {@code null}
	 */
	public GlobalRequestFuture(string request, GlobalRequestFuture.ReplyHandler handler) : base(request, null) {
		this.handler = handler;
	}

	public override string GetId() {
		return (string)base.GetId();
	}

	/*
	 * Retrieves this future's packet sequence number.
	 *
	 * @return the sequence number
	 */
	public virtual long GetSequenceNumber() {
		return sequenceNumber;
	}

	/*
	 * Sets the packet sequence number of the global request represented by this future.
	 *
	 * @param  number                   the packet sequence number
	 * @throws IllegalArgumentException if the number given is not an unsigned 32bit value
	 */
	public virtual void SetSequenceNumber(long number) {
		if (number < 0 || ((number & 0xFFFF_FFFFL) != number)) {
			throw new System.ArgumentException("Invalid sequence number " + number);
		}
		sequenceNumber = number;
	}

	/*
	 * Retrieves the {@link ReplyHandler} of this future, if any.
	 *
	 * @return the handler, or {@code null} if none was set
	 */
	public virtual GlobalRequestFuture.ReplyHandler GetHandler() {
		return handler;
	}

	/*
	 * Obtains the reply {@link Buffer} if the request was successful. If called after {@link #isDone()} is
	 * {@code true}, a non-{@code null} result means the request was successful.
	 *
	 * @return the {@link Buffer}, or {@code null} if the request was not successful or the reply was not received yet
	 */
	public virtual Buffer GetBuffer() {
		object value = GetValue();
		if (value is Buffer) {
			return (Buffer)value;
		}
		return null;
	}

	/*
	 * Retrieves an exception if the request failed. If called after {@link #isDone()} is {@code true}, a
	 * {@code null} result means the request did not fail.
	 *
	 * @return a failure reason, or {@code null} if there isn't one or if the request did not fail
	 */
	public virtual System.Exception GetException() {
		object value = GetValue();
		if (value is System.Exception) {
			return (System.Exception)value;
		}
		return null;
	}

	public virtual void OperationComplete(IoWriteFuture future) {
		if (!future.IsWritten()) {
			// Sending the request message failed
			System.Exception ioe = future.GetException();
			if (ioe != null) {
				SetValue(ioe);
			}
			else {
				SetValue(new SshException("Could not write global request " + GetId() + " seqNo=" + GetSequenceNumber()));
			}
		}
	}

	public override string ToString() {
		return base.ToString() + "[seqNo=" + sequenceNumber + ']';
	}
}
