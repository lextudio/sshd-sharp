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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractSecurityProviderRegistrar : AbstractLoggingBean, SecurityProviderRegistrar {
	protected internal readonly Map<string, object> props = new TreeMap<string, object>(Strings.CASE_INSENSITIVE_ORDER);

	protected internal readonly Map<System.Type, Map<string, bool?>> supportedEntities = new HashMap<System.Type, Map<string, bool?>>();

	protected internal readonly AtomicReference<Provider> providerHolder = new AtomicReference<Provider>(null);

	private readonly string name;

	protected internal AbstractSecurityProviderRegistrar(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name provided");
	}

	public string GetName() {
		return name;
	}

	public virtual Map<string, object> GetProperties() {
		return props;
	}

	public virtual bool IsSecurityEntitySupported(System.Type entityType, string name) {
		Map<string, bool?> supportMap;
		lock (supportedEntities) {
			supportMap = supportedEntities.ComputeIfAbsent(entityType, new FunctionLambda<System.Type, Map<string, bool?>>((k) => new TreeMap<string, bool?>(Strings.CASE_INSENSITIVE_ORDER)));
		}
		bool? supportFlag;
		lock (supportMap) {
			supportFlag = supportMap.ComputeIfAbsent(name, new FunctionLambda<string, bool?>((k) => SecurityProviderRegistrar.IsSecurityEntitySupported(this, entityType, name, ((SecurityProviderRegistrar)this).GetDefaultSecurityEntitySupportValue(entityType))));
		}
		return supportFlag.Value;
	}

	/*
	 * Attempts to see if a provider with this name already registered. If not, then uses reflection API in order to
	 * load and instantiate the specified <tt>providerClassName</tt>
	 *
	 * @param  providerClassName             The fully-qualified class name to instantiate if a provider not already
	 *                                       registered
	 * @return                               The resolved {@link Provider} instance - <B>Note:</B> the result is
	 *                                       <U>cached</U> - i.e., successful resolution result will not cause the code
	 *                                       to re-resolve the provider
	 * @throws ReflectiveOperationException  If failed to instantiate the provider
	 * @throws UnsupportedOperationException If registrar not supported
	 * @see                                  #isSupported()
	 * @see                                  Security#getProvider(String)
	 * @see                                  #createProviderInstance(String)
	 */
	protected internal virtual Provider GetOrCreateProvider(string providerClassName) {
		if (!IsSupported()) {
			throw new System.NotSupportedException("Provider not supported");
		}
		Provider provider;
		bool created = false;
		lock (providerHolder) {
			provider = providerHolder.Get();
			if (provider != null) {
				return provider;
			}
			provider = Security.GetProvider(((SecurityProviderChoice)this).GetProviderName());
			if (provider == null) {
				provider = CreateProviderInstance(providerClassName);
				created = true;
			}
			providerHolder.Set(provider);
		}
		if (created) {
			log.Info("getOrCreateProvider({}) created instance of {}", GetName(), providerClassName);
		}
		else {
			log.Info("getOrCreateProvider({}) resolved instance of {}", GetName(), provider.GetType().GetName());
		}
		return provider;
	}

	protected internal virtual Provider CreateProviderInstance(string providerClassName) {
		return SecurityProviderChoice.CreateProviderInstance(this.GetType(), providerClassName);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetName() + "]";
	}

	public abstract Provider GetSecurityProvider();

	public abstract bool IsSupported();
}
