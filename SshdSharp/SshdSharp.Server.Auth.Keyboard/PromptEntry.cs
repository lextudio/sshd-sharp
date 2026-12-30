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
namespace SshdSharp.Server.Auth.Keyboard;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PromptEntry {
	private string prompt;

	private bool echo;

	public PromptEntry() {
	}

	public PromptEntry(string prompt, bool echo) {
		this.prompt = prompt;
		this.echo = echo;
	}

	public virtual string GetPrompt() {
		return prompt;
	}

	public virtual void SetPrompt(string prompt) {
		this.prompt = prompt;
	}

	public virtual bool IsEcho() {
		return echo;
	}

	public virtual void SetEcho(bool echo) {
		this.echo = echo;
	}

	public virtual B Append<B>(B buffer) where B : Buffer {
		buffer.PutString(GetPrompt());
		buffer.PutBoolean(IsEcho());
		return buffer;
	}

	public override int GetHashCode() {
		return Objects.HashCode(GetPrompt()) + (IsEcho() ? 1 : 0);
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		PromptEntry other = (PromptEntry)obj;
		return Objects.Equals(GetPrompt(), other.GetPrompt()) && (IsEcho() == other.IsEcho());
	}

	public virtual PromptEntry Clone() {
		try {
			return ((PromptEntry)this.GetType().Cast(MemberwiseClone()));
		}
		catch (System.NotSupportedException e) {
			throw new System.NotSupportedException("Failed to clone " + ToString() + ": " + e.Message, e);
		}
	}

	public override string ToString() {
		return GetPrompt() + "(echo=" + Strings.Of(IsEcho()) + ")";
	}
}
