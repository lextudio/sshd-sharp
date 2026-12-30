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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using CommonModuleProperties = SshdSharp.Common.CommonModuleProperties;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using SimplifiedLog = SshdSharp.Common.Util.Logging.SimplifiedLog;

/*
 * Dumps everything that is written to the stream to the logger
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class LoggingFilterOutputStream : FilterOutputStream {
	private readonly string msg;

	private readonly SimplifiedLog log;

	private readonly int chunkSize;

	private readonly AtomicInteger writeCount = new AtomicInteger(0);

	public LoggingFilterOutputStream(OutputStream @out, string msg, Logger log, PropertyResolver resolver) : this(@out, msg, log, CommonModuleProperties.HEXDUMP_CHUNK_SIZE.GetRequired(resolver).Value) {
	}

	public LoggingFilterOutputStream(OutputStream @out, string msg, Logger log, int chunkSize) : base(@out) {
		this.msg = msg;
		this.log = LoggingUtils.Wrap(log);
		this.chunkSize = chunkSize;
	}

	public override void Write(int b) {
		byte[] d = new byte[1];
		d[0] = (byte)b;
		Write(d, 0, 1);
	}

	public override void Write(byte[] b, int off, int len) {
		int count = writeCount.IncrementAndGet();
		BufferUtils.DumpHex(log, BufferUtils.DEFAULT_HEXDUMP_LEVEL, msg + "[" + count + "]", BufferUtils.DEFAULT_HEX_SEPARATOR, chunkSize, b, off, len);
		@out.Write(b, off, len);
	}
}
