namespace SshdSharp.Common.Util.Security.Bouncycastle;

using Sharpen;
using AbstractSecurityProviderRegistrar = SshdSharp.Common.Util.Security.AbstractSecurityProviderRegistrar;
using BouncyCastleEdDSASupport = SshdSharp.Common.Util.Security.Eddsa.Bouncycastle.BouncyCastleEdDSASupport;
using ISecurityProviderChoice = SshdSharp.Common.Util.Security.ISecurityProviderChoice;
using ISecurityProviderRegistrar = SshdSharp.Common.Util.Security.ISecurityProviderRegistrar;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/// <summary>The one provider of the converted library.</summary>
public class BouncyCastleSecurityProviderRegistrar : AbstractSecurityProviderRegistrar, ISecurityProviderRegistrar, ISecurityProviderChoice {
	public BouncyCastleSecurityProviderRegistrar() : base(SecurityUtils.BouncyCastle) {
	}

	public virtual string ProviderName => SecurityUtils.BouncyCastle;

	public override Provider SecurityProvider => Security.GetProvider(SecurityUtils.BouncyCastle);

	public virtual string GetDefaultSecurityEntitySupportValue(System.Type entityType) {
		return ISecurityProviderRegistrar.AllOptionsValue;
	}

	public override bool IsSupported => true;

	public virtual Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> EdDSASupport => Optional.Of<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>>(new BouncyCastleEdDSASupport());
}
