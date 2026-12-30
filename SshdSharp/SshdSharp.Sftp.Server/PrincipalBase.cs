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
namespace SshdSharp.Sftp.Server;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PrincipalBase : Principal {
	private readonly string name;

	public PrincipalBase(string name) {
		if (name == null) {
			throw new System.ArgumentException("name is null");
		}
		this.name = name;
	}

	public string GetName() {
		return name;
	}

	public override bool Equals(object o) {
		if ((object)this == (object)o) {
			return true;
		}
		if ((o == null) || (this.GetType() != o.GetType())) {
			return false;
		}
		Principal that = (Principal)o;
		return Objects.Equals(GetName(), that.GetName());
	}

	public override int GetHashCode() {
		return Objects.HashCode(GetName());
	}

	public override string ToString() {
		return GetName();
	}
}
