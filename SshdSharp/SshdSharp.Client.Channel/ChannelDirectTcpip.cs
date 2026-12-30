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
namespace SshdSharp.Client.Channel;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelDirectTcpip : AsyncCapableClientChannel {
	private readonly SshdSocketAddress local;

	private readonly SshdSocketAddress remote;

	public ChannelDirectTcpip(SshdSocketAddress local, SshdSocketAddress remote) : base("direct-tcpip", false) {
		if (local == null) {
			try {
				InetAddress localHost = InetAddress.GetLocalHost();
				local = new SshdSocketAddress(localHost.GetHostName(), 0);
			}
			catch (UnknownHostException e) {
				throw new System.InvalidOperationException("Unable to retrieve local host name");
			}
		}
		if (remote == null) {
			throw new System.ArgumentException("Remote address must not be null");
		}
		this.local = local;
		this.remote = remote;
	}

	public override OpenFuture Open() {
		lock (this) {
			if (closeFuture.IsClosed()) {
				throw new SshException("Session has been closed");
			}
			openFuture = new DefaultOpenFuture(remote, futureLock);
			if (log.IsDebugEnabled()) {
				log.Debug("open({}) SSH_MSG_CHANNEL_OPEN", this);
			}
			Session session = GetSession();
			string remoteName = remote.GetHostName();
			string localName = local.GetHostName();
			LocalWindow wLocal = GetLocalWindow();
			string type = GetChannelType();
			Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_OPEN, type.Length + remoteName.Length + localName.Length + Long.SIZE);
			buffer.PutString(type);
			buffer.PutUInt(GetChannelId());
			buffer.PutUInt(wLocal.GetSize());
			buffer.PutUInt(wLocal.GetPacketSize());
			buffer.PutString(remoteName);
			buffer.PutUInt(remote.GetPort());
			buffer.PutString(localName);
			buffer.PutUInt(local.GetPort());
			WritePacket(buffer);
			return openFuture;
		}
	}

	public virtual SshdSocketAddress GetLocalSocketAddress() {
		return this.local;
	}

	public virtual SshdSocketAddress GetRemoteSocketAddress() {
		return this.remote;
	}
}
