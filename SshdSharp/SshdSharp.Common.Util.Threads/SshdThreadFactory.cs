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
namespace SshdSharp.Common.Util.Threads;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;

/*
 * Default {@link ThreadFactory} used by {@link ThreadUtils} to create thread pools if user did provide one
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SshdThreadFactory : AbstractLoggingBean, ThreadFactory {
	private readonly ThreadGroup group;

	private readonly AtomicInteger threadNumber = new AtomicInteger(1);

	private readonly string namePrefix;

	public SshdThreadFactory(string name) {
		group = Thread.CurrentThread().GetThreadGroup();
		string effectiveName = name.Replace(' ', '-');
		namePrefix = "sshd-" + effectiveName + "-thread-";
	}

	public virtual Thread NewThread(Runnable r) {
		Thread t = new Thread(group, r, namePrefix + threadNumber.GetAndIncrement());
		if (!t.IsDaemon()) {
			t.SetDaemon(true);
		}
		if (t.GetPriority() != Thread.NORM_PRIORITY) {
			t.SetPriority(Thread.NORM_PRIORITY);
		}
		if (log.IsTraceEnabled()) {
			log.Trace("newThread({})[{}] runnable={}", group, t.GetName(), r);
		}
		return t;
	}
}
