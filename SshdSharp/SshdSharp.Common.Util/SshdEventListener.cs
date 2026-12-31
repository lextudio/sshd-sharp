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
namespace SshdSharp.Common.Util;

using Sharpen;

[Sharpen.JavaName("SshdEventListener")]
public interface ISshdEventListener : EventListener {
	/// <summary>Makes sure that the listener is neither <c>null</c> nor a proxy</summary>
	/// <typeparam name="L">Type of <see cref="ISshdEventListener"/> being validation</typeparam>
	/// <param name="listener">The listener instance</param>
	/// <param name="prefix">Prefix text to be prepended to validation failure messages</param>
	/// <returns>The validated instance</returns>
	public static L ValidateListener<L>(L listener, string prefix) where L : ISshdEventListener {
		Objects.RequireNonNull<L>(listener, prefix + ": no instance");
		ValidateUtils.CheckTrue(!EventListenerUtils.IsFan(listener), prefix + ": proxies N/A");
		return listener;
	}
}
