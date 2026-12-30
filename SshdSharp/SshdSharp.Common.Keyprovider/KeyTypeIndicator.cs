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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KeyTypeIndicator {
	/*
	 * @return The <U>SSH</U> key type name - e.g., &quot;ssh-rsa&quot;, &quot;sshd-dss&quot; etc.
	 */
	string GetKeyType();

	/*
	 * @param  <I>        The {@link KeyTypeIndicator}
	 * @param  indicators The indicators to group
	 * @return            A {@link NavigableMap} where key=the case <U>insensitive</U> {@link #getKeyType() key type},
	 *                    value = the {@link List} of all indicators having the same key type
	 */
	public static NavigableMap<string, List<I>> GroupByKeyType<I>(Collection<I> indicators) where I : KeyTypeIndicator {
		return GenericUtils.IsEmpty(indicators) ? Collections.EmptyNavigableMap<string, List<I>>() : indicators.Stream().Collect<TreeMap<string, List<I>>, object>(Collectors.GroupingBy<I, string, List<I>, object, TreeMap<string, List<I>>>(new FunctionLambda<I, string>((a0_) => a0_.GetKeyType()), new SupplierLambda<TreeMap<string, List<I>>>(() => new TreeMap<string, List<I>>(Strings.CASE_INSENSITIVE_ORDER)), Collectors.ToList<I>()));
	}
}

public sealed class KeyTypeIndicatorLambda(System.Func<string> body) : KeyTypeIndicator {
	public string GetKeyType() {
		return body();
	}
}
