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
namespace SshdSharp.Common.Config;

using Sharpen;
using BuiltinCompressions = SshdSharp.Common.Compression.BuiltinCompressions;
using Compression = SshdSharp.Common.Compression.Compression;
using CompressionFactory = SshdSharp.Common.Compression.CompressionFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/*
 * Provides a &quot;bridge&quot; between the configuration values and the actual
 * {@link org.apache.sshd.common.NamedFactory} for the {@link Compression}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CompressionConfigValue : Sharpen.Enum, CompressionFactory {
	public static readonly CompressionConfigValue YES = (CompressionConfigValue)new CompressionConfigValue(BuiltinCompressions.zlib).Init("YES", 0);

	public static readonly CompressionConfigValue NO = (CompressionConfigValue)new CompressionConfigValue(BuiltinCompressions.none).Init("NO", 1);

	public static readonly CompressionConfigValue DELAYED = (CompressionConfigValue)new CompressionConfigValue(BuiltinCompressions.delayedZlib).Init("DELAYED", 2);

	private static readonly CompressionConfigValue[] values_ = { YES, NO, DELAYED };

	public static CompressionConfigValue[] Values() {
		return (CompressionConfigValue[])values_.Clone();
	}

	public static CompressionConfigValue ValueOf(string name) {
		return (CompressionConfigValue)Sharpen.Enum.ValueOf(typeof(CompressionConfigValue), name);
	}

	public static readonly Set<CompressionConfigValue> VALUES = Collections.UnmodifiableSet<CompressionConfigValue>(EnumSet.AllOf<CompressionConfigValue>(typeof(CompressionConfigValue)));

	private readonly CompressionFactory factory;

	internal CompressionConfigValue(CompressionFactory @delegate) {
		factory = @delegate;
	}

	public string GetName() {
		return factory.GetName();
	}

	public Compression Create() {
		return factory.Create();
	}

	public virtual bool IsSupported() {
		return factory.IsSupported();
	}

	public sealed override string ToString() {
		return GetName();
	}

	public virtual bool IsDelayed() {
		return factory.IsDelayed();
	}

	public virtual bool IsCompressionExecuted() {
		return factory.IsCompressionExecuted();
	}

	public static CompressionConfigValue FromName(string n) {
		if (GenericUtils.IsEmpty(Strings.Chars(n))) {
			return null;
		}
		foreach (CompressionConfigValue v in VALUES) {
			if (n.EqualsIgnoreCase(v.Name())) {
				return v;
			}
		}
		return null;
	}
}
