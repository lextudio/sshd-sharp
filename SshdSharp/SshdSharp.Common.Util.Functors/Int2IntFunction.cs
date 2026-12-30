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
namespace SshdSharp.Common.Util.Functors;

using Sharpen;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class Int2IntFunction {
	private Int2IntFunction() {
		throw new System.NotSupportedException("No instance");
	}

	public static IntUnaryOperator Sub(int delta) {
		return Add(0 - delta);
	}

	public static IntUnaryOperator Add(int delta) {
		if (delta == 0) {
			return IntUnaryOperator.Identity();
		}
		else {
			return new IntUnaryOperatorLambda((value) => value + delta);
		}
	}

	public static IntUnaryOperator Mul(int factor) {
		if (factor == 0) {
			return Constant(0);
		}
		else if (factor == 1) {
			return IntUnaryOperator.Identity();
		}
		else {
			return new IntUnaryOperatorLambda((value) => value * factor);
		}
	}

	public static IntUnaryOperator Constant(int v) {
		return new IntUnaryOperatorLambda((value) => v);
	}

	public static IntUnaryOperator Div(int factor) {
		if (factor == 1) {
			return IntUnaryOperator.Identity();
		}
		else {
			ValidateUtils.CheckTrue(factor != 0, "Zero division factor");
			return new IntUnaryOperatorLambda((value) => value / factor);
		}
	}
}
