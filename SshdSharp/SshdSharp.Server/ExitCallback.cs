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
namespace SshdSharp.Server;

using Sharpen;

/// <summary>Callback used by the shell to notify the SSH server is has exited</summary>
[Sharpen.JavaName("ExitCallback")]
public interface IExitCallback {
	/// <summary>Informs the SSH server that the shell has exited</summary>
	/// <param name="exitValue">the exit value</param>
	void OnExit(int exitValue) {
		OnExit(exitValue, false);
	}

	/// <summary>Informs the SSH server that the shell has exited</summary>
	/// <param name="exitValue">the exit value</param>
	/// <param name="closeImmediately">whether to also terminate the channel immediately or do a graceful close.</param>
	void OnExit(int exitValue, bool closeImmediately) {
		OnExit(exitValue, "", closeImmediately);
	}

	/// <summary>Informs the SSH client/server that the shell has exited</summary>
	/// <param name="exitValue">the exit value</param>
	/// <param name="exitMessage">exit value description</param>
	void OnExit(int exitValue, string exitMessage) {
		OnExit(exitValue, exitMessage, false);
	}

	/// <summary>Informs the SSH client/server that the shell has exited</summary>
	/// <param name="exitValue">the exit value</param>
	/// <param name="exitMessage">exit value description</param>
	/// <param name="closeImmediately">whether to also terminate the channel immediately or do a graceful close.</param>
	void OnExit(int exitValue, string exitMessage, bool closeImmediately);
}

public sealed class ExitCallbackLambda(System.Action<int, string, bool> body) : IExitCallback {
	public void OnExit(int a0, string a1, bool a2) {
		body(a0, a1, a2);
	}
}
