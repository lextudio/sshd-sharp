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
using IClientChannelHolder = SshdSharp.Client.Channel.IClientChannelHolder;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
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
	/// <seealso cref="ISftpClient.NameDecodingCharset"/>
	/// <seealso cref="ISftpClient.NameDecodingCharset"/>
	[Sharpen.JavaName("NAME_DECODING_CHARSET")] public static readonly global::SshdSharp.Common.IProperty<Charset> NameDecodingCharset = global::SshdSharp.Common.IProperty.Charset("sftp-name-decoding-charset", StandardCharsets.UTF_8);

	/// <summary>
	/// Property that can be used on the <see cref="IFactoryManager"/> to control the internal timeout
	/// used by the client to open a channel.
	/// </summary>
	[Sharpen.JavaName("SFTP_CHANNEL_OPEN_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> SftpChannelOpenTimeout = global::SshdSharp.Common.IProperty.Duration("sftp-channel-open-timeout", Duration.OfSeconds(15L));

	/// <summary>
	/// The maximum size of the channel pool used by an <c>org.apache.sshd.sftp.client.fs.SftpFileSystem</c>; by default
	/// 8. The value must be &gt; zero.
	/// </summary>
	/// <remarks>Deprecated. since 2.17.0 this has no effect since there is no pool anymore</remarks>
	[Sharpen.JavaName("POOL_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> PoolSize = global::SshdSharp.Common.IProperty.Integer("sftp-fs-pool-size", 8);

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
	[Sharpen.JavaName("POOL_LIFE_TIME")] public static readonly global::SshdSharp.Common.IProperty<Duration> PoolLifeTime = global::SshdSharp.Common.IProperty.Duration("sftp-fs-pool-life-time", Duration.OfSeconds(10));

	/// <summary>
	/// If &gt;= 0, that many channels may be kept open in the channel pool of an
	/// <c>org.apache.sshd.sftp.client.fs.SftpFileSystem</c> even if they are idle; by default 1. If &gt;=
	/// <see cref="SftpModuleProperties.PoolSize"/>, channels will not expire and will be closed only then the file system is closed, or if the
	/// server closes them.
	/// </summary>
	/// <remarks>Deprecated. since 2.17.0 this has no effect since there is no pool anymore</remarks>
	[Sharpen.JavaName("POOL_CORE_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> PoolCoreSize = global::SshdSharp.Common.IProperty.Integer("sftp-fs-pool-core-size", 1);

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	[Sharpen.JavaName("READ_BUFFER_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> ReadBufferSize = global::SshdSharp.Common.IProperty.Integer("sftp-fs-read-buffer-size");

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	[Sharpen.JavaName("WRITE_BUFFER_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> WriteBufferSize = global::SshdSharp.Common.IProperty.Integer("sftp-fs-write-buffer-size");

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	[Sharpen.JavaName("CONNECT_TIME")] public static readonly global::SshdSharp.Common.IProperty<Duration> ConnectTime = global::SshdSharp.Common.IProperty.Duration("sftp-fs-connect-time", Duration.OfSeconds(15L));

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	[Sharpen.JavaName("AUTH_TIME")] public static readonly global::SshdSharp.Common.IProperty<Duration> AuthTime = global::SshdSharp.Common.IProperty.Duration("sftp-fs-auth-time", Duration.OfSeconds(15L));

	/// <summary>See <c>org.apache.sshd.sftp.client.fs.SftpFileSystemProvider</c>.</summary>
	[Sharpen.JavaName("NAME_DECODER_CHARSET")] public static readonly global::SshdSharp.Common.IProperty<Charset> NameDecoderCharset = global::SshdSharp.Common.IProperty.Charset("sftp-fs-name-decoder-charset", StandardCharsets.UTF_8);

	/// <summary>
	/// Property used to avoid large buffers when
	/// <see cref="AbstractSftpClient.Write"/> is
	/// invoked with a large buffer size.
	/// </summary>
	[Sharpen.JavaName("WRITE_CHUNK_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> WriteChunkSize = global::SshdSharp.Common.IProperty.Integer("sftp-client-write-chunk-size", SshConstants.SshRequiredPayloadPacketLengthSupport - Long.SIZE);

	/// <summary>Internal allocate buffer size when copying data to/from the channel</summary>
	[Sharpen.JavaName("COPY_BUF_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> CopyBufSize = global::SshdSharp.Common.IProperty.Integer("sftp-channel-copy-buf-size", IoUtils.DefaultCopySize);

	/// <summary>
	/// Used to control whether to append the end-of-list indicator for SSH_FXP_NAME responses via
	/// <see cref="SftpHelper.IndicateEndOfNamesList"/> call, as indicated by
	/// SFTP v6 - section 9.4
	/// </summary>
	[Sharpen.JavaName("APPEND_END_OF_LIST_INDICATOR")] public static readonly global::SshdSharp.Common.IProperty<bool?> AppendEndOfListIndicator = global::SshdSharp.Common.IProperty.Bool("sftp-append-eol-indicator", true);

	/// <summary>Whether to automatically follow symbolic links when resolving paths</summary>
	[Sharpen.JavaName("AUTO_FOLLOW_LINKS")] public static readonly global::SshdSharp.Common.IProperty<bool?> AutoFollowLinks = global::SshdSharp.Common.IProperty.Bool("sftp-auto-follow-links", true);

	/// <summary>
	/// Allows controlling reports of which client extensions are supported (and reported via &quot;support&quot; and
	/// &quot;support2&quot; server extensions) as a comma-separate list of names. Note: requires overriding the
	/// <c>AbstractSftpSubsystemHelper.executeExtendedCommand(Buffer, int, String)</c> command accordingly. If empty
	/// string is set then no server extensions are reported
	/// </summary>
	[Sharpen.JavaName("CLIENT_EXTENSIONS")] public static readonly global::SshdSharp.Common.IProperty<string> ClientExtensions = global::SshdSharp.Common.IProperty.String("sftp-client-extensions");

	/// <summary>
	/// Comma-separated list of which <c>OpenSSH</c> extensions are reported and what version is reported for each -
	/// format: <c>name=version</c>. If empty value set, then no such extensions are reported. Otherwise, the
	/// <c>AbstractSftpSubsystemHelper.DEFAULT_OPEN_SSH_EXTENSIONS</c> are used
	/// </summary>
	[Sharpen.JavaName("OPENSSH_EXTENSIONS")] public static readonly global::SshdSharp.Common.IProperty<string> OpensshExtensions = global::SshdSharp.Common.IProperty.String("sftp-openssh-extensions");

	/// <summary>
	/// Comma separate list of <c>SSH_ACL_CAP_xxx</c> names - where name can be without the prefix. If not defined then
	/// <c>AbstractSftpSubsystemHelper.DEFAULT_ACL_SUPPORTED_MASK</c> is used
	/// </summary>
	[Sharpen.JavaName("ACL_SUPPORTED_MASK")] public static readonly global::SshdSharp.Common.IProperty<string> AclSupportedMask = global::SshdSharp.Common.IProperty.String("sftp-acl-supported-mask");

	/// <summary>
	/// Property that can be used to set the reported NL value. If not set, then <see cref="IoUtils.Eol"/> is used
	/// </summary>
	[Sharpen.JavaName("NEWLINE_VALUE")] public static readonly global::SshdSharp.Common.IProperty<string> NewlineValue = global::SshdSharp.Common.IProperty.String("sftp-newline", IoUtils.Eol);

	[Sharpen.JavaName("MIN_READDATA_PACKET_LENGTH")] public const int MinReaddataPacketLength = 32768;

	/// <summary>
	/// Force the use of a max. packet length for <c>AbstractSftpSubsystemHelper.doRead(Buffer, int)</c> protection
	/// against malicious packets
	/// </summary>
	[Sharpen.JavaName("MAX_READDATA_PACKET_LENGTH")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxReaddataPacketLength = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("sftp-max-readdata-packet-length", 63 * 1024), new ConsumerLambda<int?>((l) => ValidateUtils.CheckTrue(l.Value >= MinReaddataPacketLength, "Length is below min.: %d", l)));

	[Sharpen.JavaName("MIN_WRITEDATA_PACKET_LENGTH")] public const int MinWritedataPacketLength = 32768;

	/// <summary>
	/// Force the use of a max. packet length for <c>AbstractSftpSubsystemHelper.doWrite(Buffer, int)</c> protection
	/// against malicious packets
	/// </summary>
	[Sharpen.JavaName("MAX_WRITEDATA_PACKET_LENGTH")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxWritedataPacketLength = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("sftp-max-writedata-packet-length", 256 * 1024), new ConsumerLambda<int?>((l) => ValidateUtils.CheckTrue(l.Value >= MinWritedataPacketLength, "Length is below min.: %d", l)));

	/// <summary>
	/// Properties key for the maximum of available open handles per session. By default we impose virtually no limit and
	/// rely on the O/S.
	/// </summary>
	[Sharpen.JavaName("MAX_OPEN_HANDLES_PER_SESSION")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxOpenHandlesPerSession = global::SshdSharp.Common.IProperty.Integer("max-open-handles-per-session", Integer.MAX_VALUE - 1);

	[Sharpen.JavaName("MIN_FILE_HANDLE_SIZE")] public const int MinFileHandleSize = Integer.BYTES;

	// ~uint32
	[Sharpen.JavaName("DEFAULT_FILE_HANDLE_SIZE")] public const int DefaultFileHandleSize = MinFileHandleSize;

	[Sharpen.JavaName("MAX_FILE_HANDLE_SIZE")] public const int MaxFileHandleSize = 64;

	// ~sha512
	/// <summary>Size in bytes of the opaque handle value</summary>
	/// <seealso cref="SftpModuleProperties.DefaultFileHandleSize"/>
	[Sharpen.JavaName("FILE_HANDLE_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> FileHandleSize = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("sftp-handle-size", DefaultFileHandleSize), new ConsumerLambda<int?>((fhs) => {
		ValidateUtils.CheckTrue(fhs.Value >= MinFileHandleSize, "File handle size too small: %d", fhs);
		ValidateUtils.CheckTrue(fhs.Value <= MaxFileHandleSize, "File handle size too big: %d", fhs);
	}));

	[Sharpen.JavaName("MIN_FILE_HANDLE_ROUNDS")] public const int MinFileHandleRounds = 1;

	[Sharpen.JavaName("DEFAULT_FILE_HANDLE_ROUNDS")] public const int DefaultFileHandleRounds = MinFileHandleSize;

	[Sharpen.JavaName("MAX_FILE_HANDLE_ROUNDS")] public const int MaxFileHandleRounds = MaxFileHandleSize;

	/// <summary>
	/// Max. rounds to attempt to create a unique file handle - if all handles already in use after these many rounds,
	/// then an exception is thrown
	/// </summary>
	/// <seealso cref="SftpModuleProperties.DefaultFileHandleRounds"/>
	[Sharpen.JavaName("MAX_FILE_HANDLE_RAND_ROUNDS")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxFileHandleRandRounds = global::SshdSharp.Common.IProperty.DoValidating<int?>(global::SshdSharp.Common.IProperty.Integer("sftp-handle-rand-max-rounds", DefaultFileHandleRounds), new ConsumerLambda<int?>((fhrr) => {
		ValidateUtils.CheckTrue(fhrr.Value >= MinFileHandleRounds, "File handle rounds too small: %d", fhrr);
		ValidateUtils.CheckTrue(fhrr.Value <= MaxFileHandleRounds, "File handle rounds too big: %d", fhrr);
	}));

	/// <summary>
	/// Maximum amount of data allocated for listing the contents of a directory in any single invocation of
	/// <c>SftpSubsystem.doReadDir(Buffer, int)</c>
	/// </summary>
	[Sharpen.JavaName("MAX_READDIR_DATA_SIZE")] public static readonly global::SshdSharp.Common.IProperty<int?> MaxReaddirDataSize = global::SshdSharp.Common.IProperty.Integer("sftp-max-readdir-data-size", 16 * 1024);

	/// <summary>
	/// Apparently some SFTP servers may return more data than requested in SFTP read requests. This is a violation of
	/// the SFTP protocol. If this flag is <c>true</c>, such excess data is ignored and a warning is logged. If the flag
	/// is <c>false</c> (the default), an exception is thrown. The flag can be set on an SSH session or on the
	/// <see cref="IClientChannelHolder.ClientChannel">client channel</see> of an <see cref="ISftpClient"/>.
	/// </summary>
	[Sharpen.JavaName("TOLERATE_EXCESS_DATA")] public static readonly global::SshdSharp.Common.IProperty<bool?> TolerateExcessData = global::SshdSharp.Common.IProperty.Bool("sftp-tolerate-excess-data", false);

	/// <summary>Force the use of a given sftp version</summary>
	[Sharpen.JavaName("SFTP_VERSION")] public static readonly global::SshdSharp.Common.IProperty<int?> SftpVersion = SshServerConfigFileReader.SftpForcedVersionProp;

	private SftpModuleProperties() {
		throw new System.NotSupportedException("No instance");
	}
}
