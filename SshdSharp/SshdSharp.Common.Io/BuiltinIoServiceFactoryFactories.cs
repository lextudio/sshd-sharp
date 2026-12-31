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
namespace SshdSharp.Common.Io;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;
using IOptionalFeature = SshdSharp.Common.IOptionalFeature;
using Nio2ServiceFactoryFactory = SshdSharp.Common.Io.Nio2.Nio2ServiceFactoryFactory;
using ReflectionUtils = SshdSharp.Common.Util.ReflectionUtils;

public class BuiltinIoServiceFactoryFactories : Sharpen.Enum, global::SshdSharp.Common.INamedFactory<IIoServiceFactoryFactory>, IOptionalFeature {
	[Sharpen.JavaName("NIO2")] public static readonly BuiltinIoServiceFactoryFactories Nio2 = (BuiltinIoServiceFactoryFactories)new BuiltinIoServiceFactoryFactories(typeof(Nio2ServiceFactoryFactory)).Init("NIO2", 0);

	[Sharpen.JavaName("MINA")] public static readonly BuiltinIoServiceFactoryFactories Mina = (BuiltinIoServiceFactoryFactories)new BuiltinIoServiceFactoryFactories("org.apache.sshd.mina.MinaServiceFactoryFactory").Init("MINA", 1);

	[Sharpen.JavaName("NETTY")] public static readonly BuiltinIoServiceFactoryFactories Netty = (BuiltinIoServiceFactoryFactories)new BuiltinIoServiceFactoryFactories("org.apache.sshd.netty.NettyIoServiceFactoryFactory").Init("NETTY", 2);

	private static readonly BuiltinIoServiceFactoryFactories[] values_ = { Nio2, Mina, Netty };

	public static BuiltinIoServiceFactoryFactories[] Values() {
		return (BuiltinIoServiceFactoryFactories[])values_.Clone();
	}

	public static BuiltinIoServiceFactoryFactories ValueOf(string name) {
		return (BuiltinIoServiceFactoryFactories)Sharpen.Enum.ValueOf(typeof(BuiltinIoServiceFactoryFactories), name);
	}

	public static readonly Set<BuiltinIoServiceFactoryFactories> VALUES = Collections.UnmodifiableSet<BuiltinIoServiceFactoryFactories>(EnumSet.AllOf<BuiltinIoServiceFactoryFactories>(typeof(BuiltinIoServiceFactoryFactories)));

	private readonly System.Type factoryClass;

	private readonly string factoryClassName;

	internal BuiltinIoServiceFactoryFactories(System.Type clazz) {
		factoryClass = clazz;
		factoryClassName = null;
	}

	internal BuiltinIoServiceFactoryFactories(string clazz) {
		factoryClass = null;
		factoryClassName = clazz;
	}

	public string FactoryClassName {
		get {
			if (factoryClass != null) {
				return factoryClass.GetName();
			}
			else {
				return factoryClassName;
			}
		}
	}

	public System.Type FactoryClass {
		get {
			if (factoryClass != null) {
				return factoryClass;
			}
			try {
				return (System.Type)Classes.ForName(factoryClassName, true, (typeof(BuiltinIoServiceFactoryFactories)).GetClassLoader());
			}
			catch (ClassNotFoundException e) {
				try {
					return (System.Type)Classes.ForName(factoryClassName, true, Thread.CurrentThread().GetContextClassLoader());
				}
				catch (ClassNotFoundException e1) {
					throw new System.InvalidOperationException(Throwables.TextOf(e), e);
				}
			}
		}
	}

	public string Name => ((Sharpen.Enum)this).Name().ToLowerCase();

	public IIoServiceFactoryFactory Create() {
		System.Type clazz = FactoryClass;
		try {
			return ReflectionUtils.NewInstance<IIoServiceFactoryFactory>(clazz, typeof(IIoServiceFactoryFactory));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) {
			throw new System.InvalidOperationException(Throwables.TextOf(e), e);
		}
	}

	public virtual bool IsSupported {
		get {
			try {
				return FactoryClass != null;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				return false;
			}
		}
	}

	public static BuiltinIoServiceFactoryFactories FromFactoryName(string name) {
		return INamedResource.FindByName<BuiltinIoServiceFactoryFactories>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	public static BuiltinIoServiceFactoryFactories FromFactoryClass(System.Type clazz) {
		if ((clazz == null) || (!(typeof(IIoServiceFactoryFactory)).IsAssignableFrom(clazz))) {
			return null;
		}
		foreach (BuiltinIoServiceFactoryFactories f in VALUES) {
			if (!f.IsSupported) {
				continue;
			}
			if (clazz.IsAssignableFrom(f.FactoryClass)) {
				return f;
			}
		}
		return null;
	}
}
