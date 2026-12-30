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
namespace SshdSharp.Common;

using Sharpen;

/*
 * A named factory is a factory identified by a name. Such names are used mainly in the algorithm negotiation at the
 * beginning of the SSH connection.
 *
 * @param  <T> The create object instance type
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface NamedFactory<T> : Factory<T>, NamedResource {
}

public static class NamedFactory {
	/*
	 * Create an instance of the specified name by looking up the needed factory in the list.
	 *
	 * @param  factories list of available factories
	 * @param  name      the factory name to use
	 * @param  <T>       type of object to create
	 * @return           a newly created object or {@code null} if the factory is not in the list
	 */
	public static T Create<T>(Iterable<NamedFactory<T>> factories, string name) {
		NamedFactory<T> f = NamedResource.FindByName<NamedFactory<T>>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (f != null) {
			return f.Create();
		}
		else {
			return default;
		}
	}

	/*
	 * Converts a list of factories to a list of transformed factories, optionally excluding unsupported factories.
	 *
	 * @param  <S>               initial factory type
	 * @param  <E>               transformed factory type
	 * @param  ignoreUnsupported whether to filter out unsupported factories from {@code preferred}
	 * @param  preferred         initial list to filter
	 * @param  xform             the transformation to apply
	 * @return                   the filtered list of transformed factories
	 */
	public static List<E> SetUpTransformedFactories<S, E>(bool ignoreUnsupported, Collection<S> preferred, Function<S, E> xform) where S : OptionalFeature where E : NamedResource {
		return preferred.Stream().Filter(new PredicateLambda<S>((f) => ignoreUnsupported ? f.IsSupported() : true)).Map<E>(xform).Collect<List<E>, object>(Collectors.ToList<E>());
	}

	/*
	 * Filters out unsupported factories from a given list if {@code ignoreUnsupported == true}.
	 *
	 * @param  <E>               factory type
	 * @param  ignoreUnsupported whether to filter out unsupported factories from {@code preferred}
	 * @param  preferred         initial list to filter
	 * @return                   the filtered list of factories
	 */
	public static List<E> SetUpBuiltinFactories<E>(bool ignoreUnsupported, Collection<E> preferred) where E : NamedResource, OptionalFeature {
		return preferred.Stream().Filter(new PredicateLambda<E>((f) => ignoreUnsupported ? f.IsSupported() : true)).Collect<List<E>, object>(Collectors.ToList<E>());
	}
}
