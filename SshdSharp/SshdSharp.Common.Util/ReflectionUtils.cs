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
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

public sealed class ReflectionUtils {
	[Sharpen.JavaName("FIELD_NAME_EXTRACTOR")] public static readonly Function<Field, string> FieldNameExtractor = new FunctionLambda<Field, string>((f) => (f == null) ? null : f.GetName());

	private ReflectionUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static Collection<Field> GetMatchingFields(System.Type clazz, Predicate<Field> acceptor) {
		return GenericUtils.SelectMatchingMembers<Field>(acceptor, Classes.GetFields(clazz));
	}

	public static Collection<Field> GetMatchingDeclaredFields(System.Type clazz, Predicate<Field> acceptor) {
		return GenericUtils.SelectMatchingMembers<Field>(acceptor, clazz.GetDeclaredFields());
	}

	/// <summary>Checks whether a given <c>ClassLoader</c> can load a class.</summary>
	/// <param name="cl"><c>ClassLoader</c> to use</param>
	/// <param name="className">to check</param>
	/// <returns><c>true</c> if the class loader can load the class, <c>false</c> otherwise</returns>
	/// <remarks>
	/// Deprecated. The preferred method is
	///                       <see cref="ThreadUtils.ResolveDefaultClass"/>
	///                       which checks all possible ClassLoaders.
	/// </remarks>
	public static bool IsClassAvailable(ClassLoader cl, string className) {
		try {
			cl.LoadClass(className);
			return true;
		}
		catch (System.Exception ignored) {
			return false;
		}
	}

	public static object NewInstance(System.Type clazz) {
		return NewInstance<object>(clazz, typeof(object));
	}

	public static T NewInstance<T>(System.Type clazz, System.Type castType) {
		Sharpen.Constructor ctor = clazz.GetDeclaredConstructor();
		object instance = ((object)ctor.NewInstance());
		return ((T)castType.Cast(instance));
	}
}
