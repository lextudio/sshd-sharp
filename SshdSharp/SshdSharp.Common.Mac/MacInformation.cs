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
namespace SshdSharp.Common.Mac;

using Sharpen;
using IAlgorithmNameProvider = SshdSharp.Common.IAlgorithmNameProvider;

/// <summary>The reported algorithm name refers to the MAC being used</summary>
[Sharpen.JavaName("MacInformation")]
public interface IMacInformation : IAlgorithmNameProvider {
	/// <summary>MAC output block size in bytes - may be less than the default - e.g., MD5-96</summary>
	/// <value>MAC output block size in bytes - may be less than the default - e.g., MD5-96</value>
	int BlockSize { get; }

	/// <summary>The &quot;natural&quot; MAC block size in bytes</summary>
	/// <value>The &quot;natural&quot; MAC block size in bytes</value>
	int DefaultBlockSize { get; }

	bool IsEncryptThenMac => false;
}
