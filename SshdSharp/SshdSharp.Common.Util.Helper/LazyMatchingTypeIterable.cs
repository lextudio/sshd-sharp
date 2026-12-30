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

/*
 * Provides a selective {@link Iterable} over values that match a specific type out of all available. The
 * &quot;lazy&quot; denomination is due to the fact that the next matching value is calculated on-the-fly every time
 * {@link Iterator#hasNext()} is called
 *
 * @param  <T> Type of element being selected
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class LazyMatchingTypeIterable<T> : Iterable<T> {
	internal readonly Iterable<object> values;

	internal readonly System.Type type;

	public LazyMatchingTypeIterable(Iterable<object> values, System.Type type) {
		this.values = values;
		this.type = Objects.RequireNonNull<System.Type>(type, "No type selector specified");
	}

	public virtual Iterable<object> GetValues() {
		return values;
	}

	public virtual System.Type GetType() {
		return type;
	}

	public virtual global::Sharpen.Iterator<T> Iterator() {
		Iterable<object> vals = GetValues();
		if (vals == null) {
			return Collections.EmptyIterator<T>();
		}
		return LazyMatchingTypeIterator.LazySelectMatchingTypes<T>(vals.Iterator(), GetType());
	}

	public override string ToString() {
		System.Type t = GetType();
		return (typeof(Iterable<object>)).GetSimpleName() + "[lazy-select](" + t.GetSimpleName() + ")";
	}
}

public static class LazyMatchingTypeIterable {
	/*
	 * @param  <T>    Type if iterated element
	 * @param  values The source values - ignored if {@code null}
	 * @param  type   The (never @code null) type of values to select - any value whose type is assignable to this type
	 *                will be selected by the iterator.
	 * @return        {@link Iterable} whose {@link Iterator} selects only values matching the specific type.
	 *                <b>Note:</b> the matching values are not pre-calculated (hence the &quot;lazy&quot; denomination)
	 *                - i.e., the match is performed only when {@link Iterator#hasNext()} is called.
	 */
	public static Iterable<T> LazySelectMatchingTypes<T>(Iterable<object> values, System.Type type) {
		Objects.RequireNonNull<System.Type>(type, "No type selector specified");
		return (values == null) ? Collections.EmptyList<T>() : new LazyMatchingTypeIterable<T>(values, type);
	}
}
