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
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using ISession = SshdSharp.Common.Session.ISession;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;

/// <summary>
/// A <see cref="DefaultSshFuture{T}"/> that can be used to wait for the reply of an SSH_MSG_GLOBAL_REQUEST sent with
/// <c>want-reply = true</c>.
/// </summary>
/// <seealso cref="ISession.Request"/>
public class GlobalRequestFuture : DefaultSshFuture<GlobalRequestFuture>, IHasException, ISshFutureListener<IIoWriteFuture> {
	/// <summary>
	/// A <c>ReplyHandler</c> is invoked asynchronously when the reply for a request with <c>want-reply = true</c> is
	/// received. It is not invoked if the request could not be sent; to catch such cases
	/// <see cref="IWaitableFuture.Await"/> the <see cref="GlobalRequestFuture"/> and check
	/// <see cref="GlobalRequestFuture.Exception"/>.
	/// </summary>
	[Sharpen.JavaName("ReplyHandler")]
	public interface IReplyHandler {
		/// <summary>
		/// Invoked by the framework upon reception of the reply. If the global request was sent with
		/// <c>want-reply = false</c>, it is invoked with <see cref="SshConstants.SshMsgRequestSuccess"/> and an empty
		/// buffer after the request was successfully sent.
		/// </summary>
		/// <param name="cmd">
		/// the command received, can be one of <see cref="SshConstants.SshMsgRequestSuccess"/>,
		///               <see cref="SshConstants.SshMsgUnimplemented"/>, or <see cref="SshConstants.SshMsgRequestFailure"/>
		/// </param>
		/// <param name="buffer">the <see cref="global::SshdSharp.Common.Util.Buffer.Buffer"/> received</param>
		void Accept(int cmd, global::SshdSharp.Common.Util.Buffer.Buffer buffer);
	}

	public sealed class ReplyHandlerLambda(System.Action<int, global::SshdSharp.Common.Util.Buffer.Buffer> body) : IReplyHandler {
		public void Accept(int a0, global::SshdSharp.Common.Util.Buffer.Buffer a1) {
			body(a0, a1);
		}
	}

	private readonly GlobalRequestFuture.IReplyHandler handler;

	private long sequenceNumber;

	/// <summary>
	/// Creates a new <see cref="GlobalRequestFuture"/> for a global request. Synchronization occurs on the future itself. The
	/// future will be fulfilled once the reply has been received or an error occurred.
	/// </summary>
	/// <param name="request">the request identifier</param>
	public GlobalRequestFuture(string request) : this(request, null) {
	}

	/// <summary>
	/// Creates a new <see cref="GlobalRequestFuture"/> for a global request. Synchronization occurs on the future itself. The
	/// future will be fulfilled once the request has been sent, or an error occurred during sending. The framework will
	/// invoke the handler once the reply has been received. For global requests with <c>want-reply = false</c>, the
	/// handler will be invoked with an empty buffer if the request was successfully sent.
	/// </summary>
	/// <param name="request">the request identifier</param>
	/// <param name="handler">the <see cref="GlobalRequestFuture.IReplyHandler"/>, or <c>null</c></param>
	public GlobalRequestFuture(string request, GlobalRequestFuture.IReplyHandler handler) : base(request, null) {
		this.handler = handler;
	}

	public override string Id => (string)base.Id;

	/// <summary>Retrieves this future's packet sequence number.</summary>
	/// <value>the sequence number</value>
	public virtual long SequenceNumber {
		get {
			return sequenceNumber;
		}
		set {
			if (value < 0 || ((value & 0xFFFF_FFFFL) != value)) {
				throw new System.ArgumentException("Invalid sequence number " + value);
			}
			sequenceNumber = value;
		}
	}

	/// <summary>Retrieves the <see cref="GlobalRequestFuture.IReplyHandler"/> of this future, if any.</summary>
	/// <value>the handler, or <c>null</c> if none was set</value>
	public virtual GlobalRequestFuture.IReplyHandler Handler => handler;

	/// <summary>
	/// Obtains the reply <see cref="global::SshdSharp.Common.Util.Buffer.Buffer"/> if the request was successful. If called after <see cref="DefaultSshFuture{T}.IsDone"/> is
	/// <c>true</c>, a non-<c>null</c> result means the request was successful.
	/// </summary>
	/// <value>
	/// the <see cref="global::SshdSharp.Common.Util.Buffer.Buffer"/>, or <c>null</c> if the request was not successful or the reply was not received yet
	/// </value>
	public virtual global::SshdSharp.Common.Util.Buffer.Buffer Buffer {
		get {
			object value = Value;
			if (value is global::SshdSharp.Common.Util.Buffer.Buffer) {
				return (global::SshdSharp.Common.Util.Buffer.Buffer)value;
			}
			return null;
		}
	}

	/// <summary>
	/// Retrieves an exception if the request failed. If called after <see cref="DefaultSshFuture{T}.IsDone"/> is <c>true</c>, a
	/// <c>null</c> result means the request did not fail.
	/// </summary>
	/// <value>a failure reason, or <c>null</c> if there isn't one or if the request did not fail</value>
	public virtual System.Exception Exception {
		get {
			object value = Value;
			if (value is System.Exception) {
				return (System.Exception)value;
			}
			return null;
		}
	}

	public virtual void OperationComplete(IIoWriteFuture future) {
		if (!future.IsWritten) {
			// Sending the request message failed
			System.Exception ioe = future.Exception;
			if (ioe != null) {
				Value = ioe;
			}
			else {
				Value = new SshException("Could not write global request " + Id + " seqNo=" + SequenceNumber);
			}
		}
	}

	public override string ToString() {
		return base.ToString() + "[seqNo=" + sequenceNumber + ']';
	}
}
