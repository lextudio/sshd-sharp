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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFileSystemFactory = SshdSharp.Common.File.IFileSystemFactory;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Native file system factory. It uses the OS file system.</summary>
public class NativeFileSystemFactory : AbstractLoggingBean, IFileSystemFactory {
	[Sharpen.JavaName("DEFAULT_USERS_HOME")] public static readonly string DefaultUsersHome = OsUtils.IsWin32() ? "C:\\Users" : OsUtils.IsOSX() ? "/Users" : "/home";

	[Sharpen.JavaName("INSTANCE")] public static readonly NativeFileSystemFactory Instance = new NativeFileSystemFactory();

	private bool createHome;

	private string usersHomeDir = DefaultUsersHome;

	public NativeFileSystemFactory() : this(false) {
	}

	public NativeFileSystemFactory(bool createHome) {
		this.createHome = createHome;
	}

	/// <summary>The root location where users home is to be created - never <c>null</c>/empty.</summary>
	/// <value>The root location where users home is to be created - never <c>null</c>/empty.</value>
	public virtual string UsersHomeDir {
		get {
			return usersHomeDir;
		}
		set {
			this.usersHomeDir = ValidateUtils.HasContent(value, "No users home dir");
		}
	}

	/// <summary>Should the home directories be created automatically</summary>
	/// <value><c>true</c> if the file system will create the home directory if not available</value>
	public virtual bool CreateHome {
		get {
			return createHome;
		}
		set {
			this.createHome = value;
		}
	}

	public virtual Path GetUserHomeDir(ISessionContext session) {
		string userName = session.Username;
		if (GenericUtils.IsEmpty(Strings.Chars(userName))) {
			return null;
		}
		string homeRoot = UsersHomeDir;
		if (GenericUtils.IsEmpty(Strings.Chars(homeRoot))) {
			return null;
		}
		return Paths.Get(homeRoot, userName).Normalize().ToAbsolutePath();
	}

	public virtual FileSystem CreateFileSystem(ISessionContext session) {
		// create home if does not exist
		if (CreateHome) {
			Path homeDir = GetUserHomeDir(session);
			if (homeDir == null) {
				throw new InvalidPathException(session.Username, "Cannot resolve home directory");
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
