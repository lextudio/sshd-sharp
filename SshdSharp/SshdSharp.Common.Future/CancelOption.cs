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
namespace SshdSharp.Common.Future;

using Sharpen;

/// <summary>
/// A <c>CancelOption</c> defines whether a <see cref="ICancellable"/> future that is waited upon shall be cancelled if waiting
/// times out or is interrupted.
/// </summary>
/// <seealso cref="IVerifiableFuture{T}"/>
/// <seealso cref="IWaitableFuture"/>
public class CancelOption : Sharpen.Enum {
	/// <summary>Indicates that when waiting on a future times out, the future shall be canceled.</summary>
	[Sharpen.JavaName("CANCEL_ON_TIMEOUT")] public static readonly CancelOption CancelOnTimeout = (CancelOption)new CancelOption().Init("CANCEL_ON_TIMEOUT", 0);

	/// <summary>Indicates that when waiting on a future is interrupted, the future shall be canceled.</summary>
	[Sharpen.JavaName("CANCEL_ON_INTERRUPT")] public static readonly CancelOption CancelOnInterrupt = (CancelOption)new CancelOption().Init("CANCEL_ON_INTERRUPT", 1);

	/// <summary>
	/// Indicates that even if waiting on a future times out or is interrupted, it shall not be canceled.
	/// </summary>
	/// <remarks>
	/// <see cref="CancelOption.CancelOnTimeout"/> and <see cref="CancelOption.CancelOnInterrupt"/> take precedence over this flag. The main purpose of
	/// this flag is to be able to call <c>verify(timeout, NO_CANCELLATION)</c> to suppress cancelling a future on
	/// time-outs or interrupts altogether. By default, <c>verify(timeout)</c> will cancel the future on both time-outs
	/// and interrupts.
	/// </remarks>
	[Sharpen.JavaName("NO_CANCELLATION")] public static readonly CancelOption NoCancellation = (CancelOption)new CancelOption().Init("NO_CANCELLATION", 2);

	private static readonly CancelOption[] values_ = { CancelOnTimeout, CancelOnInterrupt, NoCancellation };

	public static CancelOption[] Values() {
		return (CancelOption[])values_.Clone();
	}

	public static CancelOption ValueOf(string name) {
		return (CancelOption)Sharpen.Enum.ValueOf(typeof(CancelOption), name);
	}
}
