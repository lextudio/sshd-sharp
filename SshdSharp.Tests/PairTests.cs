using System;
using System.Linq;
using Sharpen;
using SshdSharp.Client;
using SshdSharp.Client.Channel;
using SshdSharp.Client.Session;
using SshdSharp.Common;
using SshdSharp.Common.Cipher;
using SshdSharp.Common.Compression;
using SshdSharp.Common.Kex;
using SshdSharp.Common.Mac;
using SshdSharp.Common.Signature;
using SshdSharp.Server;

namespace SshdSharp.Tests;

/// <summary>The client and the server of the library with each other, with every algorithm.</summary>
public class PairTests {
	private static T[] All<T>() => new ArrayList<T>(EnumSet.AllOf<T>(typeof(T))).ToArray(new T[0]);

	private static ArrayList<T> Only<T>(T one) {
		ArrayList<T> list = new();
		list.Add(one);
		return list;
	}

	public static TheoryData<string> KeyExchanges => [.. All<BuiltinDHFactories>().Where(f => f.IsSupported).Select(f => f.Name)];
	public static TheoryData<string> Ciphers => [.. All<BuiltinCiphers>().Where(f => f.IsSupported && f.Name != "none").Select(f => f.Name)];
	public static TheoryData<string> Macs => [.. All<BuiltinMacs>().Where(f => f.IsSupported).Select(f => f.Name)];
	public static TheoryData<string> Compressions => [.. All<BuiltinCompressions>().Where(f => f.IsSupported).Select(f => f.Name)];

	/// <summary>Sends 300 KB there and back.</summary>
	private static void Exchange(Pair pair) {
		pair.Start();
		using IClientSession session = pair.SignIn();
		byte[] sent = new byte[300_000];
		new System.Random(5).NextBytes(sent);
		using ChannelExec channel = session.CreateExecChannel("cat");
		ByteArrayOutputStream received = new();
		channel.SetIn(new ByteArrayInputStream(sent));
		channel.SetOut(received);
		channel.SetErr(new ByteArrayOutputStream());
		channel.Open().Verify(10_000);
		channel.WaitFor(EnumSet.Of(ClientChannelEvent.Closed), 20_000);
		Assert.Equal(sent, received.ToByteArray());
		Assert.Equal(0, channel.ExitStatus);
	}

	[Theory, MemberData(nameof(KeyExchanges))]
	public void Key_exchange(string name) {
		using Pair pair = new();
		BuiltinDHFactories factory = All<BuiltinDHFactories>().Single(f => f.Name == name);
		pair.Client.KeyExchangeFactories = Only(ClientBuilder.Dh2kex.Apply(factory));
		pair.Server.KeyExchangeFactories = Only(ServerBuilder.Dh2kex.Apply(factory));
		Exchange(pair);
	}

	[Theory, MemberData(nameof(Ciphers))]
	public void Cipher(string name) {
		using Pair pair = new();
		var only = Only<INamedFactory<SshdSharp.Common.Cipher.ICipher>>(All<BuiltinCiphers>().Single(f => f.Name == name));
		pair.Client.CipherFactories = only;
		pair.Server.CipherFactories = only;
		Exchange(pair);
	}

	[Theory, MemberData(nameof(Macs))]
	public void Mac(string name) {
		using Pair pair = new();
		// The ciphers that come first have a check of their own.
		var cipher = Only<INamedFactory<SshdSharp.Common.Cipher.ICipher>>(BuiltinCiphers.aes128ctr);
		var only = Only<INamedFactory<SshdSharp.Common.Mac.IMac>>(All<BuiltinMacs>().Single(f => f.Name == name));
		pair.Client.CipherFactories = cipher;
		pair.Server.CipherFactories = cipher;
		pair.Client.MacFactories = only;
		pair.Server.MacFactories = only;
		Exchange(pair);
	}

	[Theory, MemberData(nameof(Compressions))]
	public void Compression(string name) {
		using Pair pair = new();
		var only = Only<INamedFactory<SshdSharp.Common.Compression.ICompression>>(All<BuiltinCompressions>().Single(f => f.Name == name));
		pair.Client.CompressionFactories = only;
		pair.Server.CompressionFactories = only;
		Exchange(pair);
	}

	[Theory]
	[InlineData("RSA", 2048, "rsa-sha2-256")]
	[InlineData("RSA", 2048, "rsa-sha2-512")]
	[InlineData("EC", 256, "ecdsa-sha2-nistp256")]
	[InlineData("EC", 384, "ecdsa-sha2-nistp384")]
	[InlineData("EC", 521, "ecdsa-sha2-nistp521")]
	[InlineData("EdDSA", 0, "ssh-ed25519")]
	public void Key_of_the_server_and_of_the_user(string algorithm, int size, string signature) {
		using Pair pair = new(Pair.NewKey(algorithm, size));
		var only = Only<INamedFactory<SshdSharp.Common.Signature.ISignature>>(All<BuiltinSignatures>().Single(f => f.Name == signature));
		pair.Client.SetSignatureFactories(only);
		pair.Server.SetSignatureFactories(only);
		Exchange(pair);
	}

	[Fact]
	public void A_password_signs_in_and_a_wrong_one_does_not() {
		using Pair pair = new();
		pair.Start();
		using (IClientSession session = Pair.Connect(pair.Client, Pair.User, pair.Server.Port)) {
			session.AddPasswordIdentity(Pair.Password);
			session.Auth().Verify(20_000);
			ByteArrayOutputStream errors = new();
			Assert.Equal("you said: hello", session.ExecuteRemoteCommand("hello", errors, StandardCharsets.UTF_8));
			Assert.Equal("noted", errors.ToString());
		}
		using (IClientSession session = Pair.Connect(pair.Client, Pair.User, pair.Server.Port)) {
			session.AddPasswordIdentity("guess");
			Assert.Throws<SshException>(() => session.Auth().Verify(20_000));
		}
	}

	[Fact]
	public void The_exit_code_of_a_command_arrives() {
		using Pair pair = new();
		pair.Start();
		using IClientSession session = pair.SignIn();
		using ChannelExec channel = session.CreateExecChannel("fail");
		channel.SetOut(new ByteArrayOutputStream());
		channel.SetErr(new ByteArrayOutputStream());
		channel.Open().Verify(10_000);
		channel.WaitFor(EnumSet.Of(ClientChannelEvent.Closed), 20_000);
		Assert.Equal(7, channel.ExitStatus);
	}

	[Fact]
	public async System.Threading.Tasks.Task Await_waits_for_connecting_authenticating_and_closing() {
		using Pair pair = new();
		pair.Start();
		IClientSession session = (await ((IClientSessionCreator)pair.Client).Connect(Pair.User, "127.0.0.1", pair.Server.Port)).Session;
		session.AddPasswordIdentity(Pair.Password);
		Assert.True((await session.Auth()).IsSuccess);
		await session.Close(false);
		Assert.True(session.IsClosed);
	}

	[Fact]
	public async System.Threading.Tasks.Task Await_throws_where_authentication_fails() {
		using Pair pair = new();
		pair.Start();
		using IClientSession session = Pair.Connect(pair.Client, Pair.User, pair.Server.Port);
		session.AddPasswordIdentity("wrong");
		await Assert.ThrowsAsync<SshException>(async () => await session.Auth());
	}

	[Fact]
	public void The_streams_of_dotnet_and_those_of_java_stand_for_each_other() {
		using Pair pair = new();
		pair.Start();
		using IClientSession session = pair.SignIn();
		using ChannelExec channel = session.CreateExecChannel("cat");
		System.IO.MemoryStream received = new();
		channel.SetIn(new System.IO.MemoryStream("over and back"u8.ToArray()));
		channel.SetOut(received);
		channel.SetErr(System.IO.Stream.Null);
		channel.Open().Verify(10_000);
		channel.WaitFor(EnumSet.Of(ClientChannelEvent.Closed), 20_000);
		Assert.Equal("over and back"u8.ToArray(), received.ToArray());

		ByteArrayOutputStream written = new();
		using (System.IO.StreamWriter writer = new(written)) writer.Write("text");
		using System.IO.StreamReader reader = new(new ByteArrayInputStream(written.ToByteArray()));
		Assert.Equal("text", reader.ReadToEnd());
	}

	[Fact]
	public void The_collections_are_those_of_dotnet_too() {
		List<string> list = new ArrayList<string>();
		list.Add("b");
		list.Add("c");
		System.Collections.Generic.IList<string> net = list;
		net.Insert(0, "a");
		Assert.Equal(3, list.Count);
		Assert.Equal(3, list.Count());
		Assert.Equal("a", list[0]);
		list[0] = "z";
		Assert.Equal(["z", "b", "c"], new System.Collections.Generic.List<string>(net));
		net.RemoveAt(0);
		Assert.True(net.Contains("b") && !list.Contains("z") && net.Remove("b"));
		Assert.Equal(["c"], list.ToArray(new string[0]));

		Map<string, int> map = new HashMap<string, int>();
		System.Collections.Generic.IDictionary<string, int> dictionary = map;
		dictionary.Add("one", 1);
		map["two"] = 2;
		Assert.Equal(2, map.Count);
		Assert.Equal(1, map["one"]);
		Assert.Equal(["one", "two"], dictionary.Keys.OrderBy(k => k));
		Assert.Equal(3, dictionary.Sum(e => e.Value));
		Assert.False(dictionary.TryGetValue("three", out _));
		Assert.Throws<System.ArgumentException>(() => dictionary.Add("one", 9));
		Assert.Throws<System.Collections.Generic.KeyNotFoundException>(() => map["three"]);
		Assert.True(dictionary.Remove("one") && !dictionary.Remove("one"));
		Assert.Equal(1, new System.Collections.Generic.Dictionary<string, int>(dictionary).Count);
	}

	[Fact]
	public void The_times_of_dotnet_stand_for_those_of_java() {
		Duration duration = System.TimeSpan.FromSeconds(1.5);
		Assert.Equal(1500, duration.ToMillis());
		System.TimeSpan span = duration;
		Assert.Equal(System.TimeSpan.FromSeconds(1.5), span);
		Assert.Equal(System.TimeSpan.MaxValue, (System.TimeSpan)Duration.OfSeconds(long.MaxValue));
		Assert.Equal(System.TimeSpan.MinValue, (System.TimeSpan)Duration.OfSeconds(long.MinValue));

		System.DateTimeOffset when = new(2026, 12, 30, 12, 0, 0, 5, System.TimeSpan.FromHours(8));
		Instant instant = when;
		Assert.Equal(when.ToUnixTimeMilliseconds(), instant.ToEpochMilli());
		System.DateTimeOffset back = instant;
		Assert.Equal(when, back);
		Assert.Equal(System.TimeSpan.Zero, back.Offset);

		using Pair pair = new();
		pair.Start();
		using IClientSession session = Pair.Connect(pair.Client, Pair.User, pair.Server.Port);
		session.AddPasswordIdentity(Pair.Password);
		Assert.True(session.Auth().Verify(System.TimeSpan.FromSeconds(20)).IsSuccess);
	}

	[Fact]
	public void Events_tell_what_listeners_are_told() {
		using Pair pair = new();
		pair.Start();
		int created = 0, removed = 0;
		System.Threading.ManualResetEventSlim opened = new(), closed = new();
		System.Action<SshdSharp.Common.Session.ISession> counted = _ => removed++;
		pair.Client.SessionCreated += _ => created++;
		pair.Client.SessionCreated += counted;
		pair.Client.SessionCreated -= counted;
		using (IClientSession session = pair.SignIn()) {
			session.SessionClosed += _ => closed.Set();
			using ChannelExec channel = session.CreateExecChannel("cat");
			channel.ChannelOpenSuccess += _ => opened.Set();
			channel.SetIn(new System.IO.MemoryStream());
			channel.SetOut(System.IO.Stream.Null);
			channel.SetErr(System.IO.Stream.Null);
			channel.Open().Verify(10_000);
			Assert.True(opened.Wait(10_000));
		}
		Assert.True(closed.Wait(10_000));
		Assert.Equal(1, created);
		Assert.Equal(0, removed);
	}

	[Fact]
	public void An_enum_is_taken_where_a_group_of_constants_is() {
		using Pair pair = new();
		pair.Start();
		System.Threading.ManualResetEventSlim closed = new();
		int reason = 0;
		pair.Server.SessionDisconnect += (_, code, _, _, initiator) => {
			if (!initiator) {
				reason = code;
				closed.Set();
			}
		};
		using IClientSession session = pair.SignIn();
		session.Disconnect(SshdSharp.Common.SshDisconnectReason.ByApplication, "done");
		Assert.True(closed.Wait(10_000));
		Assert.Equal((int)SshdSharp.Common.SshDisconnectReason.ByApplication, reason);
		Assert.Equal(SshdSharp.Common.SshConstants.Ssh2DisconnectByApplication, reason);
		Assert.Equal(4, new SshdSharp.Sftp.Common.SftpException(SshdSharp.Sftp.Common.SftpStatus.Failure, "no").Status);
	}

	[Fact]
	public void The_key_of_a_certificate_verifies_signatures() {
		using var key = System.Security.Cryptography.RSA.Create(2048);
		var request = new System.Security.Cryptography.X509Certificates.CertificateRequest("CN=test", key, System.Security.Cryptography.HashAlgorithmName.SHA256, System.Security.Cryptography.RSASignaturePadding.Pkcs1);
		using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
		PublicKey read = CertificateFactory.GetInstance("X.509").GenerateCertificate(new ByteArrayInputStream(certificate.RawData)).GetPublicKey();
		byte[] data = [1, 2, 3];
		var verifier = Sharpen.Signature.GetInstance("SHA256withRSA");
		verifier.InitVerify(read);
		verifier.Update(data);
		Assert.True(verifier.Verify(key.SignData(data, System.Security.Cryptography.HashAlgorithmName.SHA256, System.Security.Cryptography.RSASignaturePadding.Pkcs1)));
	}
}
