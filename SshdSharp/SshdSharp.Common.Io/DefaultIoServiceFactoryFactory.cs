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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using ReflectionUtils = SshdSharp.Common.Util.ReflectionUtils;

public class DefaultIoServiceFactoryFactory : AbstractIoServiceFactoryFactory {
	[Sharpen.JavaName("LOGGER")] private static readonly global::Sharpen.Logger Logger = LoggerFactory.GetLogger(typeof(DefaultIoServiceFactoryFactory));

	private IIoServiceFactoryFactory factory;

	protected internal DefaultIoServiceFactoryFactory() : this(null) {
	}

	protected internal DefaultIoServiceFactoryFactory(global::SshdSharp.Common.IFactory<ICloseableExecutorService> factory) : base(factory) {
	}

	public override IIoServiceFactory Create(IFactoryManager manager) {
		IIoServiceFactoryFactory factoryInstance = IoServiceProvider;
		return factoryInstance.Create(manager);
	}

	/// <summary>The actual <see cref="IIoServiceFactoryFactory"/> being delegated</summary>
	/// <value>The actual <see cref="IIoServiceFactoryFactory"/> being delegated</value>
	public virtual IIoServiceFactoryFactory IoServiceProvider {
		get {
			lock (this) {
				if (factory != null) {
					return factory;
				}
				factory = NewInstance<IIoServiceFactoryFactory>(typeof(IIoServiceFactoryFactory));
				if (factory == null) {
					factory = BuiltinIoServiceFactoryFactories.Nio2.Create();
					log.Info("No detected/configured IoServiceFactoryFactory; using {}", factory.GetType().GetSimpleName());
				}
				else {
					log.Info("Using {}", factory.GetType().GetSimpleName());
				}
				global::SshdSharp.Common.IFactory<ICloseableExecutorService> executorServiceFactory = ExecutorServiceFactory;
				if (executorServiceFactory != null) {
					factory.SetExecutorServiceFactory(executorServiceFactory);
				}
			}
			return factory;
		}
	}

	public static T NewInstance<T>(System.Type clazz) where T : IIoServiceFactoryFactory {
		string propName = clazz.GetName();
		string factory = JavaSystem.GetProperty(propName);
		if (!GenericUtils.IsEmpty(Strings.Chars(factory))) {
			return NewInstance<T>(clazz, factory);
		}
		Thread currentThread = Thread.CurrentThread();
		ClassLoader cl = currentThread.GetContextClassLoader();
		if (cl != null) {
			T t = TryLoad<T>(propName, ServiceLoader.Load<T>(clazz, cl));
			if (t != null) {
				return t;
			}
		}
		ClassLoader clDefault = (typeof(DefaultIoServiceFactoryFactory)).GetClassLoader();
		if (cl != clDefault) {
			T t = TryLoad<T>(propName, ServiceLoader.Load<T>(clazz, clDefault));
			if (t != null) {
				return t;
			}
		}
		return default;
	}

	public static T TryLoad<T>(string propName, ServiceLoader<T> loader) where T : IIoServiceFactoryFactory {
		Iterator<T> it = loader.Iterator();
		Deque<T> services = new LinkedList<T>();
		try {
			while (it.HasNext()) {
				try {
					T instance = it.Next();
					services.Add(instance);
				}
				catch (System.Exception t) {
					Logger.Warn("Exception while instantiating factory from ServiceLoader", t);
				}
			}
		}
		catch (System.Exception t) {
			Logger.Warn("Exception while loading factory from ServiceLoader", t);
		}
		int numDetected = services.Size();
		if (numDetected <= 0) {
			return default;
		}
		if (numDetected != 1) {
			Logger.Error("Multiple ({}) registered instances detected:", numDetected);
			foreach (T s in services) {
				Logger.Error("===> {}", s.GetType().GetName());
			}
			throw new System.InvalidOperationException("Multiple (" + numDetected + ")" + " registered " + (typeof(IIoServiceFactoryFactory)).GetSimpleName() + " instances detected." + " Please use -D" + propName + "=...factory class.. to select one" + " or remove the extra providers from the classpath");
		}
		return services.RemoveFirst();
	}

	public static T NewInstance<T>(System.Type clazz, string factory) where T : IIoServiceFactoryFactory {
		BuiltinIoServiceFactoryFactories builtin = BuiltinIoServiceFactoryFactories.FromFactoryName(factory);
		if (builtin != null) {
			IIoServiceFactoryFactory builtinInstance = builtin.Create();
			return ((T)clazz.Cast(builtinInstance));
		}
		Thread currentThread = Thread.CurrentThread();
		ClassLoader cl = currentThread.GetContextClassLoader();
		if (cl != null) {
			try {
				System.Type loaded = cl.LoadClass(factory);
				return ReflectionUtils.NewInstance<T>(loaded, clazz);
			}
			catch (System.Exception t) {
				Logger.Trace("Exception while loading factory " + factory, t);
			}
		}
		ClassLoader clDefault = (typeof(DefaultIoServiceFactoryFactory)).GetClassLoader();
		if (cl != clDefault) {
			try {
				System.Type loaded = clDefault.LoadClass(factory);
				return ReflectionUtils.NewInstance<T>(loaded, clazz);
			}
			catch (System.Exception t) {
				Logger.Trace("Exception while loading factory " + factory, t);
			}
		}
		throw new System.InvalidOperationException("Unable to create instance of class " + factory);
	}

	internal sealed class LazyDefaultIoServiceFactoryFactoryHolder {
		[Sharpen.JavaName("INSTANCE")] internal static readonly DefaultIoServiceFactoryFactory Instance = new DefaultIoServiceFactoryFactory();

		internal LazyDefaultIoServiceFactoryFactoryHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	public static DefaultIoServiceFactoryFactory GetDefaultIoServiceFactoryFactoryInstance() {
		return DefaultIoServiceFactoryFactory.LazyDefaultIoServiceFactoryFactoryHolder.Instance;
	}
}
