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

public class PrivateKeyEncryptionContext : MutablePassword {
	[Sharpen.JavaName("DEFAULT_CIPHER_MODE")] public const string DefaultCipherMode = "CBC";

	[Sharpen.JavaName("OBFUSCATORS")] private static readonly Map<string, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator> Obfuscators = Stream.Of<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(AESPrivateKeyObfuscator.Instance, DESPrivateKeyObfuscator.Instance).Collect<TreeMap<string, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>, object>(Collectors.ToMap<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator, string, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator, TreeMap<string, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>>(new FunctionLambda<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator, string>((a0_) => a0_.CipherName), Function.Identity<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(), MapEntryUtils.ThrowingMerger<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(), new SupplierLambda<TreeMap<string, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>>(() => new TreeMap<string, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(Strings.CASE_INSENSITIVE_ORDER))));

	private string cipherName;

	private string cipherType;

	private string cipherMode = DefaultCipherMode;

	private string password;

	private byte[] initVector;

	private global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator obfuscator;

	public PrivateKeyEncryptionContext() {
	}

	public PrivateKeyEncryptionContext(string algInfo) {
		ParseAlgorithmInfo(algInfo);
	}

	public virtual string CipherName {
		get {
			return cipherName;
		}
		set {
			cipherName = value;
		}
	}

	public virtual string CipherType {
		get {
			return cipherType;
		}
		set {
			cipherType = value;
		}
	}

	public virtual string CipherMode {
		get {
			return cipherMode;
		}
		set {
			cipherMode = value;
		}
	}

	public virtual string Password => password;

	public virtual void SetPassword(string value) {
		password = value;
	}

	public virtual byte[] InitVector => initVector;

	public virtual void SetInitVector(params byte[] values) {
		initVector = values;
	}

	public virtual global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator PrivateKeyObfuscator {
		get {
			return obfuscator;
		}
		set {
			obfuscator = value;
		}
	}

	public virtual global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator ResolvePrivateKeyObfuscator() {
		global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator value = PrivateKeyObfuscator;
		if (value != null) {
			return value;
		}
		return GetRegisteredPrivateKeyObfuscator(CipherName);
	}

	public static global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator RegisterPrivateKeyObfuscator(global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator o) {
		return RegisterPrivateKeyObfuscator(Objects.RequireNonNull<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(o, "No instance provided").CipherName, o);
	}

	public static global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator RegisterPrivateKeyObfuscator(string cipherName, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator o) {
		ValidateUtils.CheckNotNullAndNotEmpty(cipherName, "No cipher name");
		Objects.RequireNonNull<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(o, "No instance provided");
		lock (Obfuscators) {
			return Obfuscators.Put(cipherName, o);
		}
	}

	public static bool UnregisterPrivateKeyObfuscator(global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator o) {
		Objects.RequireNonNull<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(o, "No instance provided");
		string cipherName = o.CipherName;
		ValidateUtils.CheckNotNullAndNotEmpty(cipherName, "No cipher name");
		lock (Obfuscators) {
			global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator prev = Obfuscators.Get(cipherName);
			if (prev != o) {
				return false;
			}
			Obfuscators.Remove(cipherName);
		}
		return true;
	}

	public static global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator UnregisterPrivateKeyObfuscator(string cipherName) {
		ValidateUtils.CheckNotNullAndNotEmpty(cipherName, "No cipher name");
		lock (Obfuscators) {
			return Obfuscators.Remove(cipherName);
		}
	}

	public static global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator GetRegisteredPrivateKeyObfuscator(string cipherName) {
		if (GenericUtils.IsEmpty(Strings.Chars(cipherName))) {
			return null;
		}
		lock (Obfuscators) {
			return Obfuscators.Get(cipherName);
		}
	}

	public static NavigableSet<string> GetRegisteredPrivateKeyObfuscatorCiphers() {
		lock (Obfuscators) {
			Collection<string> names = Obfuscators.KeySet();
			return GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, names);
		}
	}

	public static List<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator> GetRegisteredPrivateKeyObfuscators() {
		lock (Obfuscators) {
			Collection<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator> l = Obfuscators.Values();
			if (GenericUtils.IsEmpty(l)) {
				return Collections.EmptyList<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>();
			}
			else {
				return new ArrayList<global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator>(l);
			}
		}
	}

	/// <param name="algInfo">The algorithm info - format: <c>name-type-mode</c></param>
	/// <returns>The updated context instance</returns>
	/// <seealso cref="PrivateKeyEncryptionContext.ParseAlgorithmInfo"/>
	public virtual PrivateKeyEncryptionContext ParseAlgorithmInfo(string algInfo) {
		return ParseAlgorithmInfo<PrivateKeyEncryptionContext>(this, algInfo);
	}

	public virtual PrivateKeyEncryptionContext Clone() {
		try {
			PrivateKeyEncryptionContext copy = ((PrivateKeyEncryptionContext)this.GetType().Cast(MemberwiseClone()));
			byte[] v = copy.InitVector;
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
		return GenericUtils.HashCode(CipherName, Boolean.TRUE) + GenericUtils.HashCode(CipherType, Boolean.TRUE) + GenericUtils.HashCode(CipherMode, Boolean.TRUE) + Objects.HashCode(Password) + Arrays.HashCode(InitVector);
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
		return (GenericUtils.SafeCompare(CipherName, other.CipherName, false) == 0) && (GenericUtils.SafeCompare(CipherType, other.CipherType, false) == 0) && (GenericUtils.SafeCompare(CipherMode, other.CipherMode, false) == 0) && (GenericUtils.SafeCompare(Password, other.Password, true) == 0) && Arrays.Equals(InitVector, other.InitVector);
	}

	public override string ToString() {
		return GenericUtils.Join<string>(new string[] { CipherName, CipherType, CipherMode }, '-');
	}

	/// <typeparam name="C">Generic context type</typeparam>
	/// <param name="context">The <see cref="PrivateKeyEncryptionContext"/> to update</param>
	/// <param name="algInfo">
	/// The algorithm info - format: <c>&lt;I&gt;name&lt;/I&gt;-&lt;I&gt;type&lt;/I&gt;-&lt;I&gt;mode&lt;/I&gt;</c>
	/// </param>
	/// <returns>The updated context</returns>
	public static C ParseAlgorithmInfo<C>(C context, string algInfo) where C : PrivateKeyEncryptionContext {
		ValidateUtils.CheckNotNullAndNotEmpty(algInfo, "No encryption algorithm data");
		string[] cipherData = GenericUtils.Split(algInfo, '-');
		ValidateUtils.CheckTrue(cipherData.Length == 3, "Bad encryption algorithm data: %s", algInfo);
		context.CipherName = cipherData[0];
		context.CipherType = cipherData[1];
		context.CipherMode = cipherData[2];
		return context;
	}

	public static PrivateKeyEncryptionContext NewPrivateKeyEncryptionContext(global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator o, string password) {
		return InitializeObfuscator<PrivateKeyEncryptionContext>(new PrivateKeyEncryptionContext(), o, password);
	}

	public static C InitializeObfuscator<C>(C context, global::SshdSharp.Common.Config.Keys.Loader.PrivateKeyObfuscator o, string password) where C : PrivateKeyEncryptionContext {
		context.CipherName = o.CipherName;
		context.PrivateKeyObfuscator = o;
		context.SetPassword(password);
		return context;
	}
}
