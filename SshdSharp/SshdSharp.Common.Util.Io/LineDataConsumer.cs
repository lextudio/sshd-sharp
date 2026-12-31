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
namespace SshdSharp.Common.Util.Io;

using Sharpen;

[Sharpen.JavaName("LineDataConsumer")]
public interface ILineDataConsumer {
	/// <summary>Ignores anything provided to it</summary>
	[Sharpen.JavaName("IGNORE")] public static readonly ILineDataConsumer Ignore = new LineDataConsumerLambda((lineData) => {
		// do nothing
	});

	/// <summary>Throws <c>StreamCorruptedException</c> with the invoked line data</summary>
	[Sharpen.JavaName("FAIL")] public static readonly ILineDataConsumer Fail = new LineDataConsumerLambda((lineData) => {
		throw new StreamCorruptedException(Objects.ToString(lineData));
	});

	void Consume(CharSequence lineData);
}

public sealed class LineDataConsumerLambda(System.Action<CharSequence> body) : ILineDataConsumer {
	public void Consume(CharSequence a0) {
		body(a0);
	}
}
