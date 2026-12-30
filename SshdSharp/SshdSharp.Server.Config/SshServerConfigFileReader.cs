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
namespace SshdSharp.Server.Config;

using Sharpen;
using AcceptAllForwardingFilter = SshdSharp.Server.Forward.AcceptAllForwardingFilter;
using AgentForwardingFilter = SshdSharp.Server.Forward.AgentForwardingFilter;
using ConfigFileReaderSupport = SshdSharp.Common.Config.ConfigFileReaderSupport;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using ForwardingFilter = SshdSharp.Server.Forward.ForwardingFilter;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using ServerBuilder = SshdSharp.Server.ServerBuilder;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;
using SessionHeartbeatController = SshdSharp.Common.Session.SessionHeartbeatController;
using SshConfigFileReader = SshdSharp.Common.Config.SshConfigFileReader;
using SshServer = SshdSharp.Server.SshServer;
using TcpForwardingFilter = SshdSharp.Server.Forward.TcpForwardingFilter;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using X11ForwardingFilter = SshdSharp.Server.Forward.X11ForwardingFilter;

/*
 * Reads and interprets some useful configurations from an OpenSSH configuration file.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="http://www.freebsd.org/cgi/man.cgi?query=sshd_config&sektion=5">sshd_config(5)</a>
 */
public sealed class SshServerConfigFileReader {
	// Some well known configuration properties names and values
	public static readonly global::SshdSharp.Common.Property<string> ALLOW_TCP_FORWARDING_CONFIG_PROP = global::SshdSharp.Common.Property.String("AllowTcpForwarding", "yes");

	public static readonly global::SshdSharp.Common.Property<string> ALLOW_AGENT_FORWARDING_CONFIG_PROP = global::SshdSharp.Common.Property.String("AllowAgentForwarding", "yes");

	public static readonly global::SshdSharp.Common.Property<string> ALLOW_X11_FORWARDING_CONFIG_PROP = global::SshdSharp.Common.Property.String("X11Forwarding", "no");

	public static readonly global::SshdSharp.Common.Property<string> BANNER_CONFIG_PROP = global::SshdSharp.Common.Property.String("Banner");

	public static readonly global::SshdSharp.Common.Property<string> VISUAL_HOST_KEY = global::SshdSharp.Common.Property.String("VisualHostKey", "no");

	public static readonly global::SshdSharp.Common.Property<Duration> SERVER_ALIVE_INTERVAL_PROP = global::SshdSharp.Common.Property.Duration("ServerAliveInterval");

	public static readonly global::SshdSharp.Common.Property<int?> SFTP_FORCED_VERSION_PROP = global::SshdSharp.Common.Property.Integer("sftp-version");

	private SshServerConfigFileReader() {
		throw new System.NotSupportedException("No instance allowed");
	}

	public static S SetupServerHeartbeat<S>(S server, PropertyResolver props) where S : ServerFactoryManager {
		if ((server == null) || (props == null)) {
			return server;
		}
		Duration interval = SERVER_ALIVE_INTERVAL_PROP.GetOrNull(props);
		if (interval == null || GenericUtils.IsNegativeOrNull(interval)) {
			return server;
		}
		server.SetSessionHeartbeat(SessionHeartbeatController.HeartbeatType.IGNORE, interval);
		return server;
	}

	public static S SetupServerHeartbeat<S>(S server, Map<string, object> options) where S : ServerFactoryManager {
		if ((server == null) || MapEntryUtils.IsEmpty(options)) {
			return server;
		}
		return SetupServerHeartbeat<S>(server, PropertyResolverUtils.ToPropertyResolver(options));
	}

	public static S SetupSftpSubsystem<S>(S server, PropertyResolver props) where S : ServerFactoryManager {
		if ((server == null) || (props == null)) {
			return server;
		}
		int? version = SFTP_FORCED_VERSION_PROP.GetOrNull(props);
		if (version != null && version.Value >= 0) {
			SFTP_FORCED_VERSION_PROP.Set(server, version);
		}
		return server;
	}

	public static S Configure<S>(S server, PropertyResolver props, bool lenient, bool ignoreUnsupported) where S : SshServer {
		SshConfigFileReader.Configure<S>(server, props, lenient, ignoreUnsupported);
		SshConfigFileReader.ConfigureKeyExchanges<S>(server, props, lenient, ServerBuilder.DH2KEX, ignoreUnsupported);
		SetupServerHeartbeat<S>(server, props);
		return server;
	}

	public static ForwardingFilter ResolveServerForwarding(PropertyResolver options) {
		if (PropertyResolver.IsEmpty(options)) {
			return AcceptAllForwardingFilter.INSTANCE;
		}
		AgentForwardingFilter agentFilter = ResolveAgentForwardingFilter(options);
		TcpForwardingFilter tcpFilter = ResolveTcpForwardingFilter(options);
		X11ForwardingFilter x11Filter = ResolveX11ForwardingFilter(options);
		return ForwardingFilter.AsForwardingFilter(agentFilter, x11Filter, tcpFilter);
	}

	public static AgentForwardingFilter ResolveAgentForwardingFilter(PropertyResolver options) {
		string value = ALLOW_AGENT_FORWARDING_CONFIG_PROP.GetRequired(options);
		return AgentForwardingFilter.Of(ConfigFileReaderSupport.ParseBooleanValue(value));
	}

	public static TcpForwardingFilter ResolveTcpForwardingFilter(PropertyResolver options) {
		string value = ALLOW_TCP_FORWARDING_CONFIG_PROP.GetRequired(options);
		TcpForwardingFilter filter = AllowTcpForwardingValue.FromString(value);
		ValidateUtils.CheckNotNull<TcpForwardingFilter>(filter, "Unknown %s value: %s", ALLOW_TCP_FORWARDING_CONFIG_PROP, value);
		return filter;
	}

	public static X11ForwardingFilter ResolveX11ForwardingFilter(PropertyResolver options) {
		string value = ALLOW_X11_FORWARDING_CONFIG_PROP.GetRequired(options);
		return X11ForwardingFilter.Of(ConfigFileReaderSupport.ParseBooleanValue(value));
	}

	public static object ResolveBanner(PropertyResolver options) {
		string bannerOption = BANNER_CONFIG_PROP.GetOrNull(options);
		if (GenericUtils.IsEmpty(Strings.Chars(bannerOption))) {
			bannerOption = VISUAL_HOST_KEY.GetRequired(options);
			if (ConfigFileReaderSupport.ParseBooleanValue(bannerOption)) {
				bannerOption = CoreModuleProperties.AUTO_WELCOME_BANNER_VALUE;
			}
			else {
				bannerOption = null;
			}
		}
		if (GenericUtils.IsEmpty(Strings.Chars(bannerOption))) {
			return "Welcome to SSHD\n";
		}
		else if (PropertyResolverUtils.IsNoneValue(bannerOption)) {
			return null;
		}
		else if (CoreModuleProperties.AUTO_WELCOME_BANNER_VALUE.EqualsIgnoreCase(bannerOption)) {
			return bannerOption;
		}
		else if (bannerOption != null) {
			return Paths.Get(bannerOption);
		}
		else {
			return null;
		}
	}
}
