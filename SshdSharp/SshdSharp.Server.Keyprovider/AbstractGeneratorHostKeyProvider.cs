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
namespace SshdSharp.Server.Keyprovider;

using Sharpen;
using AbstractKeyPairProvider = SshdSharp.Common.Keyprovider.AbstractKeyPairProvider;
using BuiltinIdentities = SshdSharp.Common.Config.Keys.BuiltinIdentities;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAlgorithmNameProvider = SshdSharp.Common.IAlgorithmNameProvider;
using IKeySizeIndicator = SshdSharp.Common.Keyprovider.IKeySizeIndicator;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/// <summary>
/// Holds a single <c>KeyPair</c> which is generated the 1st time <see cref="AbstractGeneratorHostKeyProvider.LoadKeys"/> is called. If
/// there is a file backing it up and the file exists, the key is loaded from it. Otherwise a new key pair is generated
/// and saved (provided a path is configured and <see cref="AbstractGeneratorHostKeyProvider.IsOverwriteAllowed"/>
/// </summary>
public abstract class AbstractGeneratorHostKeyProvider : AbstractKeyPairProvider, IAlgorithmNameProvider, IKeySizeIndicator {
	[Sharpen.JavaName("DEFAULT_ALGORITHM")] public const string DefaultAlgorithm = "EC";

	[Sharpen.JavaName("DEFAULT_ALLOWED_TO_OVERWRITE")] public const bool DefaultAllowedToOverwrite = true;

	private readonly AtomicReference<Iterable<KeyPair>> keyPairHolder = new AtomicReference<Iterable<KeyPair>>();

	private global::Sharpen.Path path;

	private string algorithm = DefaultAlgorithm;

	private int keySize;

	private AlgorithmParameterSpec keySpec;

	private bool overwriteAllowed = DefaultAllowedToOverwrite;

	private bool enforceFilePermissions = true;

	protected internal AbstractGeneratorHostKeyProvider() {
	}

	public virtual global::Sharpen.Path Path {
		get {
			return path;
		}
		set {
			this.path = (value == null) ? null : value.ToAbsolutePath();
		}
	}

	public virtual string Algorithm => algorithm;

	public virtual void SetAlgorithm(string algorithm) {
		this.algorithm = algorithm;
	}

	public virtual int KeySize => keySize;

	public virtual void SetKeySize(int keySize) {
		this.keySize = keySize;
	}

	public virtual AlgorithmParameterSpec KeySpec {
		get {
			return keySpec;
		}
		set {
			this.keySpec = value;
		}
	}

	public virtual bool IsOverwriteAllowed {
		get {
			return overwriteAllowed;
		}
		set {
			this.overwriteAllowed = value;
		}
	}

	public virtual bool HasStrictFilePermissions() {
		return enforceFilePermissions;
	}

	/// <summary>
	/// Sets whether this <see cref="AbstractGeneratorHostKeyProvider"/> shall enforce that a newly created host key file has
	/// file access permissions that allow only the owner to access it. By default <c>true</c>.
	/// </summary>
	/// <param name="strict">whether to restrict file permissions to owner-only access</param>
	public virtual void SetStrictFilePermissions(bool strict) {
		this.enforceFilePermissions = strict;
	}

	public virtual void ClearLoadedKeys() {
		Iterable<KeyPair> ids;
		lock (keyPairHolder) {
			ids = keyPairHolder.GetAndSet(null);
		}
		if ((ids != null) && log.IsDebugEnabled()) {
			log.Debug("clearLoadedKeys({}) removed keys", Path);
		}
	}

	public override List<KeyPair> LoadKeys(ISessionContext session) {
		lock (this) {
			global::Sharpen.Path keyPath = Path;
			Iterable<KeyPair> ids;
			lock (keyPairHolder) {
				ids = keyPairHolder.Get();
				if (ids == null) {
					try {
						ids = ResolveKeyPairs(session, keyPath);
						if (ids != null) {
							keyPairHolder.Set(ids);
						}
					}
					catch (System.Exception t) when (!Sharpen.Throwables.IsError(t)) {
						Warn("loadKeys({}) Failed ({}) to resolve: {}", keyPath, t.GetType().GetSimpleName(), t.Message, t);
					}
				}
			}
			List<KeyPair> pairs = Collections.EmptyList<KeyPair>();
			if (ids is List<KeyPair>) {
				pairs = (List<KeyPair>)(object)ids;
			}
			else if (ids != null) {
				pairs = new ArrayList<KeyPair>();
				foreach (KeyPair kp in ids) {
					if (kp == null) {
						continue;
					}
					pairs.Add(kp);
				}
			}
			return pairs;
		}
	}

	protected internal virtual Iterable<KeyPair> ResolveKeyPairs(ISessionContext session, global::Sharpen.Path keyPath) {
		string alg = Algorithm;
		if (keyPath != null) {
			try {
				Iterable<KeyPair> ids = LoadFromFile(session, alg, keyPath);
				KeyPair kp = GenericUtils.Head<KeyPair>(ids);
				if (kp != null) {
					return ids;
				}
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				Warn("resolveKeyPair({}) Failed ({}) to load: {}", keyPath, e.GetType().GetSimpleName(), e.Message, e);
			}
		}
		// either no file specified or no key in file
		KeyPair kp_1 = null;
		try {
			kp_1 = GenerateKeyPair(alg);
			if (kp_1 == null) {
				return null;
			}
			if (log.IsDebugEnabled()) {
				PublicKey key = kp_1.GetPublic();
				log.Debug("resolveKeyPair({}) generated {} key={}-{}", keyPath, alg, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
			}
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			Warn("resolveKeyPair({})[{}] Failed ({}) to generate {} key-pair: {}", keyPath, alg, e.GetType().GetSimpleName(), alg, e.Message, e);
			return null;
		}
		if (keyPath != null) {
			try {
				WriteKeyPair(kp_1, keyPath);
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				Warn("resolveKeyPair({})[{}] Failed ({}) to write {} key: {}", alg, keyPath, e.GetType().GetSimpleName(), alg, e.Message, e);
			}
		}
		return Collections.SingletonList<KeyPair>(kp_1);
	}

	protected internal virtual Iterable<KeyPair> LoadFromFile(ISessionContext session, string alg, global::Sharpen.Path keyPath) {
		LinkOption[] options = IoUtils.GetLinkOptions(true);
		if ((!Files.Exists(keyPath, options)) || (!Files.IsRegularFile(keyPath, options))) {
			return null;
		}
		Iterable<KeyPair> ids = ReadKeyPairs(session, keyPath, IoUtils.EmptyOpenOptions);
		KeyPair kp = GenericUtils.Head<KeyPair>(ids);
		if (kp == null) {
			return null;
		}
		// Assume all keys are of same type
		PublicKey key = kp.GetPublic();
		string keyAlgorithm = key.GetAlgorithm();
		if (BuiltinIdentities.Constants.Ecdsa.EqualsIgnoreCase(keyAlgorithm)) {
			keyAlgorithm = KeyUtils.EcAlgorithm;
		}
		if (Objects.Equals(alg, keyAlgorithm) || EdDSAAlgorithmsMatch(alg, keyAlgorithm)) {
			if (log.IsDebugEnabled()) {
				log.Debug("resolveKeyPair({}) loaded key={}-{}", keyPath, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
			}
			return ids;
		}
		// Not same algorithm - start again
		if (log.IsDebugEnabled()) {
			log.Debug("resolveKeyPair({}) mismatched loaded key algorithm: expected={}, loaded={}", keyPath, alg, keyAlgorithm);
		}
		Files.DeleteIfExists(keyPath);
		return null;
	}

	protected internal virtual Iterable<KeyPair> ReadKeyPairs(ISessionContext session, global::Sharpen.Path keyPath, params OpenOption[] options) {
		PathResource location = new PathResource(keyPath, options);
		using (InputStream inputStream = location.OpenInputStream())
		{
			return DoReadKeyPairs(session, location, inputStream);
		}
	}

	protected internal virtual Iterable<KeyPair> DoReadKeyPairs(ISessionContext session, INamedResource resourceKey, InputStream inputStream) {
		return SecurityUtils.LoadKeyPairIdentities(session, resourceKey, inputStream, null);
	}

	protected internal virtual void WriteKeyPair(KeyPair kp, global::Sharpen.Path keyPath) {
		Objects.RequireNonNull<KeyPair>(kp, "No host key");
		if (!Files.Exists(keyPath) || IsOverwriteAllowed) {
			// Create an empty file or truncate an existing file
			Files.NewOutputStream(keyPath).Close();
			if (enforceFilePermissions) {
				SetFilePermissions(keyPath);
			}
			try {
				using (OutputStream os = Files.NewOutputStream(keyPath, StandardOpenOption.WRITE, StandardOpenOption.TRUNCATE_EXISTING))
				{
					DoWriteKeyPair(new PathResource(keyPath), kp, os);
				}
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				Error("writeKeyPair({}) failed ({}) to write {} host key : {}", keyPath, e.GetType().GetSimpleName(), KeyUtils.GetKeyType(kp), e.Message, e);
			}
		}
		else {
			log.Warn("Overwriting host key ({}) is disabled: using throwaway {} key: {}", keyPath, KeyUtils.GetKeyType(kp), KeyUtils.GetFingerPrint(kp.GetPublic()));
		}
	}

	/// <summary>Restricts the file permissions such that only the owner can access the file.</summary>
	/// <param name="path"><c>Path</c> of a newly created (empty) host key file</param>
	/// <exception cref="System.IO.IOException">on errors</exception>
	protected internal virtual void SetFilePermissions(global::Sharpen.Path path) {
		System.Exception t = null;
		if (OsUtils.IsWin32()) {
			AclFileAttributeView view = Files.GetFileAttributeView<AclFileAttributeView>(path, typeof(AclFileAttributeView));
			UserPrincipal owner = Files.GetOwner(path);
			if (view != null && owner != null) {
				try {
					// Remove all access rights from non-owners.
					List<AclEntry> restricted = new ArrayList<AclEntry>();
					foreach (AclEntry acl in view.GetAcl()) {
						if (owner.Equals(acl.Principal())) {
							// We explicitly give the owner full access permissions below.
							continue;
						}
						if (!AclEntryType.ALLOW.Equals(acl.Type())) {
							// DENY, AUDIT, and ALARM: keep them. The owner has successfully created the (empty) file,
							// so any existing DENY entries are assumed not to have any influence on reading from or
							// writing to this file by the owner.
							restricted.Add(acl);
						}
					}
					// Give the owner full permissions to work with this file.
					restricted.Add(AclEntry.NewBuilder().SetType(AclEntryType.ALLOW).SetPrincipal(owner).SetPermissions(EnumSet.AllOf<AclEntryPermission>(typeof(AclEntryPermission))).Build());
					view.SetAcl(restricted);
					return;
				}
				catch (System.IO.IOException e) {
					t = e;
				}
				catch (System.Security.SecurityException e) {
					t = e;
				}
			}
		}
		else {
			File file = path.ToFile();
			if (!file.SetExecutable(false)) {
				log.Debug("Host key file {}: cannot set non-executable", path);
			}
			bool success = file.SetWritable(false, false) && file.SetWritable(true, true);
			success = file.SetReadable(false, false) && file.SetReadable(true, true) && success;
			if (success) {
				return;
			}
		}
		log.Warn("Host key file {}: cannot set file permissions correctly (readable and writeable only by owner)", path, t);
	}

	protected internal abstract void DoWriteKeyPair(INamedResource resourceKey, KeyPair kp, OutputStream outputStream);

	protected internal virtual KeyPair GenerateKeyPair(string algorithm) {
		KeyPairGenerator generator = SecurityUtils.GetKeyPairGenerator(algorithm);
		if (keySpec != null) {
			generator.Initialize(keySpec);
			log.Info("generateKeyPair({}) generating host key - spec={}", algorithm, keySpec.GetType().GetSimpleName());
		}
		else if (KeyUtils.EcAlgorithm.Equals(algorithm)) {
			ECCurves curve;
			// If left to our own devices choose the biggest key size possible
			if (keySize == 0) {
				int numCurves = ECCurves.SortedKeySize.Size();
				curve = ECCurves.SortedKeySize.Get(numCurves - 1);
			}
			else {
				curve = ECCurves.FromCurveSize(keySize);
				if (curve == null) {
					throw new InvalidKeyException("No match found for curve with key size=" + keySize);
				}
			}
			generator.Initialize(curve.Parameters);
			log.Info("generateKeyPair({}) generating host key={}", algorithm, curve);
		}
		else if (keySize != 0) {
			generator.Initialize(keySize);
			log.Info("generateKeyPair({}) generating host key - size={}", algorithm, keySize);
		}
		else {
			log.Info("generateKeyPair({}) generating host key", algorithm);
		}
		return generator.GenerateKeyPair();
	}

	internal virtual bool EdDSAAlgorithmsMatch(string expectedAlgorithm, string keyAlgorithm) {
		return (expectedAlgorithm.EqualsIgnoreCase(SecurityUtils.Eddsa) || expectedAlgorithm.EqualsIgnoreCase(SecurityUtils.Ed25519)) && (keyAlgorithm.EqualsIgnoreCase(SecurityUtils.Eddsa) || keyAlgorithm.EqualsIgnoreCase(SecurityUtils.Ed25519));
	}
}
