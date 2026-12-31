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
namespace SshdSharp.Common.Compression;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;

/// <summary>Interface used to compress the stream of data between the SSH server and clients.</summary>
[Sharpen.JavaName("Compression")]
public interface ICompression : ICompressionInformation {
	/// <summary>Enum identifying if this object will be used to compress or uncompress data.</summary>
	public class Type : Sharpen.Enum {
		public static readonly Type Inflater = (Type)new Type().Init("Inflater", 0);

		public static readonly Type Deflater = (Type)new Type().Init("Deflater", 1);

		private static readonly Type[] values_ = { Inflater, Deflater };

		public static Type[] Values() {
			return (Type[])values_.Clone();
		}

		public static Type ValueOf(string name) {
			return (Type)Sharpen.Enum.ValueOf(typeof(Type), name);
		}
	}

	/// <summary>
	/// Initialize this object to either compress or uncompress data. This method must be called prior to any calls to
	/// either <c>compress</c> or <c>uncompress</c>. Once the object has been initialized, only one of
	/// <c>compress</c> or <c>uncompress</c> methods can be called.
	/// </summary>
	/// <param name="type">compression type</param>
	/// <param name="level">compression level</param>
	void Init(ICompression.Type type, int level);

	/// <summary>Compress the given buffer in place.</summary>
	/// <param name="buffer">the buffer containing the data to compress</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	void Compress(Buffer buffer);

	/// <summary>Uncompress the data in a buffer into another buffer.</summary>
	/// <param name="from">the buffer containing the data to uncompress</param>
	/// <param name="to">the buffer receiving the uncompressed data</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	void Uncompress(Buffer from, Buffer to);
}
