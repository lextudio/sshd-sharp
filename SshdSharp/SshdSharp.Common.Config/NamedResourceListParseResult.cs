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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using INamedResource = SshdSharp.Common.INamedResource;

/// <typeparam name="R">Type of result <see cref="INamedResource"/></typeparam>
public abstract class NamedResourceListParseResult<R> : ListParseResult<R> where R : INamedResource {
	protected internal NamedResourceListParseResult(List<R> parsed, List<string> unsupported) : base(parsed, unsupported) {
	}

	/// <summary>
	/// The <c>List</c> of successfully parsed <see cref="INamedResource"/> instances in the same order as they
	///         were encountered during parsing
	/// </summary>
	/// <value>
	/// The <c>List</c> of successfully parsed <see cref="INamedResource"/> instances in the same order as they
	///         were encountered during parsing
	/// </value>
	public List<R> ParsedResources => ParsedValues;

	/// <summary>A <c>List</c> of unknown/unsupported configuration values for the resources</summary>
	/// <value>A <c>List</c> of unknown/unsupported configuration values for the resources</value>
	public virtual List<string> UnsupportedResources => UnsupportedValues;

	public override string ToString() {
		return "parsed=" + INamedResource.GetNames<R>(ParsedResources) + ";unknown=" + GenericUtils.Join<string>(UnsupportedResources, ',');
	}
}
