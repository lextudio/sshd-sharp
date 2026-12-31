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
		Server.Host = "127.0.0.1";
		Server.Port = 0;
		Server.KeyPairProvider = IKeyPairProvider.Wrap(Key);
		Server.PasswordAuthenticator = new Passwords();
		Server.PublickeyAuthenticator = new Keys(Key.GetPublic());
		Server.SetCommandFactory(new Commands());
	}

	public static SshClient MakeClient() {
		SshClient client = SshClient.SetUpDefaultClient();
		client.ServerKeyVerifier = AcceptAllServerKeyVerifier.Instance;
		client.KeyIdentityProvider = IKeyIdentityProvider.EmptyKeysProvider;
		client.HostConfigEntryResolver = IHostConfigEntryResolver.Empty;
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

	public static IClientSession Connect(SshClient client, string user, int port) => ((IClientSessionCreator)client).Connect(user, "127.0.0.1", port).Verify(10_000).Session;

	public IClientSession SignIn() {
		IClientSession session = Connect(Client, User, Server.Port);
		session.AddPublicKeyIdentity(Key);
		session.Auth().Verify(20_000);
		return session;
	}

	public void Dispose() {
		Client.Stop();
		Server.Stop(true);
	}

	private sealed class Passwords : IPasswordAuthenticator {
		public bool Authenticate(string user, string password, IServerSession session) => user == User && password == Password;
	}

	private sealed class Keys(PublicKey known) : IPublickeyAuthenticator {
		public bool Authenticate(string user, PublicKey key, IServerSession session) => KeyUtils.CompareKeys(key, known);
	}

	private sealed class Commands : ICommandFactory {
		public SshdSharp.Server.Command.ICommand CreateCommand(SshdSharp.Server.Channel.ChannelSession channel, string command) => new Echo(command);
	}

	/// <summary>"cat" gives back what it gets, "fail" ends with 7, everything else is repeated.</summary>
	private sealed class Echo(string command) : AbstractCommandSupport(command, null) {
		public override void Run() {
			if (Command == "cat") {
				byte[] part = new byte[32768];
				for (int n; (n = InputStream.Read(part)) > 0;) OutputStream.Write(part, 0, n);
			} else {
				OutputStream.Write(System.Text.Encoding.UTF8.GetBytes("you said: " + Command));
			}
			ErrorStream.Write("noted"u8.ToArray());
			OutputStream.Flush();
			ErrorStream.Flush();
			OnExit(Command == "fail" ? 7 : 0);
		}
	}
}
