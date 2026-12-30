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

public class HostBoundPubkeyAuthentication : AbstractKexExtensionParser<int?>, global::SshdSharp.Common.Kex.Extension.KexExtensionParser<int?> {
	public const string NAME = "publickey-hostbound@openssh.com";

	public const string AUTH_NAME = "publickey-hostbound-v00@openssh.com";

	public static readonly HostBoundPubkeyAuthentication INSTANCE = new HostBoundPubkeyAuthentication();

	private static readonly Logger LOG = LoggerFactory.GetLogger(typeof(HostBoundPubkeyAuthentication));

	public HostBoundPubkeyAuthentication() : base(NAME) {
	}

	public override int? ParseExtension(Buffer buffer) {
		return ParseExtension(buffer.Array(), buffer.Rpos(), buffer.Available());
	}

	public virtual int? ParseExtension(byte[] data, int off, int len) {
		if (len <= 0) {
			if (LOG.IsDebugEnabled()) {
				LOG.Debug("Inconsistent KEX extension {} received; no data (len={})", NAME, len);
			}
			return null;
		}
		string value = Strings.New(data, off, len, StandardCharsets.UTF_8);
		try {
			int? result = Integer.ValueOf(Integer.ParseUnsignedInt(value));
			LOG.Info("Server announced support for {} version {}", NAME, result);
			return result;
		}
		catch (NumberFormatException e) {
			if (LOG.IsDebugEnabled()) {
				LOG.Debug("Cannot parse KEX extension {} version {}", NAME, value);
			}
		}
		return null;
	}

	protected internal override void Encode(int? version, Buffer buffer) {
		buffer.PutString(Strings.Of(version));
	}
}
