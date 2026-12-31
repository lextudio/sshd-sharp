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

/// <summary>Factory for file system implementations - it returns the file system for user.</summary>
[Sharpen.JavaName("FileSystemFactory")]
public interface IFileSystemFactory {
	/// <param name="session">The session created for the user</param>
	/// <returns>The recommended user home directory - <c>null</c> if none</returns>
	/// <exception cref="System.IO.IOException">If failed to resolve user's home directory</exception>
	Path GetUserHomeDir(ISessionContext session);

	/// <summary>Create user specific file system.</summary>
	/// <param name="session">The session created for the user</param>
	/// <returns>The current <c>FileSystem</c> for the provided session</returns>
	/// <exception cref="System.IO.IOException">if the file system can not be created</exception>
	FileSystem CreateFileSystem(ISessionContext session);
}
