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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;

/*
 * Watches for changes in a configuration file and automatically reloads any changes
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ConfigFileHostEntryResolver : ModifiableFileWatcher, HostConfigEntryResolver {
	private readonly AtomicReference<HostConfigEntryResolver> delegateHolder = new AtomicReference<HostConfigEntryResolver>(HostConfigEntryResolver.EMPTY);

	public ConfigFileHostEntryResolver(global::Sharpen.Path file) : this(file, IoUtils.EMPTY_LINK_OPTIONS) {
	}

	public ConfigFileHostEntryResolver(global::Sharpen.Path file, params LinkOption[] options) : base(file, options) {
	}

	public virtual HostConfigEntry ResolveEffectiveHost(string host, int port, SocketAddress localAddress, string username, string proxyJump, AttributeRepository context) {
		try {
			HostConfigEntryResolver @delegate = Objects.RequireNonNull<HostConfigEntryResolver>(ResolveEffectiveResolver(host, port, username, proxyJump), "No delegate");
			HostConfigEntry entry = @delegate.ResolveEffectiveHost(host, port, localAddress, username, proxyJump, context);
			if (log.IsDebugEnabled()) {
				log.Debug("resolveEffectiveHost({}@{}:{}/{}) => {}", username, host, port, proxyJump, entry);
			}
			return entry;
		}
		catch (System.Exception e) {
			Debug("resolveEffectiveHost({}@{}:{}/{}) failed ({}) to resolve: {}", username, host, port, proxyJump, e.GetType().GetSimpleName(), e.Message, e);
			if (e is System.IO.IOException) {
				throw (System.IO.IOException)e;
			}
			else {
				throw new System.IO.IOException(Throwables.TextOf(e), e);
			}
		}
	}

	protected internal virtual HostConfigEntryResolver ResolveEffectiveResolver(string host, int port, string username, string proxyJump) {
		if (CheckReloadRequired()) {
			delegateHolder.Set(HostConfigEntryResolver.EMPTY);
			// start fresh
			global::Sharpen.Path path = Path;
			if (Exists()) {
				Collection<HostConfigEntry> entries = ReloadHostConfigEntries(path, host, port, username, proxyJump);
				if (GenericUtils.Size(entries) > 0) {
					delegateHolder.Set(HostConfigEntry.ToHostConfigEntryResolver(entries));
				}
			}
			else {
				log.Info("resolveEffectiveResolver({}@{}:{}/{}) no configuration file at {}", username, host, port, proxyJump, path);
			}
		}
		return delegateHolder.Get();
	}

	protected internal virtual List<HostConfigEntry> ReloadHostConfigEntries(global::Sharpen.Path path, string host, int port, string username, string proxyJump) {
		List<HostConfigEntry> entries = HostConfigEntry.ReadHostConfigEntries(path);
		log.Info("resolveEffectiveResolver({}@{}:{}) loaded {} entries from {}", username, host, port, GenericUtils.Size(entries), path);
		UpdateReloadAttributes();
		return entries;
	}
}
