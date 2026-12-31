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
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;

[Sharpen.JavaName("AttributeRepository")]
public interface IAttributeRepository {
	/// <summary>
	/// Type safe key for storage of user attributes. Typically it is used as a static variable that is shared between
	/// the producer and the consumer. To further restrict access the setting or getting it from the store one can add
	/// static <c>get/set methods</c> e.g:
	/// </summary>
	/// <typeparam name="T">type of value stored in the attribute.</typeparam>
	/// <remarks>
	/// <code>
	/// public static final AttributeKey&lt;MyValue&gt; MY_KEY = new AttributeKey&lt;MyValue&gt;();
	///
	/// public static MyValue getMyValue(Session s) {
	///   return s.getAttribute(MY_KEY);
	/// }
	///
	/// public static void setMyValue(Session s, MyValue value) {
	///   s.setAttribute(MY_KEY, value);
	/// }
	/// </code>
	/// </remarks>
	// CHECKSTYLE:OFF
	public class AttributeKey<T> {
		public AttributeKey() {
		}
	}

	// CHECKSTYLE:ON
	/// <summary>Current number of user-defined attributes stored in the repository</summary>
	/// <value>Current number of user-defined attributes stored in the repository</value>
	int AttributesCount { get; }

	/// <summary>Returns the value of the user-defined attribute.</summary>
	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="key">The key of the attribute; must not be <c>null</c>.</param>
	/// <returns><c>null</c> if there is no value associated with the specified key</returns>
	T GetAttribute<T>(IAttributeRepository.AttributeKey<T> key);

	/// <summary>Attempts to resolve the associated value by going up the store's hierarchy (if any)</summary>
	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="key">The key of the attribute; must not be <c>null</c>.</param>
	/// <returns>
	/// <c>null</c> if there is no value associated with the specified key either in this repository or any
	///             of its ancestors (if any available)
	/// </returns>
	T ResolveAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
		return GetAttribute<T>(key);
	}

	/// <returns>A <c>Collection</c> snapshot of all the currently registered attributes in the repository</returns>
	Collection<object> AttributeKeys();

	public static IAttributeRepository OfKeyValuePair<A>(IAttributeRepository.AttributeKey<A> key, A value) {
		Objects.RequireNonNull<IAttributeRepository.AttributeKey<A>>(key, "No key provided");
		Objects.RequireNonNull<A>(value, "No value provided");
		return IAttributeRepository.OfAttributesMap(Collections.SingletonMap<object, object>(key, value));
	}

	internal sealed class AttributeRepository_1 : IAttributeRepository {
		internal AttributeRepository_1(Map<object, object> val_attributes) {
			this.val_attributes = val_attributes;
		}

		public int AttributesCount => val_attributes.Size();

		public T GetAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
			Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key provided");
			return MapEntryUtils.IsEmpty(val_attributes) ? default : (T)(object)val_attributes.Get(key);
		}

		public Collection<object> AttributeKeys() {
			return MapEntryUtils.IsEmpty(val_attributes) ? Collections.EmptySet<object>() : new HashSet<object>(val_attributes.KeySet());
		}

		public override string ToString() {
			return (typeof(IAttributeRepository)).GetSimpleName() + "[" + val_attributes + "]";
		}

		internal readonly Map<object, object> val_attributes;
	}

	public static IAttributeRepository OfAttributesMap(Map<object, object> attributes) {
		return new AttributeRepository_1(attributes);
	}
}
