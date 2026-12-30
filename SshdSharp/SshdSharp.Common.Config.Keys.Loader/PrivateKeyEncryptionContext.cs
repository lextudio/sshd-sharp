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
namespace SshdSharp.Common.Config.Keys.Loader;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using MutablePassword = SshdSharp.Common.Auth.MutablePassword;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PrivateKeyEncryptionContext : MutablePassword {
	public const string DEFAULT_CIPHER_MODE = "CBC";

	private static readonly Map<string, PrivateKeyObfuscator> OBFUSCATORS = Stream.Of<PrivateKeyObfuscator>(AESPrivateKeyObfuscator.INSTANCE, DESPrivateKeyObfuscator.INSTANCE).Collect<TreeMap<string, PrivateKeyObfuscator>, object>(Collectors.ToMap<PrivateKeyObfuscator, string, PrivateKeyObfuscator, TreeMap<string, PrivateKeyObfuscator>>(new FunctionLambda<PrivateKeyObfuscator, string>((a0_) => a0_.GetCipherName()), Function.Identity<PrivateKeyObfuscator>(), MapEntryUtils.ThrowingMerger<PrivateKeyObfuscator>(), new SupplierLambda<TreeMap<string, PrivateKeyObfuscator>>(() => new TreeMap<string, PrivateKeyObfuscator>(Strings.CASE_INSENSITIVE_ORDER))));

	private string cipherName;

	private string cipherType;

	private string cipherMode = DEFAULT_CIPHER_MODE;

	private string password;

	private byte[] initVector;

	private PrivateKeyObfuscator obfuscator;

	public PrivateKeyEncryptionContext() {
	}

	public PrivateKeyEncryptionContext(string algInfo) {
		ParseAlgorithmInfo(algInfo);
	}

	public virtual string GetCipherName() {
		return cipherName;
	}

	public virtual void SetCipherName(string value) {
		cipherName = value;
	}

	public virtual string GetCipherType() {
		return cipherType;
	}

	public virtual void SetCipherType(string value) {
		cipherType = value;
	}

	public virtual string GetCipherMode() {
		return cipherMode;
	}

	public virtual void SetCipherMode(string value) {
		cipherMode = value;
	}

	public virtual string GetPassword() {
		return password;
	}

	public virtual void SetPassword(string value) {
		password = value;
	}

	public virtual byte[] GetInitVector() {
		return initVector;
	}

	public virtual void SetInitVector(params byte[] values) {
		initVector = values;
	}

	public virtual PrivateKeyObfuscator GetPrivateKeyObfuscator() {
		return obfuscator;
	}

	public virtual void SetPrivateKeyObfuscator(PrivateKeyObfuscator value) {
		obfuscator = value;
	}

	public virtual PrivateKeyObfuscator ResolvePrivateKeyObfuscator() {
		PrivateKeyObfuscator value = GetPrivateKeyObfuscator();
		if (value != null) {
			return value;
		}
		return GetRegisteredPrivateKeyObfuscator(GetCipherName());
	}

	public static PrivateKeyObfuscator RegisterPrivateKeyObfuscator(PrivateKeyObfuscator o) {
		return RegisterPrivateKeyObfuscator(Objects.RequireNonNull<PrivateKeyObfuscator>(o, "No instance provided").GetCipherName(), o);
	}

	public static PrivateKeyObfuscator RegisterPrivateKeyObfuscator(string cipherName, PrivateKeyObfuscator o) {
		ValidateUtils.CheckNotNullAndNotEmpty(cipherName, "No cipher name");
		Objects.RequireNonNull<PrivateKeyObfuscator>(o, "No instance provided");
		lock (OBFUSCATORS) {
			return OBFUSCATORS.Put(cipherName, o);
		}
	}

	public static bool UnregisterPrivateKeyObfuscator(PrivateKeyObfuscator o) {
		Objects.RequireNonNull<PrivateKeyObfuscator>(o, "No instance provided");
		string cipherName = o.GetCipherName();
		ValidateUtils.CheckNotNullAndNotEmpty(cipherName, "No cipher name");
		lock (OBFUSCATORS) {
			PrivateKeyObfuscator prev = OBFUSCATORS.Get(cipherName);
			if (prev != o) {
				return false;
			}
			OBFUSCATORS.Remove(cipherName);
		}
		return true;
	}

	public static PrivateKeyObfuscator UnregisterPrivateKeyObfuscator(string cipherName) {
		ValidateUtils.CheckNotNullAndNotEmpty(cipherName, "No cipher name");
		lock (OBFUSCATORS) {
			return OBFUSCATORS.Remove(cipherName);
		}
	}

	public static PrivateKeyObfuscator GetRegisteredPrivateKeyObfuscator(string cipherName) {
		if (GenericUtils.IsEmpty(Strings.Chars(cipherName))) {
			return null;
		}
		lock (OBFUSCATORS) {
			return OBFUSCATORS.Get(cipherName);
		}
	}

	public static NavigableSet<string> GetRegisteredPrivateKeyObfuscatorCiphers() {
		lock (OBFUSCATORS) {
			Collection<string> names = OBFUSCATORS.KeySet();
			return GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, names);
		}
	}

	public static List<PrivateKeyObfuscator> GetRegisteredPrivateKeyObfuscators() {
		lock (OBFUSCATORS) {
			Collection<PrivateKeyObfuscator> l = OBFUSCATORS.Values();
			if (GenericUtils.IsEmpty(l)) {
				return Collections.EmptyList<PrivateKeyObfuscator>();
			}
			else {
				return new ArrayList<PrivateKeyObfuscator>(l);
			}
		}
	}

	/*
	 * @param  algInfo The algorithm info - format: <I>{@code name-type-mode}</I>
	 * @return         The updated context instance
	 * @see            #parseAlgorithmInfo(PrivateKeyEncryptionContext, String)
	 */
	public virtual PrivateKeyEncryptionContext ParseAlgorithmInfo(string algInfo) {
		return ParseAlgorithmInfo<PrivateKeyEncryptionContext>(this, algInfo);
	}

	public virtual PrivateKeyEncryptionContext Clone() {
		try {
			PrivateKeyEncryptionContext copy = ((PrivateKeyEncryptionContext)this.GetType().Cast(MemberwiseClone()));
			byte[] v = copy.GetInitVector();
			if (v != null) {
				v = ((byte[])v.Clone());
				copy.SetInitVector(v);
			}
			return copy;
		}
		catch (System.NotSupportedException e) {
			// unexpected
			throw new System.NotSupportedException("Failed to clone: " + ToString());
		}
	}

	public override int GetHashCode() {
		return GenericUtils.HashCode(GetCipherName(), Boolean.TRUE) + GenericUtils.HashCode(GetCipherType(), Boolean.TRUE) + GenericUtils.HashCode(GetCipherMode(), Boolean.TRUE) + Objects.HashCode(GetPassword()) + Arrays.HashCode(GetInitVector());
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		PrivateKeyEncryptionContext other = (PrivateKeyEncryptionContext)obj;
		return (GenericUtils.SafeCompare(GetCipherName(), other.GetCipherName(), false) == 0) && (GenericUtils.SafeCompare(GetCipherType(), other.GetCipherType(), false) == 0) && (GenericUtils.SafeCompare(GetCipherMode(), other.GetCipherMode(), false) == 0) && (GenericUtils.SafeCompare(GetPassword(), other.GetPassword(), true) == 0) && Arrays.Equals(GetInitVector(), other.GetInitVector());
	}

	public override string ToString() {
		return GenericUtils.Join<string>(new string[] { GetCipherName(), GetCipherType(), GetCipherMode() }, '-');
	}

	/*
	 * @param  <C>     Generic context type
	 * @param  context The {@link PrivateKeyEncryptionContext} to update
	 * @param  algInfo The algorithm info - format: {@code <I>name</I>-<I>type</I>-<I>mode</I>}
	 * @return         The updated context
	 */
	public static C ParseAlgorithmInfo<C>(C context, string algInfo) where C : PrivateKeyEncryptionContext {
		ValidateUtils.CheckNotNullAndNotEmpty(algInfo, "No encryption algorithm data");
		string[] cipherData = GenericUtils.Split(algInfo, '-');
		ValidateUtils.CheckTrue(cipherData.Length == 3, "Bad encryption algorithm data: %s", algInfo);
		context.SetCipherName(cipherData[0]);
		context.SetCipherType(cipherData[1]);
		context.SetCipherMode(cipherData[2]);
		return context;
	}

	public static PrivateKeyEncryptionContext NewPrivateKeyEncryptionContext(PrivateKeyObfuscator o, string password) {
		return InitializeObfuscator<PrivateKeyEncryptionContext>(new PrivateKeyEncryptionContext(), o, password);
	}

	public static C InitializeObfuscator<C>(C context, PrivateKeyObfuscator o, string password) where C : PrivateKeyEncryptionContext {
		context.SetCipherName(o.GetCipherName());
		context.SetPrivateKeyObfuscator(o);
		context.SetPassword(password);
		return context;
	}
}
