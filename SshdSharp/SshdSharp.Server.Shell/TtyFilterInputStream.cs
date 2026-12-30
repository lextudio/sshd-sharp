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
namespace SshdSharp.Server.Shell;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;

/*
 * Handles the input while taking into account the {@link PtyMode}s for handling CR / LF
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class TtyFilterInputStream : FilterInputStream {
	public static readonly Set<PtyMode> INPUT_OPTIONS = Collections.UnmodifiableSet<PtyMode>(EnumSet.Of<PtyMode>(PtyMode.ONLCR, PtyMode.OCRNL, PtyMode.ONLRET, PtyMode.ONOCR));

	private readonly Set<PtyMode> ttyOptions;

	private Buffer buffer = new ByteArrayBuffer(Integer.SIZE, false);

	private int lastChar = -1;

	public TtyFilterInputStream(InputStream @in, Map<PtyMode, int?> modes) : this(@in, PtyMode.ResolveEnabledOptions(modes, INPUT_OPTIONS)) {
	}

	public TtyFilterInputStream(InputStream @in, Collection<PtyMode> ttyOptions) : base(Objects.RequireNonNull<InputStream>(@in, "No input stream provided")) {
		// we create a copy of the options so as to avoid concurrent modifications
		this.ttyOptions = GenericUtils.Of<PtyMode>(ttyOptions);
		// TODO validate non-conflicting options
	}

	public virtual void Write(int c) {
		lock (this) {
			buffer.PutByte((byte)c);
		}
	}

	public virtual void Write(byte[] buf, int off, int len) {
		lock (this) {
			if (len == 1) {
				Write(buf[off] & 0xFF);
			}
			else {
				buffer.PutBytes(buf, off, len);
			}
		}
	}

	public override int Available() {
		lock (this) {
			return base.Available() + buffer.Available();
		}
	}

	public override int Read() {
		lock (this) {
			int c = ReadRawInput();
			if (c == -1) {
				return c;
			}
			if (c == '\r') {
				c = HandleCR();
			}
			else if (c == '\n') {
				c = HandleLF();
			}
			lastChar = c;
			return c;
		}
	}

	protected internal virtual int HandleCR() {
		if (ttyOptions.Contains(PtyMode.OCRNL)) {
			return '\n';
			// Translate carriage return to newline
		}
		else {
			return '\r';
		}
	}

	protected internal virtual int HandleLF() {
		// Map NL to CR-NL.
		if ((ttyOptions.Contains(PtyMode.ONLCR) || ttyOptions.Contains(PtyMode.ONOCR)) && (lastChar != '\r')) {
			buffer = InsertCharacter(buffer, '\n');
			return '\r';
		}
		else if (ttyOptions.Contains(PtyMode.ONLRET)) {
			// Newline performs a carriage return
			return '\r';
		}
		else {
			return '\n';
		}
	}

	// TODO add 'insertXXX' methods to the Buffer class
	protected internal virtual Buffer InsertCharacter(Buffer org, int c) {
		int remaining = org.Capacity();
		int readPos = org.Rpos();
		// see if can accommodate the character in the original buffer
		if ((remaining > 0) && (readPos > 0)) {
			int writePos = org.Wpos();
			org.Wpos(readPos - 1);
			org.PutByte((byte)c);
			org.Wpos(writePos);
			org.Rpos(readPos - 1);
			return org;
		}
		else {
			Buffer buf = new ByteArrayBuffer(org.Available() + Byte.SIZE, false);
			buf.PutByte((byte)c);
			buf.PutBuffer(org);
			return buf;
		}
	}

	protected internal virtual int ReadRawInput() {
		if (buffer.Available() > 0) {
			return buffer.GetUByte();
		}
		else {
			return this.@in.Read();
		}
	}

	public override int Read(byte[] b, int off, int len) {
		lock (this) {
			if (len == 1) {
				int c = Read();
				if (c == -1) {
					return -1;
				}
				b[off] = (byte)c;
				return 1;
			}
			if (buffer.Available() == 0) {
				buffer.Compact();
				int nb = this.@in.Read(b, off, len);
				if (nb == -1) {
					return nb;
				}
				buffer.PutRawBytes(b, off, nb);
			}
			int nb_1 = 0;
			for (int curPos = off; (nb_1 < len) && (buffer.Available() > 0); nb_1++, curPos++) {
				b[curPos] = (byte)Read();
			}
			return nb_1;
		}
	}
}
