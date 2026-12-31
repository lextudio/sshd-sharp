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
	// On Windows only where it was set up for this, as the workflow does: with bash of Git as the shell of the server.
	private static readonly string windows = OperatingSystem.IsWindows() && Environment.GetEnvironmentVariable("TEST_WINDOWS_SSHD") != null
		? Path.Combine(Environment.SystemDirectory, "OpenSSH") : null;
	private static readonly string sshd = OperatingSystem.IsWindows() ? windows == null ? null : Path.Combine(windows, "sshd.exe")
		: new[] { "/usr/sbin/sshd", "/usr/bin/sshd" }.FirstOrDefault(System.IO.File.Exists);
	private readonly string folder = Directory.CreateTempSubdirectory("sshd-sharp").FullName;
	private Process server;

	private string At(string name) => Path.Combine(folder, name);

	// A program of OpenSSH: on Windows the one of the system, not another one in the path.
	private static string Tool(string name) => windows == null ? name : Path.Combine(windows, name + ".exe");

	private static string Slashes(string path) => path.Replace('\\', '/');

	public void Dispose() {
		if (server != null) {
			server.Kill(entireProcessTree: true);
			server.WaitForExit();
			server.Dispose();
			if (TestContext.Current.TestState?.Result == TestResult.Failed && System.IO.File.Exists(At("sshd.log")))
				TestContext.Current.TestOutputHelper?.WriteLine(System.IO.File.ReadAllText(At("sshd.log")));
		}
		// On Windows a process of the server that has just been killed may hold the log a moment longer.
		for (int attempt = 0; ; attempt++) {
			try {
				Directory.Delete(folder, true);
				return;
			} catch (IOException) when (attempt < 50) {
				Thread.Sleep(100);
			}
		}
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
		var (code, _, errors) = RunTool(Tool("ssh-keygen"), [], ["-q", "-t", type, "-N", passphrase, "-C", "test", "-f", At(file), .. more]);
		Assert.True(code == 0, errors);
	}

	private KeyPair Load(string file, string passphrase = null) {
		using FileInputStream from = new(At(file));
		Iterable<KeyPair> all = SecurityUtils.LoadKeyPairIdentities(null, new PathResource(Paths.Get(At(file))), from, passphrase == null ? null : IFilePasswordProvider.Of(passphrase));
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
		// The server of Windows has no PAM, and its SFTP is a program.
		string rest = windows == null ? "PidFile none\nUsePAM no\nSubsystem sftp internal-sftp\n" : "Subsystem sftp sftp-server.exe\n";
		System.IO.File.WriteAllText(At("config"), $"Port {port}\nListenAddress 127.0.0.1\nHostKey {Slashes(At("server"))}\nAuthorizedKeysFile {Slashes(At("keys"))}\nStrictModes no\nPasswordAuthentication no\nKbdInteractiveAuthentication no\n{rest}");
		server = Process.Start(new ProcessStartInfo(sshd, ["-D", "-f", At("config"), "-E", At("sshd.log")]));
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

	private static void WithSession(int port, KeyPair key, Action<IClientSession> action) {
		SshClient client = Pair.MakeClient();
		client.Start();
		try {
			using IClientSession session = Pair.Connect(client, Environment.UserName, port);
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
		string local = Directory.CreateDirectory(At("remote")).FullName;
		string remote = windows == null ? local : "/" + Slashes(local); // As SFTP names a folder of Windows.
		byte[] sent = new byte[1_500_000];
		new System.Random(7).NextBytes(sent);
		WithSession(port, Load("key"), session => {
			using ISftpClient sftp = ISftpClientFactory.Instance().CreateSftpClient(session);
			sftp.Mkdir(remote + "/sub");
			using (OutputStream to = sftp.Write(remote + "/sub/one.bin")) to.Write(sent, 0, sent.Length);
			Assert.Equal(sent, System.IO.File.ReadAllBytes(Path.Combine(local, "sub", "one.bin")));
			using (InputStream from = sftp.Read(remote + "/sub/one.bin")) Assert.Equal(sent, from.ReadAllBytes());
			Assert.Equal(sent.Length, sftp.Stat(remote + "/sub/one.bin").GetSize());
			sftp.Rename(remote + "/sub/one.bin", remote + "/sub/two.bin");
			sftp.SymLink(remote + "/sub/link", "two.bin");
			string target = sftp.ReadLink(remote + "/sub/link"); // The server of Windows answers with the whole path.
			Assert.Equal("two.bin", windows == null ? target : target[(target.LastIndexOf('/') + 1)..]);
			System.Collections.Generic.List<string> names = [];
			foreach (ISftpClient.DirEntry entry in sftp.ReadDir(remote + "/sub")) names.Add(entry.Filename);
			// The server of Windows does not list "." and "..".
			Assert.Equal(windows == null ? [".", "..", "link", "two.bin"] : ["link", "two.bin"], names.Where(n => windows == null || n is not ("." or "..")).Order(StringComparer.Ordinal));
			sftp.Remove(remote + "/sub/link");
			sftp.Remove(remote + "/sub/two.bin");
			sftp.Rmdir(remote + "/sub");
			Assert.False(Directory.Exists(Path.Combine(local, "sub")));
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
		string[] with = ["-F", "none", "-p", pair.Server.Port.ToString(), "-i", At("key"), "-o", "IdentitiesOnly=yes", "-o", "IdentityAgent=none", "-o", "BatchMode=yes", "-o", "StrictHostKeyChecking=no", "-o", "UserKnownHostsFile=" + At("known"), "-o", "LogLevel=ERROR", Pair.User + "@127.0.0.1"];
		byte[] sent = new byte[1_000_000];
		new System.Random(3).NextBytes(sent);
		var (code, output, errors) = RunTool(Tool("ssh"), sent, [.. with, "cat"]);
		Assert.True(code == 0, errors);
		Assert.Equal(sent, output);
		Assert.Equal("noted", errors);
		Assert.Equal(7, RunTool(Tool("ssh"), [], [.. with, "fail"]).Code);
	}
}
