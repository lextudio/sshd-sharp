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
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using SessionHeartbeatController = SshdSharp.Common.Session.SessionHeartbeatController;

/// <summary>Configurable properties for sshd-common.</summary>
public sealed class CommonModuleProperties {
	/// <summary>
	/// If set to <c>true</c> then
	/// <see cref="global::SshdSharp.Common.Auth.UserAuthMethodFactory.IsSecureAuthenticationTransport"/> returns
	/// <c>true</c> even if transport is insecure.
	/// </summary>
	public static readonly Property<bool?> ALLOW_INSECURE_AUTH = Property.Bool("allow-insecure-auth", false);

	/// <summary>
	/// If set to <c>true</c> then
	/// <see cref="global::SshdSharp.Common.Auth.UserAuthMethodFactory.IsDataIntegrityAuthenticationTransport"/>
	/// returns <c>true</c> even if transport has no MAC(s) to verify message integrity
	/// </summary>
	public static readonly Property<bool?> ALLOW_NON_INTEGRITY_AUTH = Property.Bool("allow-non-integrity-auth", false);

	/// <summary>
	/// Property used to register the <see cref="SessionHeartbeatController.HeartbeatType"/> -
	/// if non-existent or <c>NONE</c> then disabled. Same if some unknown string value is set as the property value.
	/// </summary>
	public static readonly Property<SessionHeartbeatController.HeartbeatType> SESSION_HEARTBEAT_TYPE = Property.Enum_<SessionHeartbeatController.HeartbeatType>("session-connection-heartbeat-type", typeof(SessionHeartbeatController.HeartbeatType), SessionHeartbeatController.HeartbeatType.NONE);

	/// <summary>
	/// Property used to register the interval for the heartbeat - if not set or non-positive then disabled
	/// </summary>
	public static readonly Property<Duration> SESSION_HEARTBEAT_INTERVAL = Property.Duration("session-connection-heartbeat-interval", Duration.ZERO);

	public static readonly Property<int?> HEXDUMP_CHUNK_SIZE = Property.Integer("sshd-hexdump-chunk-size", 64);

	/// <summary>
	/// Timeout (milliseconds) for waiting on a <see cref="CloseFuture"/> to successfully complete its action.
	/// </summary>
	public static readonly Property<Duration> CLOSE_WAIT_TIMEOUT = Property.Duration("sshd-close-wait-time", Duration.OfSeconds(15L));

	private CommonModuleProperties() {
		throw new System.NotSupportedException("No instance");
	}
}
