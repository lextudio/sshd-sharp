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

/*
 * Utility class for thread pools.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class ThreadUtils {
	/*
	 * Marks framework-internal threads.
	 */
	private static readonly ThreadLocal<bool?> IS_INTERNAL_THREAD = new ThreadLocal<bool?>();

	private ThreadUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * Runs a piece of code given as a {@link Callable} with a flag set indicating that the executing thread is an
	 * Apache MINA sshd framework-internal thread.
	 *
	 * @param  <V>       return type
	 * @param  code      code to run
	 * @return           the result of {@code code}
	 * @throws Exception propagated from {@code code.call()}
	 * @see              #isInternalThread()
	 */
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

	/*
	 * Runs an {@link IOFunction} with a flag set indicating that the executing thread is an Apache MINA sshd
	 * framework-internal thread.
	 *
	 * @param  <T>         parameter type
	 * @param  <V>         return type
	 * @param  param       parameter for the function
	 * @param  code        function to run
	 * @return             the result of {@code code}
	 * @throws IOException propagated from {@code code.apply()}
	 * @see                #isInternalThread()
	 */
	public static V RunAsInternal<T, V>(T param, global::SshdSharp.Common.Util.Io.Functors.IOFunction<T, V> code) {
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

	/*
	 * Tells whether the calling thread is an Apache MINA sshd framework-internal thread.
	 *
	 * @return {@code true} if the thread is considered internal to the framework; {@code false} if not
	 * @see    #runAsInternal(Callable)
	 */
	public static bool IsInternalThread() {
		return Boolean.TRUE.Equals(IS_INTERNAL_THREAD.Get());
	}

	/*
	 * Wraps an {@link CloseableExecutorService} in such a way as to &quot;protect&quot; it for calls to the
	 * {@link CloseableExecutorService#shutdown()} or {@link CloseableExecutorService#shutdownNow()}. All other calls
	 * are delegated as-is to the original service. <B>Note:</B> the exposed wrapped proxy will answer correctly the
	 * {@link CloseableExecutorService#isShutdown()} query if indeed one of the {@code shutdown} methods was invoked.
	 *
	 * @param  executorService The original service - ignored if {@code null}
	 * @param  shutdownOnExit  If {@code true} then it is OK to shutdown the executor so no wrapping takes place.
	 * @return                 Either the original service or a wrapped one - depending on the value of the
	 *                         <tt>shutdownOnExit</tt> parameter
	 */
	public static CloseableExecutorService ProtectExecutorServiceShutdown(CloseableExecutorService executorService, bool shutdownOnExit) {
		if (executorService == null || shutdownOnExit || executorService is NoCloseExecutor) {
			return executorService;
		}
		return new NoCloseExecutor(executorService);
	}

	public static CloseableExecutorService NoClose(CloseableExecutorService executorService) {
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

	/*
	 * <P>
	 * Attempts to find the most suitable {@link ClassLoader} as follows:
	 * </P>
	 * <UL>
	 * <LI>
	 * <P>
	 * Check the {@link Thread#getContextClassLoader()} value
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * If no thread context class loader then check the anchor class (if given) for its class loader
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * If still no loader available, then use {@link ClassLoader#getSystemClassLoader()}
	 * </P>
	 * </LI>
	 * </UL>
	 *
	 * @param  anchor The anchor {@link Class} to use if no current thread context class loader - ignored if
	 *                {@code null}
	 *
	 * @return        The resolved {@link ClassLoader} - <B>Note:</B> might still be {@code null} if went all the way
	 *                &quot;down&quot; to the system class loader and it was also {@code null}.
	 */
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

	public static CloseableExecutorService NewFixedThreadPoolIf(CloseableExecutorService executorService, string poolName, int nThreads) {
		return executorService == null ? NewFixedThreadPool(poolName, nThreads) : executorService;
	}

	public static CloseableExecutorService NewFixedThreadPool(string poolName, int nThreads) {
		return new SshThreadPoolExecutor(nThreads, nThreads, 0L, TimeUnit.MILLISECONDS, new LinkedBlockingQueue<Runnable>(), new SshdThreadFactory(poolName), new ThreadPoolExecutor.CallerRunsPolicy());
	}

	public static CloseableExecutorService NewCachedThreadPoolIf(CloseableExecutorService executorService, string poolName) {
		return executorService == null ? NewCachedThreadPool(poolName) : executorService;
	}

	public static CloseableExecutorService NewCachedThreadPool(string poolName) {
		return new SshThreadPoolExecutor(0, Integer.MAX_VALUE, 60L, TimeUnit.SECONDS, new SynchronousQueue<Runnable>(), new SshdThreadFactory(poolName), new ThreadPoolExecutor.CallerRunsPolicy());
	}

	public static ScheduledExecutorService NewSingleThreadScheduledExecutor(string poolName) {
		return new ScheduledThreadPoolExecutor(1, new SshdThreadFactory(poolName));
	}

	public static CloseableExecutorService NewSingleThreadExecutor(string poolName) {
		return NewFixedThreadPool(poolName, 1);
	}
}
