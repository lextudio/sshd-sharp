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
namespace SshdSharp.Common.Session.Helpers;

using Sharpen;

/*
 * Used to convey information about an expired timeout
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class TimeoutIndicator {
	/*
	 * Timeout status.
	 */
	public class TimeoutStatus : Sharpen.Enum {
		public static readonly TimeoutStatus NoTimeout = (TimeoutStatus)new TimeoutStatus().Init("NoTimeout", 0);

		public static readonly TimeoutStatus AuthTimeout = (TimeoutStatus)new TimeoutStatus().Init("AuthTimeout", 1);

		public static readonly TimeoutStatus IdleTimeout = (TimeoutStatus)new TimeoutStatus().Init("IdleTimeout", 2);

		private static readonly TimeoutStatus[] values_ = { NoTimeout, AuthTimeout, IdleTimeout };

		public static TimeoutStatus[] Values() {
			return (TimeoutStatus[])values_.Clone();
		}

		public static TimeoutStatus ValueOf(string name) {
			return (TimeoutStatus)Sharpen.Enum.ValueOf(typeof(TimeoutStatus), name);
		}
	}

	public static readonly TimeoutIndicator NONE = new TimeoutIndicator(TimeoutIndicator.TimeoutStatus.NoTimeout, Duration.ZERO, Duration.ZERO);

	private readonly TimeoutIndicator.TimeoutStatus status;

	private readonly Duration thresholdValue;

	private readonly Duration expiredValue;

	/*
	 * @param status         The expired timeout type (if any)
	 * @param thresholdValue The configured timeout value
	 * @param expiredValue   The actual value that cause the timeout
	 */
	public TimeoutIndicator(TimeoutIndicator.TimeoutStatus status, Duration thresholdValue, Duration expiredValue) {
		this.status = status;
		this.thresholdValue = thresholdValue;
		this.expiredValue = expiredValue;
	}

	public virtual TimeoutIndicator.TimeoutStatus GetStatus() {
		return status;
	}

	public virtual Duration GetThresholdValue() {
		return thresholdValue;
	}

	public virtual Duration GetExpiredValue() {
		return expiredValue;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[status=" + GetStatus() + ", threshold=" + ToDisplayDurationValue(GetThresholdValue()) + ", expired=" + ToDisplayDurationValue(GetExpiredValue()) + "]";
	}

	public static string ToDisplayDurationValue(Duration d) {
		return (d == null) ? null : Long.ToString(d.ToMillis());
	}
}
