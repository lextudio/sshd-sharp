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
public sealed class ReflectionUtils {
	public static readonly Function<Field, string> FIELD_NAME_EXTRACTOR = new FunctionLambda<Field, string>((f) => (f == null) ? null : f.GetName());

	private ReflectionUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static Collection<Field> GetMatchingFields(System.Type clazz, Predicate<Field> acceptor) {
		return GenericUtils.SelectMatchingMembers<Field>(acceptor, Classes.GetFields(clazz));
	}

	public static Collection<Field> GetMatchingDeclaredFields(System.Type clazz, Predicate<Field> acceptor) {
		return GenericUtils.SelectMatchingMembers<Field>(acceptor, clazz.GetDeclaredFields());
	}

	/*
	 * Checks whether a given {@link ClassLoader} can load a class.
	 *
	 * @param      cl        {@link ClassLoader} to use
	 * @param      className to check
	 * @return               {@code true} if the class loader can load the class, {@code false} otherwise
	 * @deprecated           The preferred method is
	 *                       {@link org.apache.sshd.common.util.threads.ThreadUtils#resolveDefaultClass(Class, String)}
	 *                       which checks all possible ClassLoaders.
	 */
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
