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
using ReflectionUtils = SshdSharp.Common.Util.ReflectionUtils;

/// <summary>Utility class for thread pools.</summary>
public sealed class ThreadUtils {
	/// <summary>Marks framework-internal threads.</summary>
	private static readonly ThreadLocal<bool?> IS_INTERNAL_THREAD = new ThreadLocal<bool?>();

	private ThreadUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <summary>
	/// Runs a piece of code given as a <c>Callable</c> with a flag set indicating that the executing thread is an
	/// Apache MINA sshd framework-internal thread.
	/// </summary>
	/// <typeparam name="V">return type</typeparam>
	/// <param name="code">code to run</param>
	/// <returns>the result of <c>code</c></returns>
	/// <exception cref="System.Exception">propagated from <c>code.call()</c></exception>
	/// <seealso cref="ThreadUtils.IsInternalThread"/>
	public static V RunAsInternal<V>(Callable<V> code) {
		if (IsInternalThread()) {
			return code.Call();
		}
		try {
			IS_INTERNAL_THREAD.Set(Boolean.TRUE);
			return code.Call();
		}
		finally {
			IS_INTERNAL_THREAD.Remove();
		}
	}

	/// <summary>
	/// Runs an <see cref="global::SshdSharp.Common.Util.Io.Functors.IIOFunction{T,R}"/> with a flag set indicating that the executing thread is an Apache MINA sshd
	/// framework-internal thread.
	/// </summary>
	/// <typeparam name="T">parameter type</typeparam>
	/// <typeparam name="V">return type</typeparam>
	/// <param name="param">parameter for the function</param>
	/// <param name="code">function to run</param>
	/// <returns>the result of <c>code</c></returns>
	/// <exception cref="System.IO.IOException">propagated from <c>code.apply()</c></exception>
	/// <seealso cref="ThreadUtils.IsInternalThread"/>
	public static V RunAsInternal<T, V>(T param, global::SshdSharp.Common.Util.Io.Functors.IIOFunction<T, V> code) {
		if (IsInternalThread()) {
			return code.Apply(param);
		}
		try {
			IS_INTERNAL_THREAD.Set(Boolean.TRUE);
			return code.Apply(param);
		}
		finally {
			IS_INTERNAL_THREAD.Remove();
		}
	}

	/// <summary>Tells whether the calling thread is an Apache MINA sshd framework-internal thread.</summary>
	/// <returns><c>true</c> if the thread is considered internal to the framework; <c>false</c> if not</returns>
	/// <seealso cref="ThreadUtils.RunAsInternal"/>
	public static bool IsInternalThread() {
		return Boolean.TRUE.Equals(IS_INTERNAL_THREAD.Get());
	}

	/// <summary>
	/// Wraps an <see cref="ICloseableExecutorService"/> in such a way as to &quot;protect&quot; it for calls to the
	/// <c>CloseableExecutorService.shutdown()</c> or <c>CloseableExecutorService.shutdownNow()</c>. All other calls
	/// are delegated as-is to the original service. Note: the exposed wrapped proxy will answer correctly the
	/// <c>CloseableExecutorService.isShutdown()</c> query if indeed one of the <c>shutdown</c> methods was invoked.
	/// </summary>
	/// <param name="executorService">The original service - ignored if <c>null</c></param>
	/// <param name="shutdownOnExit">If <c>true</c> then it is OK to shutdown the executor so no wrapping takes place.</param>
	/// <returns>
	/// Either the original service or a wrapped one - depending on the value of the
	///                         <c>shutdownOnExit</c> parameter
	/// </returns>
	public static ICloseableExecutorService ProtectExecutorServiceShutdown(ICloseableExecutorService executorService, bool shutdownOnExit) {
		if (executorService == null || shutdownOnExit || executorService is NoCloseExecutor) {
			return executorService;
		}
		return new NoCloseExecutor(executorService);
	}

	public static ICloseableExecutorService NoClose(ICloseableExecutorService executorService) {
		return ProtectExecutorServiceShutdown(executorService, false);
	}

	public static ClassLoader ResolveDefaultClassLoader(object anchor) {
		return ResolveDefaultClassLoader((anchor == null) ? null : anchor.GetType());
	}

	public static Iterable<ClassLoader> ResolveDefaultClassLoaders(object anchor) {
		return ResolveDefaultClassLoaders((anchor == null) ? null : anchor.GetType());
	}

	public static Iterable<ClassLoader> ResolveDefaultClassLoaders(System.Type anchor) {
		return new IterableLambda<ClassLoader>(() => IterateDefaultClassLoaders(anchor));
	}

	public static System.Type ResolveDefaultClass(System.Type anchor, string className) {
		return ResolveDefaultClass(ResolveDefaultClassLoaders(anchor), className);
	}

	public static System.Type ResolveDefaultClass(Iterable<ClassLoader> cls, string className) {
		foreach (ClassLoader cl in cls) {
			try {
				return cl.LoadClass(className);
			}
			catch (System.Exception ignored) {
				// Ignore
			}
		}
		return null;
	}

	public static T CreateDefaultInstance<T>(System.Type anchor, System.Type targetType, string className) {
		return CreateDefaultInstance<T>(ResolveDefaultClassLoaders(anchor), targetType, className);
	}

	public static T CreateDefaultInstance<T>(ClassLoader cl, System.Type targetType, string className) {
		System.Type instanceType = cl.LoadClass(className);
		return ReflectionUtils.NewInstance<T>(instanceType, targetType);
	}

	public static T CreateDefaultInstance<T>(Iterable<ClassLoader> cls, System.Type targetType, string className) {
		foreach (ClassLoader cl in cls) {
			try {
				return CreateDefaultInstance<T>(cl, targetType, className);
			}
			catch (ClassNotFoundException e) {
				// Ignore
			}
		}
		throw new ClassNotFoundException(className);
	}

	/// <summary>Attempts to find the most suitable <c>ClassLoader</c> as follows:</summary>
	/// <param name="anchor">
	/// The anchor <c>Class</c> to use if no current thread context class loader - ignored if
	///                <c>null</c>
	/// </param>
	/// <returns>
	/// The resolved <c>ClassLoader</c> - Note: might still be <c>null</c> if went all the way
	///                &quot;down&quot; to the system class loader and it was also <c>null</c>.
	/// </returns>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>
	/// <para>
	/// Check the <c>Thread.getContextClassLoader()</c> value
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// If no thread context class loader then check the anchor class (if given) for its class loader
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// If still no loader available, then use <c>ClassLoader.getSystemClassLoader()</c>
	/// </para>
	/// </description></item>
	/// </list>
	/// </remarks>
	public static ClassLoader ResolveDefaultClassLoader(System.Type anchor) {
		Thread thread = Thread.CurrentThread();
		ClassLoader cl = thread.GetContextClassLoader();
		if (cl != null) {
			return cl;
		}
		if (anchor != null) {
			cl = anchor.GetClassLoader();
		}
		if (cl == null) {
			// can happen for core Java classes
			cl = ClassLoader.GetSystemClassLoader();
		}
		return cl;
	}

	internal sealed class Iterator_1 : Iterator<ClassLoader> {
		internal Iterator_1(System.Type val_effectiveAnchor) {
			this.val_effectiveAnchor = val_effectiveAnchor;
			Init_();
		}

		internal List<Supplier<ClassLoader>> suppliers;

		internal int index;

		public bool HasNext() {
			for (; index < suppliers.Size(); index++) {
				Supplier<ClassLoader> scl = suppliers.Get(index);
				ClassLoader cl = scl.Get();
				if (cl != null) {
					return true;
				}
			}
			return false;
		}

		public ClassLoader Next() {
			if (index >= suppliers.Size()) {
				throw new NoSuchElementException("All elements exhausted");
			}
			Supplier<ClassLoader> scl = suppliers.Get(index);
			index++;
			return scl.Get();
		}

		private void Init_() {
			suppliers = Arrays.AsList<Supplier<ClassLoader>>(new SupplierLambda<ClassLoader>(() => {
				Thread thread = Thread.CurrentThread();
				return thread.GetContextClassLoader();
			}), new SupplierLambda<ClassLoader>(() => val_effectiveAnchor.GetClassLoader()), new SupplierLambda<ClassLoader>(() => ClassLoader.GetSystemClassLoader()));
		}

		internal readonly System.Type val_effectiveAnchor;
	}

	public static Iterator<ClassLoader> IterateDefaultClassLoaders(System.Type anchor) {
		System.Type effectiveAnchor = (anchor == null) ? typeof(ThreadUtils) : anchor;
		return new Iterator_1(effectiveAnchor);
	}

	public static ICloseableExecutorService NewFixedThreadPoolIf(ICloseableExecutorService executorService, string poolName, int nThreads) {
		return executorService == null ? NewFixedThreadPool(poolName, nThreads) : executorService;
	}

	public static ICloseableExecutorService NewFixedThreadPool(string poolName, int nThreads) {
		return new SshThreadPoolExecutor(nThreads, nThreads, 0L, TimeUnit.MILLISECONDS, new LinkedBlockingQueue<Runnable>(), new SshdThreadFactory(poolName), new ThreadPoolExecutor.CallerRunsPolicy());
	}

	public static ICloseableExecutorService NewCachedThreadPoolIf(ICloseableExecutorService executorService, string poolName) {
		return executorService == null ? NewCachedThreadPool(poolName) : executorService;
	}

	public static ICloseableExecutorService NewCachedThreadPool(string poolName) {
		return new SshThreadPoolExecutor(0, Integer.MAX_VALUE, 60L, TimeUnit.SECONDS, new SynchronousQueue<Runnable>(), new SshdThreadFactory(poolName), new ThreadPoolExecutor.CallerRunsPolicy());
	}

	public static ScheduledExecutorService NewSingleThreadScheduledExecutor(string poolName) {
		return new ScheduledThreadPoolExecutor(1, new SshdThreadFactory(poolName));
	}

	public static ICloseableExecutorService NewSingleThreadExecutor(string poolName) {
		return NewFixedThreadPool(poolName, 1);
	}
}
