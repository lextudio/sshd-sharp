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
namespace SshdSharp.Agent.Local;

using Sharpen;
using AbstractAgentClient = SshdSharp.Agent.Common.AbstractAgentClient;
using AbstractServerChannel = SshdSharp.Server.Channel.AbstractServerChannel;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using Closeable = SshdSharp.Common.Closeable;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using FactoryManager = SshdSharp.Common.FactoryManager;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using Session = SshdSharp.Common.Session.Session;
using SshAgent = SshdSharp.Agent.SshAgent;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * The client side channel that will receive requests forwards by the SSH server.
 */
public class ChannelAgentForwarding : AbstractServerChannel {
	private OutputStream @out;

	private SshAgent agent;

	private ChannelAgentForwarding.AgentClient client;

	public ChannelAgentForwarding(CloseableExecutorService executor) : base("", Collections.EmptyList<global::SshdSharp.Common.Channel.RequestHandler<Channel>>(), executor) {
	}

	protected internal override OpenFuture DoInit(Buffer buffer) {
		OpenFuture f = new DefaultOpenFuture(this, this);
		string changeEvent = "auth-agent";
		try {
			@out = new ChannelOutputStream(this, GetRemoteWindow(), log, SshConstants.SSH_MSG_CHANNEL_DATA, true);
			Session session = GetSession();
			FactoryManager manager = Objects.RequireNonNull<FactoryManager>(session.GetFactoryManager(), "No factory manager");
			SshAgentFactory factory = Objects.RequireNonNull<SshAgentFactory>(manager.GetAgentFactory(), "No agent factory");
			agent = factory.CreateClient(session, manager);
			client = new ChannelAgentForwarding.AgentClient(this);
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

	public override void HandleEof() {
		// Close agent forwarding channel
		try {
			if ((agent != null) && agent.IsOpen()) {
				agent.Close();
			}
		}
		finally {
			base.HandleEof();
		}
	}

	private void CloseImmediately0() {
		// We need to close the channel immediately to remove it from the
		// server session's channel table and *not* send a packet to the
		// client. A notification was already sent by our caller, or will
		// be sent after we return.
		try {
			if ((agent != null) && agent.IsOpen()) {
				try {
					agent.Close();
				}
				catch (System.IO.IOException e) {
					log.Error("closeImmediately0({}) Failed ({}) to close open local agent: {}", this, e.GetType().GetSimpleName(), e.Message);
				}
			}
		}
		finally {
			base.Close(true);
		}
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Close(base.GetInnerCloseable()).Run(ToString(), new RunnableLambda(() => this.CloseImmediately0())).Build();
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Data length exceeds int boundaries: %d", len);
		client.MessageReceived(new ByteArrayBuffer(data, off, (int)len));
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		throw new System.NotSupportedException("AgentForward channel does not support extended data");
	}

	protected internal class AgentClient : AbstractAgentClient {
		public AgentClient(ChannelAgentForwarding outer_) : base(outer_.agent) {
			this.outer_ = outer_;
		}

		protected internal override void Reply(Buffer buf) {
			outer_.@out.Write(buf.Array(), buf.Rpos(), buf.Available());
			outer_.@out.Flush();
		}

		internal readonly ChannelAgentForwarding outer_;
	}
}
