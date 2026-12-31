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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;

public interface FilePasswordProvider {
	public class ResourceDecodeResult : Sharpen.Enum {
		/// <summary>Re-throw the decoding exception</summary>
		[Sharpen.JavaName("TERMINATE")] public static readonly ResourceDecodeResult Terminate = (ResourceDecodeResult)new ResourceDecodeResult().Init("TERMINATE", 0);

		/// <summary>Try again the decoding process - including password prompt</summary>
		[Sharpen.JavaName("RETRY")] public static readonly ResourceDecodeResult Retry = (ResourceDecodeResult)new ResourceDecodeResult().Init("RETRY", 1);

		/// <summary>Skip attempt and see if can proceed without the key</summary>
		[Sharpen.JavaName("IGNORE")] public static readonly ResourceDecodeResult Ignore = (ResourceDecodeResult)new ResourceDecodeResult().Init("IGNORE", 2);

		private static readonly ResourceDecodeResult[] values_ = { Terminate, Retry, Ignore };

		public static ResourceDecodeResult[] Values() {
			return (ResourceDecodeResult[])values_.Clone();
		}

		public static ResourceDecodeResult ValueOf(string name) {
			return (ResourceDecodeResult)Sharpen.Enum.ValueOf(typeof(ResourceDecodeResult), name);
		}

		public static readonly Set<FilePasswordProvider.ResourceDecodeResult> VALUES = Collections.UnmodifiableSet<FilePasswordProvider.ResourceDecodeResult>(EnumSet.AllOf<FilePasswordProvider.ResourceDecodeResult>(typeof(FilePasswordProvider.ResourceDecodeResult)));
	}

	/// <summary>An &quot;empty&quot; provider that returns <c>null</c> - i.e., unprotected key file</summary>
	[Sharpen.JavaName("EMPTY")] public static readonly FilePasswordProvider Empty = new FilePasswordProviderLambda((session, resourceKey, retryIndex) => null);

	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c> if not
	///                     invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="resourceKey">The resource key representing the private file</param>
	/// <param name="retryIndex">
	/// The zero-based index of the invocation for the specific resource (in case invoked several
	///                     times for the same resource)
	/// </param>
	/// <returns>The password - if <c>null</c>/empty then no password is required</returns>
	/// <exception cref="System.IO.IOException">if cannot resolve password</exception>
	/// <seealso cref="FilePasswordProvider.HandleDecodeAttemptResult"/>
	string GetPassword(SessionContext session, NamedResource resourceKey, int retryIndex);

	/// <summary>
	/// Invoked to inform the password provide about the decoding result. Note: any exception thrown from this
	/// method (including if called to inform about success) will be propagated instead of the original (if any was
	/// reported)
	/// </summary>
	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="resourceKey">The resource key representing the private file</param>
	/// <param name="retryIndex">
	/// The zero-based index of the invocation for the specific resource (in case
	///                                  invoked several times for the same resource). If success report, it indicates
	///                                  the number of retries it took to succeed
	/// </param>
	/// <param name="password">The password that was attempted</param>
	/// <param name="err">The attempt result - <c>null</c> for success</param>
	/// <returns>
	/// How to proceed in case of error - ignored if invoked in order to report
	///                                  success. Note: <c>null</c> is same as
	///                                  <see cref="FilePasswordProvider.ResourceDecodeResult.Terminate"/>.
	/// </returns>
	/// <exception cref="System.IO.IOException">If cannot resolve a new password</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If not attempting to resolve a new password</remarks>
	FilePasswordProvider.ResourceDecodeResult HandleDecodeAttemptResult(SessionContext session, NamedResource resourceKey, int retryIndex, string password, System.Exception err) {
		return FilePasswordProvider.ResourceDecodeResult.Terminate;
	}

	/// <summary>Something that can produce a result given a password.</summary>
	/// <typeparam name="T">type of the result</typeparam>
	public interface Decoder<out T> {
		T Decode(string password);
	}

	public sealed class DecoderLambda<T>(System.Func<string, T> body) : Decoder<T> {
		public T Decode(string a0) {
			return body(a0);
		}
	}

	/// <summary>
	/// Obtains the password through <see cref="FilePasswordProvider.GetPassword"/>, invokes the
	/// <see cref="FilePasswordProvider.Decoder{T}"/> and then
	/// <see cref="FilePasswordProvider.HandleDecodeAttemptResult"/> and then returns the
	/// decoded result. If the decoder fails and the <see cref="FilePasswordProvider.ResourceDecodeResult"/> is <see cref="FilePasswordProvider.ResourceDecodeResult.Retry"/>,
	/// the whole process is re-tried.
	/// </summary>
	/// <typeparam name="T">Result type of the decoder</typeparam>
	/// <param name="session"><see cref="SessionContext"/>, may be <c>null</c></param>
	/// <param name="resourceKey"><see cref="NamedResource"/> used for error reporting</param>
	/// <param name="decoder"><see cref="FilePasswordProvider.Decoder{T}"/> to produce the result given a password</param>
	/// <returns>the decoder's result, or <c>null</c> if none</returns>
	/// <exception cref="System.IO.IOException">if an I/O problem occurs</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> if the decoder throws it</remarks>
	T Decode<T>(SessionContext session, NamedResource resourceKey, FilePasswordProvider.Decoder<T> decoder) {
		for (int retryCount = 0; ; retryCount++) {
			string pwd = GetPassword(session, resourceKey, retryCount);
			if (GenericUtils.IsEmpty(Strings.Chars(pwd))) {
				throw new FailedLoginException("No password data for encrypted resource=" + resourceKey);
			}
			try {
				T result = decoder.Decode(pwd);
				HandleDecodeAttemptResult(session, resourceKey, retryCount, pwd, null);
				return result;
			}
			catch (System.IO.IOException e) {
				FilePasswordProvider.ResourceDecodeResult result = HandleDecodeAttemptResult(session, resourceKey, retryCount, pwd, e);
				if (result == null) {
					throw e;
				}
				switch (result.Ordinal()) {
				case 0 /* TERMINATE */:
					throw e;
				case 1 /* RETRY */:
					continue;
				case 2 /* IGNORE */:
					return default;
				default:
					throw new ProtocolException("Unsupported decode attempt result (" + result + ") for " + resourceKey);
				}
			}
			catch (GeneralSecurityException e) {
				FilePasswordProvider.ResourceDecodeResult result = HandleDecodeAttemptResult(session, resourceKey, retryCount, pwd, e);
				if (result == null) {
					throw e;
				}
				switch (result.Ordinal()) {
				case 0 /* TERMINATE */:
					throw e;
				case 1 /* RETRY */:
					continue;
				case 2 /* IGNORE */:
					return default;
				default:
					throw new ProtocolException("Unsupported decode attempt result (" + result + ") for " + resourceKey);
				}
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				FilePasswordProvider.ResourceDecodeResult result = HandleDecodeAttemptResult(session, resourceKey, retryCount, pwd, e);
				if (result == null) {
					throw e;
				}
				switch (result.Ordinal()) {
				case 0 /* TERMINATE */:
					throw e;
				case 1 /* RETRY */:
					continue;
				case 2 /* IGNORE */:
					return default;
				default:
					throw new ProtocolException("Unsupported decode attempt result (" + result + ") for " + resourceKey);
				}
			}
		}
	}

	public static FilePasswordProvider Of(string password) {
		return new FilePasswordProviderLambda((session, resource, index) => password);
	}
}

public sealed class FilePasswordProviderLambda(System.Func<SessionContext, NamedResource, int, string> body) : FilePasswordProvider {
	public string GetPassword(SessionContext a0, NamedResource a1, int a2) {
		return body(a0, a1, a2);
	}
}
