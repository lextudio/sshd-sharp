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
namespace SshdSharp.Sftp.Common;

using Sharpen;
using NamedResource = SshdSharp.Common.NamedResource;

/*
 * Some universal identifiers used in owner and/or group specification strings
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-04#page-12">SFTP ACL</A>
 */
public class SftpUniversalOwnerAndGroup : Sharpen.Enum, NamedResource {
	public static readonly SftpUniversalOwnerAndGroup Owner = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Owner", 0);

	// The owner of the file.
	public static readonly SftpUniversalOwnerAndGroup Group = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Group", 1);

	// The group associated with the file.
	public static readonly SftpUniversalOwnerAndGroup Everyone = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Everyone", 2);

	// The world.
	public static readonly SftpUniversalOwnerAndGroup Interactive = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Interactive", 3);

	// Accessed from an interactive terminal.
	public static readonly SftpUniversalOwnerAndGroup Network = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Network", 4);

	// Accessed via the network.
	public static readonly SftpUniversalOwnerAndGroup Dialup = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Dialup", 5);

	// Accessed as a dialup user to the server.
	public static readonly SftpUniversalOwnerAndGroup Batch = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Batch", 6);

	// Accessed from a batch job.
	public static readonly SftpUniversalOwnerAndGroup Anonymous = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Anonymous", 7);

	// Accessed without any authentication.
	public static readonly SftpUniversalOwnerAndGroup Authenticated = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Authenticated", 8);

	// Any authenticated user (opposite of ANONYMOUS).
	public static readonly SftpUniversalOwnerAndGroup Service = (SftpUniversalOwnerAndGroup)new SftpUniversalOwnerAndGroup().Init("Service", 9);

	private static readonly SftpUniversalOwnerAndGroup[] values_ = { Owner, Group, Everyone, Interactive, Network, Dialup, Batch, Anonymous, Authenticated, Service };

	public static SftpUniversalOwnerAndGroup[] Values() {
		return (SftpUniversalOwnerAndGroup[])values_.Clone();
	}

	public static SftpUniversalOwnerAndGroup ValueOf(string name) {
		return (SftpUniversalOwnerAndGroup)Sharpen.Enum.ValueOf(typeof(SftpUniversalOwnerAndGroup), name);
	}

	// Access from a system service.
	public static readonly Set<SftpUniversalOwnerAndGroup> VALUES = Collections.UnmodifiableSet<SftpUniversalOwnerAndGroup>(EnumSet.AllOf<SftpUniversalOwnerAndGroup>(typeof(SftpUniversalOwnerAndGroup)));

	private readonly string name;

	internal SftpUniversalOwnerAndGroup() {
		name = ((Sharpen.Enum)this).Name().ToUpperCase() + "@";
	}

	public virtual string Name => name;

	public override string ToString() {
		return Name;
	}

	public static SftpUniversalOwnerAndGroup FromName(string name) {
		return NamedResource.FindByName<SftpUniversalOwnerAndGroup>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}
}
