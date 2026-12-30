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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface OptionalFeature {
	internal sealed class OptionalFeature_1 : OptionalFeature {
		internal OptionalFeature_1() {
		}

		public bool IsSupported() {
			return true;
		}

		public override string ToString() {
			return "TRUE";
		}
	}

	public static readonly OptionalFeature TRUE = new OptionalFeature_1();

	internal sealed class OptionalFeature_2 : OptionalFeature {
		internal OptionalFeature_2() {
		}

		public bool IsSupported() {
			return false;
		}

		public override string ToString() {
			return "FALSE";
		}
	}

	public static readonly OptionalFeature FALSE = new OptionalFeature_2();

	bool IsSupported();

	public static OptionalFeature Of(bool supported) {
		return supported ? OptionalFeature.TRUE : OptionalFeature.FALSE;
	}

	public static OptionalFeature All<T0_>(Collection<T0_> features) where T0_ : class, OptionalFeature {
		return new OptionalFeatureLambda(() => {
			if (GenericUtils.IsEmpty(features)) {
				return false;
			}
			foreach (OptionalFeature f in features) {
				if (!f.IsSupported()) {
					return false;
				}
			}
			return true;
		});
	}

	public static OptionalFeature Any<T0_>(Collection<T0_> features) where T0_ : class, OptionalFeature {
		return new OptionalFeatureLambda(() => {
			if (GenericUtils.IsEmpty(features)) {
				return false;
			}
			foreach (OptionalFeature f in features) {
				if (f.IsSupported()) {
					return true;
				}
			}
			return false;
		});
	}
}

public sealed class OptionalFeatureLambda(System.Func<bool> body) : OptionalFeature {
	public bool IsSupported() {
		return body();
	}
}
