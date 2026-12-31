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
namespace SshdSharp.Common;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

[Sharpen.JavaName("OptionalFeature")]
public interface IOptionalFeature {
	internal sealed class OptionalFeature_1 : IOptionalFeature {
		internal OptionalFeature_1() {
		}

		public bool IsSupported => true;

		public override string ToString() {
			return "TRUE";
		}
	}

	[Sharpen.JavaName("TRUE")] public static readonly IOptionalFeature True = new OptionalFeature_1();

	internal sealed class OptionalFeature_2 : IOptionalFeature {
		internal OptionalFeature_2() {
		}

		public bool IsSupported => false;

		public override string ToString() {
			return "FALSE";
		}
	}

	[Sharpen.JavaName("FALSE")] public static readonly IOptionalFeature False = new OptionalFeature_2();

	bool IsSupported { get; }

	public static IOptionalFeature Of(bool supported) {
		return supported ? IOptionalFeature.True : IOptionalFeature.False;
	}

	public static IOptionalFeature All<T0_>(Collection<T0_> features) where T0_ : class, IOptionalFeature {
		return new OptionalFeatureLambda(() => {
			if (GenericUtils.IsEmpty(features)) {
				return false;
			}
			foreach (IOptionalFeature f in features) {
				if (!f.IsSupported) {
					return false;
				}
			}
			return true;
		});
	}

	public static IOptionalFeature Any<T0_>(Collection<T0_> features) where T0_ : class, IOptionalFeature {
		return new OptionalFeatureLambda(() => {
			if (GenericUtils.IsEmpty(features)) {
				return false;
			}
			foreach (IOptionalFeature f in features) {
				if (f.IsSupported) {
					return true;
				}
			}
			return false;
		});
	}
}

public sealed class OptionalFeatureLambda(System.Func<bool> body) : IOptionalFeature {
	public bool IsSupported => body();
}
