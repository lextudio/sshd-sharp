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
namespace SshdSharp.Common.Util.Helper;

using Sharpen;

/// <summary>
/// Provides a selective <c>Iterable</c> over values that match a specific type out of all available. The
/// &quot;lazy&quot; denomination is due to the fact that the next matching value is calculated on-the-fly every time
/// <c>Iterator.hasNext()</c> is called
/// </summary>
/// <typeparam name="T">Type of element being selected</typeparam>
public class LazyMatchingTypeIterable<T> : Iterable<T> {
	internal readonly Iterable<object> values;

	internal readonly System.Type type;

	public LazyMatchingTypeIterable(Iterable<object> values, System.Type type) {
		this.values = values;
		this.type = Objects.RequireNonNull<System.Type>(type, "No type selector specified");
	}

	public virtual Iterable<object> Values => values;

	public virtual System.Type Type => type;

	public virtual global::Sharpen.Iterator<T> Iterator() {
		Iterable<object> vals = Values;
		if (vals == null) {
			return Collections.EmptyIterator<T>();
		}
		return LazyMatchingTypeIterator.LazySelectMatchingTypes<T>(vals.Iterator(), Type);
	}

	public override string ToString() {
		System.Type t = Type;
		return (typeof(Iterable<object>)).GetSimpleName() + "[lazy-select](" + t.GetSimpleName() + ")";
	}
}

public static class LazyMatchingTypeIterable {
	/// <typeparam name="T">Type if iterated element</typeparam>
	/// <param name="values">The source values - ignored if <c>null</c></param>
	/// <param name="type">
	/// The (never @code null) type of values to select - any value whose type is assignable to this type
	///                will be selected by the iterator.
	/// </param>
	/// <returns>
	/// <c>Iterable</c> whose <c>Iterator</c> selects only values matching the specific type.
	///                Note: the matching values are not pre-calculated (hence the &quot;lazy&quot; denomination)
	///                - i.e., the match is performed only when <c>Iterator.hasNext()</c> is called.
	/// </returns>
	public static Iterable<T> LazySelectMatchingTypes<T>(Iterable<object> values, System.Type type) {
		Objects.RequireNonNull<System.Type>(type, "No type selector specified");
		return (values == null) ? Collections.EmptyList<T>() : new LazyMatchingTypeIterable<T>(values, type);
	}
}
