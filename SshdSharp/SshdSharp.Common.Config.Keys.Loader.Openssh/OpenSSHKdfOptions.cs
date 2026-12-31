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
namespace SshdSharp.Common.Config.Keys.Loader.Openssh;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using INamedResource = SshdSharp.Common.INamedResource;

[Sharpen.JavaName("OpenSSHKdfOptions")]
public interface IOpenSSHKdfOptions : INamedResource, IOpenSSHKeyDecryptor {
	[Sharpen.JavaName("MAX_KDF_NAME_LENGTH")] public const int MaxKdfNameLength = 1024;

	[Sharpen.JavaName("MAX_KDF_OPTIONS_SIZE")] public const int MaxKdfOptionsSize = Short.MAX_VALUE;

	[Sharpen.JavaName("NONE_KDF")] public const string NoneKdf = "none";

	[Sharpen.JavaName("IS_NONE_KDF")] public static readonly Predicate<string> IsNoneKdf = new PredicateLambda<string>((c) => GenericUtils.IsEmpty(Strings.Chars(c)) || IOpenSSHKdfOptions.NoneKdf.EqualsIgnoreCase(c));

	void Initialize(string name, byte[] kdfOptions);
}
