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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * This host key provider loads private keys from the specified files. The loading is <U>lazy</U> - i.e., a file is not
 * loaded until it is actually required. Once required though, its loaded {@link KeyPair} result is <U>cached</U> and
 * not re-loaded.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class FileKeyPairProvider : AbstractResourceKeyPairProvider<Path> {
	private Collection<Path> files;

	public FileKeyPairProvider() {
	}

	public FileKeyPairProvider(Path path) : this(Collections.SingletonList<Path>(Objects.RequireNonNull<Path>(path, "No path provided"))) {
	}

	public FileKeyPairProvider(params Path[] files) : this(Arrays.AsList<Path>(files)) {
	}

	public FileKeyPairProvider(Collection<Path> files) {
		this.files = files;
	}

	public virtual Collection<Path> GetPaths() {
		return files;
	}

	public virtual void SetPaths(Collection<Path> paths) {
		// use absolute path in order to have unique cache keys
		Collection<Path> resolved = GenericUtils.Map<Path, Path>(paths, new FunctionLambda<Path, Path>((a0_) => a0_.ToAbsolutePath()));
		ResetCacheMap(resolved);
		files = resolved;
	}

	public override Iterable<KeyPair> LoadKeys(SessionContext session) {
		return LoadKeys(session, GetPaths());
	}

	protected internal override global::SshdSharp.Common.Util.Io.Resource.IoResource<object> GetIoResource(SessionContext session, Path resource) {
		return (resource == null) ? null : new PathResource(resource);
	}

	protected internal override Iterable<KeyPair> DoLoadKeys(SessionContext session, Path resource) {
		return base.DoLoadKeys(session, (resource == null) ? null : resource.ToAbsolutePath());
	}
}
