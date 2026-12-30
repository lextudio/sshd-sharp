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
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using SessionHeartbeatController = SshdSharp.Common.Session.SessionHeartbeatController;
using SshClient = SshdSharp.Client.SshClient;
using SshConfigFileReader = SshdSharp.Common.Config.SshConfigFileReader;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class SshClientConfigFileReader {
	public const string SETENV_PROP = "SetEnv";

	public const string SENDENV_PROP = "SendEnv";

	public const string REQUEST_TTY_OPTION = "RequestTTY";

	public static readonly global::SshdSharp.Common.Property<Duration> CLIENT_LIVECHECK_INTERVAL_PROP = global::SshdSharp.Common.Property.Duration("ClientAliveInterval", Duration.ZERO);

	public static readonly global::SshdSharp.Common.Property<bool?> CLIENT_LIVECHECK_USE_NULLS = global::SshdSharp.Common.Property.Bool("ClientAliveUseNullPackets", false);

	public static readonly global::SshdSharp.Common.Property<Duration> CLIENT_LIVECHECK_REPLIES_WAIT = global::SshdSharp.Common.Property.Duration("ClientAliveReplyWait", Duration.ZERO);

	public const long DEFAULT_LIVECHECK_REPLY_WAIT = 0L;

	private SshClientConfigFileReader() {
		throw new System.NotSupportedException("No instance allowed");
	}

	public static C SetupClientHeartbeat<C>(C client, PropertyResolver props) where C : SshClient {
		if ((client == null) || (props == null)) {
			return client;
		}
		Duration interval = CLIENT_LIVECHECK_INTERVAL_PROP.GetRequired(props);
		if (GenericUtils.IsNegativeOrNull(interval)) {
			return client;
		}
		if (CLIENT_LIVECHECK_USE_NULLS.GetRequired(props).Value) {
			CommonModuleProperties.SESSION_HEARTBEAT_TYPE.Set(client, SessionHeartbeatController.HeartbeatType.IGNORE);
			CommonModuleProperties.SESSION_HEARTBEAT_INTERVAL.Set(client, interval);
		}
		else {
			CoreModuleProperties.HEARTBEAT_INTERVAL.Set(client, interval);
			interval = CLIENT_LIVECHECK_REPLIES_WAIT.GetRequired(props);
			if (!GenericUtils.IsNegativeOrNull(interval)) {
				CoreModuleProperties.HEARTBEAT_REPLY_WAIT.Set(client, interval);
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

	public static C Configure<C>(C client, PropertyResolver props, bool lenient, bool ignoreUnsupported) where C : SshClient {
		SshConfigFileReader.Configure<C>(client, props, lenient, ignoreUnsupported);
		SshConfigFileReader.ConfigureKeyExchanges<C>(client, props, lenient, ClientBuilder.DH2KEX, ignoreUnsupported);
		SetupClientHeartbeat<C>(client, props);
		return client;
	}
}
