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
namespace SshdSharp.Server.Channel;

using Sharpen;
using AbstractChannelRequestHandler = SshdSharp.Common.Channel.AbstractChannelRequestHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IChannel = SshdSharp.Common.Channel.IChannel;
using ISession = SshdSharp.Common.Session.ISession;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;

/// <summary>
/// Handles Putty specific channel requests as indicated by
/// Appendix F: SSH-2 names specified for
/// PuTTY
/// </summary>
public class PuttyRequestHandler : AbstractChannelRequestHandler {
	/// <summary>Suffix of all PUTTY related channel requests</summary>
	[Sharpen.JavaName("REQUEST_SUFFIX")] public const string RequestSuffix = "@putty.projects.tartarus.org";

	[Sharpen.JavaName("PUTTY_OPTIONS")] public static readonly Set<PtyMode> PuttyOptions = Collections.UnmodifiableSet<PtyMode>(EnumSet.Of<PtyMode>(PtyMode.Echo, PtyMode.Icrnl, PtyMode.Onlcr));

	[Sharpen.JavaName("INSTANCE")] public static readonly PuttyRequestHandler Instance = new PuttyRequestHandler();

	public PuttyRequestHandler() {
	}

	public override global::SshdSharp.Common.Channel.IRequestHandler.Result Process(IChannel channel, string request, bool wantReply, Buffer buffer) {
		if (!IsPuttyRequest(request)) {
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.Unsupported;
		}
		string opcode = request.SubstringTo(0, request.Length - RequestSuffix.Length);
		return ProcessPuttyOpcode(channel, request, opcode, wantReply, buffer);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result ProcessPuttyOpcode(IChannel channel, string request, string opcode, bool wantReply, Buffer buffer) {
		if ("simple".EqualsIgnoreCase(opcode)) {
			// Quote: "There is no message-specific data"
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
		}
		else if ("winadj".EqualsIgnoreCase(opcode)) {
			// Quote: "Servers MUST treat it as an unrecognized request and respond with SSH_MSG_CHANNEL_FAILURE"
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("processPuttyOpcode({})[buffer size={}] [reply={}] Unknown request: {}", opcode, buffer.Available(), wantReply, request);
		}
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
	}

	/// <param name="request">The channel request value - ignored if <c>null</c>/empty</param>
	/// <returns><c>true</c> if the request ends in <see cref="PuttyRequestHandler.RequestSuffix"/></returns>
	public static bool IsPuttyRequest(string request) {
		return (GenericUtils.Length(Strings.Chars(request)) > RequestSuffix.Length) && request.EndsWithOrdinal(RequestSuffix);
	}

	/// <param name="session">The current <see cref="ISession"/> - ignored if <c>null</c></param>
	/// <returns><c>true</c> if it is a PUTTY session</returns>
	/// <seealso cref="ISessionContext.ClientVersion"/>
	/// <seealso cref="PuttyRequestHandler.IsPuttyClient"/>
	public static bool IsPuttyClient(ISession session) {
		return IsPuttyClient((session == null) ? null : session.ClientVersion);
	}

	/// <param name="clientVersion">The client identification string - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// <c>true</c> if the identification starts with the
	///                       <see cref="ISessionContext.DefaultSshVersionPrefix"/> and it contains the &quot;putty&quot;
	///                       string (case insensitive)
	/// </returns>
	public static bool IsPuttyClient(string clientVersion) {
		return (GenericUtils.Length(Strings.Chars(clientVersion)) > ISessionContext.DefaultSshVersionPrefix.Length) && clientVersion.StartsWithOrdinal(ISessionContext.DefaultSshVersionPrefix) && clientVersion.ToLowerCase().Contains("putty");
	}

	public static Map<PtyMode, int?> ResolveShellTtyOptions(Map<PtyMode, int?> modes) {
		Map<PtyMode, int?> resolved = PtyMode.CreateEnabledOptions(PuttyOptions);
		if (MapEntryUtils.Size(modes) > 0) {
			resolved.PutAll(modes);
			// TODO consider adding only non-overriding options
		}
		return resolved;
	}
}
