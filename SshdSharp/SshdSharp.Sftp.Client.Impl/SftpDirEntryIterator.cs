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
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpClientHolder = SshdSharp.Sftp.Client.SftpClientHolder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Iterates over the available directory entries for a given path. <B>Note:</B> if the iteration is carried out until no
 * more entries are available, then no need to close the iterator. Otherwise, it is recommended to close it so as to
 * release the internal handle.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SftpDirEntryIterator : AbstractLoggingBean, SftpClientHolder, Iterator<SftpClient.DirEntry>, Channel {
	private readonly AtomicReference<bool?> eolIndicator = new AtomicReference<bool?>();

	private readonly AtomicBoolean open = new AtomicBoolean(true);

	private readonly SftpClient client;

	private readonly string dirPath;

	private readonly bool closeOnFinished;

	private SftpClient.Handle dirHandle;

	private List<SftpClient.DirEntry> dirEntries;

	private int index;

	/*
	 * @param  client      The {@link SftpClient} instance to use for the iteration
	 * @param  path        The remote directory path
	 * @throws IOException If failed to gain access to the remote directory path
	 */
	public SftpDirEntryIterator(SftpClient client, string path) : this(client, path, client.OpenDir(path), true) {
	}

	/*
	 * @param client    The {@link SftpClient} instance to use for the iteration
	 * @param dirHandle The directory {@link Handle} to use for listing the entries
	 */
	public SftpDirEntryIterator(SftpClient client, SftpClient.Handle dirHandle) : this(client, Objects.ToString(dirHandle, null), dirHandle, false) {
	}

	/*
	 * @param client          The {@link SftpClient} instance to use for the iteration
	 * @param path            A hint as to the remote directory path - used only for logging
	 * @param dirHandle       The directory {@link Handle} to use for listing the entries
	 * @param closeOnFinished If {@code true} then close the directory handle when all entries have been exhausted
	 */
	public SftpDirEntryIterator(SftpClient client, string path, SftpClient.Handle dirHandle, bool closeOnFinished) {
		this.client = Objects.RequireNonNull<SftpClient>(client, "No SFTP client instance");
		this.dirPath = ValidateUtils.HasContent(path, "No path");
		this.dirHandle = Objects.RequireNonNull<SftpClient.Handle>(dirHandle, "No directory handle");
		this.closeOnFinished = closeOnFinished;
		this.dirEntries = Load(dirHandle);
	}

	public SftpClient GetClient() {
		return client;
	}

	/*
	 * The remotely accessed directory path
	 *
	 * @return Remote directory hint - may be the handle's value if accessed directly via a {@link Handle} instead of
	 *         via a path - used only for logging
	 */
	public string GetPath() {
		return dirPath;
	}

	/*
	 * @return The directory {@link Handle} used to access the remote directory
	 */
	public SftpClient.Handle GetHandle() {
		return dirHandle;
	}

	public virtual bool HasNext() {
		return (dirEntries != null) && (index < dirEntries.Size());
	}

	public virtual SftpClient.DirEntry Next() {
		SftpClient.DirEntry entry = dirEntries.Get(index++);
		if (index >= dirEntries.Size()) {
			index = 0;
			try {
				dirEntries = Load(GetHandle());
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

	public virtual bool IsCloseOnFinished() {
		return closeOnFinished;
	}

	public virtual void Close() {
		if (open.GetAndSet(false)) {
			SftpClient.Handle handle = GetHandle();
			if ((handle is Closeable) && IsCloseOnFinished()) {
				if (log.IsDebugEnabled()) {
					log.Debug("close({}) handle={}", GetPath(), handle);
				}
				((Closeable)handle).Close();
			}
		}
	}

	protected internal virtual List<SftpClient.DirEntry> Load(SftpClient.Handle handle) {
		try {
			// check if previous call yielded an end-of-list indication
			bool? eolReached = eolIndicator.GetAndSet(null);
			if ((eolReached != null) && eolReached.Value) {
				if (log.IsTraceEnabled()) {
					log.Trace("load({})[{}] exhausted all entries on previous call", GetPath(), handle);
				}
				return null;
			}
			List<SftpClient.DirEntry> entries = client.ReadDir(handle, eolIndicator);
			eolReached = eolIndicator.Get();
			if ((entries == null) || ((eolReached != null) && eolReached.Value)) {
				if (log.IsTraceEnabled()) {
					log.Trace("load({})[{}] exhausted all entries - EOL={}", GetPath(), handle, eolReached);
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
		throw new System.NotSupportedException("readDir(" + GetPath() + ")[" + GetHandle() + "] Iterator#remove() N/A");
	}
}
