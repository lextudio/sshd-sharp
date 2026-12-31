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
namespace SshdSharp.Common.Signature;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;

[Sharpen.JavaName("SignatureFactoriesHolder")]
public interface ISignatureFactoriesHolder {
	/// <summary>The list of named <c>Signature</c> factories</summary>
	/// <value>The list of named <c>Signature</c> factories</value>
	List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories { get; }

	string SignatureFactoriesNameList => INamedResource.GetNames<global::SshdSharp.Common.INamedFactory<ISignature>>(SignatureFactories);

	List<string> SignatureFactoriesNames => INamedResource.GetNameList<global::SshdSharp.Common.INamedFactory<ISignature>>(SignatureFactories);
}

public sealed class SignatureFactoriesHolderLambda(System.Func<List<global::SshdSharp.Common.INamedFactory<ISignature>>> body) : ISignatureFactoriesHolder {
	public List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories => body();
}
