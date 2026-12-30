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
namespace SshdSharp.Common.Auth;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BasicCredentialsImpl : MutableBasicCredentials {
	private string username;

	private string password;

	public BasicCredentialsImpl() {
	}

	public BasicCredentialsImpl(string username, string password) {
		this.username = username;
		this.password = password;
	}

	public virtual string GetUsername() {
		return username;
	}

	public virtual void SetUsername(string username) {
		this.username = username;
	}

	public virtual string GetPassword() {
		return password;
	}

	public virtual void SetPassword(string password) {
		this.password = password;
	}

	public virtual BasicCredentialsImpl Clone() {
		try {
			return ((BasicCredentialsImpl)this.GetType().Cast(MemberwiseClone()));
		}
		catch (System.NotSupportedException e) {
			throw new System.NotSupportedException("Unexpected failure to clone: " + e.Message, e);
		}
	}

	public override int GetHashCode() {
		return Objects.Hash(GetUsername(), GetPassword());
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
		BasicCredentialsImpl other = (BasicCredentialsImpl)obj;
		return Objects.Equals(GetUsername(), other.GetUsername()) && Objects.Equals(GetPassword(), other.GetPassword());
	}
}
