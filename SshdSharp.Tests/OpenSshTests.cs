using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Sharpen;
using Path = System.IO.Path;
using Process = System.Diagnostics.Process;
using SocketException = System.Net.Sockets.SocketException;
using Thread = System.Threading.Thread;
using SshdSharp.Client;
using SshdSharp.Client.Session;
using SshdSharp.Common.Config.Keys;
using SshdSharp.Common.Util.Io.Resource;
using SshdSharp.Common.Util.Security;
using SshdSharp.Sftp.Client;

namespace SshdSharp.Tests;

/// <summary>The library with the OpenSSH of the machine, which runs as the user of the tests and knows only keys that a test makes.</summary>
public sealed class OpenSshTests : IDisposable {
	private static readonly string sshd = OperatingSystem.IsWindows() ? null : new[] { "/usr/sbin/sshd", "/usr/bin/sshd" }.FirstOrDefault(System.IO.File.Exists);
	private readonly string folder = Directory.CreateTempSubdirectory("sshd-sharp").FullName;
	private Process server;

	private string At(string name) => Path.Combine(folder, name);

	public void Dispose() {
		if (server != null) {
			server.Kill(entireProcessTree: true);
			server.WaitForExit();
			server.Dispose();
		}
		Directory.Delete(folder, true);
	}

	private static (int Code, byte[] Output, string Errors) RunTool(string name, byte[] input, params string[] arguments) {
		using Process process = Process.Start(new ProcessStartInfo(name, arguments) { RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true });
		Task<string> errors = process.StandardError.ReadToEndAsync();
		Task writing = Task.Run(() => {
			process.StandardInput.BaseStream.Write(input);
			process.StandardInput.Close();
		});
		MemoryStream output = new();
		process.StandardOutput.BaseStream.CopyTo(output);
		Assert.True(process.WaitForExit(30_000));
		writing.Wait();
		return (process.ExitCode, output.ToArray(), errors.Result);
	}

	private void MakeKey(string file, string type, string passphrase = "", params string[] more) {
		var (code, _, errors) = RunTool("ssh-keygen", [], ["-q", "-t", type, "-N", passphrase, "-C", "test", "-f", At(file), .. more]);
		Assert.True(code == 0, errors);
	}

	private KeyPair Load(string file, string passphrase = null) {
		using FileInputStream from = new(At(file));
		Iterable<KeyPair> all = SecurityUtils.LoadKeyPairIdentities(null, new PathResource(Paths.Get(At(file))), from, passphrase == null ? null : FilePasswordProvider.Of(passphrase));
		return Assert.Single(all);
	}

	private int StartServer() {
		Assert.SkipWhen(sshd == null, "There is no sshd.");
		MakeKey("server", "ed25519");
		int port;
		using (TcpListener free = new(IPAddress.Loopback, 0)) {
			free.Start();
			port = ((IPEndPoint)free.LocalEndpoint).Port;
		}
		System.IO.File.WriteAllLines(At("keys"), Directory.GetFiles(folder, "*.pub").Select(System.IO.File.ReadAllText));
		System.IO.File.WriteAllText(At("config"), $"Port {port}\nListenAddress 127.0.0.1\nHostKey {At("server")}\nAuthorizedKeysFile {At("keys")}\nPidFile none\nStrictModes no\nUsePAM no\nPasswordAuthentication no\nKbdInteractiveAuthentication no\nSubsystem sftp internal-sftp\n");
		server = Process.Start(new ProcessStartInfo(sshd, ["-D", "-f", At("config")]));
		for (int i = 0; ; i++) {
			try {
				using TcpClient client = new();
				client.Connect(IPAddress.Loopback, port);
				return port;
			} catch (SocketException) when (i < 100) {
				Thread.Sleep(100);
			}
		}
	}

	private static void WithSession(int port, KeyPair key, Action<ClientSession> action) {
		SshClient client = Pair.MakeClient();
		client.Start();
		try {
			using ClientSession session = Pair.Connect(client, Environment.UserName, port);
			session.AddPublicKeyIdentity(key);
			session.Auth().Verify(20_000);
			action(session);
		} finally {
			client.Stop();
		}
	}

	[Theory]
	[InlineData("ed25519", null, "OPENSSH")]
	[InlineData("ed25519", "top secret", "OPENSSH")]
	[InlineData("rsa", null, "OPENSSH")]
	[InlineData("rsa", null, "PEM")]
	[InlineData("rsa", "top secret", "PEM")]
	[InlineData("ecdsa", null, "OPENSSH")]
	public void The_client_signs_in_with_a_key_file(string type, string passphrase, string format) {
		Assert.SkipWhen(sshd == null, "There is no sshd.");
		MakeKey("key", type, passphrase ?? "", format == "PEM" ? ["-m", "PEM"] : []);
		int port = StartServer();
		WithSession(port, Load("key", passphrase), session => Assert.Equal("42\n", session.ExecuteRemoteCommand("echo $((6*7))")));
	}

	[Fact]
	public void The_client_works_with_files() {
		MakeKeyForServer();
		int port = StartServer();
		string remote = Directory.CreateDirectory(At("remote")).FullName;
		byte[] sent = new byte[1_500_000];
		new System.Random(7).NextBytes(sent);
		WithSession(port, Load("key"), session => {
			using SftpClient sftp = SftpClientFactory.Instance().CreateSftpClient(session);
			sftp.Mkdir(remote + "/sub");
			using (OutputStream to = sftp.Write(remote + "/sub/one.bin")) to.Write(sent, 0, sent.Length);
			Assert.Equal(sent, System.IO.File.ReadAllBytes(Path.Combine(remote, "sub", "one.bin")));
			using (InputStream from = sftp.Read(remote + "/sub/one.bin")) Assert.Equal(sent, from.ReadAllBytes());
			Assert.Equal(sent.Length, sftp.Stat(remote + "/sub/one.bin").GetSize());
			sftp.Rename(remote + "/sub/one.bin", remote + "/sub/two.bin");
			sftp.SymLink(remote + "/sub/link", "two.bin");
			Assert.Equal("two.bin", sftp.ReadLink(remote + "/sub/link"));
			System.Collections.Generic.List<string> names = [];
			foreach (SftpClient.DirEntry entry in sftp.ReadDir(remote + "/sub")) names.Add(entry.GetFilename());
			Assert.Equal([".", "..", "link", "two.bin"], names.Order(StringComparer.Ordinal));
			sftp.Remove(remote + "/sub/link");
			sftp.Remove(remote + "/sub/two.bin");
			sftp.Rmdir(remote + "/sub");
			Assert.False(Directory.Exists(Path.Combine(remote, "sub")));
			Assert.ThrowsAny<SshdSharp.Sftp.Common.SftpException>(() => sftp.Stat(remote + "/none"));
		});
	}

	private void MakeKeyForServer() {
		Assert.SkipWhen(sshd == null, "There is no sshd.");
		MakeKey("key", "ed25519");
	}

	[Theory]
	[InlineData("ed25519")]
	[InlineData("rsa")]
	[InlineData("ecdsa")]
	public void The_installed_client_gets_what_the_server_sends(string type) {
		Assert.SkipWhen(sshd == null, "There is no OpenSSH.");
		MakeKey("key", type);
		using Pair pair = new(Load("key"));
		pair.Start();
		string[] with = ["-F", "none", "-p", pair.Server.GetPort().ToString(), "-i", At("key"), "-o", "IdentitiesOnly=yes", "-o", "IdentityAgent=none", "-o", "BatchMode=yes", "-o", "StrictHostKeyChecking=no", "-o", "UserKnownHostsFile=" + At("known"), "-o", "LogLevel=ERROR", Pair.User + "@127.0.0.1"];
		byte[] sent = new byte[1_000_000];
		new System.Random(3).NextBytes(sent);
		var (code, output, errors) = RunTool("ssh", sent, [.. with, "cat"]);
		Assert.True(code == 0, errors);
		Assert.Equal(sent, output);
		Assert.Equal("noted", errors);
		Assert.Equal(7, RunTool("ssh", [], [.. with, "fail"]).Code);
	}
}
