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
namespace SshdSharp.Common.Config;

using Sharpen;
using NamedResource = SshdSharp.Common.NamedResource;

/*
 * @param  <T> Result type
 * @param  <F> Factory type
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class FactoriesListParseResult<T, F> : ListParseResult<F> where F : NamedResource {
	protected internal FactoriesListParseResult(List<F> parsed, List<string> unsupported) : base(parsed, unsupported) {
	}

	/*
	 * @return The {@link List} of successfully parsed {@link Factory} instances in the <U>same order</U> as they were
	 *         encountered during parsing
	 */
	public List<F> GetParsedFactories() {
		return GetParsedValues();
	}

	/*
	 * @return A {@link List} of unknown/unsupported configuration values for the factories
	 */
	public virtual List<string> GetUnsupportedFactories() {
		return GetUnsupportedValues();
	}
}
