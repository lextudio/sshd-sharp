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
namespace SshdSharp.Common.Config;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

public sealed class VersionProperties {
	/// <summary>Property used to hold the reported version</summary>
	[Sharpen.JavaName("REPORTED_VERSION")] public const string ReportedVersion = "sshd-version";

	internal sealed class LazyVersionPropertiesHolder {
		[Sharpen.JavaName("PROPERTIES")] internal static readonly NavigableMap<string, string> Properties = Collections.UnmodifiableNavigableMap<string, string>(LoadVersionProperties(typeof(VersionProperties.LazyVersionPropertiesHolder)));

		internal LazyVersionPropertiesHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}

		internal static NavigableMap<string, string> LoadVersionProperties(System.Type anchor) {
			return LoadVersionProperties(anchor, ThreadUtils.IterateDefaultClassLoaders(anchor));
		}

		internal static NavigableMap<string, string> LoadVersionProperties(System.Type anchor, Iterator<ClassLoader> loaders) {
			while ((loaders != null) && loaders.HasNext()) {
				ClassLoader cl = loaders.Next();
				global::Sharpen.Properties props;
				try {
					using (InputStream input = cl.GetResourceAsStream("org/apache/sshd/sshd-version.properties"))
					{
						if (input == null) {
							continue;
						}
						props = new global::Sharpen.Properties();
						props.Load(input);
					}
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					Logger log = LoggerFactory.GetLogger(anchor);
					log.Warn("Failed ({}) to load version properties from {}: {}", e.GetType().GetSimpleName(), cl, e.Message);
					if (log.IsDebugEnabled()) {
						log.Debug("Version property failure details for loader={}", cl, e);
					}
					continue;
				}
				NavigableMap<string, string> result = new TreeMap<string, string>(Strings.CASE_INSENSITIVE_ORDER);
				foreach (string key in props.StringPropertyNames()) {
					string propValue = props.GetProperty(key);
					string value = GenericUtils.TrimToEmpty(propValue);
					if (GenericUtils.IsEmpty(Strings.Chars(value))) {
						continue;
						// we have no need for empty values
					}
					string prev = result.Put(key, value);
					if (prev != null) {
						Logger log = LoggerFactory.GetLogger(anchor);
						log.Warn("Multiple values for key={}: current={}, previous={}", key, value, prev);
					}
				}
				return result;
			}
			return Collections.EmptyNavigableMap<string, string>();
		}
	}

	private VersionProperties() {
		throw new System.NotSupportedException("No instance");
	}

	/// <returns>
	/// A case insensitive un-modifiable <c>NavigableMap</c> of the <c>sshd-version.properties</c> data
	/// </returns>
	public static NavigableMap<string, string> GetVersionProperties() {
		return VersionProperties.LazyVersionPropertiesHolder.Properties;
	}
}
