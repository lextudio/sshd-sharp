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
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpClientHolder = SshdSharp.Sftp.Client.SftpClientHolder;

public class StfpIterableDirHandle : SftpClientHolder, Iterable<SftpClient.DirEntry> {
	private readonly SftpClient client;

	private readonly SftpClient.Handle handle;

	/// <param name="client">The <see cref="SftpClient"/> to use for iteration</param>
	/// <param name="handle">The remote directory <see cref="SftpClient.Handle"/></param>
	public StfpIterableDirHandle(SftpClient client, SftpClient.Handle handle) {
		this.client = Objects.RequireNonNull<SftpClient>(client, "No client instance");
		this.handle = handle;
	}

	public SftpClient Client => client;

	/// <summary>The remote directory <see cref="SftpClient.Handle"/></summary>
	/// <value>The remote directory <see cref="SftpClient.Handle"/></value>
	public SftpClient.Handle Handle => handle;

	public virtual SftpDirEntryIterator Iterator() {
		return new SftpDirEntryIterator(Client, Handle);
	}

	global::Sharpen.Iterator<SftpClient.DirEntry> Iterable<SftpClient.DirEntry>.Iterator() {
		return Iterator();
	}
}
