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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;

/// <summary>
/// A wrapper that exposes a read-only <c>Map</c> access to the system properties. Any attempt to modify it will throw
/// <see cref="System.NotSupportedException"/>. The mapper uses the <see cref="SyspropsMapWrapper.SyspropsMappedPrefix"/> to filter and access' only
/// these properties, ignoring all others
/// </summary>
public sealed class SyspropsMapWrapper : Map<string, object> {
	/// <summary>Prefix of properties used by the mapper to identify SSHD related settings</summary>
	[Sharpen.JavaName("SYSPROPS_MAPPED_PREFIX")] public const string SyspropsMappedPrefix = "org.apache.sshd.config";

	/// <summary>
	/// Exposes the &quot;raw&quot; system properties as a <see cref="IPropertyResolver"/> without any further filtering
	/// </summary>
	[Sharpen.JavaName("RAW_PROPS_RESOLVER")] public static readonly IPropertyResolver RawPropsResolver = PropertyResolverUtils.ToPropertyResolver(JavaSystem.GetProperties());

	/// <summary>The one and only wrapper instance</summary>
	[Sharpen.JavaName("INSTANCE")] public static readonly SyspropsMapWrapper Instance = new SyspropsMapWrapper();

	internal sealed class PropertyResolver_1 : IPropertyResolver {
		internal PropertyResolver_1() {
		}

		public Map<string, object> Properties => Instance;

		public IPropertyResolver ParentPropertyResolver => null;

		public override string ToString() {
			return "SYSPROPS";
		}
	}

	/// <summary>A <see cref="IPropertyResolver"/> with no parent that exposes the system properties</summary>
	[Sharpen.JavaName("SYSPROPS_RESOLVER")] public static readonly IPropertyResolver SyspropsResolver = new PropertyResolver_1();

	private SyspropsMapWrapper() {
	}

	public void Clear() {
		throw new System.NotSupportedException("sysprops#clear() N/A");
	}

	public bool ContainsKey(object key) {
		return Get(key) != null;
	}

	public bool ContainsValue(object value) {
		// not the most efficient implementation, but we do not expect it to be called much
		Properties props = JavaSystem.GetProperties();
		foreach (string key in props.StringPropertyNames()) {
			if (!IsMappedSyspropKey(key)) {
				continue;
			}
			object v = props.GetProperty(key);
			if (Objects.Equals(v, value)) {
				return true;
			}
		}
		return false;
	}

	public Set<Map.Entry<string, object>> EntrySet() {
		Properties props = JavaSystem.GetProperties();
		// return a copy in order to avoid concurrent modifications
		Set<Map.Entry<string, object>> entries = new TreeSet<Map.Entry<string, object>>(MapEntryUtils.ByKeyEntryComparator<object>());
		foreach (string key in props.StringPropertyNames()) {
			if (!IsMappedSyspropKey(key)) {
				continue;
			}
			object v = props.GetProperty(key);
			if (v != null) {
				string unmappedKey = GetUnmappedSyspropKey(key);
				entries.Add(new AbstractMap.SimpleImmutableEntry<string, object>(unmappedKey, v));
			}
		}
		return entries;
	}

	public object Get(object key) {
		string propName = GetMappedSyspropKey(key);
		return (key is string) ? JavaSystem.GetProperty(propName) : null;
	}

	public bool IsEmpty() {
		return GenericUtils.IsEmpty(KeySet());
	}

	public Set<string> KeySet() {
		return JavaSystem.GetProperties().StringPropertyNames().Stream().Filter(new PredicateLambda<string>((a0_) => IsMappedSyspropKey(a0_))).Map<string>(new FunctionLambda<string, string>((a0_) => GetUnmappedSyspropKey(a0_))).Collect<Set<string>, object>(Collectors.ToSet<string>());
	}

	public object Put(string key, object value) {
		throw new System.NotSupportedException("sysprops#put(" + key + ")[" + value + "] N/A");
	}

	public void PutAll<T0_, T1_>(Map<T0_, T1_> m) {
		throw new System.NotSupportedException("sysprops#putAll(" + m + ") N/A");
	}

	public object Remove(object key) {
		throw new System.NotSupportedException("sysprops#remove(" + key + ") N/A");
	}

	public int Size() {
		return GenericUtils.Size(KeySet());
	}

	public Collection<object> Values() {
		Properties props = JavaSystem.GetProperties();
		// return a copy in order to avoid concurrent modifications
		return props.StringPropertyNames().Stream().Filter(new PredicateLambda<string>((a0_) => IsMappedSyspropKey(a0_))).Map<object>(new FunctionLambda<string, object>((arg0) => props.Get(arg0))).Collect<List<object>, object>(Collectors.ToList<object>());
	}

	public override string ToString() {
		return Objects.ToString(EntrySet(), null);
	}

	/// <param name="key">Key to be tested</param>
	/// <returns>
	/// <c>true</c> if key starts with <see cref="SyspropsMapWrapper.SyspropsMappedPrefix"/> and continues with a dot followed by
	///             some characters
	/// </returns>
	public static bool IsMappedSyspropKey(string key) {
		return (GenericUtils.Length(Strings.Chars(key)) > (SyspropsMappedPrefix.Length + 1)) && key.StartsWithOrdinal(SyspropsMappedPrefix) && (key[SyspropsMappedPrefix.Length] == '.');
	}

	/// <param name="key">Key to be transformed</param>
	/// <returns>The &quot;pure&quot; key name if a mapped one, same as input otherwise</returns>
	/// <seealso cref="SyspropsMapWrapper.IsMappedSyspropKey"/>
	public static string GetUnmappedSyspropKey(object key) {
		string s = Objects.ToString(key);
		return IsMappedSyspropKey(s) ? s.Substring(SyspropsMappedPrefix.Length + 1) : s;
	}

	/// <param name="key">The original key</param>
	/// <returns>A key prefixed by <see cref="SyspropsMapWrapper.SyspropsMappedPrefix"/></returns>
	/// <seealso cref="SyspropsMapWrapper.IsMappedSyspropKey"/>
	public static string GetMappedSyspropKey(object key) {
		return SyspropsMappedPrefix + "." + key;
	}
}
