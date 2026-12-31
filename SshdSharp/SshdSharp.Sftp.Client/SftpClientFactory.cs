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
using DefaultSftpClientFactory = SshdSharp.Sftp.Client.Impl.DefaultSftpClientFactory;
using IClientSession = SshdSharp.Client.Session.IClientSession;

/// <summary>TODO Add javadoc</summary>
[Sharpen.JavaName("SftpClientFactory")]
public interface ISftpClientFactory {
	public static ISftpClientFactory Instance() {
		return DefaultSftpClientFactory.INSTANCE;
	}

	/// <summary>Create an SFTP client from this session.</summary>
	/// <param name="session">The <see cref="IClientSession"/> to be used for creating the SFTP client</param>
	/// <returns>The created <see cref="ISftpClient"/></returns>
	/// <exception cref="System.IO.IOException">if failed to create the client</exception>
	ISftpClient CreateSftpClient(IClientSession session) {
		return CreateSftpClient(session, ISftpVersionSelector.Current);
	}

	/// <summary>Creates an SFTP client using the specified version</summary>
	/// <param name="session">The <see cref="IClientSession"/> to be used for creating the SFTP client</param>
	/// <param name="version">
	/// The version to use - Note: if the specified version is not supported by the server
	///                     then an exception will occur
	/// </param>
	/// <returns>The created <see cref="ISftpClient"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the client or use the specified version</exception>
	ISftpClient CreateSftpClient(IClientSession session, int version) {
		return CreateSftpClient(session, ISftpVersionSelector.FixedVersionSelector(version));
	}

	/// <param name="session">The <see cref="IClientSession"/> to which the SFTP client should be attached</param>
	/// <param name="selector">The <see cref="ISftpVersionSelector"/> to use in order to negotiate the SFTP version</param>
	/// <returns>The created <see cref="ISftpClient"/> instance</returns>
	/// <exception cref="System.IO.IOException">If failed to create the client</exception>
	ISftpClient CreateSftpClient(IClientSession session, ISftpVersionSelector selector) {
		return CreateSftpClient(session, selector, ISftpErrorDataHandler.Empty);
	}

	/// <summary>Create an SFTP client from this session.</summary>
	/// <param name="session">The <see cref="IClientSession"/> to be used for creating the SFTP client</param>
	/// <param name="errorDataHandler">
	/// The <see cref="ISftpErrorDataHandler"/> to handle incoming data through the error stream - if
	///                          <c>null</c> the data is silently ignored
	/// </param>
	/// <returns>The created <see cref="ISftpClient"/></returns>
	/// <exception cref="System.IO.IOException">if failed to create the client</exception>
	ISftpClient CreateSftpClient(IClientSession session, ISftpErrorDataHandler errorDataHandler) {
		return CreateSftpClient(session, ISftpVersionSelector.Current, errorDataHandler);
	}

	/// <param name="session">The <see cref="IClientSession"/> to which the SFTP client should be attached</param>
	/// <param name="selector">The <see cref="ISftpVersionSelector"/> to use in order to negotiate the SFTP version</param>
	/// <param name="errorDataHandler">
	/// The <see cref="ISftpErrorDataHandler"/> to handle incoming data through the error stream - if
	///                          <c>null</c> the data is silently ignored
	/// </param>
	/// <returns>The created <see cref="ISftpClient"/> instance</returns>
	/// <exception cref="System.IO.IOException">If failed to create the client</exception>
	ISftpClient CreateSftpClient(IClientSession session, ISftpVersionSelector selector, ISftpErrorDataHandler errorDataHandler);
}

public sealed class SftpClientFactoryLambda(System.Func<IClientSession, ISftpVersionSelector, ISftpErrorDataHandler, ISftpClient> body) : ISftpClientFactory {
	public ISftpClient CreateSftpClient(IClientSession a0, ISftpVersionSelector a1, ISftpErrorDataHandler a2) {
		return body(a0, a1, a2);
	}
}
