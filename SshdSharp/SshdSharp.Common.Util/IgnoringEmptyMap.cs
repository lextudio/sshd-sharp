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
namespace SshdSharp.Common.Util;

using Sharpen;

/*
 * A dummy map that ignores all {@code put/remove} calls
 *
 * @param  <K> Key type
 * @param  <V> Value type
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class IgnoringEmptyMap<K, V> : AbstractMap<K, V> {
	public IgnoringEmptyMap() {
	}

	public override int Size() {
		return 0;
	}

	public override bool IsEmpty() {
		return true;
	}

	public override bool ContainsValue(object value) {
		Objects.RequireNonNull<object>(value, "No value provided");
		return false;
	}

	public override bool ContainsKey(object key) {
		Objects.RequireNonNull<object>(key, "No key provided");
		return false;
	}

	public override V Get(object key) {
		Objects.RequireNonNull<object>(key, "No key provided");
		return default;
	}

	public override V Put(K key, V value) {
		Objects.RequireNonNull<K>(key, "No key provided");
		Objects.RequireNonNull<V>(value, "No value provided");
		return default;
	}

	public override V Remove(object key) {
		Objects.RequireNonNull<object>(key, "No key provided");
		return default;
	}

	public override void Clear() {
		// ignored
	}

	public override Set<K> KeySet() {
		return Collections.EmptySet<K>();
	}

	public override Collection<V> Values() {
		return Collections.EmptyList<V>();
	}

	public override bool Equals(object o) {
		return o != null && o.GetType() == this.GetType();
	}

	public override int GetHashCode() {
		return 0;
	}

	public override string ToString() {
		return "{}";
	}

	public override Set<Map.Entry<K, V>> EntrySet() {
		return Collections.EmptySet<Map.Entry<K, V>>();
	}
}

public static class IgnoringEmptyMap {
	public static IgnoringEmptyMap<K, V> GetInstance<K, V>() {
		return new IgnoringEmptyMap<K, V>();
	}
}
