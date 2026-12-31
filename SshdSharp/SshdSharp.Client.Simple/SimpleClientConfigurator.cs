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
namespace SshdSharp.Client.Simple;

using Sharpen;
using SshConstants = SshdSharp.Common.SshConstants;

public interface SimpleClientConfigurator {
	/// <summary>
	/// Default connect timeout (msec.) unless <see cref="SimpleClientConfigurator.ConnectTimeout"/> is used
	/// </summary>
	public const long DEFAULT_CONNECT_TIMEOUT = Long.MAX_VALUE;

	// virtually infinite
	/// <summary>
	/// Default authentication timeout (msec.) unless <see cref="SimpleClientConfigurator.AuthenticationTimeout"/> is used
	/// </summary>
	public const long DEFAULT_AUTHENTICATION_TIMEOUT = Long.MAX_VALUE;

	// virtually infinite
	public const int DEFAULT_PORT = SshConstants.DEFAULT_PORT;

	/// <summary>Current connect timeout (msec.) - always positive</summary>
	/// <value>Current connect timeout (msec.) - always positive</value>
	long ConnectTimeout { get; set; }

	/// <summary>Current authentication timeout (msec.) - always positive</summary>
	/// <value>Current authentication timeout (msec.) - always positive</value>
	long AuthenticationTimeout { get; set; }
}
