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

/// <summary>
/// A named factory is a factory identified by a name. Such names are used mainly in the algorithm negotiation at the
/// beginning of the SSH connection.
/// </summary>
/// <typeparam name="T">The create object instance type</typeparam>
[Sharpen.JavaName("NamedFactory")]
public interface INamedFactory<T> : IFactory<T>, INamedResource {
}

public static class INamedFactory {
	/// <summary>Create an instance of the specified name by looking up the needed factory in the list.</summary>
	/// <param name="factories">list of available factories</param>
	/// <param name="name">the factory name to use</param>
	/// <typeparam name="T">type of object to create</typeparam>
	/// <returns>a newly created object or <c>null</c> if the factory is not in the list</returns>
	public static T Create<T>(Iterable<INamedFactory<T>> factories, string name) {
		INamedFactory<T> f = INamedResource.FindByName<INamedFactory<T>>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (f != null) {
			return f.Create();
		}
		else {
			return default;
		}
	}

	/// <summary>
	/// Converts a list of factories to a list of transformed factories, optionally excluding unsupported factories.
	/// </summary>
	/// <typeparam name="S">initial factory type</typeparam>
	/// <typeparam name="E">transformed factory type</typeparam>
	/// <param name="ignoreUnsupported">whether to filter out unsupported factories from <c>preferred</c></param>
	/// <param name="preferred">initial list to filter</param>
	/// <param name="xform">the transformation to apply</param>
	/// <returns>the filtered list of transformed factories</returns>
	public static List<E> SetUpTransformedFactories<S, E>(bool ignoreUnsupported, Collection<S> preferred, Function<S, E> xform) where S : IOptionalFeature where E : INamedResource {
		return preferred.Stream().Filter(new PredicateLambda<S>((f) => ignoreUnsupported ? f.IsSupported : true)).Map<E>(xform).Collect<List<E>, object>(Collectors.ToList<E>());
	}

	/// <summary>Filters out unsupported factories from a given list if <c>ignoreUnsupported == true</c>.</summary>
	/// <typeparam name="E">factory type</typeparam>
	/// <param name="ignoreUnsupported">whether to filter out unsupported factories from <c>preferred</c></param>
	/// <param name="preferred">initial list to filter</param>
	/// <returns>the filtered list of factories</returns>
	public static List<E> SetUpBuiltinFactories<E>(bool ignoreUnsupported, Collection<E> preferred) where E : INamedResource, IOptionalFeature {
		return preferred.Stream().Filter(new PredicateLambda<E>((f) => ignoreUnsupported ? f.IsSupported : true)).Collect<List<E>, object>(Collectors.ToList<E>());
	}
}
