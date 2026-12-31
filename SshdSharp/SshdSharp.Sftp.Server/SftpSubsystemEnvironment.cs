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
namespace SshdSharp.Sftp.Server;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

[Sharpen.JavaName("SftpSubsystemEnvironment")]
public interface ISftpSubsystemEnvironment {
	[Sharpen.JavaName("LOWER_SFTP_IMPL")] public const int LowerSftpImpl = SftpConstants.SftpV3;

	// Working implementation from v3
	[Sharpen.JavaName("HIGHER_SFTP_IMPL")] public const int HigherSftpImpl = SftpConstants.SftpV6;

	// .. up to and including
	[Sharpen.JavaName("SUPPORTED_SFTP_VERSIONS")] public static readonly List<int?> SupportedSftpVersions = Collections.UnmodifiableList<int?>(IntStream.RangeClosed(ISftpSubsystemEnvironment.LowerSftpImpl, ISftpSubsystemEnvironment.HigherSftpImpl).Boxed().Collect<List<int?>, object>(Collectors.ToList<int?>()));

	[Sharpen.JavaName("ALL_SFTP_IMPL")] public static readonly string AllSftpImpl = GenericUtils.Join<int?>(ISftpSubsystemEnvironment.SupportedSftpVersions, ',');
}
