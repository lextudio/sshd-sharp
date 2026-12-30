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
namespace SshdSharp.Server.Channel;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ChannelPipedInputStream = SshdSharp.Common.Channel.ChannelPipedInputStream;
using ChannelPipedOutputStream = SshdSharp.Common.Channel.ChannelPipedOutputStream;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using LoggingFilterOutputStream = SshdSharp.Common.Util.Io.Output.LoggingFilterOutputStream;
using PropertyResolver = SshdSharp.Common.PropertyResolver;

/*
 * {@link ChannelDataReceiver} that buffers the received data into byte buffer and provides an {@link InputStream} to
 * consume them.
 *
 * @author Kohsuke Kawaguchi
 */
public class PipeDataReceiver : AbstractLoggingBean, ChannelDataReceiver {
	private InputStream @in;

	private OutputStream @out;

	public PipeDataReceiver(PropertyResolver resolver, LocalWindow localWindow) {
		ChannelPipedInputStream @in = new ChannelPipedInputStream(resolver, localWindow);
		this.@in = @in;
		this.@out = new ChannelPipedOutputStream(@in);
		if (log.IsTraceEnabled()) {
			@out = new LoggingFilterOutputStream(@out, "IN(" + resolver + "): ", log, resolver);
		}
	}

	public virtual InputStream GetIn() {
		return @in;
	}

	public virtual void Close() {
		@out.Close();
	}

	public virtual int Data(ChannelSession channel, byte[] buf, int start, int len) {
		@out.Write(buf, start, len);
		return 0;
		// ChannelPipedOutputStream calls consume method on its own, so here we return 0 to make the ends
		// meet.
	}
}
