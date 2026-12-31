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
namespace SshdSharp.Common.Util.Security;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using IOptionalFeature = SshdSharp.Common.IOptionalFeature;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractSecurityProviderRegistrar : AbstractLoggingBean, ISecurityProviderRegistrar {
	protected internal readonly Map<string, object> props = new TreeMap<string, object>(Strings.CASE_INSENSITIVE_ORDER);

	protected internal readonly Map<System.Type, Map<string, bool?>> supportedEntities = new HashMap<System.Type, Map<string, bool?>>();

	protected internal readonly AtomicReference<Provider> providerHolder = new AtomicReference<Provider>(null);

	private readonly string name;

	protected internal AbstractSecurityProviderRegistrar(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name provided");
	}

	public string Name => name;

	public virtual Map<string, object> Properties => props;

	public virtual bool IsSecurityEntitySupported(System.Type entityType, string name) {
		Map<string, bool?> supportMap;
		lock (supportedEntities) {
			supportMap = supportedEntities.ComputeIfAbsent(entityType, new FunctionLambda<System.Type, Map<string, bool?>>((k) => new TreeMap<string, bool?>(Strings.CASE_INSENSITIVE_ORDER)));
		}
		bool? supportFlag;
		lock (supportMap) {
			supportFlag = supportMap.ComputeIfAbsent(name, new FunctionLambda<string, bool?>((k) => ISecurityProviderRegistrar.IsSecurityEntitySupported(this, entityType, name, ((ISecurityProviderRegistrar)this).GetDefaultSecurityEntitySupportValue(entityType))));
		}
		return supportFlag.Value;
	}

	/// <summary>
	/// Attempts to see if a provider with this name already registered. If not, then uses reflection API in order to
	/// load and instantiate the specified <c>providerClassName</c>
	/// </summary>
	/// <param name="providerClassName">
	/// The fully-qualified class name to instantiate if a provider not already
	///                                       registered
	/// </param>
	/// <returns>
	/// The resolved <c>Provider</c> instance - Note: the result is
	///                                       cached - i.e., successful resolution result will not cause the code
	///                                       to re-resolve the provider
	/// </returns>
	/// <exception cref="System.NotSupportedException">If registrar not supported</exception>
	/// <seealso cref="IOptionalFeature.IsSupported"/>
	/// <seealso cref="AbstractSecurityProviderRegistrar.CreateProviderInstance"/>
	/// <remarks>Throws <c>ReflectiveOperationException</c> If failed to instantiate the provider</remarks>
	protected internal virtual Provider GetOrCreateProvider(string providerClassName) {
		if (!IsSupported) {
			throw new System.NotSupportedException("Provider not supported");
		}
		Provider provider;
		bool created = false;
		lock (providerHolder) {
			provider = providerHolder.Get();
			if (provider != null) {
				return provider;
			}
			provider = Security.GetProvider(((ISecurityProviderChoice)this).ProviderName);
			if (provider == null) {
				provider = CreateProviderInstance(providerClassName);
				created = true;
			}
			providerHolder.Set(provider);
		}
		if (created) {
			log.Info("getOrCreateProvider({}) created instance of {}", Name, providerClassName);
		}
		else {
			log.Info("getOrCreateProvider({}) resolved instance of {}", Name, provider.GetType().GetName());
		}
		return provider;
	}

	protected internal virtual Provider CreateProviderInstance(string providerClassName) {
		return ISecurityProviderChoice.CreateProviderInstance(this.GetType(), providerClassName);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Name + "]";
	}

	public abstract Provider SecurityProvider { get; }

	public abstract bool IsSupported { get; }
}
