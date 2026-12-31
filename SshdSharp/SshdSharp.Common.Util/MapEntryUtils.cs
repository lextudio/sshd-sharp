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
namespace SshdSharp.Common.Util;

using Sharpen;

/// <summary>Represents an un-modifiable pair of values</summary>
public sealed class MapEntryUtils {
	private MapEntryUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <typeparam name="V">The associated entry value</typeparam>
	/// <returns>A <c>Comparator</c> for <c>java.util.Map.Entry</c>-ies that compares the key values</returns>
	public static Comparator<Map.Entry<string, V>> ByKeyEntryComparator<V>() {
		return new ComparatorLambda<Map.Entry<string, V>>((e1, e2) => e1.GetKey().CompareToOrdinal(e2.GetKey()));
	}

	public class GenericMapPopulator<K, V, M> : Supplier<M> where M : Map<K, V> {
		internal readonly M map;

		public GenericMapPopulator(M map) {
			this.map = Objects.RequireNonNull<M>(map, "No map provided");
		}

		public virtual MapEntryUtils.GenericMapPopulator<K, V, M> Put(K k, V v) {
			if (v == null) {
				return Remove(k);
			}
			map.Put(Objects.RequireNonNull<K>(k, "No key provided"), v);
			return this;
		}

		public virtual MapEntryUtils.GenericMapPopulator<K, V, M> Remove(K k) {
			map.Remove(k);
			return this;
		}

		public virtual MapEntryUtils.GenericMapPopulator<K, V, M> PutAll<T0_, T1_>(Map<T0_, T1_> other) where T0_ : K where T1_ : V {
			if (MapEntryUtils.IsNotEmpty(other)) {
				foreach (var e in other.EntrySet()) {
					Put(e.GetKey(), e.GetValue());
				}
			}
			return this;
		}

		public virtual MapEntryUtils.GenericMapPopulator<K, V, M> Clear() {
			map.Clear();
			return this;
		}

		public virtual M Get() {
			return map;
		}
	}

	public class MapBuilder<K, V> : MapEntryUtils.GenericMapPopulator<K, V, Map<K, V>> {
		public MapBuilder() : base(new LinkedHashMap<K, V>()) {
		}

		public override MapEntryUtils.MapBuilder<K, V> Put(K k, V v) {
			base.Put(k, v);
			return this;
		}

		public override MapEntryUtils.MapBuilder<K, V> Remove(K k) {
			base.Remove(k);
			return this;
		}

		public override MapEntryUtils.MapBuilder<K, V> PutAll<T0_, T1_>(Map<T0_, T1_> other) {
			base.PutAll(other);
			return this;
		}

		public override MapEntryUtils.MapBuilder<K, V> Clear() {
			base.Clear();
			return this;
		}

		public virtual Map<K, V> Build() {
			return Get();
		}

		public virtual Map<K, V> Immutable() {
			return Collections.UnmodifiableMap<K, V>(Build());
		}
	}

	public static class MapBuilder {
		public static MapEntryUtils.MapBuilder<K, V> Builder<K, V>() {
			return new MapEntryUtils.MapBuilder<K, V>();
		}
	}

	public class NavigableMapBuilder<K, V> : MapEntryUtils.GenericMapPopulator<K, V, NavigableMap<K, V>> {
		public NavigableMapBuilder(Comparator<K> comparator) : base(new TreeMap<K, V>(Objects.RequireNonNull<Comparator<K>>(comparator, "No comparator provided"))) {
		}

		public override MapEntryUtils.NavigableMapBuilder<K, V> Put(K k, V v) {
			base.Put(k, v);
			return this;
		}

		public override MapEntryUtils.NavigableMapBuilder<K, V> Remove(K k) {
			base.Remove(k);
			return this;
		}

		public override MapEntryUtils.NavigableMapBuilder<K, V> PutAll<T0_, T1_>(Map<T0_, T1_> other) {
			base.PutAll(other);
			return this;
		}

		public override MapEntryUtils.NavigableMapBuilder<K, V> Clear() {
			base.Clear();
			return this;
		}

		public virtual NavigableMap<K, V> Build() {
			return Get();
		}

		public virtual NavigableMap<K, V> Immutable() {
			return Collections.UnmodifiableNavigableMap<K, V>(Build());
		}
	}

	public static class NavigableMapBuilder {
		public static MapEntryUtils.NavigableMapBuilder<K, V> Builder<K, V>() where K : Comparable<K> {
			return MapEntryUtils.NavigableMapBuilder.Builder<K, V>(Comparator.NaturalOrder<K>());
		}

		public static MapEntryUtils.NavigableMapBuilder<K, V> Builder<K, V>(Comparator<K> comparator) {
			return new MapEntryUtils.NavigableMapBuilder<K, V>(comparator);
		}
	}

	public class EnumMapBuilder<K, V> : MapEntryUtils.GenericMapPopulator<K, V, Map<K, V>> where K : Sharpen.Enum {
		public EnumMapBuilder(System.Type keyType) : base(new EnumMap<K, V>(Objects.RequireNonNull<System.Type>(keyType, "No enum class specified"))) {
		}

		public override MapEntryUtils.EnumMapBuilder<K, V> Put(K k, V v) {
			base.Put(k, v);
			return this;
		}

		public override MapEntryUtils.EnumMapBuilder<K, V> Remove(K k) {
			base.Remove(k);
			return this;
		}

		public override MapEntryUtils.EnumMapBuilder<K, V> PutAll<T0_, T1_>(Map<T0_, T1_> other) {
			base.PutAll(other);
			return this;
		}

		public override MapEntryUtils.EnumMapBuilder<K, V> Clear() {
			base.Clear();
			return this;
		}

		public virtual Map<K, V> Build() {
			return Get();
		}

		public virtual Map<K, V> Immutable() {
			return Collections.UnmodifiableMap<K, V>(Build());
		}
	}

	public static class EnumMapBuilder {
		public static MapEntryUtils.EnumMapBuilder<K, V> Builder<K, V>(System.Type keyType) where K : Sharpen.Enum {
			return new MapEntryUtils.EnumMapBuilder<K, V>(keyType);
		}
	}

	public static int Size<T0_, T1_>(Map<T0_, T1_> m) {
		return (m == null) ? 0 : m.Size();
	}

	public static bool IsEmpty<T0_, T1_>(Map<T0_, T1_> m) {
		return Size(m) <= 0;
	}

	public static bool IsNotEmpty<T0_, T1_>(Map<T0_, T1_> m) {
		return !IsEmpty(m);
	}

	/// <typeparam name="V">Type of mapped value</typeparam>
	/// <returns>
	/// A <c>Supplier</c> that returns a new <c>NavigableMap</c> whenever its <c>get()</c> method
	///             is invoked
	/// </returns>
	public static Supplier<NavigableMap<string, V>> CaseInsensitiveMap<V>() {
		return new SupplierLambda<NavigableMap<string, V>>(() => new TreeMap<string, V>(Strings.CASE_INSENSITIVE_ORDER));
	}

	/// <summary>Flips between keys and values of an input map</summary>
	/// <typeparam name="K">Original map key type</typeparam>
	/// <typeparam name="V">Original map value type</typeparam>
	/// <typeparam name="M">Flipped map type</typeparam>
	/// <param name="map">The original map to flip</param>
	/// <param name="mapCreator">The creator of the target map</param>
	/// <param name="allowDuplicates">Whether to ignore duplicates on flip</param>
	/// <returns>The flipped map result</returns>
	/// <exception cref="System.ArgumentException">
	/// if <c>allowDuplicates</c> is <c>false</c> and a duplicate value found in the
	///                                  original map.
	/// </exception>
	public static M FlipMap<K, V, M>(Map<K, V> map, Supplier<M> mapCreator, bool allowDuplicates) where M : Map<V, K> {
		M result = Objects.RequireNonNull<M>(mapCreator.Get(), "No map created");
		map.ForEach(new BiConsumerLambda<K, V>((key, value) => {
			K prev = result.Put(value, key);
			if ((prev != null) && (!allowDuplicates)) {
				ValidateUtils.ThrowIllegalArgumentException("Multiple values for key=%s: current=%s, previous=%s", value, key, prev);
			}
		}));
		return result;
	}

	public static M MapValues<K, V, M>(Function<V, K> keyMapper, Supplier<M> mapCreator, params V[] values) where M : Map<K, V> {
		return MapValues<K, V, M>(keyMapper, mapCreator, GenericUtils.IsEmpty<V>(values) ? Collections.EmptyList<V>() : Arrays.AsList<V>(values));
	}

	/// <summary>Creates a map out of a group of values</summary>
	/// <typeparam name="K">The key type</typeparam>
	/// <typeparam name="V">The value type</typeparam>
	/// <typeparam name="M">The result <c>Map</c> type</typeparam>
	/// <param name="keyMapper">
	/// The <c>Function</c> that generates a key for a given value. If the returned key is
	///                    <c>null</c> then the value is not mapped
	/// </param>
	/// <param name="mapCreator">
	/// The <c>Supplier</c> used to create/retrieve the result map - provided non-empty group of
	///                    values
	/// </param>
	/// <param name="values">The values to be mapped</param>
	/// <returns>
	/// The resulting <c>Map</c> - Note: no validation is made to ensure that 2 (or more)
	///                    values are not mapped to the same key
	/// </returns>
	public static M MapValues<K, V, M>(Function<V, K> keyMapper, Supplier<M> mapCreator, Collection<V> values) where M : Map<K, V> {
		M map = mapCreator.Get();
		foreach (V v in values) {
			K k = keyMapper.Apply(v);
			if (k == null) {
				continue;
				// debug breakpoint
			}
			map.Put(k, v);
		}
		return map;
	}

	public static NavigableMap<K, U> ToSortedMap<T, K, U>(Iterable<T> values, Function<T, K> keyMapper, Function<T, U> valueMapper, Comparator<K> comparator) {
		return GenericUtils.Stream<T>(values).Collect<NavigableMap<K, U>, object>(ToSortedMap<T, K, U>(keyMapper, valueMapper, comparator));
	}

	public static Collector<T, object, NavigableMap<K, U>> ToSortedMap<T, K, U>(Function<T, K> keyMapper, Function<T, U> valueMapper, Comparator<K> comparator) {
		return Collectors.ToMap<T, K, U, NavigableMap<K, U>>(keyMapper, valueMapper, ThrowingMerger<U>(), new SupplierLambda<NavigableMap<K, U>>(() => new TreeMap<K, U>(comparator)));
	}

	public static BinaryOperator<T> ThrowingMerger<T>() {
		return new BinaryOperatorLambda<T>((u, v) => {
			throw new System.InvalidOperationException(Strings.Format("Duplicate key %s", u));
		});
	}
}
