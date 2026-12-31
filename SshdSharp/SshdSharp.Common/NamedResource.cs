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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

[Sharpen.JavaName("NamedResource")]
public interface INamedResource {
	/// <summary>
	/// Returns the value of <see cref="INamedResource.Name"/> - or <c>null</c> if argument is <c>null</c>
	/// </summary>
	[Sharpen.JavaName("NAME_EXTRACTOR")] public static readonly Function<INamedResource, string> NameExtractor = new FunctionLambda<INamedResource, string>((input) => input == null ? null : input.Name);

	/// <summary>
	/// Compares 2 <see cref="INamedResource"/>s according to their <see cref="INamedResource.Name"/> value case insensitive
	/// </summary>
	[Sharpen.JavaName("BY_NAME_COMPARATOR")] public static readonly Comparator<INamedResource> ByNameComparator = Comparator.Comparing<INamedResource, string>(INamedResource.NameExtractor, Strings.CASE_INSENSITIVE_ORDER);

	/// <summary>The resource name</summary>
	/// <value>The resource name</value>
	string Name { get; }

	/// <param name="resources">The named resources</param>
	/// <returns>
	/// A <c>List</c> of all the factories names - in same order as they appear in the input
	///                   collection
	/// </returns>
	public static List<string> GetNameList<E>(Iterable<E> resources) where E : INamedResource {
		List<string> names = new ArrayList<string>();
		if (resources != null) {
			foreach (INamedResource r in resources) {
				names.Add(r.Name);
			}
		}
		return names;
	}

	/// <param name="resources">list of available resources</param>
	/// <returns>A comma separated list of factory names</returns>
	public static string GetNames<E>(Iterable<E> resources) where E : INamedResource {
		Collection<string> nameList = INamedResource.GetNameList<E>(resources);
		return GenericUtils.Join<string>(nameList, ',');
	}

	/// <summary>Remove the resource identified by the name from the list.</summary>
	/// <typeparam name="R">The generic resource type</typeparam>
	/// <param name="name">Name of the resource - ignored if <c>null</c>/empty</param>
	/// <param name="c">
	/// The <c>Comparator</c> to decide whether the <see cref="INamedResource.Name"/> matches the
	///                   <c>name</c> parameter
	/// </param>
	/// <param name="resources">The <see cref="INamedResource"/> to check - ignored if <c>null</c>/empty</param>
	/// <returns>the removed resource from the list or <c>null</c> if not in the list</returns>
	public static R RemoveByName<R>(string name, Comparator<string> c, Collection<R> resources) where R : INamedResource {
		R r = INamedResource.FindByName<R>(name, c, resources);
		if (r != null) {
			resources.Remove(r);
		}
		return r;
	}

	/// <typeparam name="R">The generic resource type</typeparam>
	/// <param name="name">Name of the resource - ignored if <c>null</c>/empty</param>
	/// <param name="c">
	/// The <c>Comparator</c> to decide whether the <see cref="INamedResource.Name"/> matches the
	///                   <c>name</c> parameter
	/// </param>
	/// <param name="resources">The <see cref="INamedResource"/> to check - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The first resource whose name matches the parameter (by invoking
	///                   <c>Comparator.compare(Object, Object)</c> - <c>null</c> if no match found
	/// </returns>
	public static R FindByName<R>(string name, Comparator<string> c, Iterable<R> resources) where R : INamedResource {
		if (!GenericUtils.IsEmpty(Strings.Chars(name)) && (resources != null)) {
			foreach (R r in resources) {
				if (c.Compare(name, r.Name) == 0) {
					return r;
				}
			}
		}
		return default;
	}

	public static R FindFirstMatchByName<R>(Collection<string> names, Comparator<string> c, Iterable<R> resources) where R : INamedResource {
		if (!GenericUtils.IsEmpty(names) && (resources != null)) {
			foreach (R r in resources) {
				foreach (string n in names) {
					if (c.Compare(n, r.Name) == 0) {
						return r;
					}
				}
			}
		}
		return default;
	}

	internal sealed class NamedResource_1 : INamedResource {
		internal NamedResource_1(string val_name) {
			this.val_name = val_name;
		}

		public string Name => val_name;

		public override string ToString() {
			return Name;
		}

		internal readonly string val_name;
	}

	/// <summary>Wraps a name value inside a <see cref="INamedResource"/></summary>
	/// <param name="name">The name value to wrap</param>
	/// <returns>The wrapper instance</returns>
	public static INamedResource OfName(string name) {
		return new NamedResource_1(name);
	}

	public static int SafeCompareByName(INamedResource r1, INamedResource r2, bool caseSensitive) {
		string n1 = (r1 == null) ? null : r1.Name;
		string n2 = (r2 == null) ? null : r2.Name;
		return GenericUtils.SafeCompare(n1, n2, caseSensitive);
	}
}

public sealed class NamedResourceLambda(System.Func<string> body) : INamedResource {
	public string Name => body();
}
