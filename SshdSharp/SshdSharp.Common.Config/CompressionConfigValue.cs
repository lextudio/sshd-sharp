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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICompression = SshdSharp.Common.Compression.ICompression;
using ICompressionFactory = SshdSharp.Common.Compression.ICompressionFactory;

/// <summary>
/// Provides a &quot;bridge&quot; between the configuration values and the actual
/// <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the <see cref="ICompression"/>.
/// </summary>
public class CompressionConfigValue : Sharpen.Enum, ICompressionFactory {
	[Sharpen.JavaName("YES")] public static readonly CompressionConfigValue Yes = (CompressionConfigValue)new CompressionConfigValue(BuiltinCompressions.zlib).Init("YES", 0);

	[Sharpen.JavaName("NO")] public static readonly CompressionConfigValue No = (CompressionConfigValue)new CompressionConfigValue(BuiltinCompressions.none).Init("NO", 1);

	[Sharpen.JavaName("DELAYED")] public static readonly CompressionConfigValue Delayed = (CompressionConfigValue)new CompressionConfigValue(BuiltinCompressions.delayedZlib).Init("DELAYED", 2);

	private static readonly CompressionConfigValue[] values_ = { Yes, No, Delayed };

	public static CompressionConfigValue[] Values() {
		return (CompressionConfigValue[])values_.Clone();
	}

	public static CompressionConfigValue ValueOf(string name) {
		return (CompressionConfigValue)Sharpen.Enum.ValueOf(typeof(CompressionConfigValue), name);
	}

	public static readonly Set<CompressionConfigValue> VALUES = Collections.UnmodifiableSet<CompressionConfigValue>(EnumSet.AllOf<CompressionConfigValue>(typeof(CompressionConfigValue)));

	private readonly ICompressionFactory factory;

	internal CompressionConfigValue(ICompressionFactory @delegate) {
		factory = @delegate;
	}

	public string Name => factory.Name;

	public ICompression Create() {
		return factory.Create();
	}

	public virtual bool IsSupported => factory.IsSupported;

	public sealed override string ToString() {
		return Name;
	}

	public virtual bool IsDelayed => factory.IsDelayed;

	public virtual bool IsCompressionExecuted => factory.IsCompressionExecuted;

	public static CompressionConfigValue FromName(string n) {
		if (GenericUtils.IsEmpty(Strings.Chars(n))) {
			return null;
		}
		foreach (CompressionConfigValue v in VALUES) {
			if (n.EqualsIgnoreCase(((Sharpen.Enum)v).Name())) {
				return v;
			}
		}
		return null;
	}
}
