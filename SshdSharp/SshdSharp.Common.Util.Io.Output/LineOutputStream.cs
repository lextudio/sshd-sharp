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
namespace SshdSharp.Common.Util.Io.Output;

using Sharpen;

/*
 * Calls the actual writing method only when LF detected in the written stream. <B>Note:</B> it strips CR if found
 * before the LF
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class LineOutputStream : OutputStream {
	protected internal readonly byte[] oneByte = new byte[1];

	protected internal byte[] lineBuf;

	protected internal int usedLen;

	protected internal LineOutputStream() {
	}

	public override void Write(int b) {
		oneByte[0] = (byte)(b & 0xff);
		Write(oneByte, 0, 1);
	}

	public override void Write(byte[] b) {
		Write(b, 0, b.Length);
	}

	public override void Write(byte[] b, int off, int len) {
		int lastOffset = off;
		int maxOffset = off + len;
		for (int curOffset = off; curOffset < maxOffset; curOffset++) {
			byte ch = b[curOffset];
			if (ch != 0x0a) {
				continue;
			}
			// Any previous line segment ?
			if (usedLen > 0) {
				AccumulateLineData(b, lastOffset, curOffset - lastOffset);
				// Strip CR
				if (lineBuf[usedLen - 1] == 0x0d) {
					usedLen--;
				}
				HandleLine(lineBuf, 0, usedLen);
				usedLen = 0;
			}
			else {
				int lineLen = curOffset - lastOffset;
				// Strip CR
				if ((lineLen > 0) && (b[curOffset - 1] == 0x0d)) {
					lineLen--;
				}
				HandleLine(b, lastOffset, lineLen);
			}
			lastOffset = curOffset + 1;
		}
		// any leftovers ?
		if (lastOffset < maxOffset) {
			AccumulateLineData(b, lastOffset, maxOffset - lastOffset);
		}
	}

	protected internal virtual void AccumulateLineData(byte[] b, int off, int len) {
		if (len <= 0) {
			return;
		}
		int reqLen = usedLen + len;
		if ((lineBuf == null) || (reqLen >= lineBuf.Length)) {
			byte[] tmp = new byte[reqLen + Byte.SIZE];
			if (usedLen > 0) {
				JavaSystem.Arraycopy(lineBuf, 0, tmp, 0, usedLen);
			}
			lineBuf = tmp;
		}
		JavaSystem.Arraycopy(b, off, lineBuf, usedLen, len);
		usedLen += len;
	}

	protected internal abstract void HandleLine(byte[] buf, int offset, int len);

	public override void Close() {
		// Last line might not be LF terminated
		if (usedLen > 0) {
			// Strip CR
			if (lineBuf[usedLen - 1] == 0x0d) {
				usedLen--;
			}
			HandleLine(lineBuf, 0, usedLen);
			usedLen = 0;
		}
	}
}
