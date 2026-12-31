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
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using Session = SshdSharp.Common.Session.Session;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds the current SSH service for a <see cref="Session"/>.</summary>
public class CurrentService {
	/// <summary>The session this <see cref="CurrentService"/> belongs to.</summary>
	protected internal readonly Session session;

	private string currentName;

	private global::SshdSharp.Common.Service currentService;

	/// <summary>
	/// Creates a new <see cref="CurrentService"/> instance belonging to the given <see cref="Session"/>.
	/// </summary>
	/// <param name="session"><see cref="Session"/> the instance belongs to</param>
	protected internal CurrentService(Session session) {
		this.session = Objects.RequireNonNull<Session>(session, "No session given");
	}

	/// <summary>Retrieves the name of the current service.</summary>
	/// <value>the name, or <c>null</c> if none is set</value>
	public virtual string Name {
		get {
			lock (this) {
				return currentName;
			}
		}
	}

	/// <summary>Retrieves the current service.</summary>
	/// <value>the current service, or <c>null</c> if none is set</value>
	public virtual global::SshdSharp.Common.Service Service {
		get {
			lock (this) {
				return currentService;
			}
		}
	}

	/// <summary>Sets the current service and its name, and optionally starts the service.</summary>
	/// <param name="service"><see cref="global::SshdSharp.Common.Service"/> to set</param>
	/// <param name="name">Name of the service (the name of the <see cref="ServiceFactory"/> that created it)</param>
	/// <param name="start">whether to start the service</param>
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

	/// <summary>Starts the current service.</summary>
	public virtual void Start() {
		global::SshdSharp.Common.Service current = Service;
		ValidateUtils.CheckState(current != null, "No current SSH service; cannot start");
		current.Start();
	}

	/// <summary>Processes a service request.</summary>
	/// <param name="cmd">the command</param>
	/// <param name="buffer">the data received with the command</param>
	/// <returns><c>true</c> if a current service is set, <c>false</c> if no current service exists</returns>
	/// <exception cref="System.Exception">when the current service fails</exception>
	public virtual bool Process(int cmd, Buffer buffer) {
		global::SshdSharp.Common.Service current = Service;
		if (current != null) {
			current.Process(cmd, buffer);
			return true;
		}
		return false;
	}
}
