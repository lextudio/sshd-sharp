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
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

[Sharpen.JavaName("FilePasswordProvider")]
public interface IFilePasswordProvider {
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

		public static readonly Set<IFilePasswordProvider.ResourceDecodeResult> VALUES = Collections.UnmodifiableSet<IFilePasswordProvider.ResourceDecodeResult>(EnumSet.AllOf<IFilePasswordProvider.ResourceDecodeResult>(typeof(IFilePasswordProvider.ResourceDecodeResult)));
	}

	/// <summary>An &quot;empty&quot; provider that returns <c>null</c> - i.e., unprotected key file</summary>
	[Sharpen.JavaName("EMPTY")] public static readonly IFilePasswordProvider Empty = new FilePasswordProviderLambda((session, resourceKey, retryIndex) => null);

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not
	///                     invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="resourceKey">The resource key representing the private file</param>
	/// <param name="retryIndex">
	/// The zero-based index of the invocation for the specific resource (in case invoked several
	///                     times for the same resource)
	/// </param>
	/// <returns>The password - if <c>null</c>/empty then no password is required</returns>
	/// <exception cref="System.IO.IOException">if cannot resolve password</exception>
	/// <seealso cref="IFilePasswordProvider.HandleDecodeAttemptResult"/>
	string GetPassword(ISessionContext session, INamedResource resourceKey, int retryIndex);

	/// <summary>
	/// Invoked to inform the password provide about the decoding result. Note: any exception thrown from this
	/// method (including if called to inform about success) will be propagated instead of the original (if any was
	/// reported)
	/// </summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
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
	///                                  <see cref="IFilePasswordProvider.ResourceDecodeResult.Terminate"/>.
	/// </returns>
	/// <exception cref="System.IO.IOException">If cannot resolve a new password</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If not attempting to resolve a new password</remarks>
	IFilePasswordProvider.ResourceDecodeResult HandleDecodeAttemptResult(ISessionContext session, INamedResource resourceKey, int retryIndex, string password, System.Exception err) {
		return IFilePasswordProvider.ResourceDecodeResult.Terminate;
	}

	/// <summary>Something that can produce a result given a password.</summary>
	/// <typeparam name="T">type of the result</typeparam>
	[Sharpen.JavaName("Decoder")]
	public interface IDecoder<out T> {
		T Decode(string password);
	}

	public sealed class DecoderLambda<T>(System.Func<string, T> body) : IDecoder<T> {
		public T Decode(string a0) {
			return body(a0);
		}
	}

	/// <summary>
	/// Obtains the password through <see cref="IFilePasswordProvider.GetPassword"/>, invokes the
	/// <see cref="IFilePasswordProvider.IDecoder{T}"/> and then
	/// <see cref="IFilePasswordProvider.HandleDecodeAttemptResult"/> and then returns the
	/// decoded result. If the decoder fails and the <see cref="IFilePasswordProvider.ResourceDecodeResult"/> is <see cref="IFilePasswordProvider.ResourceDecodeResult.Retry"/>,
	/// the whole process is re-tried.
	/// </summary>
	/// <typeparam name="T">Result type of the decoder</typeparam>
	/// <param name="session"><see cref="ISessionContext"/>, may be <c>null</c></param>
	/// <param name="resourceKey"><see cref="INamedResource"/> used for error reporting</param>
	/// <param name="decoder"><see cref="IFilePasswordProvider.IDecoder{T}"/> to produce the result given a password</param>
	/// <returns>the decoder's result, or <c>null</c> if none</returns>
	/// <exception cref="System.IO.IOException">if an I/O problem occurs</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> if the decoder throws it</remarks>
	T Decode<T>(ISessionContext session, INamedResource resourceKey, IFilePasswordProvider.IDecoder<T> decoder) {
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
				IFilePasswordProvider.ResourceDecodeResult result = HandleDecodeAttemptResult(session, resourceKey, retryCount, pwd, e);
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
				IFilePasswordProvider.ResourceDecodeResult result = HandleDecodeAttemptResult(session, resourceKey, retryCount, pwd, e);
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
				IFilePasswordProvider.ResourceDecodeResult result = HandleDecodeAttemptResult(session, resourceKey, retryCount, pwd, e);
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

	public static IFilePasswordProvider Of(string password) {
		return new FilePasswordProviderLambda((session, resource, index) => password);
	}
}

public sealed class FilePasswordProviderLambda(System.Func<ISessionContext, INamedResource, int, string> body) : IFilePasswordProvider {
	public string GetPassword(ISessionContext a0, INamedResource a1, int a2) {
		return body(a0, a1, a2);
	}
}
