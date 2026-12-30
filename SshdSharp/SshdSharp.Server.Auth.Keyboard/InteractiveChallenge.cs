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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/*
 * Represents a server &quot;challenge&quot; as per <A HREF="https://tools.ietf.org/html/rfc4256">RFC-4256</A>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class InteractiveChallenge {
	private string interactionName;

	private string interactionInstruction;

	private string languageTag;

	private List<PromptEntry> prompts = new ArrayList<PromptEntry>();

	public InteractiveChallenge() {
	}

	public virtual string GetInteractionName() {
		return interactionName;
	}

	public virtual void SetInteractionName(string interactionName) {
		this.interactionName = interactionName;
	}

	public virtual string GetInteractionInstruction() {
		return interactionInstruction;
	}

	public virtual void SetInteractionInstruction(string interactionInstruction) {
		this.interactionInstruction = interactionInstruction;
	}

	public virtual string GetLanguageTag() {
		return languageTag;
	}

	public virtual void SetLanguageTag(string languageTag) {
		this.languageTag = languageTag;
	}

	public virtual void AddPrompt(string prompt, bool echo) {
		AddPrompt(new PromptEntry(prompt, echo));
	}

	public virtual void AddPrompt(PromptEntry entry) {
		this.prompts.Add(Objects.RequireNonNull<PromptEntry>(entry, "No entry"));
	}

	public virtual List<PromptEntry> GetPrompts() {
		return prompts;
	}

	// NOTE: prompts are COPIED to the local one
	public virtual void SetPrompts<T0_>(Collection<T0_> prompts) where T0_ : PromptEntry {
		ClearPrompts();
		if (GenericUtils.Size(prompts) > 0) {
			this.prompts.AddAll(prompts);
		}
	}

	public virtual void ClearPrompts() {
		this.prompts.Clear();
	}

	public virtual B Append<B>(B buffer) where B : Buffer {
		buffer.PutString(GetInteractionName());
		buffer.PutString(GetInteractionInstruction());
		buffer.PutString(GetLanguageTag());
		List<PromptEntry> entries = GetPrompts();
		int numEntries = GenericUtils.Size(entries);
		buffer.PutUInt(numEntries);
		for (int index = 0; index < numEntries; index++) {
			PromptEntry e = entries.Get(index);
			e.Append<B>(buffer);
		}
		return buffer;
	}

	public virtual InteractiveChallenge Clone() {
		try {
			InteractiveChallenge other = ((InteractiveChallenge)this.GetType().Cast(MemberwiseClone()));
			other.prompts = new ArrayList<PromptEntry>();
			foreach (PromptEntry entry in GetPrompts()) {
				other.AddPrompt(entry.Clone());
			}
			return other;
		}
		catch (System.NotSupportedException e) {
			throw new System.NotSupportedException("Failed to clone " + ToString() + ": " + e.Message, e);
		}
	}

	public override string ToString() {
		return GetInteractionName() + "[" + GetInteractionInstruction() + "]" + "(" + GetLanguageTag() + ")" + ": " + GetPrompts();
	}
}
