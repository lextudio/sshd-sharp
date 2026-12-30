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
using IoOutputStream = SshdSharp.Common.Io.IoOutputStream;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface AsyncCommandOutputStreamAware {
	/*
	 * Set the output stream that can be used by the shell to write its output.
	 *
	 * @param out The {@link IoOutputStream} used by the shell to write its output
	 */
	void SetIoOutputStream(IoOutputStream @out);
}

public sealed class AsyncCommandOutputStreamAwareLambda(System.Action<IoOutputStream> body) : AsyncCommandOutputStreamAware {
	public void SetIoOutputStream(IoOutputStream a0) {
		body(a0);
	}
}
