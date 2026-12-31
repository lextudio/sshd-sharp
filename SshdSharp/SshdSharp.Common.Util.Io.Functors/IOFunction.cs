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
namespace SshdSharp.Common.Util.Io.Functors;

using Sharpen;

/// <summary>
/// Invokes some I/O function on the input returning some output and potentially throwing an <see cref="System.IO.IOException"/> in the
/// process
/// </summary>
/// <typeparam name="T">Type of input</typeparam>
/// <typeparam name="R">Type of output</typeparam>
[Sharpen.JavaName("IOFunction")]
public interface IIOFunction<T, R> {
	R Apply(T t);

	/// <summary>
	/// Returns a composed function that first applies the <c>before</c> function to its input, and then applies this
	/// function to the result. If evaluation of either function throws an exception, it is relayed to the caller of the
	/// composed function.
	/// </summary>
	/// <typeparam name="V">the type of input to the <c>before</c> function, and to the composed function</typeparam>
	/// <param name="before">the function to apply before this function is applied</param>
	/// <returns>
	/// a composed function that first applies the <c>before</c> function and then applies
	///                              this function
	/// </returns>
	/// <exception cref="System.NullReferenceException">if before is null</exception>
	/// <seealso cref="IIOFunction{T,R}.AndThen"/>
	IIOFunction<V, R> Compose<V>(IIOFunction<V, T> before) {
		Objects.RequireNonNull<IIOFunction<V, T>>(before, "No composing function provided");
		return new IOFunctionLambda<V, R>((v) => Apply(before.Apply(v)));
	}

	/// <summary>
	/// Returns a composed function that first applies this function to its input, and then applies the <c>after</c>
	/// function to the result. If evaluation of either function throws an exception, it is relayed to the caller of the
	/// composed function.
	/// </summary>
	/// <typeparam name="V">the type of output of the <c>after</c> function, and of the composed function</typeparam>
	/// <param name="after">the function to apply after this function is applied</param>
	/// <returns>
	/// a composed function that first applies this function and then applies the
	///                              <c>after</c> function
	/// </returns>
	/// <exception cref="System.NullReferenceException">if after is null</exception>
	/// <seealso cref="IIOFunction{T,R}.Compose"/>
	IIOFunction<T, V> AndThen<V>(IIOFunction<R, V> after) {
		Objects.RequireNonNull<IIOFunction<R, V>>(after, "No composing function provided");
		return new IOFunctionLambda<T, V>((t) => after.Apply(Apply(t)));
	}
}

public static class IIOFunction {
	/// <summary>Returns a function that always returns its input argument.</summary>
	/// <typeparam name="T">the type of the input and output objects to the function</typeparam>
	/// <returns>a function that always returns its input argument</returns>
	public static IIOFunction<T, T> Identity<T>() {
		return new IOFunctionLambda<T, T>((t) => t);
	}
}

public sealed class IOFunctionLambda<T, R>(System.Func<T, R> body) : IIOFunction<T, R> {
	public R Apply(T a0) {
		return body(a0);
	}
}
