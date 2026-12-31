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

/// <typeparam name="T">Type of information being extracted</typeparam>
[Sharpen.JavaName("FileInfoExtractor")]
public interface IFileInfoExtractor<out T> {
	T InfoOf(Path file, params LinkOption[] options);
}

public static class IFileInfoExtractor {
	[Sharpen.JavaName("EXISTS")] public static readonly IFileInfoExtractor<bool?> Exists = new FileInfoExtractorLambda<bool?>((a0_, a1_) => Files.Exists(a0_, a1_));

	[Sharpen.JavaName("ISDIR")] public static readonly IFileInfoExtractor<bool?> Isdir = new FileInfoExtractorLambda<bool?>((a0_, a1_) => Files.IsDirectory(a0_, a1_));

	[Sharpen.JavaName("ISREG")] public static readonly IFileInfoExtractor<bool?> Isreg = new FileInfoExtractorLambda<bool?>((a0_, a1_) => Files.IsRegularFile(a0_, a1_));

	[Sharpen.JavaName("ISSYMLINK")] public static readonly IFileInfoExtractor<bool?> Issymlink = new FileInfoExtractorLambda<bool?>((file, options) => Files.IsSymbolicLink(file));

	[Sharpen.JavaName("SIZE")] public static readonly IFileInfoExtractor<long?> Size = new FileInfoExtractorLambda<long?>((file, options) => Files.Size(file));

	[Sharpen.JavaName("PERMISSIONS")] public static readonly IFileInfoExtractor<Set<PosixFilePermission>> Permissions = new FileInfoExtractorLambda<Set<PosixFilePermission>>((a0_, a1_) => IoUtils.GetPermissions(a0_, a1_));

	[Sharpen.JavaName("LASTMODIFIED")] public static readonly IFileInfoExtractor<FileTime> Lastmodified = new FileInfoExtractorLambda<FileTime>((a0_, a1_) => Files.GetLastModifiedTime(a0_, a1_));
}

public sealed class FileInfoExtractorLambda<T>(System.Func<Path, LinkOption[], T> body) : IFileInfoExtractor<T> {
	public T InfoOf(Path a0, LinkOption[] a1) {
		return body(a0, a1);
	}
}
