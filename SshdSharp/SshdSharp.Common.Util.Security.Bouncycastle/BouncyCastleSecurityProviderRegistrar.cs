namespace SshdSharp.Common.Util.Security.Bouncycastle;

using Sharpen;
using AbstractSecurityProviderRegistrar = SshdSharp.Common.Util.Security.AbstractSecurityProviderRegistrar;
using BouncyCastleEdDSASupport = SshdSharp.Common.Util.Security.Eddsa.Bouncycastle.BouncyCastleEdDSASupport;
using SecurityProviderChoice = SshdSharp.Common.Util.Security.SecurityProviderChoice;
using SecurityProviderRegistrar = SshdSharp.Common.Util.Security.SecurityProviderRegistrar;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/// <summary>The one provider of the converted library.</summary>
public class BouncyCastleSecurityProviderRegistrar : AbstractSecurityProviderRegistrar, SecurityProviderRegistrar, SecurityProviderChoice {
	public BouncyCastleSecurityProviderRegistrar() : base(SecurityUtils.BOUNCY_CASTLE) {
	}

	public virtual string ProviderName => SecurityUtils.BOUNCY_CASTLE;

	public override Provider SecurityProvider => Security.GetProvider(SecurityUtils.BOUNCY_CASTLE);

	public virtual string GetDefaultSecurityEntitySupportValue(System.Type entityType) {
		return SecurityProviderRegistrar.ALL_OPTIONS_VALUE;
	}

	public override bool IsSupported => true;

	public virtual Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport<PublicKey, PrivateKey>> EdDSASupport => Optional.Of<global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport<PublicKey, PrivateKey>>(new BouncyCastleEdDSASupport());
}
