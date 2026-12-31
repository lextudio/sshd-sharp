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
namespace SshdSharp.Client.Config;

using Sharpen;
using ClientBuilder = SshdSharp.Client.ClientBuilder;
using CommonModuleProperties = SshdSharp.Common.CommonModuleProperties;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using ISessionHeartbeatController = SshdSharp.Common.Session.ISessionHeartbeatController;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using SshClient = SshdSharp.Client.SshClient;
using SshConfigFileReader = SshdSharp.Common.Config.SshConfigFileReader;

public sealed class SshClientConfigFileReader {
	[Sharpen.JavaName("SETENV_PROP")] public const string SetenvProp = "SetEnv";

	[Sharpen.JavaName("SENDENV_PROP")] public const string SendenvProp = "SendEnv";

	[Sharpen.JavaName("REQUEST_TTY_OPTION")] public const string RequestTtyOption = "RequestTTY";

	[Sharpen.JavaName("CLIENT_LIVECHECK_INTERVAL_PROP")] public static readonly global::SshdSharp.Common.IProperty<Duration> ClientLivecheckIntervalProp = global::SshdSharp.Common.IProperty.Duration("ClientAliveInterval", Duration.ZERO);

	[Sharpen.JavaName("CLIENT_LIVECHECK_USE_NULLS")] public static readonly global::SshdSharp.Common.IProperty<bool?> ClientLivecheckUseNulls = global::SshdSharp.Common.IProperty.Bool("ClientAliveUseNullPackets", false);

	[Sharpen.JavaName("CLIENT_LIVECHECK_REPLIES_WAIT")] public static readonly global::SshdSharp.Common.IProperty<Duration> ClientLivecheckRepliesWait = global::SshdSharp.Common.IProperty.Duration("ClientAliveReplyWait", Duration.ZERO);

	[Sharpen.JavaName("DEFAULT_LIVECHECK_REPLY_WAIT")] public const long DefaultLivecheckReplyWait = 0L;

	private SshClientConfigFileReader() {
		throw new System.NotSupportedException("No instance allowed");
	}

	public static C SetupClientHeartbeat<C>(C client, IPropertyResolver props) where C : SshClient {
		if ((client == null) || (props == null)) {
			return client;
		}
		Duration interval = ClientLivecheckIntervalProp.GetRequired(props);
		if (GenericUtils.IsNegativeOrNull(interval)) {
			return client;
		}
		if (ClientLivecheckUseNulls.GetRequired(props).Value) {
			CommonModuleProperties.SessionHeartbeatType.Set(client, ISessionHeartbeatController.HeartbeatType.Ignore);
			CommonModuleProperties.SessionHeartbeatInterval.Set(client, interval);
		}
		else {
			CoreModuleProperties.HeartbeatInterval.Set(client, interval);
			interval = ClientLivecheckRepliesWait.GetRequired(props);
			if (!GenericUtils.IsNegativeOrNull(interval)) {
				CoreModuleProperties.HeartbeatReplyWait.Set(client, interval);
			}
		}
		return client;
	}

	public static C SetupClientHeartbeat<C>(C client, Map<string, object> options) where C : SshClient {
		if ((client == null) || MapEntryUtils.IsEmpty(options)) {
			return client;
		}
		return SetupClientHeartbeat<C>(client, PropertyResolverUtils.ToPropertyResolver(options));
	}

	public static C Configure<C>(C client, IPropertyResolver props, bool lenient, bool ignoreUnsupported) where C : SshClient {
		SshConfigFileReader.Configure<C>(client, props, lenient, ignoreUnsupported);
		SshConfigFileReader.ConfigureKeyExchanges<C>(client, props, lenient, ClientBuilder.Dh2kex, ignoreUnsupported);
		SetupClientHeartbeat<C>(client, props);
		return client;
	}
}
