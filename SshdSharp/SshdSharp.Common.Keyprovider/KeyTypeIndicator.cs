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
namespace SshdSharp.Common.Keyprovider;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

[Sharpen.JavaName("KeyTypeIndicator")]
public interface IKeyTypeIndicator {
	/// <summary>The SSH key type name - e.g., &quot;ssh-rsa&quot;, &quot;sshd-dss&quot; etc.</summary>
	/// <value>The SSH key type name - e.g., &quot;ssh-rsa&quot;, &quot;sshd-dss&quot; etc.</value>
	string KeyType { get; }

	/// <typeparam name="I">The <see cref="IKeyTypeIndicator"/></typeparam>
	/// <param name="indicators">The indicators to group</param>
	/// <returns>
	/// A <c>NavigableMap</c> where key=the case insensitive <see cref="IKeyTypeIndicator.KeyType">key type</see>,
	///                    value = the <c>List</c> of all indicators having the same key type
	/// </returns>
	public static NavigableMap<string, List<I>> GroupByKeyType<I>(Collection<I> indicators) where I : IKeyTypeIndicator {
		return GenericUtils.IsEmpty(indicators) ? Collections.EmptyNavigableMap<string, List<I>>() : indicators.Stream().Collect<TreeMap<string, List<I>>, object>(Collectors.GroupingBy<I, string, List<I>, object, TreeMap<string, List<I>>>(new FunctionLambda<I, string>((a0_) => a0_.KeyType), new SupplierLambda<TreeMap<string, List<I>>>(() => new TreeMap<string, List<I>>(Strings.CASE_INSENSITIVE_ORDER)), Collectors.ToList<I>()));
	}
}

public sealed class KeyTypeIndicatorLambda(System.Func<string> body) : IKeyTypeIndicator {
	public string KeyType => body();
}
