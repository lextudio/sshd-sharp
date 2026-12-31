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
namespace SshdSharp.Server.Channel;

using Sharpen;
using AbstractChannel = SshdSharp.Common.Channel.AbstractChannel;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using IChannel = SshdSharp.Common.Channel.IChannel;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using ISession = SshdSharp.Common.Session.ISession;
using SshConstants = SshdSharp.Common.SshConstants;

/// <summary>TODO Add javadoc</summary>
public abstract class AbstractServerChannel : AbstractChannel, IServerChannel {
	protected internal readonly AtomicBoolean exitStatusSent = new AtomicBoolean(false);

	protected internal AbstractServerChannel(ICloseableExecutorService executor) : base("", false, Collections.EmptyList<global::SshdSharp.Common.Channel.IRequestHandler<IChannel>>(), executor) {
	}

	protected internal AbstractServerChannel(string discriminator, Collection<global::SshdSharp.Common.Channel.IRequestHandler<IChannel>> handlers, ICloseableExecutorService executor) : base(discriminator, false, handlers, executor) {
	}

	public override IOpenFuture Open(long recipient, long rwSize, long packetSize, Buffer buffer) {
		SetRecipient(recipient);
		ISession s = Session;
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(s.FactoryManager, "No factory manager");
		global::SshdSharp.Common.Channel.RemoteWindow wRemote = RemoteWindow;
		wRemote.Init(rwSize, packetSize, manager);
		ConfigureWindow();
		return DoInit(buffer);
	}

	public override void HandleOpenSuccess(long recipient, long rwSize, long packetSize, Buffer buffer) {
		throw new System.NotSupportedException("handleOpenSuccess(" + recipient + "," + rwSize + "," + packetSize + ") N/A");
	}

	public override void HandleOpenFailure(Buffer buffer) {
		throw new System.NotSupportedException("handleOpenFailure() N/A");
	}

	protected internal virtual IOpenFuture DoInit(Buffer buffer) {
		IOpenFuture f = new DefaultOpenFuture(this, this);
		string changeEvent = "doInit";
		try {
			SignalChannelOpenSuccess();
			f.SetOpened();
		}
		catch (System.Exception t) {
			System.Exception e = ExceptionUtils.PeelException(t);
			changeEvent = e.GetType().GetSimpleName();
			SignalChannelOpenFailure(e);
			f.SetException(e);
		}
		finally {
			NotifyStateChanged(changeEvent);
		}
		return f;
	}

	protected internal virtual void SendExitStatus(int v) {
		if (exitStatusSent.GetAndSet(true)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendExitStatus({}) exit-status={} - already sent", this, v);
			}
			NotifyStateChanged("exit-status");
			// just in case
			return;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("sendExitStatus({}) SSH_MSG_CHANNEL_REQUEST exit-status={}", this, v);
		}
		ISession session = Session;
		Buffer buffer = session.CreateBuffer(SshConstants.SshMsgChannelRequest, Long.SIZE);
		buffer.PutUInt(Recipient);
		buffer.PutString("exit-status");
		// want-reply - must be FALSE - see https://tools.ietf.org/html/rfc4254 section 6.10
		buffer.PutBoolean(false);
		buffer.PutInt(v);
		WritePacket(buffer);
		NotifyStateChanged("exit-status");
	}
}
