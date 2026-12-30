using System;
using Sharpen;
using SshdSharp.Client;
using SshdSharp.Client.Config.Hosts;
using SshdSharp.Client.Keyverifier;
using SshdSharp.Client.Session;
using SshdSharp.Common.Config.Keys;
using SshdSharp.Common.Keyprovider;
using SshdSharp.Common.Util.Security;
using SshdSharp.Server;
using SshdSharp.Server.Auth.Password;
using SshdSharp.Server.Auth.Pubkey;
using SshdSharp.Server.Command;
using SshdSharp.Server.Session;

namespace SshdSharp.Tests;

/// <summary>A server on this machine and a client. The client knows nothing of the user's own keys and settings.</summary>
internal sealed class Pair : IDisposable {
	public const string User = "me", Password = "secret";
	public readonly SshServer Server = SshServer.SetUpDefaultServer();
	public readonly SshClient Client = MakeClient();
	public readonly KeyPair Key;

	public Pair(KeyPair key = null) {
		Key = key ?? NewKey("EC", 256);
		Server.SetHost("127.0.0.1");
		Server.SetPort(0);
		Server.SetKeyPairProvider(KeyPairProvider.Wrap(Key));
		Server.SetPasswordAuthenticator(new Passwords());
		Server.SetPublickeyAuthenticator(new Keys(Key.GetPublic()));
		Server.SetCommandFactory(new Commands());
	}

	public static SshClient MakeClient() {
		SshClient client = SshClient.SetUpDefaultClient();
		client.SetServerKeyVerifier(AcceptAllServerKeyVerifier.INSTANCE);
		client.SetKeyIdentityProvider(KeyIdentityProvider.EMPTY_KEYS_PROVIDER);
		client.SetHostConfigEntryResolver(HostConfigEntryResolver.EMPTY);
		return client;
	}

	public static KeyPair NewKey(string algorithm, int size) {
		KeyPairGenerator generator = algorithm == "EdDSA" ? SecurityUtils.GetKeyPairGenerator(algorithm) : KeyPairGenerator.GetInstance(algorithm);
		if (size > 0) generator.Initialize(size);
		return generator.GenerateKeyPair();
	}

	public void Start() {
		Server.Start();
		Client.Start();
	}

	public static ClientSession Connect(SshClient client, string user, int port) => ((ClientSessionCreator)client).Connect(user, "127.0.0.1", port).Verify(10_000).GetSession();

	public ClientSession SignIn() {
		ClientSession session = Connect(Client, User, Server.GetPort());
		session.AddPublicKeyIdentity(Key);
		session.Auth().Verify(20_000);
		return session;
	}

	public void Dispose() {
		Client.Stop();
		Server.Stop(true);
	}

	private sealed class Passwords : PasswordAuthenticator {
		public bool Authenticate(string user, string password, ServerSession session) => user == User && password == Password;
	}

	private sealed class Keys(PublicKey known) : PublickeyAuthenticator {
		public bool Authenticate(string user, PublicKey key, ServerSession session) => KeyUtils.CompareKeys(key, known);
	}

	private sealed class Commands : CommandFactory {
		public SshdSharp.Server.Command.Command CreateCommand(SshdSharp.Server.Channel.ChannelSession channel, string command) => new Echo(command);
	}

	/// <summary>"cat" gives back what it gets, "fail" ends with 7, everything else is repeated.</summary>
	private sealed class Echo(string command) : AbstractCommandSupport(command, null) {
		public override void Run() {
			if (GetCommand() == "cat") {
				byte[] part = new byte[32768];
				for (int n; (n = GetInputStream().Read(part)) > 0;) GetOutputStream().Write(part, 0, n);
			} else {
				GetOutputStream().Write(System.Text.Encoding.UTF8.GetBytes("you said: " + GetCommand()));
			}
			GetErrorStream().Write("noted"u8.ToArray());
			GetOutputStream().Flush();
			GetErrorStream().Flush();
			OnExit(GetCommand() == "fail" ? 7 : 0);
		}
	}
}
