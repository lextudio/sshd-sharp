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
using ClientSession = SshdSharp.Client.Session.ClientSession;
using DefaultSftpClientFactory = SshdSharp.Sftp.Client.Impl.DefaultSftpClientFactory;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SftpClientFactory {
	public static SftpClientFactory Instance() {
		return DefaultSftpClientFactory.INSTANCE;
	}

	/*
	 * Create an SFTP client from this session.
	 *
	 * @param  session     The {@link ClientSession} to be used for creating the SFTP client
	 * @return             The created {@link SftpClient}
	 * @throws IOException if failed to create the client
	 */
	SftpClient CreateSftpClient(ClientSession session) {
		return CreateSftpClient(session, SftpVersionSelector.CURRENT);
	}

	/*
	 * Creates an SFTP client using the specified version
	 *
	 * @param  session     The {@link ClientSession} to be used for creating the SFTP client
	 * @param  version     The version to use - <B>Note:</B> if the specified version is not supported by the server
	 *                     then an exception will occur
	 * @return             The created {@link SftpClient}
	 * @throws IOException If failed to create the client or use the specified version
	 */
	SftpClient CreateSftpClient(ClientSession session, int version) {
		return CreateSftpClient(session, SftpVersionSelector.FixedVersionSelector(version));
	}

	/*
	 * @param  session     The {@link ClientSession} to which the SFTP client should be attached
	 * @param  selector    The {@link SftpVersionSelector} to use in order to negotiate the SFTP version
	 * @return             The created {@link SftpClient} instance
	 * @throws IOException If failed to create the client
	 */
	SftpClient CreateSftpClient(ClientSession session, SftpVersionSelector selector) {
		return CreateSftpClient(session, selector, SftpErrorDataHandler.EMPTY);
	}

	/*
	 * Create an SFTP client from this session.
	 *
	 * @param  session          The {@link ClientSession} to be used for creating the SFTP client
	 * @param  errorDataHandler The {@link SftpErrorDataHandler} to handle incoming data through the error stream - if
	 *                          {@code null} the data is silently ignored
	 * @return                  The created {@link SftpClient}
	 * @throws IOException      if failed to create the client
	 */
	SftpClient CreateSftpClient(ClientSession session, SftpErrorDataHandler errorDataHandler) {
		return CreateSftpClient(session, SftpVersionSelector.CURRENT, errorDataHandler);
	}

	/*
	 * @param  session          The {@link ClientSession} to which the SFTP client should be attached
	 * @param  selector         The {@link SftpVersionSelector} to use in order to negotiate the SFTP version
	 * @param  errorDataHandler The {@link SftpErrorDataHandler} to handle incoming data through the error stream - if
	 *                          {@code null} the data is silently ignored
	 * @return                  The created {@link SftpClient} instance
	 * @throws IOException      If failed to create the client
	 */
	SftpClient CreateSftpClient(ClientSession session, SftpVersionSelector selector, SftpErrorDataHandler errorDataHandler);
}

public sealed class SftpClientFactoryLambda(System.Func<ClientSession, SftpVersionSelector, SftpErrorDataHandler, SftpClient> body) : SftpClientFactory {
	public SftpClient CreateSftpClient(ClientSession a0, SftpVersionSelector a1, SftpErrorDataHandler a2) {
		return body(a0, a1, a2);
	}
}
