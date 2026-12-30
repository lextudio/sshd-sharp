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
namespace SshdSharp.Common.Auth;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Service = SshdSharp.Common.Service;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using Session = SshdSharp.Common.Session.Session;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractUserAuthServiceFactory : AbstractLoggingBean, ServiceFactory {
	public const string DEFAULT_NAME = "ssh-userauth";

	private readonly string name;

	protected internal AbstractUserAuthServiceFactory() : this(DEFAULT_NAME) {
	}

	protected internal AbstractUserAuthServiceFactory(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No factory name");
	}

	public string GetName() {
		return name;
	}

	public abstract Service Create(Session a0);
}
