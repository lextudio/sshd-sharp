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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface AttributeRepository {
	/*
	 * <P>
	 * Type safe key for storage of user attributes. Typically it is used as a static variable that is shared between
	 * the producer and the consumer. To further restrict access the setting or getting it from the store one can add
	 * static {@code get/set methods} e.g:
	 * </P>
	 *
	 * <pre>
	 * <code>
	 * public static final AttributeKey&lt;MyValue&gt; MY_KEY = new AttributeKey&lt;MyValue&gt;();
	 *
	 * public static MyValue getMyValue(Session s) {
	 *   return s.getAttribute(MY_KEY);
	 * }
	 *
	 * public static void setMyValue(Session s, MyValue value) {
	 *   s.setAttribute(MY_KEY, value);
	 * }
	 * </code>
	 * </pre>
	 *
	 * @param  <T> type of value stored in the attribute.
	 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	// CHECKSTYLE:OFF
	public class AttributeKey<T> {
		public AttributeKey() {
		}
	}

	// CHECKSTYLE:ON
	/*
	 * @return Current number of user-defined attributes stored in the repository
	 */
	int GetAttributesCount();

	/*
	 * Returns the value of the user-defined attribute.
	 *
	 * @param  <T> The generic attribute type
	 * @param  key The key of the attribute; must not be {@code null}.
	 * @return     {@code null} if there is no value associated with the specified key
	 */
	T GetAttribute<T>(AttributeRepository.AttributeKey<T> key);

	/*
	 * Attempts to resolve the associated value by going up the store's hierarchy (if any)
	 *
	 * @param  <T> The generic attribute type
	 * @param  key The key of the attribute; must not be {@code null}.
	 * @return     {@code null} if there is no value associated with the specified key either in this repository or any
	 *             of its ancestors (if any available)
	 */
	T ResolveAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return GetAttribute<T>(key);
	}

	/*
	 * @return A {@link Collection} <u>snapshot</u> of all the currently registered attributes in the repository
	 */
	Collection<object> AttributeKeys();

	public static AttributeRepository OfKeyValuePair<A>(AttributeRepository.AttributeKey<A> key, A value) {
		Objects.RequireNonNull<AttributeRepository.AttributeKey<A>>(key, "No key provided");
		Objects.RequireNonNull<A>(value, "No value provided");
		return AttributeRepository.OfAttributesMap(Collections.SingletonMap<object, object>(key, value));
	}

	internal sealed class AttributeRepository_1 : AttributeRepository {
		internal AttributeRepository_1(Map<object, object> val_attributes) {
			this.val_attributes = val_attributes;
		}

		public int GetAttributesCount() {
			return val_attributes.Size();
		}

		public T GetAttribute<T>(AttributeRepository.AttributeKey<T> key) {
			Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key provided");
			return MapEntryUtils.IsEmpty(val_attributes) ? default : (T)(object)val_attributes.Get(key);
		}

		public Collection<object> AttributeKeys() {
			return MapEntryUtils.IsEmpty(val_attributes) ? Collections.EmptySet<object>() : new HashSet<object>(val_attributes.KeySet());
		}

		public override string ToString() {
			return (typeof(AttributeRepository)).GetSimpleName() + "[" + val_attributes + "]";
		}

		internal readonly Map<object, object> val_attributes;
	}

	public static AttributeRepository OfAttributesMap(Map<object, object> attributes) {
		return new AttributeRepository_1(attributes);
	}
}
