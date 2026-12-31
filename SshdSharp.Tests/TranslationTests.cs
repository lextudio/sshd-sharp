using Sharpen;
using SshdSharp.Client;
using SshdSharp.Common;
using SshdSharp.Common.Config.Keys;
using SshdSharp.Common.Keyprovider;
using SshdSharp.Common.Util.Buffer;
using SshdSharp.Common.Util.Io;
using SshdSharp.Server.Auth;
using SshdSharp.Sftp;
using SshdSharp.Sftp.Client;
using SshdSharp.Sftp.Common;

namespace SshdSharp.Tests;

/// <summary>
/// Where Java does not look at type arguments and C# does: instanceof with a wildcard, and casts to raw types and to wildcards.
/// Each of these threw or did nothing in 2.21.0-preview.1.
/// </summary>
public sealed class TranslationTests {
	[Theory]
	[InlineData(1), InlineData(2), InlineData(3)]
	public void The_listeners_of_a_pending_authentication_are_told(int listeners) {
		var pending = new AsyncAuthException();
		int told = 0;
		for (int i = 0; i < listeners; i++)
			pending.AddListener(new ConsumerLambda<bool?>(ok => told += ok == true ? 1 : 0));
		pending.SetAuthed(true);
		Assert.Equal(listeners, told);
		pending.AddListener(new ConsumerLambda<bool?>(ok => told++));
		Assert.Equal(listeners + 1, told);
	}

	[Fact]
	public void The_preferred_versions_of_SFTP_can_be_named() =>
		Assert.Equal("6,3", ISftpVersionSelector.PreferredVersionSelector(6, 3).Name);

	[Fact]
	public void An_attribute_is_computed_once() {
		using SshClient client = SshClient.SetUpDefaultClient();
		var key = new IAttributeRepository.AttributeKey<string>();
		int asked = 0;
		var resolver = new FunctionLambda<IAttributeRepository.AttributeKey<string>, string>(_ => "value " + ++asked);
		Assert.Equal("value 1", client.ComputeAttributeIfAbsent(key, resolver));
		Assert.Equal("value 1", client.ComputeAttributeIfAbsent(key, resolver));
	}

	[Fact]
	public void Extended_attributes_of_SFTP_are_written() {
		var extensions = new LinkedHashMap<string, byte[]>();
		extensions.Put("name@example.com", [1, 2, 3]);
		var attributes = new LinkedHashMap<string, object>();
		attributes.Put(IoUtils.ExtendedViewAttr, extensions);
		foreach (int version in new[] { SftpConstants.SftpV3, SftpConstants.SftpV6 }) {
			var buffer = new ByteArrayBuffer();
			SftpHelper.WriteAttrs<ByteArrayBuffer>(buffer, version, attributes);
			Assert.Contains("name@example.com", System.Text.Encoding.UTF8.GetString(buffer.CompactData));
		}
	}

	[Fact]
	public void The_client_can_ask_for_the_passwords_of_key_files() {
		object provider = new FileKeyPairProvider();
		Assert.IsAssignableFrom<IFilePasswordProviderManager>(provider);
		var password = IFilePasswordProvider.Of("secret");
		((IFilePasswordProviderManager)provider).SetFilePasswordProvider(password);
		Assert.Same(password, ((FileKeyPairProvider)provider).PasswordFinder);
	}

	[Fact]
	public void Constants_read_by_their_names_are_those_of_java() {
		Assert.Equal("SSH_MSG_KEXINIT", SshdSharp.Common.SshConstants.GetCommandMessageName(SshdSharp.Common.SshConstants.SshMsgKexinit));
		Assert.Equal("SSH_FX_EOF", SshdSharp.Sftp.Common.SftpConstants.GetStatusName(SshdSharp.Sftp.Common.SftpConstants.SshFxEof));
	}
}
