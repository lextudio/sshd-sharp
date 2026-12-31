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
namespace SshdSharp.Client.Auth.Pubkey;

using Sharpen;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>Represents a public key identity</summary>
[Sharpen.JavaName("PublicKeyIdentity")]
public interface IPublicKeyIdentity {
	/// <summary>The <c>KeyPair</c> identity value</summary>
	/// <value>The <c>KeyPair</c> identity value</value>
	KeyPair KeyIdentity { get; }

	/// <summary>Proves the public key identity by signing the given data</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for calling this method - may be <c>null</c> if not called within a
	///                   session context
	/// </param>
	/// <param name="algo">
	/// Recommended signature algorithm - if <c>null</c>/empty then one will be selected based on the
	///                   key type and/or signature factories. Note: even if specific algorithm specified, the
	///                   implementation may disregard and choose another
	/// </param>
	/// <param name="data">Data to sign</param>
	/// <returns>used algorithm + signed data - using the identity</returns>
	/// <exception cref="System.Exception">If failed to sign the data</exception>
	Map.Entry<string, byte[]> Sign(ISessionContext session, string algo, byte[] data);
}
