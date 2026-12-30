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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class ValidateUtils {
	private ValidateUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static T CheckNotNull<T>(T t, string message) {
		CheckTrue(t != null, message);
		return t;
	}

	public static T CheckNotNull<T>(T t, string message, object arg) {
		CheckTrue(t != null, message, arg);
		return t;
	}

	public static T CheckNotNull<T>(T t, string message, long value) {
		CheckTrue(t != null, message, value);
		return t;
	}

	public static T CheckNotNull<T>(T t, string message, params object[] args) {
		CheckTrue(t != null, message, args);
		return t;
	}

	public static string HasContent(string t, string message) {
		if (t == null || t.IsEmpty()) {
			ThrowIllegalArgumentException(message);
		}
		return t;
	}

	public static string HasContent(string t, string message, object arg) {
		if (t == null || t.IsEmpty()) {
			ThrowIllegalArgumentException(message, arg);
		}
		return t;
	}

	public static string HasContent(string t, string message, params object[] args) {
		if (t == null || t.IsEmpty()) {
			ThrowIllegalArgumentException(message, args);
		}
		return t;
	}

	public static string CheckNotNullAndNotEmpty(string t, string message) {
		t = CheckNotNull<string>(t, message).TrimAscii();
		CheckTrue(GenericUtils.Length(Strings.Chars(t)) > 0, message);
		return t;
	}

	public static string CheckNotNullAndNotEmpty(string t, string message, object arg) {
		t = CheckNotNull<string>(t, message, arg).TrimAscii();
		CheckTrue(GenericUtils.Length(Strings.Chars(t)) > 0, message, arg);
		return t;
	}

	public static string CheckNotNullAndNotEmpty(string t, string message, params object[] args) {
		t = CheckNotNull<string>(t, message, args).TrimAscii();
		CheckTrue(GenericUtils.Length(Strings.Chars(t)) > 0, message, args);
		return t;
	}

	public static M CheckNotNullAndNotEmpty<K, V, M>(M t, string message, params object[] args) where M : Map<K, V> {
		CheckNotNull<M>(t, message, args);
		CheckTrue(MapEntryUtils.Size(t) > 0, message, args);
		return t;
	}

	public static C CheckNotNullAndNotEmpty<T, C>(C t, string message, params object[] args) where C : Iterable<T> {
		CheckNotNull<C>(t, message, args);
		CheckTrue(GenericUtils.IsNotEmpty<T>(t), message, args);
		return t;
	}

	public static byte[] CheckNotNullAndNotEmpty(byte[] a, string message) {
		CheckNotNull<byte[]>(a, message);
		CheckTrue(NumberUtils.Length(a) > 0, message);
		return a;
	}

	public static byte[] CheckNotNullAndNotEmpty(byte[] a, string message, params object[] args) {
		CheckNotNull<byte[]>(a, message, args);
		CheckTrue(NumberUtils.Length(a) > 0, message, args);
		return a;
	}

	public static char[] CheckNotNullAndNotEmpty(char[] a, string message) {
		CheckNotNull<char[]>(a, message);
		CheckTrue(GenericUtils.Length(a) > 0, message);
		return a;
	}

	public static char[] CheckNotNullAndNotEmpty(char[] a, string message, params object[] args) {
		CheckNotNull<char[]>(a, message, args);
		CheckTrue(GenericUtils.Length(a) > 0, message, args);
		return a;
	}

	public static int[] CheckNotNullAndNotEmpty(int[] a, string message) {
		CheckNotNull<int[]>(a, message);
		CheckTrue(NumberUtils.Length(a) > 0, message);
		return a;
	}

	public static int[] CheckNotNullAndNotEmpty(int[] a, string message, params object[] args) {
		CheckNotNull<int[]>(a, message, args);
		CheckTrue(NumberUtils.Length(a) > 0, message, args);
		return a;
	}

	public static T[] CheckNotNullAndNotEmpty<T>(T[] t, string message, params object[] args) {
		CheckNotNull<T[]>(t, message, args);
		CheckTrue(GenericUtils.Length<T>(t) > 0, message, args);
		return t;
	}

	public static T CheckInstanceOf<T>(object v, System.Type expected, string message, long value) {
		System.Type actual = CheckNotNull<object>(v, message, value).GetType();
		CheckTrue(expected.IsAssignableFrom(actual), message, value);
		return ((T)expected.Cast(v));
	}

	public static T CheckInstanceOf<T>(object v, System.Type expected, string message) {
		return CheckInstanceOf<T>(v, expected, message, GenericUtils.EMPTY_OBJECT_ARRAY);
	}

	public static T CheckInstanceOf<T>(object v, System.Type expected, string message, object arg) {
		System.Type actual = CheckNotNull<object>(v, message, arg).GetType();
		CheckTrue(expected.IsAssignableFrom(actual), message, arg);
		return ((T)expected.Cast(v));
	}

	public static T CheckInstanceOf<T>(object v, System.Type expected, string message, params object[] args) {
		System.Type actual = CheckNotNull<object>(v, message, args).GetType();
		CheckTrue(expected.IsAssignableFrom(actual), message, args);
		return ((T)expected.Cast(v));
	}

	public static void CheckTrue(bool flag, string message) {
		if (!flag) {
			ThrowIllegalArgumentException(message, GenericUtils.EMPTY_OBJECT_ARRAY);
		}
	}

	public static void CheckTrue(bool flag, string message, long value) {
		if (!flag) {
			ThrowIllegalArgumentException(message, value);
		}
	}

	public static void CheckTrue(bool flag, string message, object arg) {
		if (!flag) {
			ThrowIllegalArgumentException(message, arg);
		}
	}

	public static void CheckTrue(bool flag, string message, params object[] args) {
		if (!flag) {
			ThrowIllegalArgumentException(message, args);
		}
	}

	public static void ThrowIllegalArgumentException(string format, params object[] args) {
		throw CreateFormattedException<System.ArgumentException>(new FunctionLambda<string, System.ArgumentException>((a0_) => new System.ArgumentException(a0_)), format, args);
	}

	public static void CheckState(bool flag, string message) {
		if (!flag) {
			ThrowIllegalStateException(message, GenericUtils.EMPTY_OBJECT_ARRAY);
		}
	}

	public static void CheckState(bool flag, string message, long value) {
		if (!flag) {
			ThrowIllegalStateException(message, value);
		}
	}

	public static void CheckState(bool flag, string message, object arg) {
		if (!flag) {
			ThrowIllegalStateException(message, arg);
		}
	}

	public static void CheckState(bool flag, string message, params object[] args) {
		if (!flag) {
			ThrowIllegalStateException(message, args);
		}
	}

	public static void ThrowIllegalStateException(string format, params object[] args) {
		throw CreateFormattedException<System.InvalidOperationException>(new FunctionLambda<string, System.InvalidOperationException>((a0_) => new System.InvalidOperationException(a0_)), format, args);
	}

	public static T CreateFormattedException<T>(Function<string, T> constructor, string format, params object[] args) where T : System.Exception {
		string message = Strings.Format(format, args);
		return constructor.Apply(message);
	}

	public static T InitializeExceptionCause<T>(T err, System.Exception cause) where T : System.Exception {
		if (cause == null) {
			return err;
		}
		if (err.GetCause() != null) {
			return err;
			// already initialized - avoid IllegalStateException
		}
		err.InitCause(cause);
		return err;
	}
}
