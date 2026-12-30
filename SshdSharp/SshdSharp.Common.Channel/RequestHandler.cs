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

/*
 * A global request handler.
 *
 * @param  <T> Request type
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface RequestHandler<T> {
	/*
	 * Process an SSH request. If an exception is thrown, the ConnectionService will send a failure message if needed
	 * and the request will be considered handled.
	 *
	 * @param  t         The input parameter
	 * @param  request   The request string
	 * @param  wantReply Whether a reply is requested
	 * @param  buffer    The {@link Buffer} with request specific data
	 * @return           The {@link Result}
	 * @throws Exception If failed to handle the request - <B>Note:</B> in order to signal an unsupported request the
	 *                   {@link Result#Unsupported} value should be returned
	 */
	RequestHandler.Result Process(T t, string request, bool wantReply, Buffer buffer);
}

public static class RequestHandler {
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

		public static readonly Set<RequestHandler.Result> VALUES = Collections.UnmodifiableSet<RequestHandler.Result>(EnumSet.AllOf<RequestHandler.Result>(typeof(RequestHandler.Result)));

		/*
		 * @param  name The result name - ignored if {@code null}/empty
		 * @return      The matching {@link Result} value (case <U>insensitive</U>) or {@code null} if no match found
		 */
		public static RequestHandler.Result FromName(string name) {
			if (GenericUtils.IsEmpty(Strings.Chars(name))) {
				return null;
			}
			foreach (RequestHandler.Result r in VALUES) {
				if (name.EqualsIgnoreCase(r.Name())) {
					return r;
				}
			}
			return null;
		}
	}
}

public sealed class RequestHandlerLambda<T>(System.Func<T, string, bool, Buffer, RequestHandler.Result> body) : RequestHandler<T> {
	public RequestHandler.Result Process(T a0, string a1, bool a2, Buffer a3) {
		return body(a0, a1, a2, a3);
	}
}
