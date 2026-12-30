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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;

/*
 * Handles the output stream while taking care of the {@link PtyMode} for CR / LF settings
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class TtyFilterOutputStream : FilterOutputStream {
	public static readonly Set<PtyMode> OUTPUT_OPTIONS = Collections.UnmodifiableSet<PtyMode>(EnumSet.Of<PtyMode>(PtyMode.INLCR, PtyMode.ICRNL, PtyMode.IGNCR));

	private readonly Set<PtyMode> ttyOptions;

	public TtyFilterOutputStream(OutputStream @out, Map<PtyMode, int?> modes) : this(@out, PtyMode.ResolveEnabledOptions(modes, OUTPUT_OPTIONS)) {
	}

	public TtyFilterOutputStream(OutputStream @out, Collection<PtyMode> ttyOptions) : base(@out) {
		// we create a copy of the options so as to avoid concurrent modifications
		this.ttyOptions = GenericUtils.Of<PtyMode>(ttyOptions);
		// TODO validate non-conflicting options
	}

	public override void Write(int c) {
		if (c == '\r') {
			HandleCR();
		}
		else if (c == '\n') {
			HandleLF();
		}
		else {
			WriteRawOutput(c);
		}
	}

	protected internal virtual void HandleCR() {
		if (ttyOptions.Contains(PtyMode.ICRNL)) {
			WriteRawOutput('\n');
			// Map CR to NL on input
		}
		else if (ttyOptions.Contains(PtyMode.IGNCR)) {
			// Ignore CR on input
			return;
		}
		else {
			WriteRawOutput('\r');
		}
	}

	protected internal virtual void HandleLF() {
		if (ttyOptions.Contains(PtyMode.INLCR)) {
			WriteRawOutput('\r');
			// Map NL into CR on input
		}
		else {
			WriteRawOutput('\n');
		}
	}

	protected internal virtual void WriteRawOutput(int c) {
		this.@out.Write(c);
	}

	public override void Write(byte[] b, int off, int len) {
		if (len == 1) {
			Write(b[off] & 0xFF);
			return;
		}
		int lastPos = 0;
		int maxPos = off + len;
		for (int curPos = off; curPos < maxPos; curPos++) {
			int c = b[curPos] & 0xFF;
			if ((c == '\r') || (c == '\n')) {
				if (lastPos < curPos) {
					// No CR or LF in this segment
					WriteRawOutput(b, lastPos, curPos - lastPos);
				}
				lastPos = curPos + 1;
				// prepare for next character
				Write(c);
			}
		}
		if (lastPos < maxPos) {
			// No CR or LF in this segment
			WriteRawOutput(b, lastPos, maxPos - lastPos);
		}
	}

	protected internal virtual void WriteRawOutput(byte[] b, int off, int len) {
		this.@out.Write(b, off, len);
	}
}
