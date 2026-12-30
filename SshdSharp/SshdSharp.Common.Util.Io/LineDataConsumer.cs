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
namespace SshdSharp.Common.Util.Io;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface LineDataConsumer {
	/*
	 * Ignores anything provided to it
	 */
	public static readonly LineDataConsumer IGNORE = new LineDataConsumerLambda((lineData) => {
		// do nothing
	});

	/*
	 * Throws {@link StreamCorruptedException} with the invoked line data
	 */
	public static readonly LineDataConsumer FAIL = new LineDataConsumerLambda((lineData) => {
		throw new StreamCorruptedException(Objects.ToString(lineData));
	});

	void Consume(CharSequence lineData);
}

public sealed class LineDataConsumerLambda(System.Action<CharSequence> body) : LineDataConsumer {
	public void Consume(CharSequence a0) {
		body(a0);
	}
}
