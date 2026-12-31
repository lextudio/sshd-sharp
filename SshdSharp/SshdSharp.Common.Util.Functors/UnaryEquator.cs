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

/// <summary>Checks equality between 2 entities of same type</summary>
/// <typeparam name="T">Type of compared entity</typeparam>
[Sharpen.JavaName("UnaryEquator")]
public interface IUnaryEquator<T> : BiPredicate<T, T> {
	/// <summary>
	/// Returns a composed equator that represents a short-circuiting logical AND of this equator and another. When
	/// evaluating the composed equator, if this equator is <c>false</c>, then the <c>other</c> equator is not
	/// evaluated.
	/// </summary>
	/// <param name="other">The other (never <c>null</c> equator</param>
	/// <returns>The compound equator</returns>
	IUnaryEquator<T> And(IUnaryEquator<T> other) {
		Objects.RequireNonNull<IUnaryEquator<T>>(other, "No other equator to compose");
		return new UnaryEquatorLambda<T>((t1, t2) => this.Test(t1, t2) && other.Test(t1, t2));
	}

	/// <summary>
	/// Returns a composed equator that represents a short-circuiting logical AND of this equator and another. When
	/// evaluating the composed equator, if this equator is <c>true</c>, then the <c>other</c> equator is not
	/// evaluated.
	/// </summary>
	/// <param name="other">The other (never <c>null</c> equator</param>
	/// <returns>The compound equator</returns>
	IUnaryEquator<T> Or(IUnaryEquator<T> other) {
		Objects.RequireNonNull<IUnaryEquator<T>>(other, "No other equator to compose");
		return new UnaryEquatorLambda<T>((t1, t2) => this.Test(t1, t2) || other.Test(t1, t2));
	}

	/// <returns>an equator that represents the logical negation of this one</returns>
	IUnaryEquator<T> Negate() {
		return new UnaryEquatorLambda<T>((t1, t2) => !this.Test(t1, t2));
	}

	BiPredicate<T, T> BiPredicate<T, T>.Negate() {
		return Negate();
	}
}

public static class IUnaryEquator {
	public static bool IsSameReference<T>(T o1, T o2) {
		return (object)o1 == (object)o2;
	}

	/// <typeparam name="T">Type of entity</typeparam>
	/// <returns>The default equality checker</returns>
	public static IUnaryEquator<T> DefaultEquality<T>() {
		return new UnaryEquatorLambda<T>((a0_, a1_) => Objects.Equals(a0_, a1_));
	}

	/// <typeparam name="T">Type of entity</typeparam>
	/// <returns>An equator that checks reference equality</returns>
	/// <seealso cref="IUnaryEquator.IsSameReference"/>
	public static IUnaryEquator<T> ReferenceEquality<T>() {
		return new UnaryEquatorLambda<T>((a0_, a1_) => IUnaryEquator.IsSameReference<T>(a0_, a1_));
	}

	/// <summary>
	/// Converts a <c>Comparator</c> into a <see cref="IUnaryEquator{T}"/> that returns <c>true</c> if the comparator returns
	/// zero
	/// </summary>
	/// <typeparam name="T">Type of entity</typeparam>
	/// <param name="c">The (never <c>null</c>) comparator</param>
	/// <returns>The equivalent equator</returns>
	public static IUnaryEquator<T> Comparing<T>(Comparator<T> c) {
		Objects.RequireNonNull<Comparator<T>>(c, "No comparator");
		return new UnaryEquatorLambda<T>((o1, o2) => c.Compare(o1, o2) == 0);
	}

	/// <typeparam name="T">Type of evaluated entity</typeparam>
	/// <returns>A <see cref="IUnaryEquator{T}"/> that returns always <c>true</c></returns>
	public static IUnaryEquator<T> Verum<T>() {
		return new UnaryEquatorLambda<T>((o1, o2) => true);
	}

	/// <typeparam name="T">Type of evaluated entity</typeparam>
	/// <returns>A <see cref="IUnaryEquator{T}"/> that returns always <c>false</c></returns>
	public static IUnaryEquator<T> Falsum<T>() {
		return new UnaryEquatorLambda<T>((o1, o2) => false);
	}
}

public sealed class UnaryEquatorLambda<T>(System.Func<T, T, bool> body) : IUnaryEquator<T> {
	public bool Test(T a0, T a1) {
		return body(a0, a1);
	}
}
