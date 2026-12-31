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
namespace SshdSharp.Server.Auth;

using Sharpen;

/// <summary>
/// Used to indicate at which authentication phase to send the welcome banner (if any configured)
/// </summary>
/// <seealso href="https://tools.ietf.org/html/rfc4252#section-5.4"/>
public class WelcomeBannerPhase : Sharpen.Enum {
	/// <summary>Immediately after receiving &quot;ssh-userauth&quot; request</summary>
	[Sharpen.JavaName("IMMEDIATE")] public static readonly WelcomeBannerPhase Immediate = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("IMMEDIATE", 0);

	/// <summary>On first <c>SSH_MSG_USERAUTH_REQUEST</c></summary>
	[Sharpen.JavaName("FIRST_REQUEST")] public static readonly WelcomeBannerPhase FirstRequest = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("FIRST_REQUEST", 1);

	/// <summary>On first <c>SSH_MSG_USERAUTH_XXX</c> extension command</summary>
	[Sharpen.JavaName("FIRST_AUTHCMD")] public static readonly WelcomeBannerPhase FirstAuthcmd = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("FIRST_AUTHCMD", 2);

	/// <summary>On first <c>SSH_MSG_USERAUTH_FAILURE</c></summary>
	[Sharpen.JavaName("FIRST_FAILURE")] public static readonly WelcomeBannerPhase FirstFailure = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("FIRST_FAILURE", 3);

	/// <summary>After user successfully authenticates</summary>
	[Sharpen.JavaName("POST_SUCCESS")] public static readonly WelcomeBannerPhase PostSuccess = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("POST_SUCCESS", 4);

	/// <summary>
	/// Do not send a welcome banner even if one is configured. Note: this option is useful when a global welcome
	/// banner has been configured but we want to disable it for a specific session.
	/// </summary>
	[Sharpen.JavaName("NEVER")] public static readonly WelcomeBannerPhase Never = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("NEVER", 5);

	private static readonly WelcomeBannerPhase[] values_ = { Immediate, FirstRequest, FirstAuthcmd, FirstFailure, PostSuccess, Never };

	public static WelcomeBannerPhase[] Values() {
		return (WelcomeBannerPhase[])values_.Clone();
	}

	public static WelcomeBannerPhase ValueOf(string name) {
		return (WelcomeBannerPhase)Sharpen.Enum.ValueOf(typeof(WelcomeBannerPhase), name);
	}

	public static readonly Set<WelcomeBannerPhase> VALUES = Collections.UnmodifiableSet<WelcomeBannerPhase>(EnumSet.AllOf<WelcomeBannerPhase>(typeof(WelcomeBannerPhase)));
}
