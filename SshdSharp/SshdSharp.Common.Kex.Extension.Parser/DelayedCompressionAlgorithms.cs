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

	public virtual List<string> GetClient2Server() {
		return client2server;
	}

	public virtual DelayedCompressionAlgorithms WithClient2Server(List<string> client2server) {
		SetClient2Server(client2server);
		return this;
	}

	public virtual void SetClient2Server(List<string> client2server) {
		this.client2server = client2server;
	}

	public virtual List<string> GetServer2Client() {
		return server2client;
	}

	public virtual DelayedCompressionAlgorithms WithServer2Client(List<string> server2client) {
		SetServer2Client(server2client);
		return this;
	}

	public virtual void SetServer2Client(List<string> server2client) {
		this.server2client = server2client;
	}

	public override int GetHashCode() {
		// Order might differ
		return 31 * GenericUtils.Size(GetClient2Server()) + 37 * GenericUtils.Size(GetServer2Client());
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
		return (GenericUtils.FindFirstDifferentValueIndex<string>(GetClient2Server(), other.GetClient2Server()) < 0) && (GenericUtils.FindFirstDifferentValueIndex<string>(GetServer2Client(), other.GetServer2Client()) < 0);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[client2server=" + GetClient2Server() + ", server2client=" + GetServer2Client() + "]";
	}
}
