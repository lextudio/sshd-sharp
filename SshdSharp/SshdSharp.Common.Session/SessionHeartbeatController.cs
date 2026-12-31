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
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;

[Sharpen.JavaName("SessionHeartbeatController")]
public interface ISessionHeartbeatController : IPropertyResolver {
	public class HeartbeatType : Sharpen.Enum {
		/// <summary>No heartbeat</summary>
		[Sharpen.JavaName("NONE")] public static readonly HeartbeatType None = (HeartbeatType)new HeartbeatType().Init("NONE", 0);

		/// <summary>Use <c>SSH_MSG_IGNORE</c> packets</summary>
		[Sharpen.JavaName("IGNORE")] public static readonly HeartbeatType Ignore = (HeartbeatType)new HeartbeatType().Init("IGNORE", 1);

		/// <summary>Custom mechanism via <c>ReservedSessionMessagesHandler</c></summary>
		[Sharpen.JavaName("RESERVED")] public static readonly HeartbeatType Reserved = (HeartbeatType)new HeartbeatType().Init("RESERVED", 2);

		private static readonly HeartbeatType[] values_ = { None, Ignore, Reserved };

		public static HeartbeatType[] Values() {
			return (HeartbeatType[])values_.Clone();
		}

		public static HeartbeatType ValueOf(string name) {
			return (HeartbeatType)Sharpen.Enum.ValueOf(typeof(HeartbeatType), name);
		}

		public static readonly Set<ISessionHeartbeatController.HeartbeatType> VALUES = EnumSet.AllOf<ISessionHeartbeatController.HeartbeatType>(typeof(ISessionHeartbeatController.HeartbeatType));

		public static ISessionHeartbeatController.HeartbeatType FromName(string name) {
			return GenericUtils.IsEmpty(Strings.Chars(name)) ? null : VALUES.Stream().Filter(new PredicateLambda<ISessionHeartbeatController.HeartbeatType>((v) => name.EqualsIgnoreCase(v.Name()))).FindAny().OrElse(null);
		}
	}

	ISessionHeartbeatController.HeartbeatType SessionHeartbeatType => CommonModuleProperties.SessionHeartbeatType.GetRequired(this);

	Duration SessionHeartbeatInterval => CommonModuleProperties.SessionHeartbeatInterval.GetRequired(this);

	/// <summary>
	/// Disables the session heartbeat feature - Note: if heartbeat already in progress then it may be ignored.
	/// </summary>
	void DisableSessionHeartbeat() {
		SetSessionHeartbeat(ISessionHeartbeatController.HeartbeatType.None, Duration.ZERO);
	}

	void SetSessionHeartbeat(ISessionHeartbeatController.HeartbeatType type, TimeUnit unit, long count) {
		Objects.RequireNonNull<TimeUnit>(unit, "No heartbeat time unit provided");
		SetSessionHeartbeat(type, Duration.OfMillis(TimeUnit.MILLISECONDS.Convert(count, unit)));
	}

	/// <summary>Set the session heartbeat</summary>
	/// <param name="type">The type of <see cref="ISessionHeartbeatController.HeartbeatType">heartbeat</see> to use</param>
	/// <param name="interval">The (never <c>null</c>) heartbeat interval - its milliseconds value is used</param>
	void SetSessionHeartbeat(ISessionHeartbeatController.HeartbeatType type, Duration interval) {
		Objects.RequireNonNull<ISessionHeartbeatController.HeartbeatType>(type, "No heartbeat type specified");
		Objects.RequireNonNull<Duration>(interval, "No heartbeat time interval provided");
		CommonModuleProperties.SessionHeartbeatType.Set(this, type);
		CommonModuleProperties.SessionHeartbeatInterval.Set(this, interval);
	}
}
