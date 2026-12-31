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
namespace SshdSharp.Server.Session;

using Sharpen;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IServerFactoryManager = SshdSharp.Server.IServerFactoryManager;

/// <summary>The default implementation for a <see cref="IServerSession"/></summary>
public class ServerSessionImpl : AbstractServerSession {
	public ServerSessionImpl(IServerFactoryManager server, IIoSession ioSession) : base(server, ioSession) {
	}

	public override void Start() {
		string headerConfig = CoreModuleProperties.ServerExtraIdentificationLines.GetOrNull(this);
		string[] headers = GenericUtils.Split(headerConfig, CoreModuleProperties.ServerExtraIdentLinesSeparator);
		// We intentionally create a modifiable array so as to allow users to
		// modify it via SessionListener or ReservedSessionMessagesHandler
		List<string> extraLines = GenericUtils.IsEmpty<string>(headers) ? new ArrayList<string>() : new ArrayList<string>(Arrays.AsList<string>(headers));
		SendServerIdentification(extraLines);
	}
}
