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
namespace SshdSharp.Client.Channel.Exit;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Channel = SshdSharp.Common.Channel.Channel;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://tools.ietf.org/html/rfc4254#section-6.10">RFC4254 section 6.10</A>
 */
public class ExitSignalChannelRequestHandler : AbstractChannelExitRequestHandler<string> {
	public const string NAME = "exit-signal";

	public ExitSignalChannelRequestHandler(AtomicReference<string> holder, global::SshdSharp.Common.Util.EventNotifier<string> notifier) : base(holder, notifier) {
	}

	public sealed override string GetName() {
		return NAME;
	}

	protected internal override string ProcessRequestValue(Channel channel, string request, Buffer buffer) {
		return ProcessRequestValue(channel, buffer.GetString(), buffer.GetBoolean(), buffer.GetString(), buffer.GetString());
	}

	protected internal virtual string ProcessRequestValue(Channel channel, string signalName, bool coreDumped, string message, string lang) {
		if (log.IsDebugEnabled()) {
			log.Debug("processRequestValue({}) signal={}, core={}, error={}, lang={}", channel, signalName, coreDumped, message, lang);
		}
		return signalName;
	}
}
