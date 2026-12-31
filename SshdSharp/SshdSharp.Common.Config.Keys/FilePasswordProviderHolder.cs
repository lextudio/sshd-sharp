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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;

public interface FilePasswordProviderHolder {
	/// <summary>
	/// The <see cref="global::SshdSharp.Common.Config.Keys.FilePasswordProvider"/> to use if need to load encrypted identities keys - never <c>null</c>
	/// </summary>
	/// <value>
	/// The <see cref="global::SshdSharp.Common.Config.Keys.FilePasswordProvider"/> to use if need to load encrypted identities keys - never <c>null</c>
	/// </value>
	/// <seealso cref="global::SshdSharp.Common.Config.Keys.FilePasswordProvider.EMPTY"/>
	global::SshdSharp.Common.Config.Keys.FilePasswordProvider FilePasswordProvider { get; }

	public static FilePasswordProviderHolder ProviderHolderOf(global::SshdSharp.Common.Config.Keys.FilePasswordProvider provider) {
		return new FilePasswordProviderHolderLambda(() => provider);
	}
}

public sealed class FilePasswordProviderHolderLambda(System.Func<FilePasswordProvider> body) : FilePasswordProviderHolder {
	public FilePasswordProvider FilePasswordProvider => body();
}
