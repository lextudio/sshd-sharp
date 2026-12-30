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

/*
 * A channel that can be either configured to use synchronous or asynchrounous streams.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface StreamingChannel {
	public class Streaming : Sharpen.Enum {
		public static readonly Streaming Async = (Streaming)new Streaming().Init("Async", 0);

		public static readonly Streaming Sync = (Streaming)new Streaming().Init("Sync", 1);

		private static readonly Streaming[] values_ = { Async, Sync };

		public static Streaming[] Values() {
			return (Streaming[])values_.Clone();
		}

		public static Streaming ValueOf(string name) {
			return (Streaming)Sharpen.Enum.ValueOf(typeof(Streaming), name);
		}
	}

	StreamingChannel.Streaming GetStreaming();

	void SetStreaming(StreamingChannel.Streaming streaming);
}
