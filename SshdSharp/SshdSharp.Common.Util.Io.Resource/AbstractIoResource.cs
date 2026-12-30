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
namespace SshdSharp.Common.Util.Io.Resource;

using Sharpen;

/*
 * TODO Add javadoc
 *
 * @param  <T> Type of resource
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractIoResource<T> : IoResource<T> {
	internal readonly System.Type resourceType;

	internal readonly T resourceValue;

	protected internal AbstractIoResource(System.Type resourceType, T resourceValue) {
		this.resourceType = Objects.RequireNonNull<System.Type>(resourceType, "No resource type specified");
		this.resourceValue = Objects.RequireNonNull<T>(resourceValue, "No resource value provided");
	}

	public virtual System.Type GetResourceType() {
		return resourceType;
	}

	public virtual T GetResourceValue() {
		return resourceValue;
	}

	public virtual string GetName() {
		return Objects.ToString(GetResourceValue(), null);
	}

	public override string ToString() {
		return GetName();
	}

	public abstract InputStream OpenInputStream();
}
