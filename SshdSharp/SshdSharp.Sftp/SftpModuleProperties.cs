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
namespace SshdSharp.Sftp;

using Sharpen;
using AbstractSftpClient = SshdSharp.Sftp.Client.Impl.AbstractSftpClient;
using ClientChannelHolder = SshdSharp.Client.Channel.ClientChannelHolder;
using FactoryManager = SshdSharp.Common.FactoryManager;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpHelper = SshdSharp.Sftp.Common.SftpHelper;
using SshConstants = SshdSharp.Common.SshConstants;
using SshServerConfigFileReader = SshdSharp.Server.Config.SshServerConfigFileReader;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Configurable properties for sshd-sftp.</summary>
public sealed class SftpModuleProperties {
	/// <summary>
	/// Used to indicate the <c>Charset</c> (or its name) for decoding referenced files/folders names - extracted from
	/// the client session when 1st initialized.
	/// </summary>
	/// <seealso cref="SftpClient.NameDecodingCharset"/>
	/// <seealso cref="SftpClient.NameDecodingCharset"/>
	public static readonly global::SshdSharp.Common.Property<Charset> NAME_DECODING_CHARSET = global::SshdSharp.Common.Property.Charset("sftp-name-decoding-charset", StandardCharsets.UTF_8);

	/// <summary>
	/// Property that can be used on the <see cref="FactoryManager"/> to control the internal timeout
	/// used by the client to open a channel.
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<Duration> SFTP_CHANNEL_OPEN_TIMEOUT = global::SshdSharp.Common.Property.Duration("sftp-channel-open-timeout", Duration.OfSeconds(15L));

	/// <summary>
	/// The maximum size of the channel pool used by an <c>org.apache.sshd.sftp.client.fs.SftpFileSystem</c>; by default
	/// 8. The value must be &gt; zero.
	/// </summary>
	/// <remarks>Deprecated. since 2.17.0 this has no effect since there is no pool anymore</remarks>
	public static readonly global::SshdSharp.Common.Property<int?> POOL_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-pool-size", 8);

	/// <summary>
	/// A timeout after which idle channels in the pool of an <c>org.apache.sshd.sftp.client.fs.SftpFileSystem</c> are
	/// removed from the pool and closed; by default 10 seconds. If set to zero, channels in the pool will not expire and
	/// will be closed only then the file system is closed, or if the server closes them.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The duration should not be shorter than 1 millisecond. If it is, 1 millisecond will be assumed.
	/// </para><para>Deprecated. since 2.17.0 this has no effect since there is no pool anymore</para>
	/// </remarks>
	public static readonly global::SshdSharp.Common.Property<Duration> POOL_LIFE_TIME = global::SshdSharp.Common.Property.Duration("sftp-fs-pool-life-time", Duration.OfSeconds(10));

	/// <summary>
	/// If &gt;= 0, that many channels may be kept open in the channel pool of an
	/// <c>org.apache.sshd.sftp.client.fs.SftpFileSystem</c> even if they are idle; by default 1. If &gt;=
	/// <see cref="SftpModuleProperties.POOL_SIZE"/>, channels will not expire and will be closed only then the file system is closed, or if the
	/// server closes them.
	/// </summary>
	/// <remarks>Deprecated. since 2.17.0 this has no effect since there is no pool anymore</remarks>
	public static readonly global::SshdSharp.Common.Property<int?> POOL_CORE_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-pool-core-size", 1);

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	public static readonly global::SshdSharp.Common.Property<int?> READ_BUFFER_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-read-buffer-size");

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	public static readonly global::SshdSharp.Common.Property<int?> WRITE_BUFFER_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-write-buffer-size");

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	public static readonly global::SshdSharp.Common.Property<Duration> CONNECT_TIME = global::SshdSharp.Common.Property.Duration("sftp-fs-connect-time", Duration.OfSeconds(15L));

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	public static readonly global::SshdSharp.Common.Property<Duration> AUTH_TIME = global::SshdSharp.Common.Property.Duration("sftp-fs-auth-time", Duration.OfSeconds(15L));

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	public static readonly global::SshdSharp.Common.Property<Charset> NAME_DECODER_CHARSET = global::SshdSharp.Common.Property.Charset("sftp-fs-name-decoder-charset", StandardCharsets.UTF_8);

	/// <summary>
	/// Property used to avoid large buffers when
	/// <see cref="AbstractSftpClient.Write"/> is
	/// invoked with a large buffer size.
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<int?> WRITE_CHUNK_SIZE = global::SshdSharp.Common.Property.Integer("sftp-client-write-chunk-size", SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT - Long.SIZE);

	/// <summary>Internal allocate buffer size when copying data to/from the channel</summary>
	public static readonly global::SshdSharp.Common.Property<int?> COPY_BUF_SIZE = global::SshdSharp.Common.Property.Integer("sftp-channel-copy-buf-size", IoUtils.DEFAULT_COPY_SIZE);

	/// <summary>
	/// Used to control whether to append the end-of-list indicator for SSH_FXP_NAME responses via
	/// <see cref="SftpHelper.IndicateEndOfNamesList"/> call, as indicated by
	/// SFTP v6 - section 9.4
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<bool?> APPEND_END_OF_LIST_INDICATOR = global::SshdSharp.Common.Property.Bool("sftp-append-eol-indicator", true);

	/// <summary>Whether to automatically follow symbolic links when resolving paths</summary>
	public static readonly global::SshdSharp.Common.Property<bool?> AUTO_FOLLOW_LINKS = global::SshdSharp.Common.Property.Bool("sftp-auto-follow-links", true);

	/// <summary>
	/// Allows controlling reports of which client extensions are supported (and reported via &quot;support&quot; and
	/// &quot;support2&quot; server extensions) as a comma-separate list of names. Note: requires overriding the
	/// <c>AbstractSftpSubsystemHelper.executeExtendedCommand(Buffer, int, String)</c> command accordingly. If empty
	/// string is set then no server extensions are reported
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<string> CLIENT_EXTENSIONS = global::SshdSharp.Common.Property.String("sftp-client-extensions");

	/// <summary>
	/// Comma-separated list of which <c>OpenSSH</c> extensions are reported and what version is reported for each -
	/// format: <c>name=version</c>. If empty value set, then no such extensions are reported. Otherwise, the
	/// <c>AbstractSftpSubsystemHelper.DEFAULT_OPEN_SSH_EXTENSIONS</c> are used
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<string> OPENSSH_EXTENSIONS = global::SshdSharp.Common.Property.String("sftp-openssh-extensions");

	/// <summary>
	/// Comma separate list of <c>SSH_ACL_CAP_xxx</c> names - where name can be without the prefix. If not defined then
	/// <c>AbstractSftpSubsystemHelper.DEFAULT_ACL_SUPPORTED_MASK</c> is used
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<string> ACL_SUPPORTED_MASK = global::SshdSharp.Common.Property.String("sftp-acl-supported-mask");

	/// <summary>
	/// Property that can be used to set the reported NL value. If not set, then <see cref="IoUtils.EOL"/> is used
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<string> NEWLINE_VALUE = global::SshdSharp.Common.Property.String("sftp-newline", IoUtils.EOL);

	public const int MIN_READDATA_PACKET_LENGTH = 32768;

	/// <summary>
	/// Force the use of a max. packet length for <c>AbstractSftpSubsystemHelper.doRead(Buffer, int)</c> protection
	/// against malicious packets
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<int?> MAX_READDATA_PACKET_LENGTH = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-max-readdata-packet-length", 63 * 1024), new ConsumerLambda<int?>((l) => ValidateUtils.CheckTrue(l.Value >= MIN_READDATA_PACKET_LENGTH, "Length is below min.: %d", l)));

	public const int MIN_WRITEDATA_PACKET_LENGTH = 32768;

	/// <summary>
	/// Force the use of a max. packet length for <c>AbstractSftpSubsystemHelper.doWrite(Buffer, int)</c> protection
	/// against malicious packets
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<int?> MAX_WRITEDATA_PACKET_LENGTH = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-max-writedata-packet-length", 256 * 1024), new ConsumerLambda<int?>((l) => ValidateUtils.CheckTrue(l.Value >= MIN_WRITEDATA_PACKET_LENGTH, "Length is below min.: %d", l)));

	/// <summary>
	/// Properties key for the maximum of available open handles per session. By default we impose virtually no limit and
	/// rely on the O/S.
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<int?> MAX_OPEN_HANDLES_PER_SESSION = global::SshdSharp.Common.Property.Integer("max-open-handles-per-session", Integer.MAX_VALUE - 1);

	public const int MIN_FILE_HANDLE_SIZE = Integer.BYTES;

	// ~uint32
	public const int DEFAULT_FILE_HANDLE_SIZE = MIN_FILE_HANDLE_SIZE;

	public const int MAX_FILE_HANDLE_SIZE = 64;

	// ~sha512
	/// <summary>Size in bytes of the opaque handle value</summary>
	/// <seealso cref="SftpModuleProperties.DEFAULT_FILE_HANDLE_SIZE"/>
	public static readonly global::SshdSharp.Common.Property<int?> FILE_HANDLE_SIZE = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-handle-size", DEFAULT_FILE_HANDLE_SIZE), new ConsumerLambda<int?>((fhs) => {
		ValidateUtils.CheckTrue(fhs.Value >= MIN_FILE_HANDLE_SIZE, "File handle size too small: %d", fhs);
		ValidateUtils.CheckTrue(fhs.Value <= MAX_FILE_HANDLE_SIZE, "File handle size too big: %d", fhs);
	}));

	public const int MIN_FILE_HANDLE_ROUNDS = 1;

	public const int DEFAULT_FILE_HANDLE_ROUNDS = MIN_FILE_HANDLE_SIZE;

	public const int MAX_FILE_HANDLE_ROUNDS = MAX_FILE_HANDLE_SIZE;

	/// <summary>
	/// Max. rounds to attempt to create a unique file handle - if all handles already in use after these many rounds,
	/// then an exception is thrown
	/// </summary>
	/// <seealso cref="SftpModuleProperties.DEFAULT_FILE_HANDLE_ROUNDS"/>
	public static readonly global::SshdSharp.Common.Property<int?> MAX_FILE_HANDLE_RAND_ROUNDS = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-handle-rand-max-rounds", DEFAULT_FILE_HANDLE_ROUNDS), new ConsumerLambda<int?>((fhrr) => {
		ValidateUtils.CheckTrue(fhrr.Value >= MIN_FILE_HANDLE_ROUNDS, "File handle rounds too small: %d", fhrr);
		ValidateUtils.CheckTrue(fhrr.Value <= MAX_FILE_HANDLE_ROUNDS, "File handle rounds too big: %d", fhrr);
	}));

	/// <summary>
	/// Maximum amount of data allocated for listing the contents of a directory in any single invocation of
	/// <c>SftpSubsystem.doReadDir(Buffer, int)</c>
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<int?> MAX_READDIR_DATA_SIZE = global::SshdSharp.Common.Property.Integer("sftp-max-readdir-data-size", 16 * 1024);

	/// <summary>
	/// Apparently some SFTP servers may return more data than requested in SFTP read requests. This is a violation of
	/// the SFTP protocol. If this flag is <c>true</c>, such excess data is ignored and a warning is logged. If the flag
	/// is <c>false</c> (the default), an exception is thrown. The flag can be set on an SSH session or on the
	/// <see cref="ClientChannelHolder.ClientChannel">client channel</see> of an <see cref="SftpClient"/>.
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<bool?> TOLERATE_EXCESS_DATA = global::SshdSharp.Common.Property.Bool("sftp-tolerate-excess-data", false);

	/// <summary>Force the use of a given sftp version</summary>
	public static readonly global::SshdSharp.Common.Property<int?> SFTP_VERSION = SshServerConfigFileReader.SFTP_FORCED_VERSION_PROP;

	private SftpModuleProperties() {
		throw new System.NotSupportedException("No instance");
	}
}
