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
using CommonModuleProperties = SshdSharp.Common.CommonModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PropertyResolver = SshdSharp.Common.PropertyResolver;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SessionHeartbeatController : PropertyResolver {
	public class HeartbeatType : Sharpen.Enum {
		/* No heartbeat */
		public static readonly HeartbeatType NONE = (HeartbeatType)new HeartbeatType().Init("NONE", 0);

		/* Use {@code SSH_MSG_IGNORE} packets */
		public static readonly HeartbeatType IGNORE = (HeartbeatType)new HeartbeatType().Init("IGNORE", 1);

		/* Custom mechanism via {@code ReservedSessionMessagesHandler} */
		public static readonly HeartbeatType RESERVED = (HeartbeatType)new HeartbeatType().Init("RESERVED", 2);

		private static readonly HeartbeatType[] values_ = { NONE, IGNORE, RESERVED };

		public static HeartbeatType[] Values() {
			return (HeartbeatType[])values_.Clone();
		}

		public static HeartbeatType ValueOf(string name) {
			return (HeartbeatType)Sharpen.Enum.ValueOf(typeof(HeartbeatType), name);
		}

		public static readonly Set<SessionHeartbeatController.HeartbeatType> VALUES = EnumSet.AllOf<SessionHeartbeatController.HeartbeatType>(typeof(SessionHeartbeatController.HeartbeatType));

		public static SessionHeartbeatController.HeartbeatType FromName(string name) {
			return GenericUtils.IsEmpty(Strings.Chars(name)) ? null : VALUES.Stream().Filter(new PredicateLambda<SessionHeartbeatController.HeartbeatType>((v) => name.EqualsIgnoreCase(v.Name()))).FindAny().OrElse(null);
		}
	}

	SessionHeartbeatController.HeartbeatType GetSessionHeartbeatType() {
		return CommonModuleProperties.SESSION_HEARTBEAT_TYPE.GetRequired(this);
	}

	Duration GetSessionHeartbeatInterval() {
		return CommonModuleProperties.SESSION_HEARTBEAT_INTERVAL.GetRequired(this);
	}

	/*
	 * Disables the session heartbeat feature - <B>Note:</B> if heartbeat already in progress then it may be ignored.
	 */
	void DisableSessionHeartbeat() {
		SetSessionHeartbeat(SessionHeartbeatController.HeartbeatType.NONE, Duration.ZERO);
	}

	void SetSessionHeartbeat(SessionHeartbeatController.HeartbeatType type, TimeUnit unit, long count) {
		Objects.RequireNonNull<TimeUnit>(unit, "No heartbeat time unit provided");
		SetSessionHeartbeat(type, Duration.OfMillis(TimeUnit.MILLISECONDS.Convert(count, unit)));
	}

	/*
	 * Set the session heartbeat
	 *
	 * @param type     The type of {@link HeartbeatType heartbeat} to use
	 * @param interval The (never {@code null}) heartbeat interval - its milliseconds value is used
	 */
	void SetSessionHeartbeat(SessionHeartbeatController.HeartbeatType type, Duration interval) {
		Objects.RequireNonNull<SessionHeartbeatController.HeartbeatType>(type, "No heartbeat type specified");
		Objects.RequireNonNull<Duration>(interval, "No heartbeat time interval provided");
		CommonModuleProperties.SESSION_HEARTBEAT_TYPE.Set(this, type);
		CommonModuleProperties.SESSION_HEARTBEAT_INTERVAL.Set(this, interval);
	}
}
