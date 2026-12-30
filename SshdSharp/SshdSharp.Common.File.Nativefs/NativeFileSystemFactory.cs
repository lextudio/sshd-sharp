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
namespace SshdSharp.Common.File.Nativefs;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using FileSystemFactory = SshdSharp.Common.File.FileSystemFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Native file system factory. It uses the OS file system.
 *
 * @author <a href="http://mina.apache.org">Apache MINA Project</a>
 */
public class NativeFileSystemFactory : AbstractLoggingBean, FileSystemFactory {
	public static readonly string DEFAULT_USERS_HOME = OsUtils.IsWin32() ? "C:\\Users" : OsUtils.IsOSX() ? "/Users" : "/home";

	public static readonly NativeFileSystemFactory INSTANCE = new NativeFileSystemFactory();

	private bool createHome;

	private string usersHomeDir = DEFAULT_USERS_HOME;

	public NativeFileSystemFactory() : this(false) {
	}

	public NativeFileSystemFactory(bool createHome) {
		this.createHome = createHome;
	}

	/*
	 * @return The root location where users home is to be created - never {@code null}/empty.
	 */
	public virtual string GetUsersHomeDir() {
		return usersHomeDir;
	}

	/*
	 * Set the root location where users home is to be created
	 *
	 * @param usersHomeDir The root location where users home is to be created - never {@code null}/empty.
	 * @see                #isCreateHome()
	 */
	public virtual void SetUsersHomeDir(string usersHomeDir) {
		this.usersHomeDir = ValidateUtils.HasContent(usersHomeDir, "No users home dir");
	}

	/*
	 * Should the home directories be created automatically
	 *
	 * @return {@code true} if the file system will create the home directory if not available
	 */
	public virtual bool IsCreateHome() {
		return createHome;
	}

	/*
	 * Set if the home directories be created automatically
	 *
	 * @param createHome {@code true} if the file system should create the home directory automatically if not available
	 * @see              #getUsersHomeDir()
	 */
	public virtual void SetCreateHome(bool createHome) {
		this.createHome = createHome;
	}

	public virtual Path GetUserHomeDir(SessionContext session) {
		string userName = session.GetUsername();
		if (GenericUtils.IsEmpty(Strings.Chars(userName))) {
			return null;
		}
		string homeRoot = GetUsersHomeDir();
		if (GenericUtils.IsEmpty(Strings.Chars(homeRoot))) {
			return null;
		}
		return Paths.Get(homeRoot, userName).Normalize().ToAbsolutePath();
	}

	public virtual FileSystem CreateFileSystem(SessionContext session) {
		// create home if does not exist
		if (IsCreateHome()) {
			Path homeDir = GetUserHomeDir(session);
			if (homeDir == null) {
				throw new InvalidPathException(session.GetUsername(), "Cannot resolve home directory");
			}
			if (Files.Exists(homeDir)) {
				if (!Files.IsDirectory(homeDir)) {
					throw new NotDirectoryException(homeDir.ToString());
				}
			}
			else {
				Path p = Files.CreateDirectories(homeDir);
				log.Info("createFileSystem({}) created {}", session, p);
			}
		}
		return FileSystems.GetDefault();
	}
}
