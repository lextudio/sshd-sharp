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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class PropertyResolverUtils {
	public const string NONE_VALUE = "none";

	/*
	 * Case <U>insensitive</U> {@link NavigableSet} of values considered {@code true} by {@link #parseBoolean(String)}
	 */
	public static readonly NavigableSet<string> TRUE_VALUES = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, "true", "t", "yes", "y", "on"));

	/*
	 * Case <U>insensitive</U> {@link NavigableSet} of values considered {@code false} by {@link #parseBoolean(String)}
	 */
	public static readonly NavigableSet<string> FALSE_VALUES = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, "false", "f", "no", "n", "off"));

	private PropertyResolverUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * @param  v Value to examine
	 * @return   {@code true} if equals to {@value #NONE_VALUE} - case <U>insensitive</U>
	 */
	public static bool IsNoneValue(string v) {
		return NONE_VALUE.EqualsIgnoreCase(v);
	}

	/*
	 * @param  resolver              The {@link PropertyResolver} instance - ignored if {@code null}
	 * @param  name                  The property name
	 * @param  defaultValue          The default value to return if the specified property does not exist in the
	 *                               properties map
	 * @return                       The resolved property
	 * @throws NumberFormatException if malformed value
	 * @see                          #toLong(Object, long)
	 */
	public static long GetLongProperty(PropertyResolver resolver, string name, long defaultValue) {
		return ToLong(ResolvePropertyValue(resolver, name), defaultValue);
	}

	public static long GetLongProperty(Map<string, object> props, string name, long defaultValue) {
		return ToLong(ResolvePropertyValue(props, name), defaultValue);
	}

	/*
	 * Converts a generic object value to a {@code long} if possible:
	 * <UL>
	 * <LI>If value is {@code null} the default is returned</LI>
	 *
	 * <LI>If value is a {@link Number} then its {@link Number#longValue()} is returned</LI>
	 *
	 * <LI>Otherwise, the value's {@code toString()} is parsed as a {@code long}</LI>
	 * </UL>
	 *
	 * @param  value                 The resolved value - may be {@code null}
	 * @param  defaultValue          The default to use if {@code null} resolved value
	 * @return                       The resolved value
	 * @throws NumberFormatException if malformed value
	 * @see                          Long#parseLong(String)
	 */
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

	/*
	 * @param  resolver              The {@link PropertyResolver} instance - ignored if {@code null}
	 * @param  name                  The property name
	 * @return                       The {@link Long} value or {@code null} if property not found
	 * @throws NumberFormatException if malformed value
	 * @see                          #toLong(Object)
	 */
	public static long? GetLong(PropertyResolver resolver, string name) {
		return ToLong(ResolvePropertyValue(resolver, name));
	}

	public static long? GetLong(Map<string, object> props, string name) {
		return ToLong(ResolvePropertyValue(props, name));
	}

	/*
	 * Converts a generic object into a {@link Long}:
	 * <UL>
	 * <LI>If the value is {@code null} then returns {@code null}.</LI>
	 *
	 * <LI>If the value is already a {@link Long} then it is returned as such.</LI>
	 *
	 * <LI>If value is a {@link Number} then its {@link Number#longValue()} is wrapped as a {@link Long}</LI>
	 *
	 * <LI>Otherwise, the value's {@code toString()} is parsed as a {@link Long}</LI>
	 * </UL>
	 *
	 * @param  value                 The resolved value - may be {@code null}
	 * @return                       The {@link Long} value or {@code null} if property not found
	 * @throws NumberFormatException if malformed value
	 * @see                          Long#valueOf(long)
	 * @see                          Long#valueOf(String)
	 */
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

	/*
	 * Converts an enumerated configuration value:
	 * <UL>
	 * <P>
	 * <LI>If value is {@code null} then return {@code null}</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>If value already of the expected type then simply cast and return it.</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>If value is a {@link CharSequence} then convert it to a string and look for a matching enumerated value name
	 * - case <U>insensitive</U>.</LI>
	 * </P>
	 * >
	 * </UL>
	 *
	 * @param  <E>                      Type of enumerated value
	 * @param  enumType                 The enumerated class type
	 * @param  value                    The configured value - ignored if {@code null}
	 * @param  failIfNoMatch            Whether to fail if no matching name found
	 * @param  available                The available values to compare the name
	 * @return                          The matching enumerated value - {@code null} if no match found
	 * @throws IllegalArgumentException If value is neither {@code null}, nor the enumerated type nor a
	 *                                  {@link CharSequence}
	 * @throws NoSuchElementException   If no matching string name found and <tt>failIfNoMatch</tt> is {@code true}
	 */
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

	public static object UpdateProperty(PropertyResolver resolver, string name, long value) {
		return UpdateProperty(resolver.GetProperties(), name, value);
	}

	public static object UpdateProperty(Map<string, object> props, string name, long value) {
		return UpdateProperty(props, name, Long.ValueOf(value));
	}

	public static int GetIntProperty(PropertyResolver resolver, string name, int defaultValue) {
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

	public static int? GetInteger(PropertyResolver resolver, string name) {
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

	public static object UpdateProperty(PropertyResolver resolver, string name, int value) {
		return UpdateProperty(resolver.GetProperties(), name, value);
	}

	public static object UpdateProperty(Map<string, object> props, string name, int value) {
		return UpdateProperty(props, name, Integer.ValueOf(value));
	}

	public static bool GetBooleanProperty(PropertyResolver resolver, string name, bool defaultValue) {
		return ToBoolean(GetObject(resolver, name), defaultValue);
	}

	public static bool GetBooleanProperty(Map<string, object> props, string name, bool defaultValue) {
		return ToBoolean(GetObject(props, name), defaultValue);
	}

	/*
	 * @param  value        The value to convert
	 * @param  defaultValue The default value to return if value is {@code null} or and empty string, then returns the
	 *                      default value.
	 * @return              The resolved value
	 * @see                 #toBoolean(Object)
	 */
	public static bool ToBoolean(object value, bool defaultValue) {
		bool? @bool = ToBoolean(value);
		if (@bool == null) {
			return defaultValue;
		}
		else {
			return @bool.Value;
		}
	}

	public static bool? GetBoolean(PropertyResolver resolver, string name) {
		object propValue = ResolvePropertyValue(resolver, name);
		return ToBoolean(propValue);
	}

	public static bool? GetBoolean(Map<string, object> props, string name) {
		object propValue = ResolvePropertyValue(props, name);
		return ToBoolean(propValue);
	}

	/*
	 * <P>
	 * Attempts to convert the object into a {@link Boolean} value as follows:
	 * </P>
	 * </BR>
	 * <UL>
	 * <P>
	 * <LI>If {@code null} or an empty string then return {@code null}.</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>If already a {@link Boolean} then return as-is</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>If a {@link CharSequence} then invoke {@link #parseBoolean(String)}</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>Otherwise, throws an {@link UnsupportedOperationException}</LI>
	 * </P>
	 * </UL>
	 *
	 * @param  value                         The value to be converted
	 * @return                               The result - {@code null} if {@code null} or an empty string
	 * @throws UnsupportedOperationException If value cannot be converted to a boolean - e.g., a number.
	 * @see                                  #parseBoolean(String)
	 */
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

	/*
	 * Converts a string to a {@link Boolean} value by looking for it in either the {@link #TRUE_VALUES} or
	 * {@link #FALSE_VALUES}
	 *
	 * @param  value                    The value to parse
	 * @return                          The result - {@code null} if value is {@code null}/empty
	 * @throws IllegalArgumentException If non-empty string that does not match (case <U>insensitive</U>) either of the
	 *                                  known values for boolean.
	 */
	public static bool? ParseBoolean(string value) {
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return null;
		}
		else if (TRUE_VALUES.Contains(value)) {
			return Boolean.TRUE;
		}
		else if (FALSE_VALUES.Contains(value)) {
			return Boolean.FALSE;
		}
		else {
			throw new System.ArgumentException("Unknown boolean value: '" + value + "'");
		}
	}

	public static object UpdateProperty(PropertyResolver resolver, string name, bool value) {
		return UpdateProperty(resolver.GetProperties(), name, value);
	}

	public static object UpdateProperty(Map<string, object> props, string name, bool value) {
		return UpdateProperty(props, name, Boolean.ValueOf(value));
	}

	/*
	 * @param  resolver     The {@link PropertyResolver} to use - ignored if {@code null}
	 * @param  name         The property name
	 * @param  defaultValue The default value to return if property not set or empty
	 * @return              The set value (if not {@code null}/empty) or default one
	 */
	public static string GetStringProperty(PropertyResolver resolver, string name, string defaultValue) {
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

	public static Charset GetCharset(PropertyResolver resolver, string name, Charset defaultValue) {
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

	public static string GetString(PropertyResolver resolver, string name) {
		object value = GetObject(resolver, name);
		return Objects.ToString(value, null);
	}

	public static string GetString(Map<string, object> props, string name) {
		object value = GetObject(props, name);
		return Objects.ToString(value, null);
	}

	public static object GetObject(PropertyResolver resolver, string name) {
		return ResolvePropertyValue(resolver, name);
	}

	public static object GetObject(PropertyResolver resolver, string name, object defaultValue) {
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

	/*
	 * @param  resolver The {@link PropertyResolver} instance
	 * @param  name     The property name
	 * @param  value    The new value - if {@code null} or an empty {@link CharSequence} the property is <U>removed</U>
	 * @return          The previous value - {@code null} if none
	 */
	public static object UpdateProperty(PropertyResolver resolver, string name, object value) {
		return UpdateProperty(resolver.GetProperties(), name, value);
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

	/*
	 * Unwinds the resolvers hierarchy until found one with a non-{@code null} value for the requested property or
	 * reached top. If still no value found and the key starts with &quot;org.apache.sshd&quot; then the system
	 * properties are also consulted
	 *
	 * @param  resolver The {@link PropertyResolver} to start from - ignored if {@code null}
	 * @param  name     The requested property name
	 * @return          The found value or {@code null}
	 */
	public static object ResolvePropertyValue(PropertyResolver resolver, string name) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		for (PropertyResolver r = resolver; r != null; r = r.GetParentPropertyResolver()) {
			Map<string, object> props = r.GetProperties();
			object value = GetObject(props, key);
			if (value != null) {
				return value;
			}
		}
		return null;
	}

	/*
	 * Unwinds the resolvers hierarchy until found one with a non-{@code null} value for the requested property or
	 * reached top.
	 *
	 * @param  resolver The {@link PropertyResolver} to start from - ignored if {@code null}
	 * @param  name     The requested property name
	 * @return          The found properties {@link Map} or {@code null}
	 */
	public static Map<string, object> ResolvePropertiesSource(PropertyResolver resolver, string name) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		for (PropertyResolver r = resolver; r != null; r = r.GetParentPropertyResolver()) {
			Map<string, object> props = r.GetProperties();
			object value = GetObject(props, key);
			if (value != null) {
				return props;
			}
		}
		return null;
	}

	public static PropertyResolver ToPropertyResolver(Properties props) {
		if (MapEntryUtils.IsEmpty(props)) {
			return PropertyResolver.EMPTY;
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

	/*
	 * Wraps a {@link Map} into a {@link PropertyResolver} so it can be used with these utilities
	 *
	 * @param  props The properties map - may be {@code null}/empty if no properties are updated
	 * @return       The resolver wrapper
	 */
	public static PropertyResolver ToPropertyResolver(Map<string, object> props) {
		return ToPropertyResolver(props, null);
	}

	internal sealed class PropertyResolver_1 : PropertyResolver {
		internal PropertyResolver_1(PropertyResolver val_parent, Map<string, object> val_props) {
			this.val_parent = val_parent;
			this.val_props = val_props;
		}

		public PropertyResolver GetParentPropertyResolver() {
			return val_parent;
		}

		public Map<string, object> GetProperties() {
			return val_props;
		}

		public override string ToString() {
			return Objects.ToString(val_props);
		}

		internal readonly PropertyResolver val_parent;

		internal readonly Map<string, object> val_props;
	}

	public static PropertyResolver ToPropertyResolver(Map<string, object> props, PropertyResolver parent) {
		return new PropertyResolver_1(parent, props);
	}
}
