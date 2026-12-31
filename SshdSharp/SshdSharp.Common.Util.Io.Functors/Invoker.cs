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
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>
/// The complement to the <c>Callable</c> interface - accepts one argument and possibly throws something
/// </summary>
/// <typeparam name="ARG">Argument type</typeparam>
/// <typeparam name="RET">Return type</typeparam>
[Sharpen.JavaName("Invoker")]
public interface IInvoker<ARG, RET> {
	RET Invoke(ARG arg);
}

public static class IInvoker {
	/// <summary>
	/// Wraps a bunch of <see cref="IInvoker{ARG,RET}"/>-s that return no value into one that invokes them in the same order as
	/// they appear. Note: all invokers are used and any thrown exceptions are accumulated and
	/// thrown as a single exception at the end of invoking all of them.
	/// </summary>
	/// <typeparam name="ARG">The argument type</typeparam>
	/// <param name="invokers">The invokers to wrap - ignored if <c>null</c>/empty</param>
	/// <returns>The wrapper</returns>
	/// <seealso cref="IInvoker.InvokeAll"/>
	public static IInvoker<ARG, object> WrapAll<ARG, T0_>(Collection<T0_> invokers) where T0_ : class, IInvoker<ARG, object> {
		return new InvokerLambda<ARG, object>((arg) => {
			IInvoker.InvokeAll(arg, invokers);
			return null;
		});
	}

	/// <summary>
	/// Invokes all the instances ignoring the return value. Any intermediate exceptions are accumulated and
	/// thrown at the end.
	/// </summary>
	/// <typeparam name="ARG">Argument type</typeparam>
	/// <param name="arg">The argument to pass to the <see cref="IInvoker{ARG,RET}.Invoke"/> method</param>
	/// <param name="invokers">The invokers to scan - ignored if <c>null</c>/empty (also ignores <c>null</c> members)</param>
	/// <remarks>Throws <c>Throwable</c> If invocation failed</remarks>
	public static void InvokeAll<ARG, T0_>(ARG arg, Collection<T0_> invokers) where T0_ : class, IInvoker<ARG, object> {
		if (GenericUtils.IsEmpty(invokers)) {
			return;
		}
		System.Exception err = null;
		foreach (var i in invokers) {
			if (i == null) {
				continue;
			}
			try {
				i.Invoke(arg);
			}
			catch (System.Exception t) {
				err = ExceptionUtils.AccumulateException<System.Exception>(err, t);
			}
		}
		if (err != null) {
			throw err;
		}
	}

	/// <summary>
	/// Wraps a bunch of <see cref="IInvoker{ARG,RET}"/>-s that return no value into one that invokes them in the same order as
	/// they appear. Note: stops when first invoker throws an exception (otherwise invokes all)
	/// </summary>
	/// <typeparam name="ARG">The argument type</typeparam>
	/// <param name="invokers">The invokers to wrap - ignored if <c>null</c>/empty</param>
	/// <returns>The wrapper</returns>
	/// <seealso cref="IInvoker.InvokeTillFirstFailure"/>
	public static IInvoker<ARG, object> WrapFirst<ARG, T0_>(Collection<T0_> invokers) where T0_ : class, IInvoker<ARG, object> {
		return new InvokerLambda<ARG, object>((arg) => {
			Map.Entry<IInvoker<ARG, object>, System.Exception> result = IInvoker.InvokeTillFirstFailure(arg, invokers);
			if (result != null) {
				throw result.GetValue();
			}
			return null;
		});
	}

	/// <summary>Invokes all instances until 1st failure (if any)</summary>
	/// <typeparam name="ARG">Argument type</typeparam>
	/// <param name="arg">The argument to pass to the <see cref="IInvoker{ARG,RET}.Invoke"/> method</param>
	/// <param name="invokers">The invokers to scan - ignored if <c>null</c>/empty (also ignores <c>null</c> members)</param>
	/// <returns>
	/// A <c>SimpleImmutableEntry</c> representing the first failed invocation - <c>null</c> if
	///                  all were successful (or none invoked).
	/// </returns>
	public static AbstractMap.SimpleImmutableEntry<IInvoker<ARG, object>, System.Exception> InvokeTillFirstFailure<ARG, T0_>(ARG arg, Collection<T0_> invokers) where T0_ : class, IInvoker<ARG, object> {
		if (GenericUtils.IsEmpty(invokers)) {
			return null;
		}
		foreach (var i in invokers) {
			if (i == null) {
				continue;
			}
			try {
				i.Invoke(arg);
			}
			catch (System.Exception t) {
				return new AbstractMap.SimpleImmutableEntry<IInvoker<ARG, object>, System.Exception>(i, t);
			}
		}
		return null;
	}
}

public sealed class InvokerLambda<ARG, RET>(System.Func<ARG, RET> body) : IInvoker<ARG, RET> {
	public RET Invoke(ARG a0) {
		return body(a0);
	}
}
