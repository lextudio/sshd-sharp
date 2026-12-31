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
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class URLResource : AbstractIoResource<global::Sharpen.URL> {
	public URLResource(global::Sharpen.URL url) : base(typeof(global::Sharpen.URL), url) {
	}

	public virtual global::Sharpen.URL URL => ResourceValue;

	public override string Name {
		get {
			global::Sharpen.URL url = URL;
			// URL#toString() may involve a DNS lookup
			return url.ToExternalForm();
		}
	}

	public override InputStream OpenInputStream() {
		global::Sharpen.URL url = URL;
		return url.OpenStream();
	}
}
