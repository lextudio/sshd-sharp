# SshdSharp

SSH for .NET, client and server: [Apache MINA SSHD](https://mina.apache.org/sshd-project/) 2.21.0, converted from Java to C# as a whole.

Its cryptography is that of [Bouncy Castle](https://github.com/lextudio/bc-csharp/tree/generated). It is managed code only and finds nothing by its
name at run time.

## What it has

| | |
|---|---|
| Key exchange | mlkem768x25519, mlkem768nistp256, mlkem1024nistp384, sntrup761x25519, curve25519, curve448, ECDH and Diffie-Hellman |
| Ciphers | chacha20-poly1305, AES in GCM, CTR and CBC, and older ones that have to be switched on |
| Keys | Ed25519, ECDSA and RSA, in the formats of OpenSSH and PEM, with or without a passphrase |
| Client | commands, shells, SFTP, forwarded ports, `known_hosts`, `~/.ssh/config`, agents over a forwarded channel |
| Server | commands, shells, password and key authentication |

It does not have the SFTP server, SCP, GSSAPI, JAAS, the native agent of Unix and the file systems of Java. `gen/sources.json` has the whole list.

## Use

```csharp
using Sharpen;
using SshdSharp.Client;
using SshdSharp.Client.Session;

SshClient client = SshClient.SetUpDefaultClient();
client.Start();
using IClientSession session = (await ((IClientSessionCreator)client).Connect("ada", "example.com", 22)).Session;
session.AddPasswordIdentity(password);
await session.Auth();
Console.WriteLine(session.ExecuteRemoteCommand("uname -a"));
client.Stop();
```

The library is that of Java in the ways of C#, so that the documentation of MINA SSHD still applies:

- `org.apache.sshd.client` is `SshdSharp.Client`; what Java itself has is in the namespace `Sharpen`.
- Names have .NET capitals, interfaces begin with `I`, and `MAX_VALUE` is `MaxValue`.
- Getters and setters are properties: `getPort()` is `Port`. Some stay methods, as those that read the next item of a buffer.
- The futures can be awaited, which throws where `Verify()` would; `Verify(timeout)` still waits no longer than that.
- Listeners can be added as handlers: `session.SessionClosed += closed => ...`.
- Some groups of constants are enums too: `session.Disconnect(SshDisconnectReason.ByApplication, "done")`.
- Streams, collections, maps, `Duration` and `Instant` are taken where .NET wants its own, and the other way around.

The default methods of a Java interface are called through the interface, as `Connect` above.

As in Java, a client without further settings reads the keys and the settings of the user in `~/.ssh` and accepts every server with a warning.
Setting `ServerKeyVerifier` changes that: `KnownHostsServerKeyVerifier` compares with a file.

## Build

It needs the .NET 11 SDK and two packages of LeXtudio, which GitHub gives out only to those who are signed in. A source with a token that may
read packages replaces the folder in `NuGet.config`:

```
dotnet nuget update source lextudio --source https://nuget.pkg.github.com/lextudio/index.json --username <name> --password <token>
```

`LeXtudio.Sharpen` comes from a checkout of [Sharpen](https://github.com/lextudio/sharpen) beside this one when there is one.

The tests run the client and the server with each other, with every algorithm, and both with the OpenSSH of the machine:

```
dotnet test --project SshdSharp.Tests -c Release
```

## Convert again

`SshdSharp/SshdSharp.*` and `SshdSharp/resources` are never edited by hand. `gen/convert.ps1` makes them from the commit that `gen/sources.json`
names, with the converter in the checkout of Sharpen, git, PowerShell 7 and a JDK 25. For a new version of MINA SSHD, change the commit and bring
`gen/sshd.patch` in line with it. `SshdSharp/own` is written in C#: the cryptography of Java over Bouncy Castle.

## License

Apache License 2.0, see [LICENSE](LICENSE) and [NOTICE](NOTICE).
