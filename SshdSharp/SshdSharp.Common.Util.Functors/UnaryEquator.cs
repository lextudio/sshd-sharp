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
namespace SshdSharp.Common.Util.Functors;

using Sharpen;

/*
 * Checks equality between 2 entities of same type
 *
 * @param  <T> Type of compared entity
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface UnaryEquator<T> : BiPredicate<T, T> {
	/*
	 * Returns a composed equator that represents a short-circuiting logical AND of this equator and another. When
	 * evaluating the composed equator, if this equator is {@code false}, then the {@code other} equator is not
	 * evaluated.
	 *
	 * @param  other The other (never {@code null} equator
	 * @return       The compound equator
	 */
	UnaryEquator<T> And(UnaryEquator<T> other) {
		Objects.RequireNonNull<UnaryEquator<T>>(other, "No other equator to compose");
		return new UnaryEquatorLambda<T>((t1, t2) => this.Test(t1, t2) && other.Test(t1, t2));
	}

	/*
	 * Returns a composed equator that represents a short-circuiting logical AND of this equator and another. When
	 * evaluating the composed equator, if this equator is {@code true}, then the {@code other} equator is not
	 * evaluated.
	 *
	 * @param  other The other (never {@code null} equator
	 * @return       The compound equator
	 */
	UnaryEquator<T> Or(UnaryEquator<T> other) {
		Objects.RequireNonNull<UnaryEquator<T>>(other, "No other equator to compose");
		return new UnaryEquatorLambda<T>((t1, t2) => this.Test(t1, t2) || other.Test(t1, t2));
	}

	/*
	 * @return an equator that represents the logical negation of this one
	 */
	UnaryEquator<T> Negate() {
		return new UnaryEquatorLambda<T>((t1, t2) => !this.Test(t1, t2));
	}

	BiPredicate<T, T> BiPredicate<T, T>.Negate() {
		return Negate();
	}
}

public static class UnaryEquator {
	public static bool IsSameReference<T>(T o1, T o2) {
		return (object)o1 == (object)o2;
	}

	/*
	 * @param  <T> Type of entity
	 * @return     The default equality checker
	 * @see        Objects#equals(Object, Object)
	 */
	public static UnaryEquator<T> DefaultEquality<T>() {
		return new UnaryEquatorLambda<T>((a0_, a1_) => Objects.Equals(a0_, a1_));
	}

	/*
	 * @param  <T> Type of entity
	 * @return     An equator that checks reference equality
	 * @see        UnaryEquator#isSameReference(Object, Object)
	 */
	public static UnaryEquator<T> ReferenceEquality<T>() {
		return new UnaryEquatorLambda<T>((a0_, a1_) => UnaryEquator.IsSameReference<T>(a0_, a1_));
	}

	/*
	 * Converts a {@link Comparator} into a {@link UnaryEquator} that returns {@code true} if the comparator returns
	 * zero
	 *
	 * @param  <T> Type of entity
	 * @param  c   The (never {@code null}) comparator
	 * @return     The equivalent equator
	 */
	public static UnaryEquator<T> Comparing<T>(Comparator<T> c) {
		Objects.RequireNonNull<Comparator<T>>(c, "No comparator");
		return new UnaryEquatorLambda<T>((o1, o2) => c.Compare(o1, o2) == 0);
	}

	/*
	 * @param  <T> Type of evaluated entity
	 * @return     A {@link UnaryEquator} that returns always {@code true}
	 * @see        <A HREF="https://en.wikipedia.org/wiki/Tee_(symbol)">verum</A>
	 */
	public static UnaryEquator<T> Verum<T>() {
		return new UnaryEquatorLambda<T>((o1, o2) => true);
	}

	/*
	 * @param  <T> Type of evaluated entity
	 * @return     A {@link UnaryEquator} that returns always {@code false}
	 * @see        <A HREF="https://en.wikipedia.org/wiki/Up_tack">falsum</A>
	 */
	public static UnaryEquator<T> Falsum<T>() {
		return new UnaryEquatorLambda<T>((o1, o2) => false);
	}
}

public sealed class UnaryEquatorLambda<T>(System.Func<T, T, bool> body) : UnaryEquator<T> {
	public bool Test(T a0, T a1) {
		return body(a0, a1);
	}
}
