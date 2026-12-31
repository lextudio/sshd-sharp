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
namespace SshdSharp.Common.Util.Io;

using Sharpen;

/// <summary>
/// A snapshot of file metadata that can be used to determine whether a file has been modified since the last time it was
/// read. Intended usage:
/// </summary>
/// <remarks>
/// <code>
/// FileSnapshot fileSnapshot = FileSnapshot.save(path);
/// byte[] content = Files.readAllBytes(path);
/// ...
/// FileSnapshot newSnapshot = oldSnapshot.reload(path);
/// if (newSnapshot == fileSnapshot) {
///   // File was not modified
/// } else {
///   // File may have been modified
///   fileSnapshot = newSnapshot;
///   content = Files.readAllBytes(path);
/// }
/// </code>
///
/// <para>
/// File modifications that occur quicker than the resolution of the system's "last modified" timestamp of a file cannot
/// be detected reliably. This implementation assumes a worst-case filesystem timestamp resolution of 2 seconds (as it
/// exists on FAT file systems). A snapshot taken within 2 seconds since the last modified time is considered "racily
/// clean" only: the file will be considered potentially modified even if the metadata matches.
/// </para>
/// </remarks>
public class FileSnapshot {
	/// <summary>A value indicating an unknown file size.</summary>
	[Sharpen.JavaName("UNKNOWN_SIZE")] public const long UnknownSize = -1L;

	/// <summary>A <see cref="FileSnapshot"/> describing a non-existing file.</summary>
	[Sharpen.JavaName("NO_FILE")] public static readonly FileSnapshot NoFile = new FileSnapshot(Instant.Now(), null, UnknownSize, null);

	// FAT has a truly crude timestamp resolution.
	[Sharpen.JavaName("WORST_CASE_TIMESTAMP_RESOLUTION")] private static readonly Duration WorstCaseTimestampResolution = Duration.OfMillis(2000);

	// File metadata
	private readonly FileTime lastModified;

	private readonly long size;

	private readonly object fileKey;

	// The time the snapshot was taken; needed to determine whether it might be "racily clean"
	private readonly Instant snapTime;

	/// <summary>Creates a new <see cref="FileSnapshot"/> instance.</summary>
	/// <param name="snapTime">the <c>Instant</c> the snapshot was taken</param>
	/// <param name="lastModified">the "last modified" <c>FileTime</c></param>
	/// <param name="size">the file size</param>
	/// <param name="fileKey">the file key</param>
	protected internal FileSnapshot(Instant snapTime, FileTime lastModified, long size, object fileKey) {
		this.snapTime = Objects.RequireNonNull<Instant>(snapTime);
		this.lastModified = lastModified;
		this.size = size;
		this.fileKey = fileKey;
	}

	/// <summary>Retrieves the "last modified" time as recorded in this <see cref="FileSnapshot"/>.</summary>
	/// <value>the <c>FileTime</c>, may be <c>null</c></value>
	protected internal virtual FileTime LastModified => lastModified;

	/// <summary>Retrieves the file size as recorded in this <see cref="FileSnapshot"/>.</summary>
	/// <value>the size, <see cref="FileSnapshot.UnknownSize"/> for a snapshot of a non-existing file</value>
	protected internal virtual long Size => size;

	/// <summary>Retrieves the file key as recorded in this <see cref="FileSnapshot"/>.</summary>
	/// <value>the file key, may be <c>null</c></value>
	protected internal virtual object FileKey => fileKey;

	/// <summary>Retrieves the time this <see cref="FileSnapshot"/> was taken.</summary>
	/// <value>the <c>Instant</c> the snapshot was taken, never <c>null</c></value>
	protected internal virtual Instant Time => snapTime;

	/// <summary>Creates a new <see cref="FileSnapshot"/> for the given path.</summary>
	/// <param name="file">to take the snapshot of</param>
	/// <param name="options"><c>LinkOption</c>s to use</param>
	/// <returns>the <see cref="FileSnapshot"/>, never <c>null</c></returns>
	/// <exception cref="System.IO.IOException">if an I/O error occurs</exception>
	public static FileSnapshot Save(Path file, params LinkOption[] options) {
		BasicFileAttributes attributes = null;
		Instant now = Instant.Now();
		try {
			attributes = Files.ReadAttributes<BasicFileAttributes>(file, typeof(BasicFileAttributes), options);
		}
		catch (NoSuchFileException e) {
			return NoFile;
		}
		if (attributes == null) {
			return NoFile;
		}
		return new FileSnapshot(now, attributes.LastModifiedTime(), attributes.Size(), attributes.FileKey());
	}

	/// <summary>Reload the <see cref="FileSnapshot"/> for the given file.</summary>
	/// <param name="file">to take the snapshot of</param>
	/// <param name="options"><c>LinkOption</c>s to use</param>
	/// <returns>
	/// a <see cref="FileSnapshot"/>, never <c>null</c>; if <c>== this</c>, the file may be assumed
	///                     unmodified
	/// </returns>
	/// <exception cref="System.IO.IOException">if an I/O error occurs</exception>
	public virtual FileSnapshot Reload(Path file, params LinkOption[] options) {
		FileSnapshot newSnapshot = Save(file, options);
		if (newSnapshot.MayBeRacilyClean()) {
			return newSnapshot;
		}
		return Same(newSnapshot) && !MayBeRacilyClean() ? this : newSnapshot;
	}

	/// <summary>
	/// Determines whether this <see cref="FileSnapshot"/> was taken within the file timestamp resolution of the file system
	/// after the last modified time of the file.
	/// </summary>
	/// <returns><c>true</c> if so, <c>false</c> otherwise</returns>
	protected internal virtual bool MayBeRacilyClean() {
		FileTime fTime = LastModified;
		return fTime != null && Duration.Between(fTime.ToInstant(), Time).CompareTo(WorstCaseTimestampResolution) <= 0;
	}

	/// <summary>Compares the snapshots' file metadata.</summary>
	/// <param name="other"><see cref="FileSnapshot"/> to compare to (should be for the same <c>Path</c>)</param>
	/// <returns><c>true</c> if the two snapshots have the same file metadata, <c>false</c> otherwise</returns>
	public virtual bool Same(FileSnapshot other) {
		if (this == other) {
			return true;
		}
		if (other == null) {
			return false;
		}
		return Objects.Equals(FileKey, other.FileKey) && Objects.Equals(LastModified, other.LastModified) && Size == other.Size;
	}
}
