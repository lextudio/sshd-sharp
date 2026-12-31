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
using ConfigFileReaderSupport = SshdSharp.Common.Config.ConfigFileReaderSupport;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAgentForwardingFilter = SshdSharp.Server.Forward.IAgentForwardingFilter;
using IForwardingFilter = SshdSharp.Server.Forward.IForwardingFilter;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using IServerFactoryManager = SshdSharp.Server.IServerFactoryManager;
using ISessionHeartbeatController = SshdSharp.Common.Session.ISessionHeartbeatController;
using ITcpForwardingFilter = SshdSharp.Server.Forward.ITcpForwardingFilter;
using IX11ForwardingFilter = SshdSharp.Server.Forward.IX11ForwardingFilter;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using ServerBuilder = SshdSharp.Server.ServerBuilder;
using SshConfigFileReader = SshdSharp.Common.Config.SshConfigFileReader;
using SshServer = SshdSharp.Server.SshServer;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Reads and interprets some useful configurations from an OpenSSH configuration file.</summary>
/// <seealso href="http://www.freebsd.org/cgi/man.cgi?query=sshd_config&amp;sektion=5"/>
public sealed class SshServerConfigFileReader {
	// Some well known configuration properties names and values
	[Sharpen.JavaName("ALLOW_TCP_FORWARDING_CONFIG_PROP")] public static readonly global::SshdSharp.Common.IProperty<string> AllowTcpForwardingConfigProp = global::SshdSharp.Common.IProperty.String("AllowTcpForwarding", "yes");

	[Sharpen.JavaName("ALLOW_AGENT_FORWARDING_CONFIG_PROP")] public static readonly global::SshdSharp.Common.IProperty<string> AllowAgentForwardingConfigProp = global::SshdSharp.Common.IProperty.String("AllowAgentForwarding", "yes");

	[Sharpen.JavaName("ALLOW_X11_FORWARDING_CONFIG_PROP")] public static readonly global::SshdSharp.Common.IProperty<string> AllowX11ForwardingConfigProp = global::SshdSharp.Common.IProperty.String("X11Forwarding", "no");

	[Sharpen.JavaName("BANNER_CONFIG_PROP")] public static readonly global::SshdSharp.Common.IProperty<string> BannerConfigProp = global::SshdSharp.Common.IProperty.String("Banner");

	[Sharpen.JavaName("VISUAL_HOST_KEY")] public static readonly global::SshdSharp.Common.IProperty<string> VisualHostKey = global::SshdSharp.Common.IProperty.String("VisualHostKey", "no");

	[Sharpen.JavaName("SERVER_ALIVE_INTERVAL_PROP")] public static readonly global::SshdSharp.Common.IProperty<Duration> ServerAliveIntervalProp = global::SshdSharp.Common.IProperty.Duration("ServerAliveInterval");

	[Sharpen.JavaName("SFTP_FORCED_VERSION_PROP")] public static readonly global::SshdSharp.Common.IProperty<int?> SftpForcedVersionProp = global::SshdSharp.Common.IProperty.Integer("sftp-version");

	private SshServerConfigFileReader() {
		throw new System.NotSupportedException("No instance allowed");
	}

	public static S SetupServerHeartbeat<S>(S server, IPropertyResolver props) where S : IServerFactoryManager {
		if ((server == null) || (props == null)) {
			return server;
		}
		Duration interval = ServerAliveIntervalProp.GetOrNull(props);
		if (interval == null || GenericUtils.IsNegativeOrNull(interval)) {
			return server;
		}
		server.SetSessionHeartbeat(ISessionHeartbeatController.HeartbeatType.Ignore, interval);
		return server;
	}

	public static S SetupServerHeartbeat<S>(S server, Map<string, object> options) where S : IServerFactoryManager {
		if ((server == null) || MapEntryUtils.IsEmpty(options)) {
			return server;
		}
		return SetupServerHeartbeat<S>(server, PropertyResolverUtils.ToPropertyResolver(options));
	}

	public static S SetupSftpSubsystem<S>(S server, IPropertyResolver props) where S : IServerFactoryManager {
		if ((server == null) || (props == null)) {
			return server;
		}
		int? version = SftpForcedVersionProp.GetOrNull(props);
		if (version != null && version.Value >= 0) {
			SftpForcedVersionProp.Set(server, version);
		}
		return server;
	}

	public static S Configure<S>(S server, IPropertyResolver props, bool lenient, bool ignoreUnsupported) where S : SshServer {
		SshConfigFileReader.Configure<S>(server, props, lenient, ignoreUnsupported);
		SshConfigFileReader.ConfigureKeyExchanges<S>(server, props, lenient, ServerBuilder.Dh2kex, ignoreUnsupported);
		SetupServerHeartbeat<S>(server, props);
		return server;
	}

	public static IForwardingFilter ResolveServerForwarding(IPropertyResolver options) {
		if (IPropertyResolver.IsEmpty(options)) {
			return AcceptAllForwardingFilter.Instance;
		}
		IAgentForwardingFilter agentFilter = ResolveAgentForwardingFilter(options);
		ITcpForwardingFilter tcpFilter = ResolveTcpForwardingFilter(options);
		IX11ForwardingFilter x11Filter = ResolveX11ForwardingFilter(options);
		return IForwardingFilter.AsForwardingFilter(agentFilter, x11Filter, tcpFilter);
	}

	public static IAgentForwardingFilter ResolveAgentForwardingFilter(IPropertyResolver options) {
		string value = AllowAgentForwardingConfigProp.GetRequired(options);
		return IAgentForwardingFilter.Of(ConfigFileReaderSupport.ParseBooleanValue(value));
	}

	public static ITcpForwardingFilter ResolveTcpForwardingFilter(IPropertyResolver options) {
		string value = AllowTcpForwardingConfigProp.GetRequired(options);
		ITcpForwardingFilter filter = AllowTcpForwardingValue.FromString(value);
		ValidateUtils.CheckNotNull<ITcpForwardingFilter>(filter, "Unknown %s value: %s", AllowTcpForwardingConfigProp, value);
		return filter;
	}

	public static IX11ForwardingFilter ResolveX11ForwardingFilter(IPropertyResolver options) {
		string value = AllowX11ForwardingConfigProp.GetRequired(options);
		return IX11ForwardingFilter.Of(ConfigFileReaderSupport.ParseBooleanValue(value));
	}

	public static object ResolveBanner(IPropertyResolver options) {
		string bannerOption = BannerConfigProp.GetOrNull(options);
		if (GenericUtils.IsEmpty(Strings.Chars(bannerOption))) {
			bannerOption = VisualHostKey.GetRequired(options);
			if (ConfigFileReaderSupport.ParseBooleanValue(bannerOption)) {
				bannerOption = CoreModuleProperties.AutoWelcomeBannerValue;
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
		else if (CoreModuleProperties.AutoWelcomeBannerValue.EqualsIgnoreCase(bannerOption)) {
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
