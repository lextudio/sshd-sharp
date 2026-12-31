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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Property definition.</summary>
/// <typeparam name="T">The generic property type</typeparam>
public interface Property<T> : NamedResource {
	/// <summary>Property type - Note: for primitive types the wrapper equivalent is returned</summary>
	/// <value>Property type - Note: for primitive types the wrapper equivalent is returned</value>
	System.Type Type { get; }

	/// <summary>The <c>Optional</c> pre-defined default value</summary>
	/// <value>The <c>Optional</c> pre-defined default value</value>
	Optional<T> Default { get; }

	T RequiredDefault => Default.Get();

	/// <param name="resolver">The <see cref="PropertyResolver"/> to query for the property value.</param>
	/// <returns>
	/// The <c>Optional</c> result - if resolver contains a value then the resolver's value, otherwise
	///                  the pre-defined <see cref="Property{T}.Default">default</see>
	/// </returns>
	Optional<T> Get(PropertyResolver resolver);

	/// <param name="resolver">The <see cref="PropertyResolver"/> to query for the property value.</param>
	/// <returns>The resolved value</returns>
	/// <remarks>
	/// Throws <c>NoSuchElementException</c> if resolver contains no value and no <see cref="Property{T}.Default"/> defined
	/// </remarks>
	T GetRequired(PropertyResolver resolver) {
		return Get(resolver).Get();
	}

	/// <param name="resolver">The <see cref="PropertyResolver"/> to query for the property value.</param>
	/// <returns>
	/// The resolver's value or <c>null</c> if no specific value found in the resolver - regardless of
	///                  whether there is a default value
	/// </returns>
	T GetOrNull(PropertyResolver resolver) {
		return GetOrCustomDefault(resolver, default);
	}

	/// <param name="resolver">The <see cref="PropertyResolver"/> to query for the property value.</param>
	/// <param name="defaultValue">The default value to return if no specific value found in resolver</param>
	/// <returns>
	/// The resolver's value or specified default if no specific value found in the resolver -
	///                      regardless of whether there is a default value
	/// </returns>
	T GetOrCustomDefault(PropertyResolver resolver, T defaultValue);

	/// <param name="resolver">The <see cref="PropertyResolver"/> to update with the property value.</param>
	/// <param name="value">The value to set</param>
	void Set(PropertyResolver resolver, T value);

	/// <param name="resolver">The <see cref="PropertyResolver"/> to remove the property from</param>
	void Remove(PropertyResolver resolver) {
		PropertyResolverUtils.UpdateProperty(resolver, Name, null);
	}
}

public static class Property {
	public static Property<string> String(string name) {
		return Property.String(name, null);
	}

	public static Property<string> String(string name, string def) {
		return new Property.StringProperty(name, def);
	}

	public static Property<bool?> Bool(string name) {
		return new Property.BooleanProperty(name);
	}

	public static Property<bool?> Bool(string name, bool def) {
		return new Property.BooleanProperty(name, def);
	}

	public static Property<int?> Integer(string name) {
		return new Property.IntegerProperty(name);
	}

	public static Property<int?> Integer(string name, int def) {
		return new Property.IntegerProperty(name, def);
	}

	// CHECKSTYLE:OFF
	public static Property<long?> Long_(string name) {
		return new Property.LongProperty(name);
	}

	public static Property<long?> Long_(string name, long def) {
		return new Property.LongProperty(name, def);
	}

	public static Property<T> Enum_<T>(string name, System.Type type) where T : Sharpen.Enum {
		return Property.Enum_<T>(name, type, default);
	}

	public static Property<T> Enum_<T>(string name, System.Type type, T def) where T : Sharpen.Enum {
		return new Property.EnumProperty<T>(name, type, def);
	}

	// CHECKSTYLE:ON
	public static Property<global::Sharpen.Duration> Duration(string name) {
		return Property.Duration(name, null);
	}

	public static Property<global::Sharpen.Duration> Duration(string name, global::Sharpen.Duration def) {
		return new Property.DurationProperty(name, def);
	}

	public static Property<global::Sharpen.Duration> Duration(string name, global::Sharpen.Duration def, global::Sharpen.Duration min) {
		return new Property.DurationProperty(name, def, min);
	}

	public static Property<global::Sharpen.Duration> DurationSec(string name) {
		return Property.DurationSec(name, null);
	}

	public static Property<global::Sharpen.Duration> DurationSec(string name, global::Sharpen.Duration def) {
		return new Property.DurationInSecondsProperty(name, def);
	}

	public static Property<global::Sharpen.Duration> DurationSec(string name, global::Sharpen.Duration def, global::Sharpen.Duration min) {
		return new Property.DurationInSecondsProperty(name, def, min);
	}

	public static Property<global::Sharpen.Charset> Charset(string name) {
		return Property.Charset(name, null);
	}

	public static Property<global::Sharpen.Charset> Charset(string name, global::Sharpen.Charset def) {
		return new Property.CharsetProperty(name, def);
	}

	public static Property<object> Object(string name) {
		return Property.Object(name, null);
	}

	public static Property<object> Object(string name, object def) {
		return new Property.ObjectProperty(name, def);
	}

	public static Property<T> DoValidating<T>(Property<T> prop, Consumer<T> validator) {
		return new Property.Validating<T>(prop, validator);
	}

	public abstract class BaseProperty<T> : Property<T> {
		internal readonly string name;

		internal readonly System.Type type;

		internal readonly Optional<T> defaultValue;

		protected internal BaseProperty(string name, System.Type type) : this(name, type, default) {
		}

		protected internal BaseProperty(string name, System.Type type, T defaultValue) {
			this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name provided");
			this.type = Objects.RequireNonNull<System.Type>(type, "Type must be provided");
			this.defaultValue = Optional.OfNullable<T>(defaultValue);
		}

		public virtual string Name => name;

		public virtual System.Type Type => type;

		public virtual Optional<T> Default => defaultValue;

		public virtual Optional<T> Get(PropertyResolver resolver) {
			object propValue = PropertyResolverUtils.ResolvePropertyValue(resolver, Name);
			return (propValue != null) ? Optional.Of<T>(FromStorage(propValue)) : Default;
		}

		public virtual T GetOrCustomDefault(PropertyResolver resolver, T defaultValue) {
			object propValue = PropertyResolverUtils.ResolvePropertyValue(resolver, Name);
			return (propValue != null) ? FromStorage(propValue) : defaultValue;
		}

		public virtual void Set(PropertyResolver resolver, T value) {
			PropertyResolverUtils.UpdateProperty(resolver, Name, ToStorage(value));
		}

		protected internal virtual object ToStorage(T value) {
			return value;
		}

		protected internal abstract T FromStorage(object value);

		public override string ToString() {
			return "Property[" + Name + "](" + Type.GetSimpleName() + "]";
		}
	}

	public class DurationProperty : Property.BaseProperty<global::Sharpen.Duration> {
		protected internal readonly global::Sharpen.Duration min;

		public DurationProperty(string name) : this(name, null) {
		}

		public DurationProperty(string name, global::Sharpen.Duration def) : base(name, typeof(global::Sharpen.Duration), def) {
			min = null;
		}

		public DurationProperty(string name, global::Sharpen.Duration def, global::Sharpen.Duration min) : base(name, typeof(global::Sharpen.Duration), AtLeast(name, def, min)) {
			this.min = min;
		}

		protected internal override object ToStorage(global::Sharpen.Duration value) {
			AtLeast(Name, value, min);
			return (value != null) ? value.ToMillis() : null;
		}

		protected internal override global::Sharpen.Duration FromStorage(object value) {
			long? val = PropertyResolverUtils.ToLong(value);
			return (val != null) ? global::Sharpen.Duration.OfMillis(val.Value) : null;
		}

		internal static long? ToMillis(global::Sharpen.Duration value) {
			return value == null ? null : value.ToMillis();
		}

		protected internal static global::Sharpen.Duration AtLeast(string name, global::Sharpen.Duration value, global::Sharpen.Duration min) {
			if (min != null) {
				ValidateUtils.CheckTrue(value != null && min.CompareTo(value) <= 0, "Property %s must be at least %d ms; actual value: %d ms", name, ToMillis(min), ToMillis(value));
			}
			return value;
		}
	}

	public class DurationInSecondsProperty : Property.DurationProperty {
		public DurationInSecondsProperty(string name) : this(name, null) {
		}

		public DurationInSecondsProperty(string name, global::Sharpen.Duration def) : base(name, def) {
		}

		public DurationInSecondsProperty(string name, global::Sharpen.Duration def, global::Sharpen.Duration min) : base(name, def, min) {
		}

		protected internal override object ToStorage(global::Sharpen.Duration value) {
			Property.DurationProperty.AtLeast(Name, value, min);
			return (value != null) ? value.GetSeconds() : null;
		}

		protected internal override global::Sharpen.Duration FromStorage(object value) {
			long? val = PropertyResolverUtils.ToLong(value);
			return val != null ? global::Sharpen.Duration.OfSeconds(val.Value) : null;
		}
	}

	public class StringProperty : Property.BaseProperty<string> {
		public StringProperty(string name) : this(name, null) {
		}

		public StringProperty(string name, string def) : base(name, typeof(string), def) {
		}

		protected internal override string FromStorage(object value) {
			return (value != null) ? value.ToString() : null;
		}
	}

	public class BooleanProperty : Property.BaseProperty<bool?> {
		public BooleanProperty(string name) : this(name, null) {
		}

		public BooleanProperty(string name, bool? defaultValue) : base(name, typeof(bool), defaultValue) {
		}

		protected internal override bool? FromStorage(object value) {
			return PropertyResolverUtils.ToBoolean(value);
		}
	}

	public class LongProperty : Property.BaseProperty<long?> {
		public LongProperty(string name) : this(name, null) {
		}

		public LongProperty(string name, long? defaultValue) : base(name, typeof(long), defaultValue) {
		}

		protected internal override long? FromStorage(object value) {
			return PropertyResolverUtils.ToLong(value);
		}
	}

	public class IntegerProperty : Property.BaseProperty<int?> {
		public IntegerProperty(string name) : this(name, null) {
		}

		public IntegerProperty(string name, int? defaultValue) : base(name, typeof(int), defaultValue) {
		}

		protected internal override int? FromStorage(object value) {
			return PropertyResolverUtils.ToInteger(value);
		}
	}

	public class CharsetProperty : Property.BaseProperty<global::Sharpen.Charset> {
		public CharsetProperty(string name) : this(name, null) {
		}

		public CharsetProperty(string name, global::Sharpen.Charset defaultValue) : base(name, typeof(global::Sharpen.Charset), defaultValue) {
		}

		protected internal override global::Sharpen.Charset FromStorage(object value) {
			return PropertyResolverUtils.ToCharset(value);
		}
	}

	public class ObjectProperty : Property.BaseProperty<object> {
		public ObjectProperty(string name) : this(name, null) {
		}

		public ObjectProperty(string name, object defaultValue) : base(name, typeof(object), defaultValue) {
		}

		protected internal override object FromStorage(object value) {
			return value;
		}
	}

	public class EnumProperty<T> : Property.BaseProperty<T> where T : Sharpen.Enum {
		protected internal readonly Collection<T> values;

		public EnumProperty(string name, System.Type type) : this(name, type, default) {
		}

		public EnumProperty(string name, System.Type type, T def) : base(name, type, def) {
			values = Collections.UnmodifiableSet<T>(EnumSet.AllOf<T>(type));
		}

		protected internal override T FromStorage(object value) {
			System.Type type = Type;
			return PropertyResolverUtils.ToEnum<T>(type, value, false, values);
		}
	}

	public class Validating<T> : Property<T> {
		protected internal readonly Property<T> @delegate;

		protected internal readonly Consumer<T> validator;

		public Validating(Property<T> @delegate, Consumer<T> validator) {
			this.@delegate = @delegate;
			this.validator = validator;
		}

		public virtual string Name => @delegate.Name;

		public virtual System.Type Type => @delegate.Type;

		public virtual Optional<T> Default => @delegate.Default;

		public virtual T RequiredDefault => @delegate.RequiredDefault;

		public virtual Optional<T> Get(PropertyResolver resolver) {
			Optional<T> t = @delegate.Get(resolver);
			t.IfPresent(validator);
			return t;
		}

		public virtual T GetOrCustomDefault(PropertyResolver resolver, T defaultValue) {
			T value = @delegate.GetOrCustomDefault(resolver, defaultValue);
			validator.Accept(value);
			return value;
		}

		public virtual void Set(PropertyResolver resolver, T value) {
			validator.Accept(value);
			@delegate.Set(resolver, value);
		}

		public virtual void Remove(PropertyResolver resolver) {
			@delegate.Remove(resolver);
		}
	}
}
