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
namespace SshdSharp.Server.Command;

using Sharpen;
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using FileSystemAware = SshdSharp.Common.File.FileSystemAware;

/*
 * Provides a basic useful skeleton for {@link Command} executions that require file system access
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractFileSystemCommand : AbstractCommandSupport, FileSystemAware {
	protected internal global::Sharpen.FileSystem fileSystem;

	protected internal AbstractFileSystemCommand(string command, CloseableExecutorService executorService) : base(command, executorService) {
	}

	public virtual global::Sharpen.FileSystem FileSystem => fileSystem;

	public virtual void SetFileSystem(global::Sharpen.FileSystem fileSystem) {
		this.fileSystem = fileSystem;
	}

	public override void Destroy(ChannelSession channel) {
		try {
			base.Destroy(channel);
		}
		finally {
			if (fileSystem != null) {
				try {
					fileSystem.Close();
				}
				catch (System.NotSupportedException e) {
					if (log.IsDebugEnabled()) {
						log.Debug("destroy({}) - failed ({}) to close file system={}: {}", this, e.GetType().GetSimpleName(), fileSystem, e.Message);
					}
				}
				catch (System.IO.IOException e) {
					if (log.IsDebugEnabled()) {
						log.Debug("destroy({}) - failed ({}) to close file system={}: {}", this, e.GetType().GetSimpleName(), fileSystem, e.Message);
					}
				}
				finally {
					fileSystem = null;
				}
			}
		}
	}
}
