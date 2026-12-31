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
namespace SshdSharp.Common;

using Sharpen;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ISessionHeartbeatController = SshdSharp.Common.Session.ISessionHeartbeatController;

/// <summary>Configurable properties for sshd-common.</summary>
public sealed class CommonModuleProperties {
	/// <summary>
	/// If set to <c>true</c> then
	/// <see cref="global::SshdSharp.Common.Auth.IUserAuthMethodFactory.IsSecureAuthenticationTransport"/> returns
	/// <c>true</c> even if transport is insecure.
	/// </summary>
	[Sharpen.JavaName("ALLOW_INSECURE_AUTH")] public static readonly IProperty<bool?> AllowInsecureAuth = IProperty.Bool("allow-insecure-auth", false);

	/// <summary>
	/// If set to <c>true</c> then
	/// <see cref="global::SshdSharp.Common.Auth.IUserAuthMethodFactory.IsDataIntegrityAuthenticationTransport"/>
	/// returns <c>true</c> even if transport has no MAC(s) to verify message integrity
	/// </summary>
	[Sharpen.JavaName("ALLOW_NON_INTEGRITY_AUTH")] public static readonly IProperty<bool?> AllowNonIntegrityAuth = IProperty.Bool("allow-non-integrity-auth", false);

	/// <summary>
	/// Property used to register the <see cref="ISessionHeartbeatController.HeartbeatType"/> -
	/// if non-existent or <c>NONE</c> then disabled. Same if some unknown string value is set as the property value.
	/// </summary>
	[Sharpen.JavaName("SESSION_HEARTBEAT_TYPE")] public static readonly IProperty<ISessionHeartbeatController.HeartbeatType> SessionHeartbeatType = IProperty.Enum_<ISessionHeartbeatController.HeartbeatType>("session-connection-heartbeat-type", typeof(ISessionHeartbeatController.HeartbeatType), ISessionHeartbeatController.HeartbeatType.None);

	/// <summary>
	/// Property used to register the interval for the heartbeat - if not set or non-positive then disabled
	/// </summary>
	[Sharpen.JavaName("SESSION_HEARTBEAT_INTERVAL")] public static readonly IProperty<Duration> SessionHeartbeatInterval = IProperty.Duration("session-connection-heartbeat-interval", Duration.ZERO);

	[Sharpen.JavaName("HEXDUMP_CHUNK_SIZE")] public static readonly IProperty<int?> HexdumpChunkSize = IProperty.Integer("sshd-hexdump-chunk-size", 64);

	/// <summary>
	/// Timeout (milliseconds) for waiting on a <see cref="ICloseFuture"/> to successfully complete its action.
	/// </summary>
	[Sharpen.JavaName("CLOSE_WAIT_TIMEOUT")] public static readonly IProperty<Duration> CloseWaitTimeout = IProperty.Duration("sshd-close-wait-time", Duration.OfSeconds(15L));

	private CommonModuleProperties() {
		throw new System.NotSupportedException("No instance");
	}
}
