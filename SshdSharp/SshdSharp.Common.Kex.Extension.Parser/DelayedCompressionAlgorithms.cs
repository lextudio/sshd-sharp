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
namespace SshdSharp.Common.Kex.Extension.Parser;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://tools.ietf.org/html/rfc8308#section-3.2">RFC-8308 - section 3.2</A>
 */
public class DelayedCompressionAlgorithms {
	private List<string> client2server;

	private List<string> server2client;

	public DelayedCompressionAlgorithms() {
	}

	public virtual List<string> Client2Server {
		get {
			return client2server;
		}
		set {
			this.client2server = value;
		}
	}

	public virtual DelayedCompressionAlgorithms WithClient2Server(List<string> client2server) {
		Client2Server = client2server;
		return this;
	}

	public virtual List<string> Server2Client {
		get {
			return server2client;
		}
		set {
			this.server2client = value;
		}
	}

	public virtual DelayedCompressionAlgorithms WithServer2Client(List<string> server2client) {
		Server2Client = server2client;
		return this;
	}

	public override int GetHashCode() {
		// Order might differ
		return 31 * GenericUtils.Size(Client2Server) + 37 * GenericUtils.Size(Server2Client);
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)obj == (object)this) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		DelayedCompressionAlgorithms other = (DelayedCompressionAlgorithms)obj;
		return (GenericUtils.FindFirstDifferentValueIndex<string>(Client2Server, other.Client2Server) < 0) && (GenericUtils.FindFirstDifferentValueIndex<string>(Server2Client, other.Server2Client) < 0);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[client2server=" + Client2Server + ", server2client=" + Server2Client + "]";
	}
}
