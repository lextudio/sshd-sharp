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
using Session = SshdSharp.Common.Session.Session;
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

	private readonly Session session;

	protected internal AbstractDHKeyExchange(Session session) {
		this.session = Objects.RequireNonNull<Session>(session, "No session provided");
	}

	public virtual void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		this.v_s = ValidateUtils.CheckNotNullAndNotEmpty(v_s, "No v_s value");
		this.v_c = ValidateUtils.CheckNotNullAndNotEmpty(v_c, "No v_c value");
		this.i_s = ValidateUtils.CheckNotNullAndNotEmpty(i_s, "No i_s value");
		this.i_c = ValidateUtils.CheckNotNullAndNotEmpty(i_c, "No i_c value");
	}

	public virtual Session GetSession() {
		return session;
	}

	public virtual Digest GetHash() {
		return hash;
	}

	public virtual byte[] GetH() {
		return h;
	}

	public virtual byte[] GetK() {
		return k;
	}

	protected internal virtual byte[] GetE() {
		return e;
	}

	protected internal virtual BigInteger GetEValue() {
		if (eValue == null) {
			eValue = BufferUtils.FromMPIntBytes(GetE());
		}
		return eValue;
	}

	protected internal virtual byte[] UpdateE(Buffer buffer) {
		return UpdateE(buffer.GetMPIntAsBytes());
	}

	protected internal virtual byte[] UpdateE(byte[] mpInt) {
		SetE(mpInt);
		return mpInt;
	}

	protected internal virtual void SetE(byte[] e) {
		this.e = e;
		if (eValue != null) {
			eValue = null;
			// force lazy re-initialization
		}
	}

	protected internal virtual void ValidateEValue(BigInteger pValue) {
		BigInteger value = Objects.RequireNonNull<BigInteger>(GetEValue(), "No DH 'e' value set");
		if (!KeyExchange.IsValidDHValue(value, pValue)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: invalid DH 'e' value");
		}
	}

	protected internal virtual byte[] GetF() {
		return f;
	}

	protected internal virtual BigInteger GetFValue() {
		if (fValue == null) {
			fValue = BufferUtils.FromMPIntBytes(GetF());
		}
		return fValue;
	}

	protected internal virtual byte[] UpdateF(Buffer buffer) {
		return UpdateF(buffer.GetMPIntAsBytes());
	}

	protected internal virtual byte[] UpdateF(byte[] mpInt) {
		SetF(mpInt);
		return mpInt;
	}

	protected internal virtual void SetF(byte[] f) {
		this.f = f;
		if (fValue != null) {
			fValue = null;
			// force lazy re-initialization
		}
	}

	protected internal virtual void ValidateFValue(BigInteger pValue) {
		BigInteger value = Objects.RequireNonNull<BigInteger>(GetFValue(), "No DH 'f' value set");
		if (!KeyExchange.IsValidDHValue(value, pValue)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: invalid DH 'f' value");
		}
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetName() + "]";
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

	public abstract string GetName();
}
