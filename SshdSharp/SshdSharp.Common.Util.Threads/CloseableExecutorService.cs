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
using ICloseable = SshdSharp.Common.ICloseable;

[Sharpen.JavaName("CloseableExecutorService")]
public interface ICloseableExecutorService : ExecutorService, ICloseable {
	bool AwaitTermination(Duration timeout) {
		Objects.RequireNonNull<Duration>(timeout, "No timeout specified");
		return AwaitTermination(timeout.ToMillis(), TimeUnit.MILLISECONDS);
	}

	void Close() {
		try {
			ICloseable.Close(this);
		}
		catch (System.IO.IOException e) {
			throw new UncheckedIOException(e);
		}
	}

	void ICloseable.Close() {
		Close();
	}

	void AutoCloseable.Close() {
		Close();
	}
}
