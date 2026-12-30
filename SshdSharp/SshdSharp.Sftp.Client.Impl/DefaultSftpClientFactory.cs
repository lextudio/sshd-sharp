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
namespace SshdSharp.Sftp.Client.Impl;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpClientFactory = SshdSharp.Sftp.Client.SftpClientFactory;
using SftpErrorDataHandler = SshdSharp.Sftp.Client.SftpErrorDataHandler;
using SftpVersionSelector = SshdSharp.Sftp.Client.SftpVersionSelector;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultSftpClientFactory : AbstractLoggingBean, SftpClientFactory {
	public static readonly DefaultSftpClientFactory INSTANCE = new DefaultSftpClientFactory();

	public DefaultSftpClientFactory() {
	}

	public virtual SftpClient CreateSftpClient(ClientSession session, SftpVersionSelector selector, SftpErrorDataHandler errorDataHandler) {
		DefaultSftpClient client = CreateDefaultSftpClient(session, selector, errorDataHandler);
		try {
			client.NegotiateVersion(selector);
		}
		catch (System.IO.IOException e) {
			Debug("createSftpClient({}) failed ({}) to negotiate version: {}", session, e.GetType().GetSimpleName(), e.Message, e);
			client.Close();
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Debug("createSftpClient({}) failed ({}) to negotiate version: {}", session, e.GetType().GetSimpleName(), e.Message, e);
			client.Close();
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Debug("createSftpClient({}) failed ({}) to negotiate version: {}", session, e.GetType().GetSimpleName(), e.Message, e);
			client.Close();
			throw e;
		}
		return client;
	}

	protected internal virtual DefaultSftpClient CreateDefaultSftpClient(ClientSession session, SftpVersionSelector selector, SftpErrorDataHandler errorDataHandler) {
		return new DefaultSftpClient(session, selector, errorDataHandler);
	}
}
