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
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PathResource : AbstractIoResource<global::Sharpen.Path> {
	private readonly OpenOption[] openOptions;

	public PathResource(global::Sharpen.Path path) : base(typeof(global::Sharpen.Path), path) {
		this.openOptions = IoUtils.EMPTY_OPEN_OPTIONS;
	}

	public PathResource(global::Sharpen.Path path, params OpenOption[] openOptions) : base(typeof(global::Sharpen.Path), path) {
		// Use a clone to avoid shared instance modification
		this.openOptions = (openOptions == null) ? IoUtils.EMPTY_OPEN_OPTIONS : ((OpenOption[])openOptions.Clone());
	}

	public virtual global::Sharpen.Path Path => ResourceValue;

	public virtual OpenOption[] OpenOptions {
		get {
			// Use a clone to avoid shared instance modification
			return (openOptions.Length <= 0) ? openOptions : ((OpenOption[])openOptions.Clone());
		}
	}

	public override InputStream OpenInputStream() {
		return Files.NewInputStream(Path, OpenOptions);
	}
}
