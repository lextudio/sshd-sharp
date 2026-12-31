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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using BuiltinMacs = SshdSharp.Common.Mac.BuiltinMacs;
using IMac = SshdSharp.Common.Mac.IMac;
using INamedResource = SshdSharp.Common.INamedResource;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Available digesters for known hosts entries</summary>
public class KnownHostDigest : Sharpen.Enum, global::SshdSharp.Common.INamedFactory<IMac> {
	[Sharpen.JavaName("SHA1")] public static readonly KnownHostDigest Sha1 = (KnownHostDigest)new KnownHostDigest("1", BuiltinMacs.hmacsha1).Init("SHA1", 0);

	private static readonly KnownHostDigest[] values_ = { Sha1 };

	public static KnownHostDigest[] Values() {
		return (KnownHostDigest[])values_.Clone();
	}

	public static KnownHostDigest ValueOf(string name) {
		return (KnownHostDigest)Sharpen.Enum.ValueOf(typeof(KnownHostDigest), name);
	}

	public static readonly Set<KnownHostDigest> VALUES = Collections.UnmodifiableSet<KnownHostDigest>(EnumSet.AllOf<KnownHostDigest>(typeof(KnownHostDigest)));

	private readonly string name;

	private readonly global::SshdSharp.Common.IFactory<IMac> factory;

	internal KnownHostDigest(string name, global::SshdSharp.Common.IFactory<IMac> factory) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name");
		this.factory = Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IMac>>(factory, "No factory");
	}

	public virtual string Name => name;

	public virtual IMac Create() {
		return factory.Create();
	}

	public static KnownHostDigest FromName(string name) {
		return INamedResource.FindByName<KnownHostDigest>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}
}
