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
namespace SshdSharp.Common.Util.Net;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class NetworkConnector : AbstractLoggingBean {
	public const string DEFAULT_HOST = "127.0.0.1";

	public static readonly long DEFAULT_CONNECT_TIMEOUT = TimeUnit.SECONDS.ToMillis(5L);

	public static readonly long DEFAULT_READ_TIMEOUT = TimeUnit.SECONDS.ToMillis(15L);

	private string protocol;

	private string host = DEFAULT_HOST;

	private int port;

	private long connectTimeout = DEFAULT_CONNECT_TIMEOUT;

	private long readTimeout = DEFAULT_READ_TIMEOUT;

	public NetworkConnector() {
	}

	public virtual string GetProtocol() {
		return protocol;
	}

	public virtual void SetProtocol(string protocol) {
		this.protocol = protocol;
	}

	public virtual string GetHost() {
		return host;
	}

	public virtual void SetHost(string host) {
		this.host = host;
	}

	public virtual int GetPort() {
		return port;
	}

	public virtual void SetPort(int port) {
		this.port = port;
	}

	public virtual long GetConnectTimeout() {
		return connectTimeout;
	}

	public virtual void SetConnectTimeout(long connectTimeout) {
		this.connectTimeout = connectTimeout;
	}

	public virtual long GetReadTimeout() {
		return readTimeout;
	}

	public virtual void SetReadTimeout(long readTimeout) {
		this.readTimeout = readTimeout;
	}

	public override string ToString() {
		return GetProtocol() + "://" + GetHost() + ":" + GetPort() + ";connect=" + GetConnectTimeout() + ";read=" + GetReadTimeout();
	}
}
