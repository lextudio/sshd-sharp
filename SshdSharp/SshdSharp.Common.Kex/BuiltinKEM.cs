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
namespace SshdSharp.Common.Kex;

using Sharpen;
using NamedResource = SshdSharp.Common.NamedResource;
using OptionalFeature = SshdSharp.Common.OptionalFeature;

/*
 * All built in key encapsulation methods (KEM).
 */
public abstract class BuiltinKEM : Sharpen.Enum, KeyEncapsulationMethod, NamedResource, OptionalFeature {
	internal sealed class BuiltinKEM_1 : BuiltinKEM {
		internal BuiltinKEM_1(string base0_) : base(base0_) {
		}

		public override KeyEncapsulationMethod.Client GetClient() {
			return MLKEM.GetClient(MLKEM.Parameters.mlkem768);
		}

		public override KeyEncapsulationMethod.Server GetServer() {
			return MLKEM.GetServer(MLKEM.Parameters.mlkem768);
		}

		public override bool IsSupported() {
			return MLKEM.Parameters.mlkem768.IsSupported();
		}
	}

	public static readonly BuiltinKEM mlkem768 = (BuiltinKEM)new BuiltinKEM_1("mlkem768").Init("mlkem768", 0);

	internal sealed class BuiltinKEM_2 : BuiltinKEM {
		internal BuiltinKEM_2(string base0_) : base(base0_) {
		}

		public override KeyEncapsulationMethod.Client GetClient() {
			return MLKEM.GetClient(MLKEM.Parameters.mlkem1024);
		}

		public override KeyEncapsulationMethod.Server GetServer() {
			return MLKEM.GetServer(MLKEM.Parameters.mlkem1024);
		}

		public override bool IsSupported() {
			return MLKEM.Parameters.mlkem1024.IsSupported();
		}
	}

	public static readonly BuiltinKEM mlkem1024 = (BuiltinKEM)new BuiltinKEM_2("mlkem1024").Init("mlkem1024", 1);

	internal sealed class BuiltinKEM_3 : BuiltinKEM {
		internal BuiltinKEM_3(string base0_) : base(base0_) {
		}

		public override KeyEncapsulationMethod.Client GetClient() {
			return new SNTRUP761.Client();
		}

		public override KeyEncapsulationMethod.Server GetServer() {
			return new SNTRUP761.Server();
		}

		public override bool IsSupported() {
			return SNTRUP761.IsSupported();
		}
	}

	public static readonly BuiltinKEM sntrup761 = (BuiltinKEM)new BuiltinKEM_3("sntrup761").Init("sntrup761", 2);

	private static readonly BuiltinKEM[] values_ = { mlkem768, mlkem1024, sntrup761 };

	public static BuiltinKEM[] Values() {
		return (BuiltinKEM[])values_.Clone();
	}

	public static BuiltinKEM ValueOf(string name) {
		return (BuiltinKEM)Sharpen.Enum.ValueOf(typeof(BuiltinKEM), name);
	}

	private string name;

	internal BuiltinKEM(string name) {
		this.name = name;
	}

	public virtual string GetName() {
		return name;
	}

	public abstract KeyEncapsulationMethod.Client GetClient();

	public abstract KeyEncapsulationMethod.Server GetServer();

	public abstract bool IsSupported();
}
