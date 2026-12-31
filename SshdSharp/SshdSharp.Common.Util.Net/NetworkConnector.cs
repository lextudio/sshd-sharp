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

	public virtual string Protocol {
		get {
			return protocol;
		}
		set {
			this.protocol = value;
		}
	}

	public virtual string Host {
		get {
			return host;
		}
		set {
			this.host = value;
		}
	}

	public virtual int Port {
		get {
			return port;
		}
		set {
			this.port = value;
		}
	}

	public virtual long ConnectTimeout {
		get {
			return connectTimeout;
		}
		set {
			this.connectTimeout = value;
		}
	}

	public virtual long ReadTimeout {
		get {
			return readTimeout;
		}
		set {
			this.readTimeout = value;
		}
	}

	public override string ToString() {
		return Protocol + "://" + Host + ":" + Port + ";connect=" + ConnectTimeout + ";read=" + ReadTimeout;
	}
}
