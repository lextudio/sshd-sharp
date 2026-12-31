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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;

/// <summary>Watches for changes in a configuration file and automatically reloads any changes</summary>
public class ConfigFileHostEntryResolver : ModifiableFileWatcher, IHostConfigEntryResolver {
	private readonly AtomicReference<IHostConfigEntryResolver> delegateHolder = new AtomicReference<IHostConfigEntryResolver>(IHostConfigEntryResolver.Empty);

	public ConfigFileHostEntryResolver(global::Sharpen.Path file) : this(file, IoUtils.EmptyLinkOptions) {
	}

	public ConfigFileHostEntryResolver(global::Sharpen.Path file, params LinkOption[] options) : base(file, options) {
	}

	public virtual HostConfigEntry ResolveEffectiveHost(string host, int port, SocketAddress localAddress, string username, string proxyJump, IAttributeRepository context) {
		try {
			IHostConfigEntryResolver @delegate = Objects.RequireNonNull<IHostConfigEntryResolver>(ResolveEffectiveResolver(host, port, username, proxyJump), "No delegate");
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

	protected internal virtual IHostConfigEntryResolver ResolveEffectiveResolver(string host, int port, string username, string proxyJump) {
		if (CheckReloadRequired()) {
			delegateHolder.Set(IHostConfigEntryResolver.Empty);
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
