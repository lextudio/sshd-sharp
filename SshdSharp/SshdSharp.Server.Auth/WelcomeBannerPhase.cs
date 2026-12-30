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

/*
 * Used to indicate at which authentication phase to send the welcome banner (if any configured)
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="https://tools.ietf.org/html/rfc4252#section-5.4">RFC-4252 section 5.4</a>
 */
public class WelcomeBannerPhase : Sharpen.Enum {
	/* Immediately after receiving &quot;ssh-userauth&quot; request */
	public static readonly WelcomeBannerPhase IMMEDIATE = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("IMMEDIATE", 0);

	/* On first {@code SSH_MSG_USERAUTH_REQUEST} */
	public static readonly WelcomeBannerPhase FIRST_REQUEST = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("FIRST_REQUEST", 1);

	/* On first {@code SSH_MSG_USERAUTH_XXX} extension command */
	public static readonly WelcomeBannerPhase FIRST_AUTHCMD = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("FIRST_AUTHCMD", 2);

	/* On first {@code SSH_MSG_USERAUTH_FAILURE} */
	public static readonly WelcomeBannerPhase FIRST_FAILURE = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("FIRST_FAILURE", 3);

	/* After user successfully authenticates */
	public static readonly WelcomeBannerPhase POST_SUCCESS = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("POST_SUCCESS", 4);

	/*
	 * Do not send a welcome banner even if one is configured. <B>Note:</B> this option is useful when a global welcome
	 * banner has been configured but we want to disable it for a specific session.
	 */
	public static readonly WelcomeBannerPhase NEVER = (WelcomeBannerPhase)new WelcomeBannerPhase().Init("NEVER", 5);

	private static readonly WelcomeBannerPhase[] values_ = { IMMEDIATE, FIRST_REQUEST, FIRST_AUTHCMD, FIRST_FAILURE, POST_SUCCESS, NEVER };

	public static WelcomeBannerPhase[] Values() {
		return (WelcomeBannerPhase[])values_.Clone();
	}

	public static WelcomeBannerPhase ValueOf(string name) {
		return (WelcomeBannerPhase)Sharpen.Enum.ValueOf(typeof(WelcomeBannerPhase), name);
	}

	public static readonly Set<WelcomeBannerPhase> VALUES = Collections.UnmodifiableSet<WelcomeBannerPhase>(EnumSet.AllOf<WelcomeBannerPhase>(typeof(WelcomeBannerPhase)));
}
