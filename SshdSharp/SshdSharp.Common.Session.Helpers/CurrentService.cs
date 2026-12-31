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
namespace SshdSharp.Common.Session.Helpers;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Session = SshdSharp.Common.Session.Session;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Holds the current SSH service for a {@link Session}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CurrentService {
	/* The session this {@link CurrentService} belongs to. */
	protected internal readonly Session session;

	private string currentName;

	private global::SshdSharp.Common.Service currentService;

	/*
	 * Creates a new {@link CurrentService} instance belonging to the given {@link Session}.
	 *
	 * @param session {@link Session} the instance belongs to
	 */
	protected internal CurrentService(Session session) {
		this.session = Objects.RequireNonNull<Session>(session, "No session given");
	}

	/*
	 * Retrieves the name of the current service.
	 *
	 * @return the name, or {@code null} if none is set
	 */
	public virtual string Name {
		get {
			lock (this) {
				return currentName;
			}
		}
	}

	/*
	 * Retrieves the current service.
	 *
	 * @return the current service, or {@code null} if none is set
	 */
	public virtual global::SshdSharp.Common.Service Service {
		get {
			lock (this) {
				return currentService;
			}
		}
	}

	/*
	 * Sets the current service and its name, and optionally starts the service.
	 *
	 * @param service {@link Service} to set
	 * @param name    Name of the service (the name of the {@link ServiceFactory} that created it)
	 * @param start   whether to start the service
	 */
	public virtual void Set(global::SshdSharp.Common.Service service, string name, bool start) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No service name specified");
		Objects.RequireNonNull<global::SshdSharp.Common.Service>(service, "No service specified");
		lock (this) {
			currentName = name;
			currentService = service;
		}
		if (start) {
			service.Start();
		}
	}

	/*
	 * Starts the current service.
	 */
	public virtual void Start() {
		global::SshdSharp.Common.Service current = Service;
		ValidateUtils.CheckState(current != null, "No current SSH service; cannot start");
		current.Start();
	}

	/*
	 * Processes a service request.
	 *
	 * @param  cmd       the command
	 * @param  buffer    the data received with the command
	 * @return           {@code true} if a current service is set, {@code false} if no current service exists
	 * @throws Exception when the current service fails
	 */
	public virtual bool Process(int cmd, Buffer buffer) {
		global::SshdSharp.Common.Service current = Service;
		if (current != null) {
			current.Process(cmd, buffer);
			return true;
		}
		return false;
	}
}
