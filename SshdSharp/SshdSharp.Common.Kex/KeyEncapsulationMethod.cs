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
namespace SshdSharp.Common.Kex;

using Sharpen;

/// <summary>General interface for key encapsulation methods (KEM).</summary>
[Sharpen.JavaName("KeyEncapsulationMethod")]
public interface IKeyEncapsulationMethod {
	/// <summary>Client-side KEM operations.</summary>
	[Sharpen.JavaName("Client")]
	public interface IClient {
		/// <summary>Initializes the KEM and generates a new key pair.</summary>
		void Init();

		/// <summary>Gets the KEM public key.</summary>
		/// <value>the KEM public key.</value>
		byte[] PublicKey { get; }

		/// <summary>Extracts the secret from an encapsulation ciphertext.</summary>
		/// <param name="encapsulated">ciphertext to process.</param>
		/// <returns>the secret from an encapsulation ciphertext.</returns>
		/// <exception cref="System.ArgumentException">if <c>encapsulated</c> doesn't have the expected length</exception>
		/// <exception cref="System.NullReferenceException">if <c>encapsulated == null</c></exception>
		byte[] ExtractSecret(byte[] encapsulated);

		/// <summary>Gets the required encapsulation length in bytes.</summary>
		/// <value>the length required for a valid encapsulation ciphertext.</value>
		int EncapsulationLength { get; }
	}

	/// <summary>Server-side KEM operations.</summary>
	[Sharpen.JavaName("Server")]
	public interface IServer {
		/// <summary>Retrieves the required length of the KEM public key, in bytes.</summary>
		/// <value>the length of the key</value>
		int PublicKeyLength { get; }

		/// <summary>
		/// Initializes the KEM with a public key received from a client and prepares an encapsulated secret.
		/// </summary>
		/// <param name="publicKey">
		/// data received from the client, expected to contain the public key at the
		///                                  start
		/// </param>
		/// <returns>the remaining bytes of <c>publicKey</c> after the public key</returns>
		/// <exception cref="System.ArgumentException">if <c>publicKey</c> does not have enough bytes for a valid public key</exception>
		/// <exception cref="System.NullReferenceException">if <c>publicKey == null</c></exception>
		byte[] Init(byte[] publicKey);

		/// <summary>Retrieves the secret.</summary>
		/// <value>the secret, not encapsulated</value>
		byte[] Secret { get; }

		/// <summary>Retrieves the encapsulation of the secret.</summary>
		/// <value>the encapsulation of the secret that may be sent to the client</value>
		byte[] Encapsulation { get; }
	}

	IKeyEncapsulationMethod.IClient GetClient();

	IKeyEncapsulationMethod.IServer GetServer();
}
