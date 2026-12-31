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

public sealed class ExceptionUtils {
	private ExceptionUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static void RethrowAsIoException(System.Exception e) {
		if (e is System.IO.IOException) {
			throw (System.IO.IOException)e;
		}
		else if (Sharpen.Throwables.IsRuntime(e)) {
			throw (System.Exception)e;
		}
		else if (Sharpen.Throwables.IsError(e)) {
			throw (System.Exception)e;
		}
		else {
			throw new System.IO.IOException(Throwables.TextOf(e), e);
		}
	}

	/// <summary>
	/// Used to &quot;accumulate&quot; exceptions of the same type. If the current exception is <c>null</c> then
	/// the new one becomes the current, otherwise the new one is added as a suppressed exception to the current
	/// one
	/// </summary>
	/// <typeparam name="T">The exception type</typeparam>
	/// <param name="current">The current exception</param>
	/// <param name="extra">The extra/new exception</param>
	/// <returns>The resolved exception</returns>
	public static T AccumulateException<T>(T current, T extra) where T : System.Exception {
		if (current == null) {
			return extra;
		}
		if ((extra == null) || ((object)extra == (object)current)) {
			return current;
		}
		current.AddSuppressed(extra);
		return current;
	}

	/// <param name="t">The original <c>Throwable</c> - ignored if <c>null</c></param>
	/// <returns>
	/// If <c>Throwable.getCause()</c> is non-<c>null</c> then the cause, otherwise the original exception -
	///           <c>null</c> if the original exception was <c>null</c>
	/// </returns>
	public static System.Exception ResolveExceptionCause(System.Exception t) {
		if (t == null) {
			return t;
		}
		System.Exception c = t.GetCause();
		if (c == null) {
			return t;
		}
		else {
			return c;
		}
	}

	/// <summary>
	/// Attempts to get to the &quot;effective&quot; exception being thrown, by taking care of some known exceptions that
	/// wrap the original thrown one.
	/// </summary>
	/// <param name="t">The original <c>Throwable</c> - ignored if <c>null</c></param>
	/// <returns>The effective exception - same as input if not a wrapper</returns>
	public static System.Exception PeelException(System.Exception t) {
		// NOTE: check order is important - e.g., InvocationTargetException extends ReflectiveOperationException
		if (t == null) {
			return t;
		}
		else if (t is UndeclaredThrowableException) {
			System.Exception wrapped = ((UndeclaredThrowableException)t).GetUndeclaredThrowable();
			// according to the Javadoc it may be null, in which case 'getCause'
			// might contain the information we need
			if (wrapped != null) {
				return PeelException(wrapped);
			}
			wrapped = t.GetCause();
			if (wrapped != t) {
				// make sure it is a real cause
				return PeelException(wrapped);
			}
		}
		else if (t is InvocationTargetException) {
			System.Exception target = ((InvocationTargetException)t).GetTargetException();
			if (target != null) {
				return PeelException(target);
			}
		}
		else if (t is ExecutionException) {
			return PeelException(ResolveExceptionCause(t));
		}
		return t;
		// no special handling required or available
	}

	/// <summary>Converts a thrown generic exception to a <see cref="System.Exception"/></summary>
	/// <param name="t">The original thrown exception</param>
	/// <param name="peelThrowable">Whether to determine the root cause by &quot;peeling&quot; any enclosing exceptions</param>
	/// <returns>
	/// The thrown cause if already a runtime exception, otherwise a runtime exception of the
	///                       resolved exception as its cause
	/// </returns>
	/// <seealso cref="ExceptionUtils.PeelException"/>
	public static System.Exception ToRuntimeException(System.Exception t, bool peelThrowable) {
		System.Exception e = peelThrowable ? PeelException(t) : t;
		if (Sharpen.Throwables.IsRuntime(e)) {
			return (System.Exception)e;
		}
		return new Sharpen.RuntimeException(Throwables.TextOf(e), e);
	}

	public static System.Exception ToRuntimeException(System.Exception t) {
		return ToRuntimeException(t, true);
	}
}
