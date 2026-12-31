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
namespace SshdSharp.Server.Command;

using Sharpen;
using IIoInputStream = SshdSharp.Common.Io.IIoInputStream;

[Sharpen.JavaName("AsyncCommandInputStreamAware")]
public interface IAsyncCommandInputStreamAware {
	/// <summary>Set the input stream that can be used by the shell to read input.</summary>
	/// <param name="in">The <see cref="IIoInputStream"/> used by the shell to read input</param>
	void SetIoInputStream(IIoInputStream @in);
}

public sealed class AsyncCommandInputStreamAwareLambda(System.Action<IIoInputStream> body) : IAsyncCommandInputStreamAware {
	public void SetIoInputStream(IIoInputStream a0) {
		body(a0);
	}
}
