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
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using SshServerConfigFileReader = SshdSharp.Server.Config.SshServerConfigFileReader;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Configurable properties for sshd-sftp.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class SftpModuleProperties {
	/*
	 * Used to indicate the {@link Charset} (or its name) for decoding referenced files/folders names - extracted from
	 * the client session when 1st initialized.
	 *
	 * @see SftpClient#getNameDecodingCharset()
	 * @see SftpClient#setNameDecodingCharset(Charset)
	 */
	public static readonly global::SshdSharp.Common.Property<Charset> NAME_DECODING_CHARSET = global::SshdSharp.Common.Property.Charset("sftp-name-decoding-charset", StandardCharsets.UTF_8);

	/*
	 * Property that can be used on the {@link org.apache.sshd.common.FactoryManager} to control the internal timeout
	 * used by the client to open a channel.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> SFTP_CHANNEL_OPEN_TIMEOUT = global::SshdSharp.Common.Property.Duration("sftp-channel-open-timeout", Duration.OfSeconds(15L));

	/*
	 * The maximum size of the channel pool used by an {@link org.apache.sshd.sftp.client.fs.SftpFileSystem}; by default
	 * 8. The value must be &gt; zero.
	 *
	 * @see        org.apache.sshd.sftp.client.fs.SftpFileSystem
	 * @deprecated since 2.17.0 this has no effect since there is no pool anymore
	 */
	public static readonly global::SshdSharp.Common.Property<int?> POOL_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-pool-size", 8);

	/*
	 * A timeout after which idle channels in the pool of an {@link org.apache.sshd.sftp.client.fs.SftpFileSystem} are
	 * removed from the pool and closed; by default 10 seconds. If set to zero, channels in the pool will not expire and
	 * will be closed only then the file system is closed, or if the server closes them.
	 * <p>
	 * The duration should not be shorter than 1 millisecond. If it is, 1 millisecond will be assumed.
	 * </p>
	 *
	 * @see        org.apache.sshd.sftp.client.fs.SftpFileSystem
	 * @deprecated since 2.17.0 this has no effect since there is no pool anymore
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> POOL_LIFE_TIME = global::SshdSharp.Common.Property.Duration("sftp-fs-pool-life-time", Duration.OfSeconds(10));

	/*
	 * If &gt;= 0, that many channels may be kept open in the channel pool of an
	 * {@link org.apache.sshd.sftp.client.fs.SftpFileSystem} even if they are idle; by default 1. If &gt;=
	 * {@link #POOL_SIZE}, channels will not expire and will be closed only then the file system is closed, or if the
	 * server closes them.
	 *
	 * @see        org.apache.sshd.sftp.client.fs.SftpFileSystem
	 * @deprecated since 2.17.0 this has no effect since there is no pool anymore
	 */
	public static readonly global::SshdSharp.Common.Property<int?> POOL_CORE_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-pool-core-size", 1);

	/*
	 * See {@link org.apache.sshd.sftp.client.fs.SftpFileSystemProvider}.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> READ_BUFFER_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-read-buffer-size");

	/*
	 * See {@link org.apache.sshd.sftp.client.fs.SftpFileSystemProvider}.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> WRITE_BUFFER_SIZE = global::SshdSharp.Common.Property.Integer("sftp-fs-write-buffer-size");

	/*
	 * See {@link org.apache.sshd.sftp.client.fs.SftpFileSystemProvider}.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> CONNECT_TIME = global::SshdSharp.Common.Property.Duration("sftp-fs-connect-time", Duration.OfSeconds(15L));

	/*
	 * See {@link org.apache.sshd.sftp.client.fs.SftpFileSystemProvider}.
	 */
	public static readonly global::SshdSharp.Common.Property<Duration> AUTH_TIME = global::SshdSharp.Common.Property.Duration("sftp-fs-auth-time", Duration.OfSeconds(15L));

	/*
	 * See {@link org.apache.sshd.sftp.client.fs.SftpFileSystemProvider}.
	 */
	public static readonly global::SshdSharp.Common.Property<Charset> NAME_DECODER_CHARSET = global::SshdSharp.Common.Property.Charset("sftp-fs-name-decoder-charset", StandardCharsets.UTF_8);

	/*
	 * Property used to avoid large buffers when
	 * {@link org.apache.sshd.sftp.client.impl.AbstractSftpClient#write(SftpClient.Handle, long, byte[], int, int)} is
	 * invoked with a large buffer size.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> WRITE_CHUNK_SIZE = global::SshdSharp.Common.Property.Integer("sftp-client-write-chunk-size", SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT - Long.SIZE);

	/*
	 * Internal allocate buffer size when copying data to/from the channel
	 */
	public static readonly global::SshdSharp.Common.Property<int?> COPY_BUF_SIZE = global::SshdSharp.Common.Property.Integer("sftp-channel-copy-buf-size", IoUtils.DEFAULT_COPY_SIZE);

	/*
	 * Used to control whether to append the end-of-list indicator for SSH_FXP_NAME responses via
	 * {@link SftpHelper#indicateEndOfNamesList(Buffer, int, PropertyResolver, boolean)} call, as indicated by
	 * <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#section-9.4">SFTP v6 - section 9.4</A>
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> APPEND_END_OF_LIST_INDICATOR = global::SshdSharp.Common.Property.Bool("sftp-append-eol-indicator", true);

	/*
	 * Whether to automatically follow symbolic links when resolving paths
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> AUTO_FOLLOW_LINKS = global::SshdSharp.Common.Property.Bool("sftp-auto-follow-links", true);

	/*
	 * Allows controlling reports of which client extensions are supported (and reported via &quot;support&quot; and
	 * &quot;support2&quot; server extensions) as a comma-separate list of names. <B>Note:</B> requires overriding the
	 * {@link AbstractSftpSubsystemHelper#executeExtendedCommand(Buffer, int, String)} command accordingly. If empty
	 * string is set then no server extensions are reported
	 *
	 * @see AbstractSftpSubsystemHelper#DEFAULT_SUPPORTED_CLIENT_EXTENSIONS
	 */
	public static readonly global::SshdSharp.Common.Property<string> CLIENT_EXTENSIONS = global::SshdSharp.Common.Property.String("sftp-client-extensions");

	/*
	 * Comma-separated list of which {@code OpenSSH} extensions are reported and what version is reported for each -
	 * format: {@code name=version}. If empty value set, then no such extensions are reported. Otherwise, the
	 * {@link AbstractSftpSubsystemHelper#DEFAULT_OPEN_SSH_EXTENSIONS} are used
	 */
	public static readonly global::SshdSharp.Common.Property<string> OPENSSH_EXTENSIONS = global::SshdSharp.Common.Property.String("sftp-openssh-extensions");

	/*
	 * Comma separate list of {@code SSH_ACL_CAP_xxx} names - where name can be without the prefix. If not defined then
	 * {@link AbstractSftpSubsystemHelper#DEFAULT_ACL_SUPPORTED_MASK} is used
	 */
	public static readonly global::SshdSharp.Common.Property<string> ACL_SUPPORTED_MASK = global::SshdSharp.Common.Property.String("sftp-acl-supported-mask");

	/*
	 * Property that can be used to set the reported NL value. If not set, then {@link IoUtils#EOL} is used
	 */
	public static readonly global::SshdSharp.Common.Property<string> NEWLINE_VALUE = global::SshdSharp.Common.Property.String("sftp-newline", IoUtils.EOL);

	public const int MIN_READDATA_PACKET_LENGTH = 32768;

	/*
	 * Force the use of a max. packet length for {@link AbstractSftpSubsystemHelper#doRead(Buffer, int)} protection
	 * against malicious packets
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_READDATA_PACKET_LENGTH = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-max-readdata-packet-length", 63 * 1024), new ConsumerLambda<int?>((l) => ValidateUtils.CheckTrue(l.Value >= MIN_READDATA_PACKET_LENGTH, "Length is below min.: %d", l)));

	public const int MIN_WRITEDATA_PACKET_LENGTH = 32768;

	/*
	 * Force the use of a max. packet length for {@link AbstractSftpSubsystemHelper#doWrite(Buffer, int)} protection
	 * against malicious packets
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_WRITEDATA_PACKET_LENGTH = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-max-writedata-packet-length", 256 * 1024), new ConsumerLambda<int?>((l) => ValidateUtils.CheckTrue(l.Value >= MIN_WRITEDATA_PACKET_LENGTH, "Length is below min.: %d", l)));

	/*
	 * Properties key for the maximum of available open handles per session. By default we impose virtually no limit and
	 * rely on the O/S.
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_OPEN_HANDLES_PER_SESSION = global::SshdSharp.Common.Property.Integer("max-open-handles-per-session", Integer.MAX_VALUE - 1);

	public const int MIN_FILE_HANDLE_SIZE = Integer.BYTES;

	// ~uint32
	public const int DEFAULT_FILE_HANDLE_SIZE = MIN_FILE_HANDLE_SIZE;

	public const int MAX_FILE_HANDLE_SIZE = 64;

	// ~sha512
	/*
	 * Size in bytes of the opaque handle value
	 *
	 * @see #DEFAULT_FILE_HANDLE_SIZE
	 */
	public static readonly global::SshdSharp.Common.Property<int?> FILE_HANDLE_SIZE = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-handle-size", DEFAULT_FILE_HANDLE_SIZE), new ConsumerLambda<int?>((fhs) => {
		ValidateUtils.CheckTrue(fhs.Value >= MIN_FILE_HANDLE_SIZE, "File handle size too small: %d", fhs);
		ValidateUtils.CheckTrue(fhs.Value <= MAX_FILE_HANDLE_SIZE, "File handle size too big: %d", fhs);
	}));

	public const int MIN_FILE_HANDLE_ROUNDS = 1;

	public const int DEFAULT_FILE_HANDLE_ROUNDS = MIN_FILE_HANDLE_SIZE;

	public const int MAX_FILE_HANDLE_ROUNDS = MAX_FILE_HANDLE_SIZE;

	/*
	 * Max. rounds to attempt to create a unique file handle - if all handles already in use after these many rounds,
	 * then an exception is thrown
	 *
	 * @see SftpSubsystem#generateFileHandle(Path)
	 * @see #DEFAULT_FILE_HANDLE_ROUNDS
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_FILE_HANDLE_RAND_ROUNDS = global::SshdSharp.Common.Property.DoValidating<int?>(global::SshdSharp.Common.Property.Integer("sftp-handle-rand-max-rounds", DEFAULT_FILE_HANDLE_ROUNDS), new ConsumerLambda<int?>((fhrr) => {
		ValidateUtils.CheckTrue(fhrr.Value >= MIN_FILE_HANDLE_ROUNDS, "File handle rounds too small: %d", fhrr);
		ValidateUtils.CheckTrue(fhrr.Value <= MAX_FILE_HANDLE_ROUNDS, "File handle rounds too big: %d", fhrr);
	}));

	/*
	 * Maximum amount of data allocated for listing the contents of a directory in any single invocation of
	 * {@link SftpSubsystem#doReadDir(Buffer, int)}
	 */
	public static readonly global::SshdSharp.Common.Property<int?> MAX_READDIR_DATA_SIZE = global::SshdSharp.Common.Property.Integer("sftp-max-readdir-data-size", 16 * 1024);

	/*
	 * Apparently some SFTP servers may return more data than requested in SFTP read requests. This is a violation of
	 * the SFTP protocol. If this flag is {@code true}, such excess data is ignored and a warning is logged. If the flag
	 * is {@code false} (the default), an exception is thrown. The flag can be set on an SSH session or on the
	 * {@link SftpClient#getClientChannel() client channel} of an {@link SftpClient}.
	 */
	public static readonly global::SshdSharp.Common.Property<bool?> TOLERATE_EXCESS_DATA = global::SshdSharp.Common.Property.Bool("sftp-tolerate-excess-data", false);

	/*
	 * Force the use of a given sftp version
	 */
	public static readonly global::SshdSharp.Common.Property<int?> SFTP_VERSION = SshServerConfigFileReader.SFTP_FORCED_VERSION_PROP;

	private SftpModuleProperties() {
		throw new System.NotSupportedException("No instance");
	}
}
