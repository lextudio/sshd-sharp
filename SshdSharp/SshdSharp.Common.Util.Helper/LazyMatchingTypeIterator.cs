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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>
/// An <c>Iterator</c> that selects only objects of a certain type from the underlying available ones. The
/// &quot;lazy&quot; denomination is due to the fact that selection occurs only when <see cref="LazyMatchingTypeIterator{T}.HasNext"/> is called
/// </summary>
/// <typeparam name="T">Type of iterated element</typeparam>
public class LazyMatchingTypeIterator<T> : Iterator<T> {
	protected internal bool finished;

	protected internal T nextValue;

	internal readonly Iterator<object> values;

	internal readonly System.Type type;

	public LazyMatchingTypeIterator(Iterator<object> values, System.Type type) {
		this.values = values;
		this.type = Objects.RequireNonNull<System.Type>(type, "No type selector specified");
	}

	public virtual Iterator<object> Values => values;

	public virtual System.Type Type => type;

	public virtual bool HasNext() {
		if (finished) {
			return false;
		}
		nextValue = GenericUtils.SelectNextMatchingValue<T>(Values, Type);
		if (nextValue == null) {
			finished = true;
		}
		return !finished;
	}

	public virtual T Next() {
		if (finished) {
			throw new NoSuchElementException("All values have been exhausted");
		}
		if (nextValue == null) {
			throw new System.InvalidOperationException("'next()' called without asking 'hasNext()'");
		}
		T v = nextValue;
		nextValue = default;
		// so it will be re-fetched when 'hasNext' is called
		return v;
	}

	public override string ToString() {
		System.Type t = Type;
		return (typeof(Iterator<object>)).GetSimpleName() + "[lazy-select](" + t.GetSimpleName() + ")";
	}
}

public static class LazyMatchingTypeIterator {
	/// <typeparam name="T">Type if iterated element</typeparam>
	/// <param name="values">The source values - ignored if <c>null</c></param>
	/// <param name="type">
	/// The (never @code null) type of values to select - any value whose type is assignable to this type
	///                will be selected by the iterator.
	/// </param>
	/// <returns>
	/// An <c>Iterator</c> whose <c>next()</c> call selects only values matching the specific type.
	///                Note: the matching values are not pre-calculated (hence the &quot;lazy&quot; denomination)
	///                - i.e., the match is performed only when <c>Iterator.hasNext()</c> is called.
	/// </returns>
	public static Iterator<T> LazySelectMatchingTypes<T>(Iterator<object> values, System.Type type) {
		Objects.RequireNonNull<System.Type>(type, "No type selector specified");
		return (values == null) ? Collections.EmptyIterator<T>() : new LazyMatchingTypeIterator<T>(values, type);
	}
}
