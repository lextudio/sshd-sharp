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
namespace SshdSharp.Common.Channel;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>A global request handler.</summary>
/// <typeparam name="T">Request type</typeparam>
[Sharpen.JavaName("RequestHandler")]
public interface IRequestHandler<T> {
	/// <summary>
	/// Process an SSH request. If an exception is thrown, the ConnectionService will send a failure message if needed
	/// and the request will be considered handled.
	/// </summary>
	/// <param name="t">The input parameter</param>
	/// <param name="request">The request string</param>
	/// <param name="wantReply">Whether a reply is requested</param>
	/// <param name="buffer">The <see cref="Buffer"/> with request specific data</param>
	/// <returns>The <see cref="IRequestHandler.Result"/></returns>
	/// <exception cref="System.Exception">
	/// If failed to handle the request - Note: in order to signal an unsupported request the
	///                   <see cref="IRequestHandler.Result.Unsupported"/> value should be returned
	/// </exception>
	IRequestHandler.Result Process(T t, string request, bool wantReply, Buffer buffer);
}

public static class IRequestHandler {
	public class Result : Sharpen.Enum {
		public static readonly Result Unsupported = (Result)new Result().Init("Unsupported", 0);

		public static readonly Result Replied = (Result)new Result().Init("Replied", 1);

		public static readonly Result ReplySuccess = (Result)new Result().Init("ReplySuccess", 2);

		public static readonly Result ReplyFailure = (Result)new Result().Init("ReplyFailure", 3);

		private static readonly Result[] values_ = { Unsupported, Replied, ReplySuccess, ReplyFailure };

		public static Result[] Values() {
			return (Result[])values_.Clone();
		}

		public static Result ValueOf(string name) {
			return (Result)Sharpen.Enum.ValueOf(typeof(Result), name);
		}

		public static readonly Set<IRequestHandler.Result> VALUES = Collections.UnmodifiableSet<IRequestHandler.Result>(EnumSet.AllOf<IRequestHandler.Result>(typeof(IRequestHandler.Result)));

		/// <param name="name">The result name - ignored if <c>null</c>/empty</param>
		/// <returns>
		/// The matching <see cref="IRequestHandler.Result"/> value (case insensitive) or <c>null</c> if no match found
		/// </returns>
		public static IRequestHandler.Result FromName(string name) {
			if (GenericUtils.IsEmpty(Strings.Chars(name))) {
				return null;
			}
			foreach (IRequestHandler.Result r in VALUES) {
				if (name.EqualsIgnoreCase(r.Name())) {
					return r;
				}
			}
			return null;
		}
	}
}

public sealed class RequestHandlerLambda<T>(System.Func<T, string, bool, Buffer, IRequestHandler.Result> body) : IRequestHandler<T> {
	public IRequestHandler.Result Process(T a0, string a1, bool a2, Buffer a3) {
		return body(a0, a1, a2, a3);
	}
}
