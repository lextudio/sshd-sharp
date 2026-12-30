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
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ClassLoaderResource : AbstractIoResource<ClassLoader> {
	private readonly string resourceName;

	public ClassLoaderResource(ClassLoader loader, string resourceName) : base(typeof(ClassLoader), (loader == null) ? ThreadUtils.ResolveDefaultClassLoader(typeof(ClassLoaderResource)) : loader) {
		this.resourceName = ValidateUtils.CheckNotNullAndNotEmpty(resourceName, "No resource name provided");
	}

	public virtual ClassLoader GetResourceLoader() {
		return GetResourceValue();
	}

	public override string GetName() {
		return resourceName;
	}

	public override InputStream OpenInputStream() {
		string name = GetName();
		ClassLoader cl = GetResourceLoader();
		if (cl == null) {
			throw new StreamCorruptedException("No resource loader for " + name);
		}
		InputStream input = cl.GetResourceAsStream(name);
		if (input == null) {
			throw new System.IO.FileNotFoundException("Cannot find resource " + name);
		}
		return input;
	}
}
