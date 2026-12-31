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
namespace SshdSharp.Common.File;

using Sharpen;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>
/// Interface that can be implemented by a command to be able to access the file system in which this command will be
/// used.
/// </summary>
[Sharpen.JavaName("FileSystemAware")]
public interface IFileSystemAware {
	/// <summary>
	/// Sets the <see cref="IFileSystemFactory"/> used to create the <c>FileSystem</c> to be used by the session
	/// </summary>
	/// <param name="factory">The factory instance</param>
	/// <param name="session">The <see cref="ISessionContext"/></param>
	/// <exception cref="System.IO.IOException">If failed to resolve/create the file system</exception>
	/// <seealso cref="IFileSystemAware.SetFileSystem"/>
	void SetFileSystemFactory(IFileSystemFactory factory, ISessionContext session) {
		FileSystem fs = factory.CreateFileSystem(session);
		SetFileSystem(fs);
	}

	/// <summary>Set the file system in which this shell will be executed.</summary>
	/// <param name="fileSystem">the file system</param>
	void SetFileSystem(FileSystem fileSystem);
}

public sealed class FileSystemAwareLambda(System.Action<FileSystem> body) : IFileSystemAware {
	public void SetFileSystem(FileSystem a0) {
		body(a0);
	}
}
