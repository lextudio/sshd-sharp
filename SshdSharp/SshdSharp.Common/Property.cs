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
[Sharpen.JavaName("Property")]
public interface IProperty<T> : INamedResource {
	/// <summary>Property type - Note: for primitive types the wrapper equivalent is returned</summary>
	/// <value>Property type - Note: for primitive types the wrapper equivalent is returned</value>
	System.Type Type { get; }

	/// <summary>The <c>Optional</c> pre-defined default value</summary>
	/// <value>The <c>Optional</c> pre-defined default value</value>
	Optional<T> Default { get; }

	T RequiredDefault => Default.Get();

	/// <param name="resolver">The <see cref="IPropertyResolver"/> to query for the property value.</param>
	/// <returns>
	/// The <c>Optional</c> result - if resolver contains a value then the resolver's value, otherwise
	///                  the pre-defined <see cref="IProperty{T}.Default">default</see>
	/// </returns>
	Optional<T> Get(IPropertyResolver resolver);

	/// <param name="resolver">The <see cref="IPropertyResolver"/> to query for the property value.</param>
	/// <returns>The resolved value</returns>
	/// <remarks>
	/// Throws <c>NoSuchElementException</c> if resolver contains no value and no <see cref="IProperty{T}.Default"/> defined
	/// </remarks>
	T GetRequired(IPropertyResolver resolver) {
		return Get(resolver).Get();
	}

	/// <param name="resolver">The <see cref="IPropertyResolver"/> to query for the property value.</param>
	/// <returns>
	/// The resolver's value or <c>null</c> if no specific value found in the resolver - regardless of
	///                  whether there is a default value
	/// </returns>
	T GetOrNull(IPropertyResolver resolver) {
		return GetOrCustomDefault(resolver, default);
	}

	/// <param name="resolver">The <see cref="IPropertyResolver"/> to query for the property value.</param>
	/// <param name="defaultValue">The default value to return if no specific value found in resolver</param>
	/// <returns>
	/// The resolver's value or specified default if no specific value found in the resolver -
	///                      regardless of whether there is a default value
	/// </returns>
	T GetOrCustomDefault(IPropertyResolver resolver, T defaultValue);

	/// <param name="resolver">The <see cref="IPropertyResolver"/> to update with the property value.</param>
	/// <param name="value">The value to set</param>
	void Set(IPropertyResolver resolver, T value);

	/// <param name="resolver">The <see cref="IPropertyResolver"/> to remove the property from</param>
	void Remove(IPropertyResolver resolver) {
		PropertyResolverUtils.UpdateProperty(resolver, Name, null);
	}
}

public static class IProperty {
	public static IProperty<string> String(string name) {
		return IProperty.String(name, null);
	}

	public static IProperty<string> String(string name, string def) {
		return new IProperty.StringProperty(name, def);
	}

	public static IProperty<bool?> Bool(string name) {
		return new IProperty.BooleanProperty(name);
	}

	public static IProperty<bool?> Bool(string name, bool def) {
		return new IProperty.BooleanProperty(name, def);
	}

	public static IProperty<int?> Integer(string name) {
		return new IProperty.IntegerProperty(name);
	}

	public static IProperty<int?> Integer(string name, int def) {
		return new IProperty.IntegerProperty(name, def);
	}

	// CHECKSTYLE:OFF
	public static IProperty<long?> Long_(string name) {
		return new IProperty.LongProperty(name);
	}

	public static IProperty<long?> Long_(string name, long def) {
		return new IProperty.LongProperty(name, def);
	}

	public static IProperty<T> Enum_<T>(string name, System.Type type) where T : Sharpen.Enum {
		return IProperty.Enum_<T>(name, type, default);
	}

	public static IProperty<T> Enum_<T>(string name, System.Type type, T def) where T : Sharpen.Enum {
		return new IProperty.EnumProperty<T>(name, type, def);
	}

	// CHECKSTYLE:ON
	public static IProperty<global::Sharpen.Duration> Duration(string name) {
		return IProperty.Duration(name, null);
	}

	public static IProperty<global::Sharpen.Duration> Duration(string name, global::Sharpen.Duration def) {
		return new IProperty.DurationProperty(name, def);
	}

	public static IProperty<global::Sharpen.Duration> Duration(string name, global::Sharpen.Duration def, global::Sharpen.Duration min) {
		return new IProperty.DurationProperty(name, def, min);
	}

	public static IProperty<global::Sharpen.Duration> DurationSec(string name) {
		return IProperty.DurationSec(name, null);
	}

	public static IProperty<global::Sharpen.Duration> DurationSec(string name, global::Sharpen.Duration def) {
		return new IProperty.DurationInSecondsProperty(name, def);
	}

	public static IProperty<global::Sharpen.Duration> DurationSec(string name, global::Sharpen.Duration def, global::Sharpen.Duration min) {
		return new IProperty.DurationInSecondsProperty(name, def, min);
	}

	public static IProperty<global::Sharpen.Charset> Charset(string name) {
		return IProperty.Charset(name, null);
	}

	public static IProperty<global::Sharpen.Charset> Charset(string name, global::Sharpen.Charset def) {
		return new IProperty.CharsetProperty(name, def);
	}

	public static IProperty<object> Object(string name) {
		return IProperty.Object(name, null);
	}

	public static IProperty<object> Object(string name, object def) {
		return new IProperty.ObjectProperty(name, def);
	}

	public static IProperty<T> DoValidating<T>(IProperty<T> prop, Consumer<T> validator) {
		return new IProperty.Validating<T>(prop, validator);
	}

	public abstract class BaseProperty<T> : IProperty<T> {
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

		public virtual Optional<T> Get(IPropertyResolver resolver) {
			object propValue = PropertyResolverUtils.ResolvePropertyValue(resolver, Name);
			return (propValue != null) ? Optional.Of<T>(FromStorage(propValue)) : Default;
		}

		public virtual T GetOrCustomDefault(IPropertyResolver resolver, T defaultValue) {
			object propValue = PropertyResolverUtils.ResolvePropertyValue(resolver, Name);
			return (propValue != null) ? FromStorage(propValue) : defaultValue;
		}

		public virtual void Set(IPropertyResolver resolver, T value) {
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

	public class DurationProperty : IProperty.BaseProperty<global::Sharpen.Duration> {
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

	public class DurationInSecondsProperty : IProperty.DurationProperty {
		public DurationInSecondsProperty(string name) : this(name, null) {
		}

		public DurationInSecondsProperty(string name, global::Sharpen.Duration def) : base(name, def) {
		}

		public DurationInSecondsProperty(string name, global::Sharpen.Duration def, global::Sharpen.Duration min) : base(name, def, min) {
		}

		protected internal override object ToStorage(global::Sharpen.Duration value) {
			IProperty.DurationProperty.AtLeast(Name, value, min);
			return (value != null) ? value.GetSeconds() : null;
		}

		protected internal override global::Sharpen.Duration FromStorage(object value) {
			long? val = PropertyResolverUtils.ToLong(value);
			return val != null ? global::Sharpen.Duration.OfSeconds(val.Value) : null;
		}
	}

	public class StringProperty : IProperty.BaseProperty<string> {
		public StringProperty(string name) : this(name, null) {
		}

		public StringProperty(string name, string def) : base(name, typeof(string), def) {
		}

		protected internal override string FromStorage(object value) {
			return (value != null) ? value.ToString() : null;
		}
	}

	public class BooleanProperty : IProperty.BaseProperty<bool?> {
		public BooleanProperty(string name) : this(name, null) {
		}

		public BooleanProperty(string name, bool? defaultValue) : base(name, typeof(bool), defaultValue) {
		}

		protected internal override bool? FromStorage(object value) {
			return PropertyResolverUtils.ToBoolean(value);
		}
	}

	public class LongProperty : IProperty.BaseProperty<long?> {
		public LongProperty(string name) : this(name, null) {
		}

		public LongProperty(string name, long? defaultValue) : base(name, typeof(long), defaultValue) {
		}

		protected internal override long? FromStorage(object value) {
			return PropertyResolverUtils.ToLong(value);
		}
	}

	public class IntegerProperty : IProperty.BaseProperty<int?> {
		public IntegerProperty(string name) : this(name, null) {
		}

		public IntegerProperty(string name, int? defaultValue) : base(name, typeof(int), defaultValue) {
		}

		protected internal override int? FromStorage(object value) {
			return PropertyResolverUtils.ToInteger(value);
		}
	}

	public class CharsetProperty : IProperty.BaseProperty<global::Sharpen.Charset> {
		public CharsetProperty(string name) : this(name, null) {
		}

		public CharsetProperty(string name, global::Sharpen.Charset defaultValue) : base(name, typeof(global::Sharpen.Charset), defaultValue) {
		}

		protected internal override global::Sharpen.Charset FromStorage(object value) {
			return PropertyResolverUtils.ToCharset(value);
		}
	}

	public class ObjectProperty : IProperty.BaseProperty<object> {
		public ObjectProperty(string name) : this(name, null) {
		}

		public ObjectProperty(string name, object defaultValue) : base(name, typeof(object), defaultValue) {
		}

		protected internal override object FromStorage(object value) {
			return value;
		}
	}

	public class EnumProperty<T> : IProperty.BaseProperty<T> where T : Sharpen.Enum {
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

	public class Validating<T> : IProperty<T> {
		protected internal readonly IProperty<T> @delegate;

		protected internal readonly Consumer<T> validator;

		public Validating(IProperty<T> @delegate, Consumer<T> validator) {
			this.@delegate = @delegate;
			this.validator = validator;
		}

		public virtual string Name => @delegate.Name;

		public virtual System.Type Type => @delegate.Type;

		public virtual Optional<T> Default => @delegate.Default;

		public virtual T RequiredDefault => @delegate.RequiredDefault;

		public virtual Optional<T> Get(IPropertyResolver resolver) {
			Optional<T> t = @delegate.Get(resolver);
			t.IfPresent(validator);
			return t;
		}

		public virtual T GetOrCustomDefault(IPropertyResolver resolver, T defaultValue) {
			T value = @delegate.GetOrCustomDefault(resolver, defaultValue);
			validator.Accept(value);
			return value;
		}

		public virtual void Set(IPropertyResolver resolver, T value) {
			validator.Accept(value);
			@delegate.Set(resolver, value);
		}

		public virtual void Remove(IPropertyResolver resolver) {
			@delegate.Remove(resolver);
		}
	}
}
