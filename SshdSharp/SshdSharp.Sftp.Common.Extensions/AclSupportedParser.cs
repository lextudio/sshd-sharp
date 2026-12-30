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
namespace SshdSharp.Sftp.Common.Extensions;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class AclSupportedParser : AbstractParser<AclSupportedParser.AclCapabilities> {
	/*
	 * The &quot;acl-supported&quot; information as per
	 * <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-11">DRAFT 11 - section 5.4</A>
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class AclCapabilities {
		internal int capabilities;

		public AclCapabilities() : this(0) {
		}

		public AclCapabilities(int capabilities) {
			// Protect against malicious or malformed packets
			ValidateUtils.CheckTrue((capabilities >= 0) && (capabilities < SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT), "Illogical ACL capabilities count: %d", capabilities);
			this.capabilities = capabilities;
		}

		public virtual int GetCapabilities() {
			return capabilities;
		}

		public virtual void SetCapabilities(int capabilities) {
			this.capabilities = capabilities;
		}

		public override int GetHashCode() {
			return GetCapabilities();
		}

		public override bool Equals(object obj) {
			if (obj == null) {
				return false;
			}
			if ((object)obj == (object)this) {
				return true;
			}
			if (this.GetType() != obj.GetType()) {
				return false;
			}
			return ((AclSupportedParser.AclCapabilities)obj).GetCapabilities() == GetCapabilities();
		}

		public virtual AclSupportedParser.AclCapabilities Clone() {
			try {
				return ((AclSupportedParser.AclCapabilities)this.GetType().Cast(MemberwiseClone()));
			}
			catch (System.NotSupportedException e) {
				throw new System.NotSupportedException("Failed to clone " + ToString() + ": " + e.Message, e);
			}
		}

		public override string ToString() {
			return Objects.ToString(DecodeAclCapabilities(GetCapabilities()));
		}

		internal sealed class LazyAclCapabilityNameHolder {
			internal const string ACL_CAP_NAME_PREFIX = "SSH_ACL_CAP_";

			internal static readonly NavigableMap<int?, string> ACL_VALUES_MAP = LoggingUtils.GenerateMnemonicMap(typeof(SftpConstants), ACL_CAP_NAME_PREFIX);

			internal static readonly NavigableMap<string, int?> ACL_NAMES_MAP = Collections.UnmodifiableNavigableMap<string, int?>(MapEntryUtils.FlipMap<int?, string, NavigableMap<string, int?>>(ACL_VALUES_MAP, MapEntryUtils.CaseInsensitiveMap<int?>(), false));

			internal LazyAclCapabilityNameHolder() {
				throw new System.NotSupportedException("No instance allowed");
			}
		}

		public static NavigableMap<string, int?> GetAclCapabilityNamesMap() {
			return AclSupportedParser.AclCapabilities.LazyAclCapabilityNameHolder.ACL_NAMES_MAP;
		}

		/*
		 * @param  name The ACL capability name - may be without the &quot;SSH_ACL_CAP_xxx&quot; prefix. Ignored if
		 *              {@code null}/empty
		 * @return      The matching {@link Integer} value - or {@code null} if no match found
		 */
		public static int? GetAclCapabilityValue(string name) {
			if (GenericUtils.IsEmpty(Strings.Chars(name))) {
				return null;
			}
			name = name.ToUpperCase();
			if (!name.StartsWithOrdinal(AclSupportedParser.AclCapabilities.LazyAclCapabilityNameHolder.ACL_CAP_NAME_PREFIX)) {
				name += AclSupportedParser.AclCapabilities.LazyAclCapabilityNameHolder.ACL_CAP_NAME_PREFIX;
			}
			Map<string, int?> map = GetAclCapabilityNamesMap();
			return map.Get(name);
		}

		public static NavigableMap<int?, string> GetAclCapabilityValuesMap() {
			return AclSupportedParser.AclCapabilities.LazyAclCapabilityNameHolder.ACL_VALUES_MAP;
		}

		public static string GetAclCapabilityName(int aclCapValue) {
			Map<int?, string> map = GetAclCapabilityValuesMap();
			string name = map.Get(aclCapValue);
			if (GenericUtils.IsEmpty(Strings.Chars(name))) {
				return Integer.ToString(aclCapValue);
			}
			else {
				return name;
			}
		}

		public static NavigableSet<string> DecodeAclCapabilities(int mask) {
			if (mask == 0) {
				return Collections.EmptyNavigableSet<string>();
			}
			NavigableSet<string> caps = new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER);
			Map<int?, string> map = GetAclCapabilityValuesMap();
			map.ForEach(new BiConsumerLambda<int?, string>((value, name) => {
				if ((mask & value.Value) != 0) {
					caps.Add(name);
				}
			}));
			return caps;
		}

		public static int ConstructAclCapabilities(Collection<int?> maskValues) {
			if (GenericUtils.IsEmpty(maskValues)) {
				return 0;
			}
			int mask = 0;
			foreach (int? v in maskValues) {
				mask |= v.Value;
			}
			return mask;
		}

		public static Set<int?> DeconstructAclCapabilities(int mask) {
			if (mask == 0) {
				return Collections.EmptySet<int?>();
			}
			Map<int?, string> map = GetAclCapabilityValuesMap();
			Set<int?> caps = new HashSet<int?>(map.Size());
			foreach (int? v in map.KeySet()) {
				if ((mask & v.Value) != 0) {
					caps.Add(v);
				}
			}
			return caps;
		}
	}

	public static readonly AclSupportedParser INSTANCE = new AclSupportedParser();

	public AclSupportedParser() : base(SftpConstants.EXT_ACL_SUPPORTED) {
	}

	public override AclSupportedParser.AclCapabilities Parse(byte[] input, int offset, int len) {
		return Parse(new ByteArrayBuffer(input, offset, len));
	}

	public virtual AclSupportedParser.AclCapabilities Parse(Buffer buffer) {
		return new AclSupportedParser.AclCapabilities(buffer.GetInt());
	}
}
