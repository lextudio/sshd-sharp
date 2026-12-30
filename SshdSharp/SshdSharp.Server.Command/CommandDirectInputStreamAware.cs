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
namespace SshdSharp.Server.Command;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface CommandDirectInputStreamAware {
	/*
	 * Set the input stream that can be used by the shell to read input.
	 *
	 * @param in The {@link InputStream} used by the shell to read input.
	 */
	void SetInputStream(InputStream @in);
}

public sealed class CommandDirectInputStreamAwareLambda(System.Action<InputStream> body) : CommandDirectInputStreamAware {
	public void SetInputStream(InputStream a0) {
		body(a0);
	}
}
