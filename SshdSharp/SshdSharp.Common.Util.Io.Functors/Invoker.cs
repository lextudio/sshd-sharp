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

/*
 * The complement to the {@code Callable} interface - accepts one argument and possibly throws something
 *
 * @param  <ARG> Argument type
 * @param  <RET> Return type
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface Invoker<ARG, RET> {
	RET Invoke(ARG arg);
}

public static class Invoker {
	/*
	 * Wraps a bunch of {@link Invoker}-s that return no value into one that invokes them in the same <U>order</U> as
	 * they appear. <B>Note:</B> <U>all</U> invokers are used and any thrown exceptions are <U>accumulated</U> and
	 * thrown as a single exception at the end of invoking all of them.
	 *
	 * @param  <ARG>    The argument type
	 * @param  invokers The invokers to wrap - ignored if {@code null}/empty
	 * @return          The wrapper
	 * @see             #invokeAll(Object, Collection) invokeAll
	 */
	public static Invoker<ARG, object> WrapAll<ARG, T0_>(Collection<T0_> invokers) where T0_ : class, Invoker<ARG, object> {
		return new InvokerLambda<ARG, object>((arg) => {
			Invoker.InvokeAll(arg, invokers);
			return null;
		});
	}

	/*
	 * Invokes <U>all</U> the instances ignoring the return value. Any intermediate exceptions are accumulated and
	 * thrown at the end.
	 *
	 * @param  <ARG>     Argument type
	 * @param  arg       The argument to pass to the {@link #invoke(Object)} method
	 * @param  invokers  The invokers to scan - ignored if {@code null}/empty (also ignores {@code null} members)
	 * @throws Throwable If invocation failed
	 */
	public static void InvokeAll<ARG, T0_>(ARG arg, Collection<T0_> invokers) where T0_ : class, Invoker<ARG, object> {
		if (GenericUtils.IsEmpty(invokers)) {
			return;
		}
		System.Exception err = null;
		foreach (Invoker<ARG, object> i in invokers) {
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

	/*
	 * Wraps a bunch of {@link Invoker}-s that return no value into one that invokes them in the same <U>order</U> as
	 * they appear. <B>Note:</B> stops when <U>first</U> invoker throws an exception (otherwise invokes all)
	 *
	 * @param  <ARG>    The argument type
	 * @param  invokers The invokers to wrap - ignored if {@code null}/empty
	 * @return          The wrapper
	 * @see             #invokeTillFirstFailure(Object, Collection) invokeTillFirstFailure
	 */
	public static Invoker<ARG, object> WrapFirst<ARG, T0_>(Collection<T0_> invokers) where T0_ : class, Invoker<ARG, object> {
		return new InvokerLambda<ARG, object>((arg) => {
			Map.Entry<Invoker<ARG, object>, System.Exception> result = Invoker.InvokeTillFirstFailure(arg, invokers);
			if (result != null) {
				throw result.GetValue();
			}
			return null;
		});
	}

	/*
	 * Invokes all instances until 1st failure (if any)
	 *
	 * @param  <ARG>    Argument type
	 * @param  arg      The argument to pass to the {@link #invoke(Object)} method
	 * @param  invokers The invokers to scan - ignored if {@code null}/empty (also ignores {@code null} members)
	 * @return          A {@link SimpleImmutableEntry} representing the <U>first</U> failed invocation - {@code null} if
	 *                  all were successful (or none invoked).
	 */
	public static AbstractMap.SimpleImmutableEntry<Invoker<ARG, object>, System.Exception> InvokeTillFirstFailure<ARG, T0_>(ARG arg, Collection<T0_> invokers) where T0_ : class, Invoker<ARG, object> {
		if (GenericUtils.IsEmpty(invokers)) {
			return null;
		}
		foreach (Invoker<ARG, object> i in invokers) {
			if (i == null) {
				continue;
			}
			try {
				i.Invoke(arg);
			}
			catch (System.Exception t) {
				return new AbstractMap.SimpleImmutableEntry<Invoker<ARG, object>, System.Exception>(i, t);
			}
		}
		return null;
	}
}

public sealed class InvokerLambda<ARG, RET>(System.Func<ARG, RET> body) : Invoker<ARG, RET> {
	public RET Invoke(ARG a0) {
		return body(a0);
	}
}
