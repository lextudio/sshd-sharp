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
using Channel = SshdSharp.Common.Channel.Channel;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;
using Session = SshdSharp.Common.Session.Session;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * Handles Putty specific channel requests as indicated by
 * <A HREF="http://tartarus.org/~simon/putty-snapshots/htmldoc/AppendixF.html">Appendix F: SSH-2 names specified for
 * PuTTY</A>
 */
public class PuttyRequestHandler : AbstractChannelRequestHandler {
	/*
	 * Suffix of all PUTTY related channel requests
	 */
	public const string REQUEST_SUFFIX = "@putty.projects.tartarus.org";

	public static readonly Set<PtyMode> PUTTY_OPTIONS = Collections.UnmodifiableSet<PtyMode>(EnumSet.Of<PtyMode>(PtyMode.ECHO, PtyMode.ICRNL, PtyMode.ONLCR));

	public static readonly PuttyRequestHandler INSTANCE = new PuttyRequestHandler();

	public PuttyRequestHandler() {
	}

	public override global::SshdSharp.Common.Channel.RequestHandler.Result Process(Channel channel, string request, bool wantReply, Buffer buffer) {
		if (!IsPuttyRequest(request)) {
			return global::SshdSharp.Common.Channel.RequestHandler.Result.Unsupported;
		}
		string opcode = request.SubstringTo(0, request.Length - REQUEST_SUFFIX.Length);
		return ProcessPuttyOpcode(channel, request, opcode, wantReply, buffer);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result ProcessPuttyOpcode(Channel channel, string request, string opcode, bool wantReply, Buffer buffer) {
		if ("simple".EqualsIgnoreCase(opcode)) {
			// Quote: "There is no message-specific data"
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
		}
		else if ("winadj".EqualsIgnoreCase(opcode)) {
			// Quote: "Servers MUST treat it as an unrecognized request and respond with SSH_MSG_CHANNEL_FAILURE"
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("processPuttyOpcode({})[buffer size={}] [reply={}] Unknown request: {}", opcode, buffer.Available(), wantReply, request);
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
	}

	/*
	 * @param  request The channel request value - ignored if {@code null}/empty
	 * @return         {@code true} if the request ends in {@link #REQUEST_SUFFIX}
	 */
	public static bool IsPuttyRequest(string request) {
		return (GenericUtils.Length(Strings.Chars(request)) > REQUEST_SUFFIX.Length) && request.EndsWithOrdinal(REQUEST_SUFFIX);
	}

	/*
	 * @param  session The current {@link Session} - ignored if {@code null}
	 * @return         {@code true} if it is a PUTTY session
	 * @see            Session#getClientVersion()
	 * @see            #isPuttyClient(String)
	 */
	public static bool IsPuttyClient(Session session) {
		return IsPuttyClient((session == null) ? null : session.GetClientVersion());
	}

	/*
	 * @param  clientVersion The client identification string - ignored if {@code null}/empty
	 * @return               {@code true} if the identification starts with the
	 *                       {@link SessionContext#DEFAULT_SSH_VERSION_PREFIX} and it contains the &quot;putty&quot;
	 *                       string (case insensitive)
	 */
	public static bool IsPuttyClient(string clientVersion) {
		return (GenericUtils.Length(Strings.Chars(clientVersion)) > SessionContext.DEFAULT_SSH_VERSION_PREFIX.Length) && clientVersion.StartsWithOrdinal(SessionContext.DEFAULT_SSH_VERSION_PREFIX) && clientVersion.ToLowerCase().Contains("putty");
	}

	public static Map<PtyMode, int?> ResolveShellTtyOptions(Map<PtyMode, int?> modes) {
		Map<PtyMode, int?> resolved = PtyMode.CreateEnabledOptions(PUTTY_OPTIONS);
		if (MapEntryUtils.Size(modes) > 0) {
			resolved.PutAll(modes);
			// TODO consider adding only non-overriding options
		}
		return resolved;
	}
}
