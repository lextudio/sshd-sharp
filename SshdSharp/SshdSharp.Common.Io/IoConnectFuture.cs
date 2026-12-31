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
namespace SshdSharp.Common.Io;

using Sharpen;
using ICancellable = SshdSharp.Common.Future.ICancellable;
using IHasException = SshdSharp.Common.Future.IHasException;

[Sharpen.JavaName("IoConnectFuture")]
public interface IIoConnectFuture : global::SshdSharp.Common.Future.ISshFuture<IIoConnectFuture>, ICancellable {
	/// <summary>
	/// The current <see cref="IIoSession"/> - may be <c>null</c> if connect operation not finished yet or attempt has
	///         failed
	/// </summary>
	/// <value>
	/// The current <see cref="IIoSession"/> - may be <c>null</c> if connect operation not finished yet or attempt has
	///         failed
	/// </value>
	/// <seealso cref="IHasException.Exception"/>
	IIoSession Session { get; set; }

	/// <summary><c>true</c> if the connect operation is finished successfully.</summary>
	/// <value><c>true</c> if the connect operation is finished successfully.</value>
	bool IsConnected { get; }
}
