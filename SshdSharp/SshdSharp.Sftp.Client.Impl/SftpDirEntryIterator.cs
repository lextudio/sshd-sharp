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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ISftpClientHolder = SshdSharp.Sftp.Client.ISftpClientHolder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Iterates over the available directory entries for a given path. Note: if the iteration is carried out until no
/// more entries are available, then no need to close the iterator. Otherwise, it is recommended to close it so as to
/// release the internal handle.
/// </summary>
public class SftpDirEntryIterator : AbstractLoggingBean, ISftpClientHolder, Iterator<ISftpClient.DirEntry>, Channel {
	private readonly AtomicReference<bool?> eolIndicator = new AtomicReference<bool?>();

	private readonly AtomicBoolean open = new AtomicBoolean(true);

	private readonly ISftpClient client;

	private readonly string dirPath;

	private readonly bool closeOnFinished;

	private ISftpClient.Handle dirHandle;

	private List<ISftpClient.DirEntry> dirEntries;

	private int index;

	/// <param name="client">The <see cref="ISftpClient"/> instance to use for the iteration</param>
	/// <param name="path">The remote directory path</param>
	/// <exception cref="System.IO.IOException">If failed to gain access to the remote directory path</exception>
	public SftpDirEntryIterator(ISftpClient client, string path) : this(client, path, client.OpenDir(path), true) {
	}

	/// <param name="client">The <see cref="ISftpClient"/> instance to use for the iteration</param>
	/// <param name="dirHandle">The directory <see cref="ISftpClient.Handle"/> to use for listing the entries</param>
	public SftpDirEntryIterator(ISftpClient client, ISftpClient.Handle dirHandle) : this(client, Objects.ToString(dirHandle, null), dirHandle, false) {
	}

	/// <param name="client">The <see cref="ISftpClient"/> instance to use for the iteration</param>
	/// <param name="path">A hint as to the remote directory path - used only for logging</param>
	/// <param name="dirHandle">The directory <see cref="ISftpClient.Handle"/> to use for listing the entries</param>
	/// <param name="closeOnFinished">If <c>true</c> then close the directory handle when all entries have been exhausted</param>
	public SftpDirEntryIterator(ISftpClient client, string path, ISftpClient.Handle dirHandle, bool closeOnFinished) {
		this.client = Objects.RequireNonNull<ISftpClient>(client, "No SFTP client instance");
		this.dirPath = ValidateUtils.HasContent(path, "No path");
		this.dirHandle = Objects.RequireNonNull<ISftpClient.Handle>(dirHandle, "No directory handle");
		this.closeOnFinished = closeOnFinished;
		this.dirEntries = Load(dirHandle);
	}

	public ISftpClient Client => client;

	/// <summary>The remotely accessed directory path</summary>
	/// <value>
	/// Remote directory hint - may be the handle's value if accessed directly via a <see cref="ISftpClient.Handle"/> instead of
	///         via a path - used only for logging
	/// </value>
	public string Path => dirPath;

	/// <summary>The directory <see cref="ISftpClient.Handle"/> used to access the remote directory</summary>
	/// <value>The directory <see cref="ISftpClient.Handle"/> used to access the remote directory</value>
	public ISftpClient.Handle Handle => dirHandle;

	public virtual bool HasNext() {
		return (dirEntries != null) && (index < dirEntries.Size());
	}

	public virtual ISftpClient.DirEntry Next() {
		ISftpClient.DirEntry entry = dirEntries.Get(index++);
		if (index >= dirEntries.Size()) {
			index = 0;
			try {
				dirEntries = Load(Handle);
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				dirEntries = null;
				throw e;
			}
		}
		return entry;
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public virtual bool IsCloseOnFinished => closeOnFinished;

	public virtual void Close() {
		if (open.GetAndSet(false)) {
			ISftpClient.Handle handle = Handle;
			if ((handle is Closeable) && IsCloseOnFinished) {
				if (log.IsDebugEnabled()) {
					log.Debug("close({}) handle={}", Path, handle);
				}
				((Closeable)handle).Close();
			}
		}
	}

	protected internal virtual List<ISftpClient.DirEntry> Load(ISftpClient.Handle handle) {
		try {
			// check if previous call yielded an end-of-list indication
			bool? eolReached = eolIndicator.GetAndSet(null);
			if ((eolReached != null) && eolReached.Value) {
				if (log.IsTraceEnabled()) {
					log.Trace("load({})[{}] exhausted all entries on previous call", Path, handle);
				}
				return null;
			}
			List<ISftpClient.DirEntry> entries = client.ReadDir(handle, eolIndicator);
			eolReached = eolIndicator.Get();
			if ((entries == null) || ((eolReached != null) && eolReached.Value)) {
				if (log.IsTraceEnabled()) {
					log.Trace("load({})[{}] exhausted all entries - EOL={}", Path, handle, eolReached);
				}
				Close();
			}
			return entries;
		}
		catch (System.IO.IOException e) {
			try {
				Close();
			}
			catch (System.IO.IOException t) {
				e.AddSuppressed(t);
				Debug("{} while close handle={} due to {} [{}]: {}", t.GetType().GetSimpleName(), handle, e.GetType().GetSimpleName(), e.Message, t);
			}
			throw new UncheckedIOException(e);
		}
	}

	public virtual void Remove() {
		throw new System.NotSupportedException("readDir(" + Path + ")[" + Handle + "] Iterator#remove() N/A");
	}
}
