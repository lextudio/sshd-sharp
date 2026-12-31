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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public sealed class PropertyResolverUtils {
	[Sharpen.JavaName("NONE_VALUE")] public const string NoneValue = "none";

	/// <summary>
	/// Case insensitive <c>NavigableSet</c> of values considered <c>true</c> by <see cref="PropertyResolverUtils.ParseBoolean"/>
	/// </summary>
	[Sharpen.JavaName("TRUE_VALUES")] public static readonly NavigableSet<string> TrueValues = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, "true", "t", "yes", "y", "on"));

	/// <summary>
	/// Case insensitive <c>NavigableSet</c> of values considered <c>false</c> by <see cref="PropertyResolverUtils.ParseBoolean"/>
	/// </summary>
	[Sharpen.JavaName("FALSE_VALUES")] public static readonly NavigableSet<string> FalseValues = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, "false", "f", "no", "n", "off"));

	private PropertyResolverUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/// <param name="v">Value to examine</param>
	/// <returns><c>true</c> if equals to <c>#NONE_VALUE</c> - case insensitive</returns>
	public static bool IsNoneValue(string v) {
		return NoneValue.EqualsIgnoreCase(v);
	}

	/// <param name="resolver">The <see cref="IPropertyResolver"/> instance - ignored if <c>null</c></param>
	/// <param name="name">The property name</param>
	/// <param name="defaultValue">
	/// The default value to return if the specified property does not exist in the
	///                               properties map
	/// </param>
	/// <returns>The resolved property</returns>
	/// <seealso cref="PropertyResolverUtils.ToLong"/>
	/// <remarks>Throws <c>NumberFormatException</c> if malformed value</remarks>
	public static long GetLongProperty(IPropertyResolver resolver, string name, long defaultValue) {
		return ToLong(ResolvePropertyValue(resolver, name), defaultValue);
	}

	public static long GetLongProperty(Map<string, object> props, string name, long defaultValue) {
		return ToLong(ResolvePropertyValue(props, name), defaultValue);
	}

	/// <summary>Converts a generic object value to a <c>long</c> if possible:</summary>
	/// <param name="value">The resolved value - may be <c>null</c></param>
	/// <param name="defaultValue">The default to use if <c>null</c> resolved value</param>
	/// <returns>The resolved value</returns>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>If value is <c>null</c> the default is returned</description></item>
	///
	/// <item><description>If value is a <c>Number</c> then its <c>Number.longValue()</c> is returned</description></item>
	///
	/// <item><description>Otherwise, the value's <c>toString()</c> is parsed as a <c>long</c></description></item>
	/// </list><para>Throws <c>NumberFormatException</c> if malformed value</para>
	/// </remarks>
	public static long ToLong(object value, long defaultValue) {
		if (value == null) {
			return defaultValue;
		}
		else if (value is object) {
			return Number.LongValue(((object)value));
		}
		else {
			// we parse the string in case it is not a valid long value
			return Long.ParseLong(value.ToString());
		}
	}

	/// <param name="resolver">The <see cref="IPropertyResolver"/> instance - ignored if <c>null</c></param>
	/// <param name="name">The property name</param>
	/// <returns>The <c>Long</c> value or <c>null</c> if property not found</returns>
	/// <seealso cref="PropertyResolverUtils.ToLong"/>
	/// <remarks>Throws <c>NumberFormatException</c> if malformed value</remarks>
	public static long? GetLong(IPropertyResolver resolver, string name) {
		return ToLong(ResolvePropertyValue(resolver, name));
	}

	public static long? GetLong(Map<string, object> props, string name) {
		return ToLong(ResolvePropertyValue(props, name));
	}

	/// <summary>Converts a generic object into a <c>Long</c>:</summary>
	/// <param name="value">The resolved value - may be <c>null</c></param>
	/// <returns>The <c>Long</c> value or <c>null</c> if property not found</returns>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>If the value is <c>null</c> then returns <c>null</c>.</description></item>
	///
	/// <item><description>If the value is already a <c>Long</c> then it is returned as such.</description></item>
	///
	/// <item><description>If value is a <c>Number</c> then its <c>Number.longValue()</c> is wrapped as a <c>Long</c></description></item>
	///
	/// <item><description>Otherwise, the value's <c>toString()</c> is parsed as a <c>Long</c></description></item>
	/// </list><para>Throws <c>NumberFormatException</c> if malformed value</para>
	/// </remarks>
	public static long? ToLong(object value) {
		if (value == null) {
			return null;
		}
		else if (value is long) {
			return (long?)value;
		}
		else if (value is object) {
			return Number.LongValue(((object)value));
		}
		else {
			// we parse the string in case it is not a valid long value
			return Long.ValueOf(value.ToString());
		}
	}

	/// <summary>Converts an enumerated configuration value:</summary>
	/// <typeparam name="E">Type of enumerated value</typeparam>
	/// <param name="enumType">The enumerated class type</param>
	/// <param name="value">The configured value - ignored if <c>null</c></param>
	/// <param name="failIfNoMatch">Whether to fail if no matching name found</param>
	/// <param name="available">The available values to compare the name</param>
	/// <returns>The matching enumerated value - <c>null</c> if no match found</returns>
	/// <exception cref="System.ArgumentException">
	/// If value is neither <c>null</c>, nor the enumerated type nor a
	///                                  <c>CharSequence</c>
	/// </exception>
	/// <remarks>
	/// <list type="bullet">
	/// <para>
	/// <item><description>If value is <c>null</c> then return <c>null</c></description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>If value already of the expected type then simply cast and return it.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>If value is a <c>CharSequence</c> then convert it to a string and look for a matching enumerated value name
	/// - case insensitive.</description></item>
	/// </para>
	/// &gt;
	/// </list><para>Throws <c>NoSuchElementException</c> If no matching string name found and <c>failIfNoMatch</c> is <c>true</c></para>
	/// </remarks>
	public static E ToEnum<E>(System.Type enumType, object value, bool failIfNoMatch, Collection<E> available) where E : Sharpen.Enum {
		if (value == null) {
			return default;
		}
		else if (enumType.IsInstance(value)) {
			return ((E)enumType.Cast(value));
		}
		else if (value is CharSequence) {
			string name = value.ToString();
			if (GenericUtils.Size(available) > 0) {
				foreach (E v in available) {
					if (name.EqualsIgnoreCase(v.Name())) {
						return v;
					}
				}
			}
			if (failIfNoMatch) {
				throw new NoSuchElementException("No match found for " + enumType.GetSimpleName() + "[" + name + "]");
			}
			return default;
		}
		else {
			throw new System.ArgumentException("Bad value type for enum conversion: " + value.GetType().GetSimpleName());
		}
	}

	public static object UpdateProperty(IPropertyResolver resolver, string name, long value) {
		return UpdateProperty(resolver.Properties, name, value);
	}

	public static object UpdateProperty(Map<string, object> props, string name, long value) {
		return UpdateProperty(props, name, Long.ValueOf(value));
	}

	public static int GetIntProperty(IPropertyResolver resolver, string name, int defaultValue) {
		return ToInteger(ResolvePropertyValue(resolver, name), defaultValue);
	}

	public static int GetIntProperty(Map<string, object> props, string name, int defaultValue) {
		return ToInteger(ResolvePropertyValue(props, name), defaultValue);
	}

	public static int ToInteger(object value, int defaultValue) {
		if (value == null) {
			return defaultValue;
		}
		else if (value is object) {
			return Number.IntValue(((object)value));
		}
		else {
			// we parse the string in case this is NOT an integer
			return Integer.ParseInt(value.ToString());
		}
	}

	public static int? GetInteger(IPropertyResolver resolver, string name) {
		return ToInteger(ResolvePropertyValue(resolver, name));
	}

	public static int? GetInteger(Map<string, object> props, string name) {
		return ToInteger(ResolvePropertyValue(props, name));
	}

	public static int? ToInteger(object value) {
		if (value == null) {
			return null;
		}
		else if (value is int) {
			return (int?)value;
		}
		else if (value is object) {
			return Number.IntValue(((object)value));
		}
		else {
			// we parse the string in case this is NOT a valid integer string
			return Integer.ValueOf(value.ToString());
		}
	}

	public static object UpdateProperty(IPropertyResolver resolver, string name, int value) {
		return UpdateProperty(resolver.Properties, name, value);
	}

	public static object UpdateProperty(Map<string, object> props, string name, int value) {
		return UpdateProperty(props, name, Integer.ValueOf(value));
	}

	public static bool GetBooleanProperty(IPropertyResolver resolver, string name, bool defaultValue) {
		return ToBoolean(GetObject(resolver, name), defaultValue);
	}

	public static bool GetBooleanProperty(Map<string, object> props, string name, bool defaultValue) {
		return ToBoolean(GetObject(props, name), defaultValue);
	}

	/// <param name="value">The value to convert</param>
	/// <param name="defaultValue">
	/// The default value to return if value is <c>null</c> or and empty string, then returns the
	///                      default value.
	/// </param>
	/// <returns>The resolved value</returns>
	/// <seealso cref="PropertyResolverUtils.ToBoolean"/>
	public static bool ToBoolean(object value, bool defaultValue) {
		bool? @bool = ToBoolean(value);
		if (@bool == null) {
			return defaultValue;
		}
		else {
			return @bool.Value;
		}
	}

	public static bool? GetBoolean(IPropertyResolver resolver, string name) {
		object propValue = ResolvePropertyValue(resolver, name);
		return ToBoolean(propValue);
	}

	public static bool? GetBoolean(Map<string, object> props, string name) {
		object propValue = ResolvePropertyValue(props, name);
		return ToBoolean(propValue);
	}

	/// <summary>Attempts to convert the object into a <c>Boolean</c> value as follows:</summary>
	/// <param name="value">The value to be converted</param>
	/// <returns>The result - <c>null</c> if <c>null</c> or an empty string</returns>
	/// <exception cref="System.NotSupportedException">If value cannot be converted to a boolean - e.g., a number.</exception>
	/// <seealso cref="PropertyResolverUtils.ParseBoolean"/>
	/// <remarks>
	/// <list type="bullet">
	/// <para>
	/// <item><description>If <c>null</c> or an empty string then return <c>null</c>.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>If already a <c>Boolean</c> then return as-is</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>If a <c>CharSequence</c> then invoke <see cref="PropertyResolverUtils.ParseBoolean"/></description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>Otherwise, throws an <see cref="System.NotSupportedException"/></description></item>
	/// </para>
	/// </list>
	/// </remarks>
	public static bool? ToBoolean(object value) {
		if (value == null) {
			return null;
		}
		else if (value is bool) {
			return (bool?)value;
		}
		else if (value is CharSequence) {
			return ParseBoolean(value.ToString());
		}
		else {
			throw new System.NotSupportedException("Cannot convert " + value.GetType().GetSimpleName() + "[" + value + "] to boolean");
		}
	}

	/// <summary>
	/// Converts a string to a <c>Boolean</c> value by looking for it in either the <see cref="PropertyResolverUtils.TrueValues"/> or
	/// <see cref="PropertyResolverUtils.FalseValues"/>
	/// </summary>
	/// <param name="value">The value to parse</param>
	/// <returns>The result - <c>null</c> if value is <c>null</c>/empty</returns>
	/// <exception cref="System.ArgumentException">
	/// If non-empty string that does not match (case insensitive) either of the
	///                                  known values for boolean.
	/// </exception>
	public static bool? ParseBoolean(string value) {
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return null;
		}
		else if (TrueValues.Contains(value)) {
			return Boolean.TRUE;
		}
		else if (FalseValues.Contains(value)) {
			return Boolean.FALSE;
		}
		else {
			throw new System.ArgumentException("Unknown boolean value: '" + value + "'");
		}
	}

	public static object UpdateProperty(IPropertyResolver resolver, string name, bool value) {
		return UpdateProperty(resolver.Properties, name, value);
	}

	public static object UpdateProperty(Map<string, object> props, string name, bool value) {
		return UpdateProperty(props, name, Boolean.ValueOf(value));
	}

	/// <param name="resolver">The <see cref="IPropertyResolver"/> to use - ignored if <c>null</c></param>
	/// <param name="name">The property name</param>
	/// <param name="defaultValue">The default value to return if property not set or empty</param>
	/// <returns>The set value (if not <c>null</c>/empty) or default one</returns>
	public static string GetStringProperty(IPropertyResolver resolver, string name, string defaultValue) {
		string value = GetString(resolver, name);
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return defaultValue;
		}
		else {
			return value;
		}
	}

	public static string GetStringProperty(Map<string, object> props, string name, string defaultValue) {
		object value = ResolvePropertyValue(props, name);
		if (value == null) {
			return defaultValue;
		}
		else {
			return Objects.ToString(value);
		}
	}

	public static Charset GetCharset(IPropertyResolver resolver, string name, Charset defaultValue) {
		object value = GetObject(resolver, name);
		return (value == null) ? defaultValue : ToCharset(value);
	}

	public static Charset GetCharset(Map<string, object> props, string name, Charset defaultValue) {
		object value = GetObject(props, name);
		return (value == null) ? defaultValue : ToCharset(value);
	}

	public static Charset ToCharset(object value) {
		if (value == null) {
			return null;
		}
		else if (value is Charset) {
			return (Charset)value;
		}
		else if (value is CharSequence) {
			return Charset.ForName(value.ToString());
		}
		else {
			throw new System.ArgumentException("Invalid charset conversion value: " + value);
		}
	}

	public static string GetString(IPropertyResolver resolver, string name) {
		object value = GetObject(resolver, name);
		return Objects.ToString(value, null);
	}

	public static string GetString(Map<string, object> props, string name) {
		object value = GetObject(props, name);
		return Objects.ToString(value, null);
	}

	public static object GetObject(IPropertyResolver resolver, string name) {
		return ResolvePropertyValue(resolver, name);
	}

	public static object GetObject(IPropertyResolver resolver, string name, object defaultValue) {
		object value = ResolvePropertyValue(resolver, name);
		return value != null ? value : defaultValue;
	}

	// for symmetrical reasons...
	public static object GetObject(Map<string, object> props, string name) {
		return ResolvePropertyValue(props, name);
	}

	public static object ResolvePropertyValue(Map<string, object> props, string name) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		return (props != null) ? props.Get(key) : null;
	}

	/// <param name="resolver">The <see cref="IPropertyResolver"/> instance</param>
	/// <param name="name">The property name</param>
	/// <param name="value">The new value - if <c>null</c> or an empty <c>CharSequence</c> the property is removed</param>
	/// <returns>The previous value - <c>null</c> if none</returns>
	public static object UpdateProperty(IPropertyResolver resolver, string name, object value) {
		return UpdateProperty(resolver.Properties, name, value);
	}

	public static object UpdateProperty(Map<string, object> props, string name, object value) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		if ((value == null) || ((value is CharSequence) && GenericUtils.IsEmpty((CharSequence)value))) {
			return props.Remove(key);
		}
		else {
			return props.Put(key, value);
		}
	}

	/// <summary>
	/// Unwinds the resolvers hierarchy until found one with a non-<c>null</c> value for the requested property or
	/// reached top. If still no value found and the key starts with &quot;org.apache.sshd&quot; then the system
	/// properties are also consulted
	/// </summary>
	/// <param name="resolver">The <see cref="IPropertyResolver"/> to start from - ignored if <c>null</c></param>
	/// <param name="name">The requested property name</param>
	/// <returns>The found value or <c>null</c></returns>
	public static object ResolvePropertyValue(IPropertyResolver resolver, string name) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		for (IPropertyResolver r = resolver; r != null; r = r.ParentPropertyResolver) {
			Map<string, object> props = r.Properties;
			object value = GetObject(props, key);
			if (value != null) {
				return value;
			}
		}
		return null;
	}

	/// <summary>
	/// Unwinds the resolvers hierarchy until found one with a non-<c>null</c> value for the requested property or
	/// reached top.
	/// </summary>
	/// <param name="resolver">The <see cref="IPropertyResolver"/> to start from - ignored if <c>null</c></param>
	/// <param name="name">The requested property name</param>
	/// <returns>The found properties <c>Map</c> or <c>null</c></returns>
	public static Map<string, object> ResolvePropertiesSource(IPropertyResolver resolver, string name) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		for (IPropertyResolver r = resolver; r != null; r = r.ParentPropertyResolver) {
			Map<string, object> props = r.Properties;
			object value = GetObject(props, key);
			if (value != null) {
				return props;
			}
		}
		return null;
	}

	public static IPropertyResolver ToPropertyResolver(Properties props) {
		if (MapEntryUtils.IsEmpty(props)) {
			return IPropertyResolver.Empty;
		}
		Collection<string> names = props.StringPropertyNames();
		Map<string, object> propsMap = new ConcurrentHashMap<string, object>(GenericUtils.Size(names));
		foreach (string key in names) {
			string value = props.GetProperty(key);
			if (value == null) {
				continue;
			}
			propsMap.Put(key, value);
		}
		return ToPropertyResolver(propsMap);
	}

	/// <summary>
	/// Wraps a <c>Map</c> into a <see cref="IPropertyResolver"/> so it can be used with these utilities
	/// </summary>
	/// <param name="props">The properties map - may be <c>null</c>/empty if no properties are updated</param>
	/// <returns>The resolver wrapper</returns>
	public static IPropertyResolver ToPropertyResolver(Map<string, object> props) {
		return ToPropertyResolver(props, null);
	}

	internal sealed class PropertyResolver_1 : IPropertyResolver {
		internal PropertyResolver_1(IPropertyResolver val_parent, Map<string, object> val_props) {
			this.val_parent = val_parent;
			this.val_props = val_props;
		}

		public IPropertyResolver ParentPropertyResolver => val_parent;

		public Map<string, object> Properties => val_props;

		public override string ToString() {
			return Objects.ToString(val_props);
		}

		internal readonly IPropertyResolver val_parent;

		internal readonly Map<string, object> val_props;
	}

	public static IPropertyResolver ToPropertyResolver(Map<string, object> props, IPropertyResolver parent) {
		return new PropertyResolver_1(parent, props);
	}
}
