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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface FilePasswordProvider {
	public class ResourceDecodeResult : Sharpen.Enum {
		/* Re-throw the decoding exception */
		public static readonly ResourceDecodeResult TERMINATE = (ResourceDecodeResult)new ResourceDecodeResult().Init("TERMINATE", 0);

		/* Try again the decoding process - including password prompt */
		public static readonly ResourceDecodeResult RETRY = (ResourceDecodeResult)new ResourceDecodeResult().Init("RETRY", 1);

		/* Skip attempt and see if can proceed without the key */
		public static readonly ResourceDecodeResult IGNORE = (ResourceDecodeResult)new ResourceDecodeResult().Init("IGNORE", 2);

		private static readonly ResourceDecodeResult[] values_ = { TERMINATE, RETRY, IGNORE };

		public static ResourceDecodeResult[] Values() {
			return (ResourceDecodeResult[])values_.Clone();
		}

		public static ResourceDecodeResult ValueOf(string name) {
			return (ResourceDecodeResult)Sharpen.Enum.ValueOf(typeof(ResourceDecodeResult), name);
		}

		public static readonly Set<FilePasswordProvider.ResourceDecodeResult> VALUES = Collections.UnmodifiableSet<FilePasswordProvider.ResourceDecodeResult>(EnumSet.AllOf<FilePasswordProvider.ResourceDecodeResult>(typeof(FilePasswordProvider.ResourceDecodeResult)));
	}

	/*
	 * An &quot;empty&quot; provider that returns {@code null} - i.e., unprotected key file
	 */
	public static readonly FilePasswordProvider EMPTY = new FilePasswordProviderLambda((session, resourceKey, retryIndex) => null);

	/*
	 * @param  session     The {@link SessionContext} for invoking this load command - may be {@code null} if not
	 *                     invoked within a session context (e.g., offline tool or session unknown).
	 * @param  resourceKey The resource key representing the <U>private</U> file
	 * @param  retryIndex  The zero-based index of the invocation for the specific resource (in case invoked several
	 *                     times for the same resource)
	 * @return             The password - if {@code null}/empty then no password is required
	 * @throws IOException if cannot resolve password
	 * @see                #handleDecodeAttemptResult(SessionContext, NamedResource, int, String, Exception)
	 */
	string GetPassword(SessionContext session, NamedResource resourceKey, int retryIndex);

	/*
	 * Invoked to inform the password provide about the decoding result. <b>Note:</b> any exception thrown from this
	 * method (including if called to inform about success) will be propagated instead of the original (if any was
	 * reported)
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  resourceKey              The resource key representing the <U>private</U> file
	 * @param  retryIndex               The zero-based index of the invocation for the specific resource (in case
	 *                                  invoked several times for the same resource). If success report, it indicates
	 *                                  the number of retries it took to succeed
	 * @param  password                 The password that was attempted
	 * @param  err                      The attempt result - {@code null} for success
	 * @return                          How to proceed in case of error - <u>ignored</u> if invoked in order to report
	 *                                  success. <b>Note:</b> {@code null} is same as
	 *                                  {@link ResourceDecodeResult#TERMINATE}.
	 * @throws IOException              If cannot resolve a new password
	 * @throws GeneralSecurityException If not attempting to resolve a new password
	 */
	FilePasswordProvider.ResourceDecodeResult HandleDecodeAttemptResult(SessionContext session, NamedResource resourceKey, int retryIndex, string password, System.Exception err) {
		return FilePasswordProvider.ResourceDecodeResult.TERMINATE;
	}

	/*
	 * Something that can produce a result given a password.
	 *
	 * @param <T> type of the result
	 */
	public interface Decoder<out T> {
		T Decode(string password);
	}

	public sealed class DecoderLambda<T>(System.Func<string, T> body) : Decoder<T> {
		public T Decode(string a0) {
			return body(a0);
		}
	}

	/*
	 * Obtains the password through {@link #getPassword(SessionContext, NamedResource, int)}, invokes the
	 * {@link Decoder} and then
	 * {@link #handleDecodeAttemptResult(SessionContext, NamedResource, int, String, Exception)} and then returns the
	 * decoded result. If the decoder fails and the {@link ResourceDecodeResult} is {@link ResourceDecodeResult#RETRY},
	 * the whole process is re-tried.
	 *
	 * @param  <T>                      Result type of the decoder
	 * @param  session                  {@link SessionContext}, may be {@code null}
	 * @param  resourceKey              {@link NamedResource} used for error reporting
	 * @param  decoder                  {@link Decoder} to produce the result given a password
	 * @return                          the decoder's result, or {@code null} if none
	 * @throws IOException              if an I/O problem occurs
	 * @throws GeneralSecurityException if the decoder throws it
	 */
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
