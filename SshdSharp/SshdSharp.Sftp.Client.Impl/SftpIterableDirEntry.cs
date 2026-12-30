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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Provides an {@link Iterable} implementation of the {@link DirEntry}-ies for a remote directory
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SftpIterableDirEntry : SftpClientHolder, Iterable<SftpClient.DirEntry> {
	private readonly SftpClient client;

	private readonly string path;

	/*
	 * @param client The {@link SftpClient} instance to use for the iteration
	 * @param path   The remote directory path
	 */
	public SftpIterableDirEntry(SftpClient client, string path) {
		this.client = Objects.RequireNonNull<SftpClient>(client, "No client instance");
		this.path = ValidateUtils.HasContent(path, "No remote path");
	}

	public SftpClient GetClient() {
		return client;
	}

	/*
	 * The remotely accessed directory path
	 *
	 * @return Remote directory path
	 */
	public string GetPath() {
		return path;
	}

	public virtual SftpDirEntryIterator Iterator() {
		try {
			return new SftpDirEntryIterator(GetClient(), GetPath());
		}
		catch (System.IO.IOException e) {
			throw new UncheckedIOException(e);
		}
	}

	global::Sharpen.Iterator<SftpClient.DirEntry> Iterable<SftpClient.DirEntry>.Iterator() {
		return Iterator();
	}
}
