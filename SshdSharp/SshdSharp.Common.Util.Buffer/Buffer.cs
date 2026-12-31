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
namespace SshdSharp.Common.Util.Buffer;

using Sharpen;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using IReadable = SshdSharp.Common.Util.IReadable;
using ISimplifiedLog = SshdSharp.Common.Util.Logging.ISimplifiedLog;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using UnsupportedSshPublicKey = SshdSharp.Common.Config.Keys.UnsupportedSshPublicKey;

/// <summary>Provides an abstract message buffer for encoding SSH messages</summary>
public abstract class Buffer : IReadable {
	protected internal readonly byte[] workBuf = new byte[Long.BYTES];

	protected internal Buffer() {
	}

	/// <returns>Current reading position</returns>
	public abstract int Rpos();

	/// <param name="rpos">Set current reading position</param>
	public abstract void Rpos(int rpos);

	/// <returns>Current writing position</returns>
	public abstract int Wpos();

	/// <param name="wpos">
	/// Set current writing position - Note: if necessary, the underlying data buffer will be
	///             increased so as to allow writing from the new position
	/// </param>
	public abstract void Wpos(int wpos);

	/// <returns>Number of bytes that can still be written without re-sizing the internal buffer</returns>
	public abstract int Capacity();

	/// <returns>The raw underlying data bytes</returns>
	public abstract byte[] Array();

	/// <summary>The bytes consumed so far</summary>
	/// <value>The bytes consumed so far</value>
	public abstract byte[] BytesConsumed { get; }

	/// <returns>The bytes consumed since the given position</returns>
	public abstract byte[] GetBytesConsumed(int from);

	/// <param name="pos">A position in the raw underlying data bytes</param>
	/// <returns>
	/// The byte at the specified position without changing the current <see cref="Buffer.Rpos">read position</see>.
	///             Note: no validation is made whether the position lies within array boundaries
	/// </returns>
	public virtual byte RawByte(int pos) {
		byte[] data = Array();
		return data[pos];
	}

	/// <param name="pos">A position in the raw underlying data bytes</param>
	/// <returns>
	/// The unsigned 32 bit integer at the specified position without changing the current <see cref="Buffer.Rpos">read position</see>. Note: no validation is made whether the position and the required extra 4
	///             bytes lie within array boundaries
	/// </returns>
	public virtual long RawUInt(int pos) {
		byte[] data = Array();
		return BufferUtils.GetUInt(data, pos, Integer.BYTES);
	}

	/// <summary>&quot;Shift&quot; the internal data so that reading starts from position zero.</summary>
	public abstract void Compact();

	public virtual byte[] CompactData {
		get {
			int l = Available();
			if (l > 0) {
				byte[] b = new byte[l];
				JavaSystem.Arraycopy(Array(), Rpos(), b, 0, l);
				return b;
			}
			else {
				return GenericUtils.EmptyByteArray;
			}
		}
	}

	/// <summary>Reset read/write positions to zero - Note: zeroes any previously existing data</summary>
	/// <returns>Reference to this buffer</returns>
	/// <seealso cref="Buffer.Clear"/>
	public virtual Buffer Clear() {
		return Clear(true);
	}

	/// <summary>Reset read/write positions to zero</summary>
	/// <param name="wipeData">Whether to zero any previously existing data</param>
	/// <returns>Reference to this buffer</returns>
	public abstract Buffer Clear(bool wipeData);

	public virtual bool IsValidMessageStructure(params System.Type[] fieldTypes) {
		return IsValidMessageStructure(GenericUtils.IsEmpty<System.Type>(fieldTypes) ? Collections.EmptyList<System.Type>() : Arrays.AsList<System.Type>(fieldTypes));
	}

	public virtual bool IsValidMessageStructure(Collection<System.Type> fieldTypes) {
		if (GenericUtils.IsEmpty(fieldTypes)) {
			return true;
		}
		int remainLen = Available();
		int readOffset = 0;
		foreach (var ft in fieldTypes) {
			if ((ft == typeof(bool)) || (ft == typeof(bool)) || (ft == typeof(byte)) || (ft == typeof(byte))) {
				if (remainLen < Byte.BYTES) {
					return false;
				}
				remainLen -= Byte.BYTES;
				readOffset += Byte.BYTES;
			}
			else if ((ft == typeof(short)) || (ft == typeof(short))) {
				if (remainLen < Short.BYTES) {
					return false;
				}
				remainLen -= Short.BYTES;
				readOffset += Short.BYTES;
			}
			else if ((ft == typeof(int)) || (ft == typeof(int))) {
				if (remainLen < Integer.BYTES) {
					return false;
				}
				remainLen -= Integer.BYTES;
				readOffset += Integer.BYTES;
			}
			else if ((ft == typeof(long)) || (ft == typeof(long))) {
				if (remainLen < Long.BYTES) {
					return false;
				}
				remainLen -= Long.BYTES;
				readOffset += Long.BYTES;
			}
			else if ((ft == typeof(byte[])) || (ft == typeof(string))) {
				if (remainLen < Integer.BYTES) {
					return false;
				}
				CopyRawBytes(readOffset, workBuf, 0, Integer.BYTES);
				remainLen -= Integer.BYTES;
				readOffset += Integer.BYTES;
				long length = BufferUtils.GetUInt(workBuf, 0, Integer.BYTES);
				if (length > remainLen) {
					return false;
				}
				remainLen -= (int)length;
				readOffset += (int)length;
			}
		}
		return true;
	}

	protected internal abstract void CopyRawBytes(int offset, byte[] buf, int pos, int len);

	public virtual string ToHex() {
		return BufferUtils.ToHex(Array(), Rpos(), Available());
	}

	public virtual void DumpHex(ISimplifiedLog logger, string prefix, IPropertyResolver resolver) {
		DumpHex(logger, BufferUtils.DefaultHexdumpLevel, prefix, resolver);
	}

	public virtual void DumpHex(ISimplifiedLog logger, Level level, string prefix, IPropertyResolver resolver) {
		byte[] data = Array();
		int rpos = Rpos();
		int length = Available();
		if (length > 0) {
			int cmd = data[rpos] & 0xFF;
			if (IsSensitiveData(cmd)) {
				return;
			}
		}
		BufferUtils.DumpHex(logger, level, prefix, resolver, BufferUtils.DefaultHexSeparator, data, rpos, length);
	}

	private static bool IsSensitiveData(int cmd) {
		switch (cmd) {
		case (sbyte)SshConstants.SshMsgUserauthRequest:
		case (sbyte)SshConstants.SshMsgUserauthInfoResponse:
			return true;
		default:
			return false;
		}
	}

	/*
	 * ====================== Read methods ======================
	 */
	public virtual int GetUByte() {
		return GetByte() & 0xFF;
	}

	public virtual byte GetByte() {
		EnsureAvailable(Byte.BYTES);
		GetRawBytes(workBuf, 0, Byte.BYTES);
		return workBuf[0];
	}

	public virtual short GetShort() {
		EnsureAvailable(Short.BYTES);
		GetRawBytes(workBuf, 0, Short.BYTES);
		short v = (short)(((sbyte)workBuf[0] << Byte.SIZE) & 0xFF00);
		v |= (short)(workBuf[1] & 0xFF);
		return v;
	}

	public virtual int GetUShort() {
		return GetShort() & 0xFFFF;
	}

	public virtual int GetInt() {
		return (int)GetUInt();
	}

	public virtual long GetUInt() {
		EnsureAvailable(Integer.BYTES);
		GetRawBytes(workBuf, 0, Integer.BYTES);
		return BufferUtils.GetUInt(workBuf, 0, Integer.BYTES);
	}

	public virtual long GetLong() {
		EnsureAvailable(Long.BYTES);
		GetRawBytes(workBuf, 0, Long.BYTES);
		long l = ((long)(sbyte)workBuf[0] << 56) & unchecked((long)0xff00000000000000UL);
		l |= ((long)(sbyte)workBuf[1] << 48) & 0x00ff000000000000L;
		l |= ((long)(sbyte)workBuf[2] << 40) & 0x0000ff0000000000L;
		l |= ((long)(sbyte)workBuf[3] << 32) & 0x000000ff00000000L;
		l |= ((long)(sbyte)workBuf[4] << 24) & 0x00000000ff000000L;
		l |= ((long)(sbyte)workBuf[5] << 16) & 0x0000000000ff0000L;
		l |= ((long)(sbyte)workBuf[6] << 8) & 0x000000000000ff00L;
		l |= (workBuf[7]) & 0x00000000000000ffL;
		return l;
	}

	public virtual bool GetBoolean() {
		return GetByte() != 0;
	}

	/// <returns>Reads a UTF-8 encoded string</returns>
	public virtual string GetString() {
		return GetString(StandardCharsets.UTF_8);
	}

	/// <summary>
	/// According to RFC 4251:
	///
	/// A name-list is represented as a uint32 containing its length (number of bytes that follow) followed by a
	/// comma-separated list of zero or more names.
	/// </summary>
	/// <returns>The parsed result</returns>
	public virtual List<string> GetNameList() {
		return GetNameList(StandardCharsets.UTF_8);
	}

	public virtual List<string> GetNameList(Charset charset) {
		return GetNameList(charset, ',');
	}

	public virtual List<string> GetNameList(char separator) {
		return GetNameList(StandardCharsets.UTF_8, separator);
	}

	/// <summary>Parses a string that contains values separated by a delimiter</summary>
	/// <param name="charset">The <c>Charset</c> to use to read the string</param>
	/// <param name="separator">The separator</param>
	/// <returns>A <c>List</c> of the parsed values</returns>
	public virtual List<string> GetNameList(Charset charset, char separator) {
		string list = GetString(charset);
		string[] values = GenericUtils.Split(list, separator);
		return GenericUtils.IsEmpty<string>(values) ? Collections.EmptyList<string>() : Arrays.AsList<string>(values);
	}

	public virtual List<IOpenSshCertificate.CertificateOption> GetCertificateOptions() {
		return GetCertificateOptions(StandardCharsets.UTF_8);
	}

	/// <summary>
	/// According to PROTOCOL.certkeys:
	///
	/// Critical Options is a set of bytes that is
	///
	/// [overall length][name(string)][[length of buffer][[length of string][data(string)]]]...
	///
	/// Where each Certificate Option is encoded as a name (string) and buffer of data (string packed in a buffer)
	///
	/// Then the entire name (string) + data (buffer) are added as bytes (which will get a length prefix)
	/// </summary>
	/// <param name="charset"><c>Charset</c> to use for converting bytes to characters</param>
	/// <returns>the parsed result, never <c>null</c>, but possibly empty</returns>
	public virtual List<IOpenSshCertificate.CertificateOption> GetCertificateOptions(Charset charset) {
		List<IOpenSshCertificate.CertificateOption> list = new ArrayList<IOpenSshCertificate.CertificateOption>();
		if (Available() > 0) {
			// pull out entire Certificate Options section
			Buffer optionBuffer = new ByteArrayBuffer(GetBytes());
			while (optionBuffer.Available() > 0) {
				string name = optionBuffer.GetString(charset);
				string data = null;
				Buffer dataBuffer = new ByteArrayBuffer(optionBuffer.GetBytes());
				if (dataBuffer.Available() > 0) {
					data = GenericUtils.TrimToEmpty(dataBuffer.GetString(charset));
					data = data.Length > 0 ? data : null;
				}
				list.Add(new IOpenSshCertificate.CertificateOption(name, data));
			}
		}
		return list;
	}

	/// <param name="usePrependedLength">
	/// If <c>true</c> then there is a 32-bit value indicating the number of strings to read.
	///                            Otherwise, the method will use a &quot;greedy&quot; reading of strings while more data
	///                            available.
	/// </param>
	/// <returns>A <c>Collection</c> of the read strings</returns>
	/// <seealso cref="Buffer.GetStringList"/>
	public virtual Collection<string> GetStringList(bool usePrependedLength) {
		return GetStringList(usePrependedLength, StandardCharsets.UTF_8);
	}

	/// <param name="usePrependedLength">
	/// If <c>true</c> then there is a 32-bit value indicating the number of strings to read.
	///                            Otherwise, the method will use a &quot;greedy&quot; reading of strings while more data
	///                            available.
	/// </param>
	/// <param name="charset">The <c>Charset</c> to use for the strings</param>
	/// <returns>A <c>Collection</c> of the read strings</returns>
	/// <seealso cref="Buffer.GetStringList"/>
	/// <seealso cref="Buffer.GetAvailableStrings"/>
	public virtual Collection<string> GetStringList(bool usePrependedLength, Charset charset) {
		if (usePrependedLength) {
			int count = GetInt();
			return GetStringList(count, charset);
		}
		else {
			return GetAvailableStrings(charset);
		}
	}

	/// <returns>The remaining data as a list of strings</returns>
	/// <seealso cref="Buffer.GetAvailableStrings"/>
	public virtual Collection<string> GetAvailableStrings() {
		return GetAvailableStrings(StandardCharsets.UTF_8);
	}

	/// <param name="charset">The <c>Charset</c> to use for the strings</param>
	/// <returns>The remaining data as a list of strings</returns>
	/// <seealso cref="IReadable.Available"/>
	/// <seealso cref="Buffer.GetString"/>
	public virtual Collection<string> GetAvailableStrings(Charset charset) {
		Collection<string> list = new LinkedList<string>();
		while (Available() > 0) {
			string s = GetString(charset);
			list.Add(s);
		}
		return list;
	}

	/// <param name="count">The exact number of strings to read - can be zero</param>
	/// <returns>A <c>List</c> with the specified number of strings</returns>
	/// <seealso cref="Buffer.GetStringList"/>
	public virtual List<string> GetStringList(int count) {
		return GetStringList(count, StandardCharsets.UTF_8);
	}

	/// <param name="count">The exact number of strings to read - can be zero</param>
	/// <param name="charset">The <c>Charset</c> of the strings</param>
	/// <returns>A <c>List</c> with the specified number of strings</returns>
	/// <seealso cref="Buffer.GetString"/>
	public virtual List<string> GetStringList(int count, Charset charset) {
		if ((count < 0) || (count > SshConstants.SshRequiredPayloadPacketLengthSupport)) {
			throw new System.IndexOutOfRangeException("Illogical string list length: " + count);
		}
		if (count == 0) {
			return Collections.EmptyList<string>();
		}
		List<string> list = new ArrayList<string>(count);
		for (int index = 1; index <= count; index++) {
			string s = GetString(charset);
			list.Add(s);
		}
		return list;
	}

	/// <summary>Reads a string using a given charset.</summary>
	/// <param name="charset">The <c>Charset</c> to use for the string bytes</param>
	/// <returns>The read string</returns>
	public abstract string GetString(Charset charset);

	public virtual BigInteger GetMPInt() {
		return new BigInteger(GetMPIntAsBytes());
	}

	public virtual byte[] GetMPIntAsBytes() {
		return GetBytes();
	}

	public virtual byte[] GetBytes() {
		/*
		 * NOTE: technically we should support UINT32 but
		 * we cannot support them since an array of bytes
		 * can be allocated only with and integer value
		 */
		int reqLen = GetInt();
		int len = EnsureAvailable(reqLen);
		byte[] b = new byte[len];
		GetRawBytes(b);
		return b;
	}

	public virtual void GetRawBytes(byte[] buf) {
		GetRawBytes(buf, 0, buf.Length);
	}

	public virtual PublicKey GetPublicKey() {
		return GetPublicKey(global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser.Default);
	}

	/// <param name="parser">
	/// A <see cref="global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser{PUB}"/> to extract the key from the buffer - never <c>null</c>
	/// </param>
	/// <returns>The extracted <c>PublicKey</c> - may be <c>null</c> if the parser so decided</returns>
	/// <exception cref="SshException">If failed to extract the key</exception>
	/// <seealso cref="Buffer.GetRawPublicKey"/>
	public virtual PublicKey GetPublicKey(global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> parser) {
		int ow = Wpos();
		int len = EnsureAvailable(GetInt());
		int afterKey = Rpos() + len;
		Wpos(afterKey);
		try {
			return GetRawPublicKey(parser);
		}
		finally {
			Wpos(ow);
			// Skip this key, even if the parser failed.
			Rpos(afterKey);
		}
	}

	public virtual PublicKey GetRawPublicKey() {
		return GetRawPublicKey(global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser.Default);
	}

	/// <param name="parser">
	/// A <see cref="global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser{PUB}"/> to extract the key from the buffer - never <c>null</c>
	/// </param>
	/// <returns>The extracted <c>PublicKey</c> - may be <c>null</c> if the parser so decided</returns>
	/// <exception cref="SshException">If failed to extract the key</exception>
	public virtual PublicKey GetRawPublicKey(global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> parser) {
		Objects.RequireNonNull<global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey>>(parser, "No key data parser");
		try {
			string keyType = GetString();
			if (!parser.IsKeyTypeSupported(keyType)) {
				throw new NoSuchAlgorithmException("Key type=" + keyType + ") not supported by parser=" + parser);
			}
			return parser.GetRawPublicKey(keyType, this);
		}
		catch (GeneralSecurityException e) {
			throw new SshException(e);
		}
	}

	public virtual KeyPair GetKeyPair() {
		try {
			PublicKey pub;
			PrivateKey prv;
			string keyAlg = GetString();
			if (IKeyPairProvider.SshRsa.Equals(keyAlg)) {
				BigInteger e = GetMPInt();
				BigInteger n = GetMPInt();
				BigInteger d = GetMPInt();
				BigInteger qInv = GetMPInt();
				BigInteger q = GetMPInt();
				BigInteger p = GetMPInt();
				BigInteger dP = d.Remainder(p.Subtract(BigInteger.ValueOf(1)));
				BigInteger dQ = d.Remainder(q.Subtract(BigInteger.ValueOf(1)));
				KeyFactory keyFactory = SecurityUtils.GetKeyFactory(KeyUtils.RsaAlgorithm);
				pub = keyFactory.GeneratePublic(new RSAPublicKeySpec(n, e));
				prv = keyFactory.GeneratePrivate(new RSAPrivateCrtKeySpec(n, e, d, p, q, dP, dQ, qInv));
			}
			else if (IKeyPairProvider.SshDss.Equals(keyAlg)) {
				BigInteger p = GetMPInt();
				BigInteger q = GetMPInt();
				BigInteger g = GetMPInt();
				BigInteger y = GetMPInt();
				BigInteger x = GetMPInt();
				KeyFactory keyFactory = SecurityUtils.GetKeyFactory(KeyUtils.DssAlgorithm);
				pub = keyFactory.GeneratePublic(new DSAPublicKeySpec(y, p, q, g));
				prv = keyFactory.GeneratePrivate(new DSAPrivateKeySpec(x, p, q, g));
			}
			else if (IKeyPairProvider.SshEd25519.Equals(keyAlg)) {
				return SecurityUtils.ExtractEDDSAKeyPair(this, keyAlg);
			}
			else {
				ECCurves curve = ECCurves.FromKeyType(keyAlg);
				if (curve == null) {
					throw new NoSuchAlgorithmException("Unsupported key pair algorithm: " + keyAlg);
				}
				string curveName = curve.Name;
				ECParameterSpec @params = curve.Parameters;
				return ExtractEC(curveName, @params);
			}
			return new KeyPair(pub, prv);
		}
		catch (GeneralSecurityException e) {
			throw new SshException(e);
		}
	}

	protected internal virtual KeyPair ExtractEC(string expectedCurveName, ECParameterSpec spec) {
		string curveName = GetString();
		if (!expectedCurveName.Equals(curveName)) {
			throw new InvalidKeySpecException("extractEC(" + expectedCurveName + ") mismatched curve name: " + curveName);
		}
		byte[] groupBytes = GetBytes();
		BigInteger exponent = GetMPInt();
		if (spec == null) {
			throw new InvalidKeySpecException("extractEC(" + expectedCurveName + ") missing parameters for curve");
		}
		ECPoint group;
		try {
			group = ECCurves.OctetStringToEcPoint(groupBytes);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw new InvalidKeySpecException("extractEC(" + expectedCurveName + ")" + " failed (" + e.GetType().GetSimpleName() + ")" + " to decode EC group for curve: " + e.Message, e);
		}
		KeyFactory keyFactory = SecurityUtils.GetKeyFactory(KeyUtils.EcAlgorithm);
		PublicKey pubKey = keyFactory.GeneratePublic(new ECPublicKeySpec(group, spec));
		PrivateKey privKey = keyFactory.GeneratePrivate(new ECPrivateKeySpec(exponent, spec));
		return new KeyPair(pubKey, privKey);
	}

	/// <summary>Makes sure the buffer contains enough data to accommodate the requested length</summary>
	/// <param name="reqLen">Requested data in bytes</param>
	/// <returns>Same as input if validation successful</returns>
	/// <exception cref="BufferException">If negative length or beyond available requested</exception>
	public virtual int EnsureAvailable(int reqLen) {
		if (reqLen < 0) {
			throw new BufferException("Bad item length: " + reqLen);
		}
		int availLen = Available();
		if (availLen < reqLen) {
			throw new BufferException("Underflow: requested=" + reqLen + ", available=" + availLen);
		}
		return reqLen;
	}

	/*
	 * ====================== Write methods ======================
	 */
	public virtual void PutByte(byte b) {
		EnsureCapacity(Byte.BYTES);
		workBuf[0] = b;
		PutRawBytes(workBuf, 0, Byte.BYTES);
	}

	/// <summary>
	/// Checks if the <c>buffer</c> argument is an array of bytes, a <see cref="IReadable"/> instance or a <c>ByteBuffer</c>
	/// and invokes the appropriate <c>putXXX</c> method. If <c>null</c> then puts an empty byte array value
	/// </summary>
	/// <param name="buffer">The buffered data object to inspect</param>
	/// <seealso cref="Buffer.PutBufferedData"/>
	public virtual void PutOptionalBufferedData(object buffer) {
		if (buffer == null) {
			PutBytes(GenericUtils.EmptyByteArray);
		}
		else {
			PutBufferedData(buffer);
		}
	}

	/// <summary>
	/// Checks if the <c>buffer</c> argument is an array of bytes, a <see cref="IReadable"/> instance or a <c>ByteBuffer</c>
	/// and invokes the appropriate <c>putXXX</c> method.
	/// </summary>
	/// <param name="buffer">The (never <c>null</c>) buffer object to put</param>
	/// <exception cref="System.ArgumentException">If <c>buffer</c> is none of the supported types</exception>
	public virtual void PutBufferedData(object buffer) {
		Objects.RequireNonNull<object>(buffer, "No buffered data to encode");
		if (buffer is byte[]) {
			PutBytes((byte[])buffer);
		}
		else if (buffer is IReadable) {
			PutBuffer((IReadable)buffer);
		}
		else if (buffer is ByteBuffer) {
			PutBuffer((ByteBuffer)buffer);
		}
		else {
			throw new System.ArgumentException("No buffered overload found for " + ((buffer == null) ? "null" : buffer.GetType().GetName()));
		}
	}

	public virtual void PutBuffer(IReadable buffer) {
		PutBuffer(buffer, true);
	}

	public abstract int PutBuffer(IReadable buffer, bool expand);

	public abstract void PutBuffer(ByteBuffer buffer);

	/// <summary>Writes 16 bits</summary>
	/// <param name="i">The 16-bit value</param>
	public virtual void PutShort(int i) {
		EnsureCapacity(Short.BYTES);
		workBuf[0] = (byte)(i >> 8);
		workBuf[1] = (byte)i;
		PutRawBytes(workBuf, 0, Short.BYTES);
	}

	public virtual void PutInt(long i) {
		BufferUtils.ValidateInt32Value(i, "Invalid INT32 value: %d");
		EnsureCapacity(Integer.BYTES);
		BufferUtils.PutUInt(i, workBuf, 0, Integer.BYTES);
		PutRawBytes(workBuf, 0, Integer.BYTES);
	}

	/// <summary>Writes 32 bits</summary>
	/// <param name="i">The 32-bit value</param>
	public virtual void PutUInt(long i) {
		BufferUtils.ValidateUint32Value(i, "Invalid UINT32 value: %d");
		EnsureCapacity(Integer.BYTES);
		BufferUtils.PutUInt(i, workBuf, 0, Integer.BYTES);
		PutRawBytes(workBuf, 0, Integer.BYTES);
	}

	/// <summary>Writes 64 bits</summary>
	/// <param name="i">The 64-bit value</param>
	public virtual void PutLong(long i) {
		EnsureCapacity(Long.BYTES);
		workBuf[0] = (byte)(i >> 56);
		workBuf[1] = (byte)(i >> 48);
		workBuf[2] = (byte)(i >> 40);
		workBuf[3] = (byte)(i >> 32);
		workBuf[4] = (byte)(i >> 24);
		workBuf[5] = (byte)(i >> 16);
		workBuf[6] = (byte)(i >> 8);
		workBuf[7] = (byte)i;
		PutRawBytes(workBuf, 0, Long.BYTES);
	}

	public virtual void PutBoolean(bool b) {
		PutByte(b ? unchecked((byte)(1)) : unchecked((byte)(0)));
	}

	/// <summary>
	/// Adds the bytes to the buffer and wipes the data from the input buffer after having added it - useful for
	/// sensitive information such as password
	/// </summary>
	/// <param name="b">The buffer to add - OK if <c>null</c></param>
	public virtual void PutAndWipeBytes(byte[] b) {
		PutAndWipeBytes(b, 0, NumberUtils.Length(b));
	}

	public virtual void PutAndWipeBytes(byte[] b, int off, int len) {
		PutBytes(b, off, len);
		for (int pos = off, index = 0; index < len; pos++, index++) {
			b[pos] = unchecked((byte)(0));
		}
	}

	public virtual void PutBytes(byte[] b) {
		PutBytes(b, 0, NumberUtils.Length(b));
	}

	public virtual void PutBytes(byte[] b, int off, int len) {
		PutUInt(len);
		PutRawBytes(b, off, len);
	}

	/// <summary>Encodes the <c>toString</c> value of each member.</summary>
	/// <param name="objects">The objects to be encoded in the buffer - OK if <c>null</c>/empty</param>
	/// <param name="prependLength">
	/// If <c>true</c> then the list is preceded by a 32-bit count of the number of members in the
	///                      list
	/// </param>
	/// <seealso cref="Buffer.PutStringList"/>
	public virtual void PutStringList<T0_>(Collection<T0_> objects, bool prependLength) {
		PutStringList(objects, StandardCharsets.UTF_8, prependLength);
	}

	/// <summary>Encodes the <c>toString</c> value of each member</summary>
	/// <param name="objects">The objects to be encoded in the buffer - OK if <c>null</c>/empty</param>
	/// <param name="charset">The <c>Charset</c> to use for encoding</param>
	/// <param name="prependLength">
	/// If <c>true</c> then the list is preceded by a 32-bit count of the number of members in the
	///                      list
	/// </param>
	/// <seealso cref="Buffer.PutString"/>
	public virtual void PutStringList<T0_>(Collection<T0_> objects, Charset charset, bool prependLength) {
		int numObjects = GenericUtils.Size(objects);
		if (prependLength) {
			PutUInt(numObjects);
		}
		if (numObjects <= 0) {
			return;
		}
		foreach (object o in objects) {
			string s = Objects.ToString(o, null);
			PutString(s, charset);
		}
	}

	public virtual void PutCertificateOptions(List<IOpenSshCertificate.CertificateOption> options) {
		PutCertificateOptions(options, StandardCharsets.UTF_8);
	}

	/// <summary>
	/// According to PROTOCOL.certkeys:
	///
	/// Certificate Options is a set of bytes that is
	///
	/// [overall length][name(string)][[length of buffer][[length of string][data(string)]]]...
	///
	/// Where each Certificate Option is encoded as a name (string) and data (string packed in a buffer)
	///
	/// Then the entire name (string) + data (buffer) are added as bytes (which will get a length prefix)
	/// </summary>
	/// <param name="options">
	/// to write into the buffer, may be <c>null</c> or empty but must not contain <c>null</c> elements
	/// </param>
	/// <param name="charset">The <c>Charset</c> to use for string options</param>
	public virtual void PutCertificateOptions(List<IOpenSshCertificate.CertificateOption> options, Charset charset) {
		int numObjects = GenericUtils.Size(options);
		if (numObjects <= 0) {
			PutBytes(GenericUtils.EmptyByteArray);
			return;
		}
		ByteArrayBuffer optionBuffer = new ByteArrayBuffer();
		foreach (IOpenSshCertificate.CertificateOption option in options) {
			optionBuffer.PutString(option.Name, charset);
			if (GenericUtils.IsEmpty(Strings.Chars(option.Data))) {
				optionBuffer.PutBytes(GenericUtils.EmptyByteArray);
			}
			else {
				ByteArrayBuffer dataBuffer = new ByteArrayBuffer();
				dataBuffer.PutString(option.Data, charset);
				optionBuffer.PutBytes(dataBuffer.CompactData);
			}
		}
		PutBytes(optionBuffer.CompactData);
	}

	/// <summary>
	/// According to RFC 4251: <c>
	///      A name-list is represented as a uint32 containing its length (number of bytes
	///      that follow) followed by a comma-separated list of zero or more names.
	/// </c>
	/// </summary>
	/// <param name="names">The name list to put</param>
	public virtual void PutNameList(Collection<string> names) {
		PutNameList(names, StandardCharsets.UTF_8);
	}

	public virtual void PutNameList(Collection<string> names, Charset charset) {
		PutNameList(names, charset, ',');
	}

	public virtual void PutNameList(Collection<string> names, char separator) {
		PutNameList(names, StandardCharsets.UTF_8, separator);
	}

	/// <summary>Adds a string that contains values separated by a delimiter</summary>
	/// <param name="names">The names to set</param>
	/// <param name="charset">The <c>Charset</c> to use to encode the string</param>
	/// <param name="separator">The separator</param>
	public virtual void PutNameList(Collection<string> names, Charset charset, char separator) {
		string list = GenericUtils.Join<string>(names, separator);
		PutString(list, charset);
	}

	public virtual void PutString(string @string) {
		PutString(@string, StandardCharsets.UTF_8);
	}

	public virtual void PutString(string @string, Charset charset) {
		if (GenericUtils.IsEmpty(Strings.Chars(@string))) {
			PutBytes(GenericUtils.EmptyByteArray);
		}
		else {
			byte[] bytes = @string.GetBytes(charset);
			PutBytes(bytes);
		}
	}

	/// <summary>
	/// Zeroes the input array after having put the characters in the buffer - useful for sensitive information
	/// such as passwords
	/// </summary>
	/// <param name="chars">The characters to put in the buffer - may be <c>null</c>/empty</param>
	/// <seealso cref="Buffer.PutAndWipeChars"/>
	/// <seealso cref="Buffer.PutChars"/>
	public virtual void PutAndWipeChars(char[] chars) {
		PutAndWipeChars(chars, 0, GenericUtils.Length(chars));
	}

	public virtual void PutAndWipeChars(char[] chars, int offset, int len) {
		PutAndWipeChars(chars, offset, len, StandardCharsets.UTF_8);
	}

	public virtual void PutAndWipeChars(char[] chars, Charset charset) {
		PutAndWipeChars(chars, 0, GenericUtils.Length(chars), charset);
	}

	public virtual void PutAndWipeChars(char[] chars, int offset, int len, Charset charset) {
		PutChars(chars, offset, len, charset);
		for (int pos = offset, index = 0; index < len; index++, pos++) {
			chars[pos] = '\u0000';
		}
	}

	public virtual void PutChars(char[] chars) {
		PutChars(chars, 0, GenericUtils.Length(chars));
	}

	public virtual void PutChars(char[] chars, int offset, int len) {
		PutChars(chars, offset, len, StandardCharsets.UTF_8);
	}

	public virtual void PutChars(char[] chars, Charset charset) {
		PutChars(chars, 0, GenericUtils.Length(chars), charset);
	}

	public virtual void PutChars(char[] chars, int offset, int len, Charset charset) {
		if (len <= 0) {
			PutBytes(GenericUtils.EmptyByteArray);
		}
		else {
			CharBuffer charBuf = CharBuffer.Wrap(chars, offset, len);
			ByteBuffer byteBuf = charset.Encode(charBuf);
			PutBuffer(byteBuf);
		}
	}

	public virtual void PutMPInt(BigInteger bigint) {
		PutMPInt(bigint.ToByteArray());
	}

	public virtual void PutMPInt(byte[] mpInt) {
		if ((mpInt[0] & 0x80) != 0) {
			PutUInt(mpInt.Length + 1);
			PutByte(unchecked((byte)(0)));
		}
		else {
			PutUInt(mpInt.Length);
		}
		PutRawBytes(mpInt);
	}

	public virtual void PutRawBytes(byte[] d) {
		PutRawBytes(d, 0, d.Length);
	}

	public abstract void PutRawBytes(byte[] d, int off, int len);

	public virtual void PutPublicKey(PublicKey key) {
		int ow = Wpos();
		PutUInt(0L);
		int ow1 = Wpos();
		PutRawPublicKey(key);
		int ow2 = Wpos();
		Wpos(ow);
		PutUInt(ow2 - ow1);
		Wpos(ow2);
	}

	public virtual void PutRawPublicKey(PublicKey key) {
		PutString(KeyUtils.GetKeyType(key));
		PutRawPublicKeyBytes(key);
	}

	public virtual void PutRawPublicKeyBytes(PublicKey key) {
		Objects.RequireNonNull<PublicKey>(key, "No key");
		if (key is UnsupportedSshPublicKey) {
			PutRawBytes(((UnsupportedSshPublicKey)key).KeyData);
		}
		else if (key is RSAPublicKey) {
			RSAPublicKey rsaPub = (RSAPublicKey)key;
			PutMPInt(rsaPub.GetPublicExponent());
			PutMPInt(rsaPub.GetModulus());
		}
		else if (key is DSAPublicKey) {
			DSAPublicKey dsaPub = (DSAPublicKey)key;
			DSAParams dsaParams = dsaPub.GetParams();
			PutMPInt(dsaParams.GetP());
			PutMPInt(dsaParams.GetQ());
			PutMPInt(dsaParams.GetG());
			PutMPInt(dsaPub.GetY());
		}
		else if (key is ECPublicKey) {
			ECPublicKey ecKey = (ECPublicKey)key;
			ECParameterSpec ecParams = ecKey.GetParams();
			ECCurves curve = ECCurves.FromCurveParameters(ecParams);
			if (curve == null) {
				throw new BufferException("Unsupported EC curve parameters");
			}
			byte[] ecPoint = ECCurves.EncodeECPoint(ecKey.GetW(), ecParams);
			PutString(curve.Name);
			PutBytes(ecPoint);
		}
		else if (SecurityUtils.Eddsa.Equals(key.GetAlgorithm()) || SecurityUtils.Ed25519.Equals(key.GetAlgorithm())) {
			SecurityUtils.PutRawEDDSAPublicKey<Buffer>(this, key);
		}
		else if (key is global::SshdSharp.Common.Config.Keys.U2f.ISecurityKeyPublicKey<PublicKey>) {
			PutRawPublicKeyBytes(((global::SshdSharp.Common.Config.Keys.U2f.ISecurityKeyPublicKey<PublicKey>)(object)key).DelegatePublicKey);
			PutString(((global::SshdSharp.Common.Config.Keys.U2f.ISecurityKeyPublicKey<PublicKey>)(object)key).AppName);
		}
		else if (key is IOpenSshCertificate) {
			IOpenSshCertificate cert = (IOpenSshCertificate)key;
			PutBytes(cert.Nonce);
			PutRawPublicKeyBytes(cert.CertPubKey);
			PutLong(cert.Serial);
			PutUInt(cert.GetType().Code);
			PutString(cert.Id);
			ByteArrayBuffer tmpBuffer = new ByteArrayBuffer();
			tmpBuffer.PutStringList(cert.Principals, false);
			PutBytes(tmpBuffer.CompactData);
			PutLong(cert.ValidAfter);
			PutLong(cert.ValidBefore);
			PutCertificateOptions(cert.CriticalOptions);
			PutCertificateOptions(cert.Extensions);
			// must always be an empty string
			PutString(cert.Reserved);
			tmpBuffer = new ByteArrayBuffer();
			// TODO tmpBuffer.clear() instead of allocate new buffer
			tmpBuffer.PutRawPublicKey(cert.CaPubKey);
			PutBytes(tmpBuffer.CompactData);
			// only append signature when present, it's useful to *not* append a sig when building a buf for signing
			if (cert.Signature != null) {
				PutBytes(cert.Signature);
			}
		}
		else {
			throw new BufferException("Unsupported raw public key algorithm: " + key.GetAlgorithm());
		}
	}

	public virtual void PutKeyPair(KeyPair kp) {
		PublicKey pubKey = kp.GetPublic();
		PrivateKey prvKey = kp.GetPrivate();
		if (prvKey is RSAPrivateCrtKey) {
			RSAPublicKey rsaPub = (RSAPublicKey)pubKey;
			RSAPrivateCrtKey rsaPrv = (RSAPrivateCrtKey)prvKey;
			PutString(IKeyPairProvider.SshRsa);
			PutMPInt(rsaPub.GetPublicExponent());
			PutMPInt(rsaPub.GetModulus());
			PutMPInt(rsaPrv.GetPrivateExponent());
			PutMPInt(rsaPrv.GetCrtCoefficient());
			PutMPInt(rsaPrv.GetPrimeQ());
			PutMPInt(rsaPrv.GetPrimeP());
		}
		else if (pubKey is DSAPublicKey) {
			DSAPublicKey dsaPub = (DSAPublicKey)pubKey;
			DSAParams dsaParams = dsaPub.GetParams();
			DSAPrivateKey dsaPrv = (DSAPrivateKey)prvKey;
			PutString(IKeyPairProvider.SshDss);
			PutMPInt(dsaParams.GetP());
			PutMPInt(dsaParams.GetQ());
			PutMPInt(dsaParams.GetG());
			PutMPInt(dsaPub.GetY());
			PutMPInt(dsaPrv.GetX());
		}
		else if (pubKey is ECPublicKey) {
			ECPublicKey ecPub = (ECPublicKey)pubKey;
			ECPrivateKey ecPriv = (ECPrivateKey)prvKey;
			ECParameterSpec ecParams = ecPub.GetParams();
			ECCurves curve = ECCurves.FromCurveParameters(ecParams);
			if (curve == null) {
				throw new BufferException("Unsupported EC curve parameters");
			}
			byte[] ecPoint = ECCurves.EncodeECPoint(ecPub.GetW(), ecParams);
			PutString(curve.KeyType);
			PutString(curve.Name);
			PutBytes(ecPoint);
			PutMPInt(ecPriv.GetS());
		}
		else if (SecurityUtils.Eddsa.Equals(pubKey.GetAlgorithm())) {
			SecurityUtils.PutEDDSAKeyPair<Buffer>(this, pubKey, prvKey);
		}
		else {
			throw new BufferException("Unsupported key pair algorithm: " + pubKey.GetAlgorithm());
		}
	}

	public virtual Buffer EnsureCapacity(int capacity) {
		return EnsureCapacity(capacity, BufferUtils.DefaultBufferGrowthFactor);
	}

	/// <param name="capacity">The required capacity</param>
	/// <param name="growthFactor">
	/// An <c>IntUnaryOperator</c> that is invoked if the current capacity is insufficient. The
	///                      argument is the minimum required new data length, the function result should be the
	///                      effective new data length to be allocated - if less than minimum then an exception is thrown
	/// </param>
	/// <returns>This buffer instance</returns>
	public abstract Buffer EnsureCapacity(int capacity, IntUnaryOperator growthFactor);

	/// <returns>Current size of underlying backing data bytes array</returns>
	protected internal abstract int Size();

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[rpos=" + Rpos() + ", wpos=" + Wpos() + ", size=" + Size() + "]";
	}

	public abstract int Available();

	public abstract void GetRawBytes(byte[] a0, int a1, int a2);
}
