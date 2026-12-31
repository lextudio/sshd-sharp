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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;

/// <typeparam name="PUB">Type of <c>PublicKey</c></typeparam>
/// <typeparam name="PRV">Type of <c>PrivateKey</c></typeparam>
[Sharpen.JavaName("IdentityResourceLoader")]
public interface IIdentityResourceLoader<out PUB, out PRV> : IKeyTypeNamesSupport where PUB : PublicKey where PRV : PrivateKey {
	/// <summary>The <c>Class</c> of the <c>PublicKey</c> that is the result of decoding</summary>
	/// <value>The <c>Class</c> of the <c>PublicKey</c> that is the result of decoding</value>
	System.Type PublicKeyType { get; }

	/// <summary>The <c>Class</c> of the <c>PrivateKey</c> that matches the public one</summary>
	/// <value>The <c>Class</c> of the <c>PrivateKey</c> that matches the public one</value>
	System.Type PrivateKeyType { get; }
}

public static class IIdentityResourceLoader {
	/// <summary>
	/// A reasonable max. number of octets used for a <c>BigInteger</c> in the context of keys based on such numbers
	/// </summary>
	[Sharpen.JavaName("MAX_BIGINT_OCTETS_COUNT")] public const int MaxBigintOctetsCount = Short.MAX_VALUE;
}
