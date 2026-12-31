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

public class StfpIterableDirHandle : ISftpClientHolder, Iterable<ISftpClient.DirEntry> {
	private readonly ISftpClient client;

	private readonly ISftpClient.Handle handle;

	/// <param name="client">The <see cref="ISftpClient"/> to use for iteration</param>
	/// <param name="handle">The remote directory <see cref="ISftpClient.Handle"/></param>
	public StfpIterableDirHandle(ISftpClient client, ISftpClient.Handle handle) {
		this.client = Objects.RequireNonNull<ISftpClient>(client, "No client instance");
		this.handle = handle;
	}

	public ISftpClient Client => client;

	/// <summary>The remote directory <see cref="ISftpClient.Handle"/></summary>
	/// <value>The remote directory <see cref="ISftpClient.Handle"/></value>
	public ISftpClient.Handle Handle => handle;

	public virtual SftpDirEntryIterator Iterator() {
		return new SftpDirEntryIterator(Client, Handle);
	}

	global::Sharpen.Iterator<ISftpClient.DirEntry> Iterable<ISftpClient.DirEntry>.Iterator() {
		return Iterator();
	}
}
