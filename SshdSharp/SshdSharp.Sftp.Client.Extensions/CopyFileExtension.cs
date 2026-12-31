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
namespace SshdSharp.Sftp.Client.Extensions;

using Sharpen;

[Sharpen.JavaName("CopyFileExtension")]
public interface ICopyFileExtension : ISftpClientExtension {
	/// <param name="src">The (remote) file source path</param>
	/// <param name="dst">The (remote) file destination path</param>
	/// <param name="overwriteDestination">If <c>true</c> then OK to override destination if exists</param>
	/// <exception cref="System.IO.IOException">If failed to execute the command or extension not supported</exception>
	void CopyFile(string src, string dst, bool overwriteDestination);
}
