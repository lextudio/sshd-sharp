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
namespace SshdSharp.Common.Random;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;

/// <summary>A pseudo random number generator.</summary>
[Sharpen.JavaName("Random")]
public interface IRandom : INamedResource {
	/// <summary>Fill the buffer with random values</summary>
	/// <param name="bytes">The bytes to fill</param>
	/// <seealso cref="IRandom.Fill"/>
	void Fill(byte[] bytes) {
		Fill(bytes, 0, bytes.Length);
	}

	/// <summary>Fill part of bytes with random values.</summary>
	/// <param name="bytes">byte array to be filled.</param>
	/// <param name="start">index to start filling at.</param>
	/// <param name="len">length of segment to fill.</param>
	void Fill(byte[] bytes, int start, int len);

	/// <summary>Returns a pseudo-random uniformly distributed <c>int</c> in the half-open range [0, n).</summary>
	/// <param name="n">The range upper limit</param>
	/// <returns>The randomly selected value in the range</returns>
	int Random(int n);
}
