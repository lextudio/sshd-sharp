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
namespace SshdSharp.Common;

using Sharpen;

/// <summary>Provides the capability to attach in-memory attributes to the entity</summary>
[Sharpen.JavaName("AttributeStore")]
public interface IAttributeStore : IAttributeRepository {
	/// <summary>
	/// If the specified key is not already associated with a value (or is mapped to <c>null</c>), attempts to compute
	/// its value using the given mapping function and enters it into this map unless <c>null</c>.
	/// </summary>
	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="key">The key of the attribute; must not be <c>null</c>.</param>
	/// <param name="resolver">
	/// The (never <c>null</c>) mapping function to use if value not already mapped. If returns
	///                  <c>null</c> then value is not mapped to the provided key.
	/// </param>
	/// <returns>
	/// The resolved value - <c>null</c> if value not mapped and resolver did not return a
	///                  non-<c>null</c> value for it
	/// </returns>
	T ComputeAttributeIfAbsent<T>(IAttributeRepository.AttributeKey<T> key, Function<IAttributeRepository.AttributeKey<T>, T> resolver) {
		Objects.RequireNonNull<Function<IAttributeRepository.AttributeKey<T>, T>>(resolver, "No resolver provided");
		T value = GetAttribute<T>(key);
		if (value != null) {
			return value;
		}
		value = resolver.Apply(key);
		if (value == null) {
			return default;
		}
		SetAttribute<T>(key, value);
		return value;
	}

	/// <summary>Sets a user-defined attribute.</summary>
	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="key">The key of the attribute; must not be <c>null</c>.</param>
	/// <param name="value">The value of the attribute; must not be <c>null</c>.</param>
	/// <returns>The old value of the attribute; <c>null</c> if it is new.</returns>
	T SetAttribute<T>(IAttributeRepository.AttributeKey<T> key, T value);

	/// <summary>Removes the user-defined attribute</summary>
	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="key">The key of the attribute; must not be <c>null</c>.</param>
	/// <returns>The removed value; <c>null</c> if no previous value</returns>
	T RemoveAttribute<T>(IAttributeRepository.AttributeKey<T> key);

	/// <summary>Removes all currently stored user-defined attributes</summary>
	void ClearAttributes();
}
