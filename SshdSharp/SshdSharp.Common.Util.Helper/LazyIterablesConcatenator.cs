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
 * Creates a &quot;smooth&quot; wrapping {@link Iterable} using several underlying ones to provide the values. The
 * &quot;lazy&quot; denomination is due to the fact that no iterable is consulted until the one(s) before it have been
 * fully exhausted.
 *
 * @param  <T> Type of element being iterared
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class LazyIterablesConcatenator<T> : Iterable<T> {
	internal readonly Iterable<Iterable<T>> iterables;

	public LazyIterablesConcatenator(Iterable<Iterable<T>> iterables) {
		this.iterables = iterables;
	}

	public virtual Iterable<Iterable<T>> GetIterables() {
		return iterables;
	}

	internal sealed class Iterator_1 : global::Sharpen.Iterator<T> {
		internal Iterator_1(LazyIterablesConcatenator<T> outer_) {
			this.outer_ = outer_;
			Init_();
		}

		internal global::Sharpen.Iterator<Iterable<T>> itit;

		internal global::Sharpen.Iterator<T> currentIterator;

		internal bool finished;

		public bool HasNext() {
			if (finished) {
				return false;
			}
			// Do we have a current iterator, and if so does it still have values in it
			if ((currentIterator != null) && currentIterator.HasNext()) {
				return true;
			}
			while (itit.HasNext()) {
				Iterable<T> currentIterable = itit.Next();
				currentIterator = currentIterable.Iterator();
				if (currentIterator.HasNext()) {
					return true;
				}
			}
			// exhausted all
			finished = true;
			return false;
		}

		public T Next() {
			if (finished) {
				throw new NoSuchElementException("All elements have been exhausted");
			}
			if (currentIterator == null) {
				throw new System.InvalidOperationException("'next()' called without a preceding 'hasNext()' query");
			}
			return currentIterator.Next();
		}

		public override string ToString() {
			return (typeof(global::Sharpen.Iterator<object>)).GetSimpleName() + "[lazy-concat]";
		}

		private void Init_() {
			itit = (outer_.iterables == null) ? Collections.EmptyIterator<Iterable<T>>() : outer_.iterables.Iterator();
		}

		internal readonly LazyIterablesConcatenator<T> outer_;
	}

	public virtual global::Sharpen.Iterator<T> Iterator() {
		return new Iterator_1(this);
	}

	public override string ToString() {
		return (typeof(Iterable<object>)).GetSimpleName() + "[lazy-concat]";
	}
}

public static class LazyIterablesConcatenator {
	/*
	 * @param  <T>       Type if iterated element
	 * @param  iterables The iterables to concatenate - ignored if {@code null}
	 * @return           An {@link Iterable} that goes over all the elements in the wrapped iterables one after the
	 *                   other. The denomination &quot;lazy&quot; indicates that no iterable is consulted until the
	 *                   previous one has been fully exhausted.
	 */
	public static Iterable<T> LazyConcatenateIterables<T>(Iterable<Iterable<T>> iterables) {
		return (iterables == null) ? Collections.EmptyList<T>() : new LazyIterablesConcatenator<T>(iterables);
	}
}
