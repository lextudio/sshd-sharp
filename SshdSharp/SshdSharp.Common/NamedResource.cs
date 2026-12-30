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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface NamedResource {
	/*
	 * Returns the value of {@link #getName()} - or {@code null} if argument is {@code null}
	 */
	public static readonly Function<NamedResource, string> NAME_EXTRACTOR = new FunctionLambda<NamedResource, string>((input) => input == null ? null : input.GetName());

	/*
	 * Compares 2 {@link NamedResource}s according to their {@link #getName()} value case <U>insensitive</U>
	 */
	public static readonly Comparator<NamedResource> BY_NAME_COMPARATOR = Comparator.Comparing<NamedResource, string>(NamedResource.NAME_EXTRACTOR, Strings.CASE_INSENSITIVE_ORDER);

	/*
	 * @return The resource name
	 */
	string GetName();

	/*
	 * @param  resources The named resources
	 * @return           A {@link List} of all the factories names - in same order as they appear in the input
	 *                   collection
	 */
	public static List<string> GetNameList<E>(Iterable<E> resources) where E : NamedResource {
		List<string> names = new ArrayList<string>();
		if (resources != null) {
			foreach (NamedResource r in resources) {
				names.Add(r.GetName());
			}
		}
		return names;
	}

	/*
	 * @param  resources list of available resources
	 * @return           A comma separated list of factory names
	 */
	public static string GetNames<E>(Iterable<E> resources) where E : NamedResource {
		Collection<string> nameList = NamedResource.GetNameList<E>(resources);
		return GenericUtils.Join<string>(nameList, ',');
	}

	/*
	 * Remove the resource identified by the name from the list.
	 *
	 * @param  <R>       The generic resource type
	 * @param  name      Name of the resource - ignored if {@code null}/empty
	 * @param  c         The {@link Comparator} to decide whether the {@link NamedResource#getName()} matches the
	 *                   <tt>name</tt> parameter
	 * @param  resources The {@link NamedResource} to check - ignored if {@code null}/empty
	 * @return           the removed resource from the list or {@code null} if not in the list
	 */
	public static R RemoveByName<R>(string name, Comparator<string> c, Collection<R> resources) where R : NamedResource {
		R r = NamedResource.FindByName<R>(name, c, resources);
		if (r != null) {
			resources.Remove(r);
		}
		return r;
	}

	/*
	 * @param  <R>       The generic resource type
	 * @param  name      Name of the resource - ignored if {@code null}/empty
	 * @param  c         The {@link Comparator} to decide whether the {@link NamedResource#getName()} matches the
	 *                   <tt>name</tt> parameter
	 * @param  resources The {@link NamedResource} to check - ignored if {@code null}/empty
	 * @return           The <U>first</U> resource whose name matches the parameter (by invoking
	 *                   {@link Comparator#compare(Object, Object)} - {@code null} if no match found
	 */
	public static R FindByName<R>(string name, Comparator<string> c, Iterable<R> resources) where R : NamedResource {
		if (!GenericUtils.IsEmpty(Strings.Chars(name)) && (resources != null)) {
			foreach (R r in resources) {
				if (c.Compare(name, r.GetName()) == 0) {
					return r;
				}
			}
		}
		return default;
	}

	public static R FindFirstMatchByName<R>(Collection<string> names, Comparator<string> c, Iterable<R> resources) where R : NamedResource {
		if (!GenericUtils.IsEmpty(names) && (resources != null)) {
			foreach (R r in resources) {
				foreach (string n in names) {
					if (c.Compare(n, r.GetName()) == 0) {
						return r;
					}
				}
			}
		}
		return default;
	}

	internal sealed class NamedResource_1 : NamedResource {
		internal NamedResource_1(string val_name) {
			this.val_name = val_name;
		}

		public string GetName() {
			return val_name;
		}

		public override string ToString() {
			return GetName();
		}

		internal readonly string val_name;
	}

	/*
	 * Wraps a name value inside a {@link NamedResource}
	 *
	 * @param  name The name value to wrap
	 * @return      The wrapper instance
	 */
	public static NamedResource OfName(string name) {
		return new NamedResource_1(name);
	}

	public static int SafeCompareByName(NamedResource r1, NamedResource r2, bool caseSensitive) {
		string n1 = (r1 == null) ? null : r1.GetName();
		string n2 = (r2 == null) ? null : r2.GetName();
		return GenericUtils.SafeCompare(n1, n2, caseSensitive);
	}
}

public sealed class NamedResourceLambda(System.Func<string> body) : NamedResource {
	public string GetName() {
		return body();
	}
}
