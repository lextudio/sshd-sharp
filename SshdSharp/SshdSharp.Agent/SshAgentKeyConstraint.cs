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
namespace SshdSharp.Agent;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>
/// A <see cref="SshAgentKeyConstraint"/> describes usage constraints for keys when being added to an SSH2 agent.
/// </summary>
public abstract class SshAgentKeyConstraint {
	internal sealed class SshAgentKeyConstraint_1 : SshAgentKeyConstraint {
		internal SshAgentKeyConstraint_1(byte base0_) : base(base0_) {
		}

	}

	/// <summary>
	/// The singleton OpenSSH confirmation <see cref="SshAgentKeyConstraint"/>. If set, the SSH agent is supposed to prompt the
	/// user before each use of a key in a signing operation.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Users who have this option set via ssh config <c>AddKeysToAgent confirm</c> are responsible themselves for
	/// having configured their agent correctly so that it prompts in whatever way is appropriate.
	/// </para>
	/// <para>
	/// The OpenSSH agent prompts via via <c>ssh-askpass</c> or whatever program the environment variable SSH_ASKPASS
	/// defines. These prompts don't go through the prompting callback mechanisms of Apache MINA sshd.
	/// </para>
	/// </remarks>
	[Sharpen.JavaName("CONFIRM")] public static readonly SshAgentKeyConstraint Confirm = new SshAgentKeyConstraint_1(SshAgentConstants.SshAgentConstrainConfirm);

	private readonly byte id;

	/// <summary>Constructor setting the agent protocol ID of the constraint.</summary>
	/// <param name="id">for the key constraint</param>
	protected internal SshAgentKeyConstraint(byte id) {
		this.id = id;
	}

	/// <summary>Retrieves the protocol ID of this constraint.</summary>
	/// <value>the protocol id of this constraint</value>
	public virtual byte Id => id;

	/// <summary>Writes this constraint into the given <see cref="Buffer"/>.</summary>
	/// <param name="buffer"><see cref="Buffer"/> to write into at the current buffer write position</param>
	public virtual void Put(Buffer buffer) {
		buffer.PutByte(id);
	}

	/// <summary>
	/// An OpenSSH lifetime constraint expires a key added to an SSH agent after the given number of seconds.
	/// </summary>
	public class LifeTime : SshAgentKeyConstraint {
		internal readonly int secondsToLive;

		/// <summary>Creates a new <see cref="SshAgentKeyConstraint.LifeTime"/> constraint.</summary>
		/// <param name="secondsToLive">
		/// number of seconds after which the agent shall automatically remove the key again; must
		///                      be strictly positive
		/// </param>
		public LifeTime(int secondsToLive) : base(SshAgentConstants.SshAgentConstrainLifetime) {
			if (secondsToLive <= 0) {
				throw new System.ArgumentException("Key lifetime must be > 0, was " + secondsToLive);
			}
			this.secondsToLive = secondsToLive;
		}

		public override void Put(Buffer buffer) {
			base.Put(buffer);
			buffer.PutUInt(secondsToLive);
		}
	}

	/// <summary>An OpenSSH <see cref="SshAgentKeyConstraint"/> extension. Extensions are identified by name.</summary>
	public abstract class Extension : SshAgentKeyConstraint {
		internal readonly string name;

		/// <summary>Creates a new <see cref="SshAgentKeyConstraint.Extension"/>.</summary>
		/// <param name="name">of the extension, must not be <c>null</c> or empty</param>
		protected internal Extension(string name) : base(SshAgentConstants.SshAgentConstrainExtension) {
			if (GenericUtils.IsEmpty(Strings.Chars(name))) {
				throw new System.ArgumentException("Key constraint extension name must be non-empty");
			}
			this.name = name;
		}

		public override void Put(Buffer buffer) {
			base.Put(buffer);
			buffer.PutString(name);
		}
	}

	/// <summary>
	/// The OpenSSH "sk-provider@openssh.com" key constraint extension used for FIDO keys. Could be set via ssh config
	/// <c>SecurityKeyProvider</c>.
	/// </summary>
	public class FidoProviderExtension : SshAgentKeyConstraint.Extension {
		internal readonly string provider;

		/// <summary>Creates a new <see cref="SshAgentKeyConstraint.FidoProviderExtension"/>.</summary>
		/// <param name="provider">path to a middleware library; must not be <c>null</c> or empty</param>
		public FidoProviderExtension(string provider) : base("sk-provider@openssh.com") {
			if (GenericUtils.IsEmpty(Strings.Chars(provider))) {
				throw new System.ArgumentException("FIDO provider library path must be non-empty");
			}
			this.provider = provider;
		}

		public override void Put(Buffer buffer) {
			base.Put(buffer);
			buffer.PutString(provider);
		}
	}
}
