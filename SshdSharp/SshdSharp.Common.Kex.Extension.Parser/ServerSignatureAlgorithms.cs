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
namespace SshdSharp.Common.Kex.Extension.Parser;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

public class ServerSignatureAlgorithms : AbstractKexExtensionParser<List<string>>, global::SshdSharp.Common.Kex.Extension.IKexExtensionParser<List<string>> {
	public const string NAME = "server-sig-algs";

	[Sharpen.JavaName("INSTANCE")] public static readonly ServerSignatureAlgorithms Instance = new ServerSignatureAlgorithms();

	public ServerSignatureAlgorithms() : base(NAME) {
	}

	public virtual List<string> ParseExtension(byte[] data, int off, int len) {
		string s = (len <= 0) ? "" : Strings.New(data, off, len, StandardCharsets.UTF_8);
		string[] vals = GenericUtils.IsEmpty(Strings.Chars(s)) ? GenericUtils.EmptyStringArray : GenericUtils.Split(s, ',');
		return GenericUtils.IsEmpty<string>(vals) ? Collections.EmptyList<string>() : Arrays.AsList<string>(vals);
	}

	public override List<string> ParseExtension(Buffer buffer) {
		return ParseExtension(buffer.Array(), buffer.Rpos(), buffer.Available());
	}

	protected internal override void Encode(List<string> names, Buffer buffer) {
		buffer.PutNameList(names);
	}
}
