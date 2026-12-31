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
namespace SshdSharp.Common.Session;

using Sharpen;
using SshChannelNotFoundException = SshdSharp.Common.Channel.Exception.SshChannelNotFoundException;

public interface UnknownChannelReferenceHandlerManager {
	/// <summary>
	/// The <see cref="UnknownChannelReferenceHandlerManager"/> to use - if <c>null</c> then any reference to unknown
	///         channel causes an <see cref="SshChannelNotFoundException"/>
	/// </summary>
	/// <value>
	/// The <see cref="UnknownChannelReferenceHandlerManager"/> to use - if <c>null</c> then any reference to unknown
	///         channel causes an <see cref="SshChannelNotFoundException"/>
	/// </value>
	global::SshdSharp.Common.Session.UnknownChannelReferenceHandler UnknownChannelReferenceHandler { get; set; }

	/// <summary>
	/// Check if current manager has a specific handler set for it - if not, try and resolve one from the
	/// &quot;parent&quot; container (if any)
	/// </summary>
	/// <returns>The resolved handler instance</returns>
	global::SshdSharp.Common.Session.UnknownChannelReferenceHandler ResolveUnknownChannelReferenceHandler();
}
