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
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ISftpClientHolder = SshdSharp.Sftp.Client.ISftpClientHolder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Provides an <c>Iterable</c> implementation of the <see cref="ISftpClient.DirEntry"/>-ies for a remote directory
/// </summary>
public class SftpIterableDirEntry : ISftpClientHolder, Iterable<ISftpClient.DirEntry> {
	private readonly ISftpClient client;

	private readonly string path;

	/// <param name="client">The <see cref="ISftpClient"/> instance to use for the iteration</param>
	/// <param name="path">The remote directory path</param>
	public SftpIterableDirEntry(ISftpClient client, string path) {
		this.client = Objects.RequireNonNull<ISftpClient>(client, "No client instance");
		this.path = ValidateUtils.HasContent(path, "No remote path");
	}

	public ISftpClient Client => client;

	/// <summary>The remotely accessed directory path</summary>
	/// <value>Remote directory path</value>
	public string Path => path;

	public virtual SftpDirEntryIterator Iterator() {
		try {
			return new SftpDirEntryIterator(Client, Path);
		}
		catch (System.IO.IOException e) {
			throw new UncheckedIOException(e);
		}
	}

	global::Sharpen.Iterator<ISftpClient.DirEntry> Iterable<ISftpClient.DirEntry>.Iterator() {
		return Iterator();
	}
}
