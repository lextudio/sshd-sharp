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
namespace SshdSharp.Common.Kex.Dh;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using Digest = SshdSharp.Common.Digest.Digest;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractDHKeyExchange : AbstractLoggingBean, KeyExchange {
	protected internal byte[] v_s;

	protected internal byte[] v_c;

	protected internal byte[] i_s;

	protected internal byte[] i_c;

	protected internal Digest hash;

	protected internal byte[] k;

	protected internal byte[] h;

	private byte[] e;

	private BigInteger eValue;

	private byte[] f;

	private BigInteger fValue;

	private readonly global::SshdSharp.Common.Session.Session session;

	protected internal AbstractDHKeyExchange(global::SshdSharp.Common.Session.Session session) {
		this.session = Objects.RequireNonNull<global::SshdSharp.Common.Session.Session>(session, "No session provided");
	}

	public virtual void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		this.v_s = ValidateUtils.CheckNotNullAndNotEmpty(v_s, "No v_s value");
		this.v_c = ValidateUtils.CheckNotNullAndNotEmpty(v_c, "No v_c value");
		this.i_s = ValidateUtils.CheckNotNullAndNotEmpty(i_s, "No i_s value");
		this.i_c = ValidateUtils.CheckNotNullAndNotEmpty(i_c, "No i_c value");
	}

	public virtual global::SshdSharp.Common.Session.Session Session => session;

	public virtual Digest Hash => hash;

	public virtual byte[] H => h;

	public virtual byte[] K => k;

	protected internal virtual byte[] E {
		get {
			return e;
		}
		set {
			this.e = value;
			if (eValue != null) {
				eValue = null;
				// force lazy re-initialization
			}
		}
	}

	protected internal virtual BigInteger EValue {
		get {
			if (eValue == null) {
				eValue = BufferUtils.FromMPIntBytes(E);
			}
			return eValue;
		}
	}

	protected internal virtual byte[] UpdateE(Buffer buffer) {
		return UpdateE(buffer.GetMPIntAsBytes());
	}

	protected internal virtual byte[] UpdateE(byte[] mpInt) {
		E = mpInt;
		return mpInt;
	}

	protected internal virtual void ValidateEValue(BigInteger pValue) {
		BigInteger value = Objects.RequireNonNull<BigInteger>(EValue, "No DH 'e' value set");
		if (!KeyExchange.IsValidDHValue(value, pValue)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: invalid DH 'e' value");
		}
	}

	protected internal virtual byte[] F {
		get {
			return f;
		}
		set {
			this.f = value;
			if (fValue != null) {
				fValue = null;
				// force lazy re-initialization
			}
		}
	}

	protected internal virtual BigInteger FValue {
		get {
			if (fValue == null) {
				fValue = BufferUtils.FromMPIntBytes(F);
			}
			return fValue;
		}
	}

	protected internal virtual byte[] UpdateF(Buffer buffer) {
		return UpdateF(buffer.GetMPIntAsBytes());
	}

	protected internal virtual byte[] UpdateF(byte[] mpInt) {
		F = mpInt;
		return mpInt;
	}

	protected internal virtual void ValidateFValue(BigInteger pValue) {
		BigInteger value = Objects.RequireNonNull<BigInteger>(FValue, "No DH 'f' value set");
		if (!KeyExchange.IsValidDHValue(value, pValue)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: invalid DH 'f' value");
		}
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Name + "]";
	}

	protected internal virtual byte[] Normalize(byte[] mpInt) {
		if (!NumberUtils.IsEmpty(mpInt) && (mpInt[0] & 0x80) != 0) {
			byte[] result = new byte[mpInt.Length + 1];
			result[0] = 0;
			JavaSystem.Arraycopy(mpInt, 0, result, 1, mpInt.Length);
			return result;
		}
		return mpInt;
	}

	public abstract bool Next(int a0, Buffer a1);

	public abstract string Name { get; }
}
