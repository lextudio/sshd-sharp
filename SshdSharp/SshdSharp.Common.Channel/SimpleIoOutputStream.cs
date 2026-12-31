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
namespace SshdSharp.Common.Channel;

using Sharpen;
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IIoOutputStream = SshdSharp.Common.Io.IIoOutputStream;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;

/// <summary>
/// An implementation of <see cref="IIoOutputStream"/> using a synchronous <see cref="ChannelOutputStream"/>.
/// </summary>
public class SimpleIoOutputStream : AbstractCloseable, IIoOutputStream {
	protected internal readonly ChannelOutputStream os;

	public SimpleIoOutputStream(ChannelOutputStream os) {
		this.os = os;
	}

	protected internal override void DoCloseImmediately() {
		IoUtils.CloseQuietly(os);
		base.DoCloseImmediately();
	}

	public virtual IIoWriteFuture WriteBuffer(Buffer buffer) {
		os.Write(buffer.Array(), buffer.Rpos(), buffer.Available());
		os.Flush();
		SimpleIoOutputStream.DefaultIoWriteFuture f = new SimpleIoOutputStream.DefaultIoWriteFuture(this, null);
		f.Value = true;
		return f;
	}

	protected internal class DefaultIoWriteFuture : AbstractIoWriteFuture {
		public DefaultIoWriteFuture(object id, object @lock) : base(id, @lock) {
		}
	}
}
