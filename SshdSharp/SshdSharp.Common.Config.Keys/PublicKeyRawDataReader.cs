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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using URLResource = SshdSharp.Common.Util.Io.Resource.URLResource;

/// <typeparam name="PUB">The generic <c>PublicKey</c> type</typeparam>
[Sharpen.JavaName("PublicKeyRawDataReader")]
public interface IPublicKeyRawDataReader<out PUB> where PUB : PublicKey {
	PUB ReadPublicKey(ISessionContext session, Path path, params OpenOption[] options) {
		return ReadPublicKey(session, path, StandardCharsets.UTF_8, options);
	}

	PUB ReadPublicKey(ISessionContext session, Path path, Charset cs, params OpenOption[] options) {
		return ReadPublicKey(session, new PathResource(path, options), cs);
	}

	PUB ReadPublicKey(ISessionContext session, URL url) {
		return ReadPublicKey(session, url, StandardCharsets.UTF_8);
	}

	PUB ReadPublicKey(ISessionContext session, URL url, Charset cs) {
		return ReadPublicKey(session, new URLResource(url), cs);
	}

	PUB ReadPublicKey(ISessionContext session, global::SshdSharp.Common.Util.Io.Resource.IIoResource<object> resource) {
		return ReadPublicKey(session, resource, StandardCharsets.UTF_8);
	}

	PUB ReadPublicKey(ISessionContext session, global::SshdSharp.Common.Util.Io.Resource.IIoResource<object> resource, Charset cs) {
		using (InputStream stream = Objects.RequireNonNull<global::SshdSharp.Common.Util.Io.Resource.IIoResource<object>>(resource, "No resource data").OpenInputStream())
		{
			return ReadPublicKey(session, resource, stream, cs);
		}
	}

	PUB ReadPublicKey(ISessionContext session, INamedResource resourceKey, InputStream stream) {
		return ReadPublicKey(session, resourceKey, stream, StandardCharsets.UTF_8);
	}

	PUB ReadPublicKey(ISessionContext session, INamedResource resourceKey, InputStream stream, Charset cs) {
		using (Reader reader = new InputStreamReader(Objects.RequireNonNull<InputStream>(stream, "No stream instance"), Objects.RequireNonNull<Charset>(cs, "No charset")))
		{
			return ReadPublicKey(session, resourceKey, reader);
		}
	}

	PUB ReadPublicKey(ISessionContext session, INamedResource resourceKey, Reader rdr) {
		using (BufferedReader br = new BufferedReader(Objects.RequireNonNull<Reader>(rdr, "No reader instance"), IoUtils.DefaultCopySize))
		{
			return ReadPublicKey(session, resourceKey, br);
		}
	}

	PUB ReadPublicKey(ISessionContext session, INamedResource resourceKey, BufferedReader rdr) {
		List<string> lines = IoUtils.ReadAllLines(rdr);
		try {
			return ReadPublicKey(session, resourceKey, lines);
		}
		finally {
			lines.Clear();
			// clean up sensitive data a.s.a.p.
		}
	}

	PUB ReadPublicKey(ISessionContext session, INamedResource resourceKey, List<string> lines);
}

public sealed class PublicKeyRawDataReaderLambda<PUB>(System.Func<ISessionContext, INamedResource, List<string>, PUB> body) : IPublicKeyRawDataReader<PUB> where PUB : PublicKey {
	public PUB ReadPublicKey(ISessionContext a0, INamedResource a1, List<string> a2) {
		return body(a0, a1, a2);
	}
}
