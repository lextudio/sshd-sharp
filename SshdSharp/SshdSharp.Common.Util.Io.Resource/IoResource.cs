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
namespace SshdSharp.Common.Util.Io.Resource;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;

/// <typeparam name="T">Type of resource</typeparam>
[Sharpen.JavaName("IoResource")]
public interface IIoResource<out T> : INamedResource, IResourceStreamProvider {
	/// <summary>The type of resource being represented</summary>
	/// <value>The type of resource being represented</value>
	System.Type ResourceType { get; }

	/// <summary>The resource value serving as basis for the provided data stream</summary>
	/// <value>The resource value serving as basis for the provided data stream</value>
	T ResourceValue { get; }
}

public static class IIoResource {
	/// <summary>Attempts to find the best wrapper for the resource</summary>
	/// <param name="resource">The resource object - ignored if <c>null</c></param>
	/// <returns>
	/// The best wrapper out of the supported ones (<c>null</c> if no initial
	///                                       resource)
	/// </returns>
	/// <exception cref="System.NotSupportedException">if no match found</exception>
	public static IIoResource<object> ForResource(object resource) {
		if (resource == null) {
			return null;
		}
		else if (resource is Path) {
			return new PathResource((Path)resource);
		}
		else if (resource is URL) {
			return new URLResource((URL)resource);
		}
		else if (resource is URI) {
			return new URIResource((URI)resource);
		}
		else {
			throw new System.NotSupportedException("Unsupported resource type " + resource.GetType().GetSimpleName() + ": " + resource);
		}
	}
}
