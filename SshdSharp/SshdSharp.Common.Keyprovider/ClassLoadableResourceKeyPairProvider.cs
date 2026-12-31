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
namespace SshdSharp.Common.Keyprovider;

using Sharpen;
using ClassLoaderResource = SshdSharp.Common.Util.Io.Resource.ClassLoaderResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// This provider loads private keys from the specified resources that are accessible via
/// <c>ClassLoader.getResourceAsStream(String)</c>. If no loader configured via <see cref="ClassLoadableResourceKeyPairProvider.ResourceLoader"/>,
/// then <see cref="ThreadUtils.ResolveDefaultClassLoader"/> is used
/// </summary>
public class ClassLoadableResourceKeyPairProvider : AbstractResourceKeyPairProvider<string> {
	private ClassLoader classLoader;

	private Collection<string> resources;

	public ClassLoadableResourceKeyPairProvider() : this(Collections.EmptyList<string>()) {
	}

	public ClassLoadableResourceKeyPairProvider(ClassLoader cl) : this(cl, Collections.EmptyList<string>()) {
	}

	public ClassLoadableResourceKeyPairProvider(string res) : this(Collections.SingletonList<string>(ValidateUtils.CheckNotNullAndNotEmpty(res, "No resource specified"))) {
	}

	public ClassLoadableResourceKeyPairProvider(ClassLoader cl, string res) : this(cl, Collections.SingletonList<string>(ValidateUtils.CheckNotNullAndNotEmpty(res, "No resource specified"))) {
	}

	public ClassLoadableResourceKeyPairProvider(Collection<string> resources) {
		this.classLoader = ThreadUtils.ResolveDefaultClassLoader(this.GetType());
		this.resources = (resources == null) ? Collections.EmptyList<string>() : resources;
	}

	public ClassLoadableResourceKeyPairProvider(ClassLoader cl, Collection<string> resources) {
		this.classLoader = cl;
		this.resources = (resources == null) ? Collections.EmptyList<string>() : resources;
	}

	public virtual Collection<string> Resources {
		get {
			return resources;
		}
		set {
			this.resources = (value == null) ? Collections.EmptyList<string>() : value;
		}
	}

	public virtual ClassLoader ResourceLoader {
		get {
			return classLoader;
		}
		set {
			this.classLoader = value;
		}
	}

	public override Iterable<KeyPair> LoadKeys(ISessionContext session) {
		return LoadKeys(session, Resources);
	}

	protected internal override global::SshdSharp.Common.Util.Io.Resource.IIoResource<object> GetIoResource(ISessionContext session, string resource) {
		return new ClassLoaderResource(ResolveClassLoader(), resource);
	}

	protected internal virtual ClassLoader ResolveClassLoader() {
		ClassLoader cl = ResourceLoader;
		if (cl == null) {
			cl = ThreadUtils.ResolveDefaultClassLoader(this.GetType());
		}
		return cl;
	}
}
