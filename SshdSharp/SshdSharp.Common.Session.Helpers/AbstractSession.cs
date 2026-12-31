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
namespace SshdSharp.Common.Session.Helpers;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultKeyExchangeFuture = SshdSharp.Common.Future.DefaultKeyExchangeFuture;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using GlobalRequestException = SshdSharp.Common.Global.GlobalRequestException;
using GlobalRequestFuture = SshdSharp.Common.Future.GlobalRequestFuture;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IChannelListener = SshdSharp.Common.Channel.IChannelListener;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICipherFactory = SshdSharp.Common.Cipher.ICipherFactory;
using ICipherInformation = SshdSharp.Common.Cipher.ICipherInformation;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using ICompression = SshdSharp.Common.Compression.ICompression;
using ICompressionInformation = SshdSharp.Common.Compression.ICompressionInformation;
using IDigest = SshdSharp.Common.Digest.IDigest;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IKexExtensionHandler = SshdSharp.Common.Kex.Extension.IKexExtensionHandler;
using IKeyExchange = SshdSharp.Common.Kex.IKeyExchange;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using IKeyExchangeFuture = SshdSharp.Common.Future.IKeyExchangeFuture;
using IMac = SshdSharp.Common.Mac.IMac;
using IMacInformation = SshdSharp.Common.Mac.IMacInformation;
using INamedResource = SshdSharp.Common.INamedResource;
using IPortForwardingEventListener = SshdSharp.Common.Forward.IPortForwardingEventListener;
using IRandom = SshdSharp.Common.Random.IRandom;
using IReadable = SshdSharp.Common.Util.IReadable;
using IReservedSessionMessagesHandler = SshdSharp.Common.Session.IReservedSessionMessagesHandler;
using IService = SshdSharp.Common.IService;
using ISession = SshdSharp.Common.Session.ISession;
using ISessionDisconnectHandler = SshdSharp.Common.Session.ISessionDisconnectHandler;
using ISessionListener = SshdSharp.Common.Session.ISessionListener;
using IWaitableFuture = SshdSharp.Common.Future.IWaitableFuture;
using KexExtensions = SshdSharp.Common.Kex.Extension.KexExtensions;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SessionWorkBuffer = SshdSharp.Common.Session.SessionWorkBuffer;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// <para>
/// The AbstractSession handles all the basic SSH protocol such as key exchange, authentication, encoding and decoding.
/// Both server side and client side sessions should inherit from this abstract class. Some basic packet processing
/// methods are defined but the actual call to these methods should be done from the <see cref="AbstractSession.HandleMessage"/>
/// method, which is dependent on the state and side of this session.
/// </para>
///
/// TODO: if there is any very big packet, decoderBuffer and uncompressBuffer will get quite big and they won't be
/// resized down at any time. Though the packet size is really limited by the channel max packet size
/// </summary>
public abstract class AbstractSession : SessionHelper {
	/// <summary>
	/// Name of the property where this session is stored in the attributes of the underlying MINA session. See
	/// <see cref="AbstractSession.GetSession"/> and <see cref="AbstractSession.AttachSession"/>.
	/// </summary>
	[Sharpen.JavaName("SESSION")] public const string Session = "org.apache.sshd.session";

	/// <summary>The pseudo random generator</summary>
	protected internal readonly IRandom random;

	/// <summary>Session listeners container</summary>
	protected internal readonly Collection<ISessionListener> sessionListeners = new CopyOnWriteArraySet<ISessionListener>();

	protected internal readonly ISessionListener sessionListenerProxy;

	/// <summary>Channel events listener container</summary>
	protected internal readonly Collection<IChannelListener> channelListeners = new CopyOnWriteArraySet<IChannelListener>();

	protected internal readonly IChannelListener channelListenerProxy;

	/// <summary>Port forwarding events listener container</summary>
	protected internal readonly Collection<IPortForwardingEventListener> tunnelListeners = new CopyOnWriteArraySet<IPortForwardingEventListener>();

	protected internal readonly IPortForwardingEventListener tunnelListenerProxy;

	/*
	 * Key exchange support
	 */
	protected internal byte[] sessionId;

	protected internal string serverVersion;

	protected internal string clientVersion;

	// if empty then means not-initialized
	protected internal readonly Map<KexProposalOption, string> serverProposal = new EnumMap<KexProposalOption, string>(typeof(KexProposalOption));

	protected internal Map<KexProposalOption, string> unmodServerProposal;

	protected internal readonly Map<KexProposalOption, string> clientProposal = new EnumMap<KexProposalOption, string>(typeof(KexProposalOption));

	protected internal Map<KexProposalOption, string> unmodClientProposal;

	protected internal readonly Map<KexProposalOption, string> negotiationResult = new EnumMap<KexProposalOption, string>(typeof(KexProposalOption));

	protected internal Map<KexProposalOption, string> unmodNegotiationResult;

	protected internal IKeyExchange kex;

	protected internal bool? firstKexPacketFollows;

	protected internal bool initialKexDone;

	/// <summary>Holds the current key exchange state.</summary>
	protected internal readonly AtomicReference<global::SshdSharp.Common.Kex.KexState> kexState = new AtomicReference<global::SshdSharp.Common.Kex.KexState>(global::SshdSharp.Common.Kex.KexState.Unknown);

	protected internal readonly AtomicReference<DefaultKeyExchangeFuture> kexFutureHolder = new AtomicReference<DefaultKeyExchangeFuture>(null);

	// The kexInitializedFuture is fulfilled when this side (client or server) has prepared its own proposal. Access is
	// synchronized on kexState.
	protected internal DefaultKeyExchangeFuture kexInitializedFuture;

	/*
	 * SSH packets encoding / decoding support
	 */
	protected internal ICipher outCipher;

	protected internal ICipher inCipher;

	protected internal int outCipherSize = 8;

	protected internal int inCipherSize = 8;

	protected internal IMac outMac;

	protected internal IMac inMac;

	protected internal int outMacSize;

	protected internal int inMacSize;

	protected internal byte[] inMacResult;

	protected internal ICompression outCompression;

	protected internal ICompression inCompression;

	/// <summary>Input packet sequence number.</summary>
	protected internal long seqi;

	/// <summary>Output packet sequence number.</summary>
	protected internal long seqo;

	protected internal SessionWorkBuffer uncompressBuffer;

	protected internal readonly SessionWorkBuffer decoderBuffer;

	protected internal int decoderState;

	protected internal int decoderLength;

	protected internal SshException discarding;

	protected internal readonly ReentrantLock encodeLock = new ReentrantLock();

	protected internal readonly ReentrantLock decodeLock = new ReentrantLock();

	protected internal readonly object requestLock = new object();

	/// <summary>
	/// "Strict KEX" is a mitigation for the "Terrapin attack". The KEX protocol is modified as follows:
	/// </summary>
	/// <remarks>
	/// <list type="number">
	/// <item><description>During the initial (unencrypted) KEX, no extra messages not strictly necessary for KEX are allowed. The
	/// KEX_INIT message must be the first one after the version identification, and no IGNORE or DEBUG messages are
	/// allowed until the KEX is completed. If a party receives such a message, it terminates the connection.</description></item>
	/// <item><description>Message sequence numbers are reset to zero after a key exchange (initial or later). When the NEW_KEYS message
	/// has been sent, the outgoing message number is reset; after a NEW_KEYS message has been received, the incoming
	/// message number is reset.</description></item>
	/// </list>
	/// Strict KEX is negotiated in the original KEX proposal; it is active if and only if both parties indicate that
	/// they support strict KEX.
	/// </remarks>
	protected internal bool strictKex;

	protected internal long initialKexInitSequenceNumber = -1;

	/// <summary>
	/// The <see cref="KeyExchangeMessageHandler"/> instance also serves as lock protecting <see cref="AbstractSession.kexState"/> changes from DONE
	/// to INIT or RUN, and from KEYS to DONE.
	/// </summary>
	protected internal readonly KeyExchangeMessageHandler kexHandler;

	/*
	 * Rekeying
	 */
	protected internal readonly AtomicLong inPacketsCount = new AtomicLong(0L);

	protected internal readonly AtomicLong outPacketsCount = new AtomicLong(0L);

	protected internal readonly AtomicLong inBytesCount = new AtomicLong(0L);

	protected internal readonly AtomicLong outBytesCount = new AtomicLong(0L);

	protected internal readonly AtomicLong inBlocksCount = new AtomicLong(0L);

	protected internal readonly AtomicLong outBlocksCount = new AtomicLong(0L);

	protected internal readonly AtomicReference<Instant> lastKeyTimeValue = new AtomicReference<Instant>(Instant.Now());

	// we initialize them here in case super constructor calls some methods that use these values
	protected internal long maxRekyPackets;

	protected internal long maxRekeyBytes;

	protected internal Duration maxRekeyInterval;

	/// <summary>Resulting message coding settings at the end of a key exchange for incoming messages.</summary>
	/// <seealso cref="AbstractSession.PrepareNewKeys"/>
	/// <seealso cref="AbstractSession.SetInputEncoding"/>
	protected internal AbstractSession.MessageCodingSettings inSettings;

	/// <summary>Resulting message coding settings at the end of a key exchange for outgoing messages.</summary>
	/// <seealso cref="AbstractSession.PrepareNewKeys"/>
	/// <seealso cref="AbstractSession.SetOutputEncoding"/>
	protected internal AbstractSession.MessageCodingSettings outSettings;

	protected internal readonly CurrentService currentService;

	// SSH_MSG_IGNORE stream padding
	protected internal int ignorePacketDataLength;

	protected internal long ignorePacketsFrequency;

	protected internal int ignorePacketsVariance;

	protected internal readonly AtomicLong maxRekeyBlocks = new AtomicLong(CoreModuleProperties.RekeyBytesLimit.RequiredDefault.Value / 16);

	protected internal readonly AtomicLong ignorePacketsCount = new AtomicLong(CoreModuleProperties.IgnoreMessageFrequency.RequiredDefault.Value);

	/// <summary>
	/// Used to wait for results of global requests sent with <c>want-reply = true</c>. Note that per RFC 4254, global
	/// requests may be sent at any time, but success/failure replies MUST come in the order the requests were sent. Some
	/// implementations may also reply with SSH_MSG_UNIMPLEMENTED, on which RFC 4253 says they must be sent in the order
	/// the message was received.
	/// </summary>
	/// <seealso href="https://tools.ietf.org/html/rfc4254#section-4"/>
	/// <seealso href="https://tools.ietf.org/html/rfc4253#section-11.4"/>
	/// <seealso cref="AbstractSession.Request"/>
	/// <seealso cref="AbstractSession.RequestSuccess"/>
	/// <seealso cref="AbstractSession.RequestFailure"/>
	/// <seealso cref="AbstractSession.DoInvokeUnimplementedMessageHandler"/>
	/// <seealso cref="AbstractSession.PreClose"/>
	/// <remarks>
	/// <para>
	/// This implies that it is legal to send "nested" global requests: a client or server may send two (or more) global
	/// requests, and then receives two (or more) replies in the correct order: first reply for the first request sent;
	/// second reply for the second request sent.
	/// </para>
	/// <para>
	/// We keep a FIFO list of pending global requests for which we expect a reply. We always add new global requests at
	/// the head. For success and failure replies, which don't identify the message sequence number of the global
	/// request, we apply the reply to the tail of the list. For unimplemented messages, we apply it to the request
	/// identified by the message sequence number, which normally also should be the tail.
	/// </para>
	/// <para>
	/// When a reply is received, the corresponding global request is removed from the list.
	/// </para>
	/// <para>
	/// Global requests sent with <c>want-reply = false</c> are never added to this list; they are fire-and-forget.
	/// According to the SSH RFCs, the peer MUST not reply on a message with <c>want-reply = false</c>. If it does so
	/// all the same, it is broken. We might then apply the result to the wrong pending global request if we have any.
	/// </para>
	/// </remarks>
	private readonly Deque<GlobalRequestFuture> pendingGlobalRequests = new ConcurrentLinkedDeque<GlobalRequestFuture>();

	private readonly Map<Buffer, LongConsumer> globalSequenceNumbers = new ConcurrentHashMap<Buffer, LongConsumer>();

	private byte[] clientKexData;

	// the payload of the client's SSH_MSG_KEXINIT
	private byte[] serverKexData;

	// the payload of the server's SSH_MSG_KEXINIT
	/// <summary>Create a new session.</summary>
	/// <param name="serverSession"><c>true</c> if this is a server session, <c>false</c> if client one</param>
	/// <param name="factoryManager">the factory manager</param>
	/// <param name="ioSession">the underlying I/O session</param>
	protected internal AbstractSession(bool serverSession, IFactoryManager factoryManager, IIoSession ioSession) : base(serverSession, factoryManager, ioSession) {
		Init_();
		this.decoderBuffer = new SessionWorkBuffer(this);
		kexHandler = Objects.RequireNonNull<KeyExchangeMessageHandler>(InitializeKeyExchangeMessageHandler(), "No KeyExchangeMessageHandler set on the session");
		currentService = Objects.RequireNonNull<CurrentService>(InitializeCurrentService(), "No CurrentService set on the session");
		AttachSession(ioSession, this);
		global::SshdSharp.Common.IFactory<IRandom> factory = ValidateUtils.CheckNotNull<global::SshdSharp.Common.IFactory<IRandom>>(factoryManager.RandomFactory, "No random factory for %s", ioSession);
		random = ValidateUtils.CheckNotNull<IRandom>(factory.Create(), "No randomizer instance for %s", ioSession);
		RefreshConfiguration();
		sessionListenerProxy = EventListenerUtils.Sessions(sessionListeners);
		channelListenerProxy = EventListenerUtils.Channels(channelListeners);
		tunnelListenerProxy = EventListenerUtils.Tunnels(tunnelListeners);
		try {
			SignalSessionEstablished(ioSession);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			throw new RuntimeSshException(e);
		}
	}

	/// <summary>
	/// Starts the SSH protocol. Invoked by the framework after the session object was fully created, and after
	/// <see cref="ISessionListener.SessionCreated"/> has been invoked.
	/// </summary>
	/// <exception cref="System.Exception">on errors</exception>
	public abstract void Start();

	/// <summary>
	/// Creates a new <see cref="KeyExchangeMessageHandler"/> instance managing packet sending for this session.
	/// </summary>
	/// <returns>a new <see cref="KeyExchangeMessageHandler"/> instance for the session</returns>
	/// <remarks>
	/// This initialization method is invoked once from the <see cref="AbstractSession"/> constructor. Do not rely on subclass
	/// fields being initialized.
	/// </remarks>
	protected internal virtual KeyExchangeMessageHandler InitializeKeyExchangeMessageHandler() {
		return new KeyExchangeMessageHandler(this, log);
	}

	/// <summary>
	/// Creates a new <see cref="CurrentService"/> instance managing this session's current SSH service.
	/// </summary>
	/// <returns>a new <see cref="CurrentService"/> instance for the session</returns>
	/// <remarks>
	/// This initialization method is invoked once from the <see cref="AbstractSession"/> constructor. Do not rely on subclass
	/// fields being initialized.
	/// </remarks>
	protected internal virtual CurrentService InitializeCurrentService() {
		return new CurrentService(this);
	}

	/// <param name="len">The packet payload size</param>
	/// <param name="blockSize">The cipher block size</param>
	/// <param name="etmMode">Whether using &quot;encrypt-then-MAC&quot; mode</param>
	/// <returns>The required padding length</returns>
	public static int CalculatePadLength(int len, int blockSize, bool etmMode) {
		/*
		 * Note: according to RFC-4253 section 6:
		 *
		 * The minimum size of a packet is 16 (or the cipher block size, whichever is larger) bytes (plus 'mac').
		 *
		 * Since all out ciphers, MAC(s), etc. have a block size > 8 then the minimum size of the packet will be at
		 * least 16 due to the padding at the very least - so even packets that contain an opcode with no arguments will
		 * be above this value. This avoids an un-necessary call to Math.max(len, 16) for each and every packet
		 */
		len++;
		// the pad length
		if (!etmMode) {
			len += Integer.BYTES;
		}
		/*
		 * Note: according to RFC-4253 section 6:
		 *
		 * Note that the length of the concatenation of 'packet_length', 'padding_length', 'payload', and 'random
		 * padding' MUST be a multiple of the cipher block size or 8, whichever is larger.
		 *
		 * However, we currently do not have ciphers with a block size of less than 8 so we do not take this into
		 * account in order to accelerate the calculation and avoiding an un-necessary call to Math.max(blockSize, 8)
		 * for each and every packet.
		 */
		int pad = (-len) & (blockSize - 1);
		if (pad < blockSize) {
			pad += blockSize;
		}
		return pad;
	}

	public override string ServerVersion => serverVersion;

	public override Map<KexProposalOption, string> ServerKexProposals => unmodServerProposal;

	public override string ClientVersion => clientVersion;

	public override Map<KexProposalOption, string> ClientKexProposals => unmodClientProposal;

	public override IKeyExchange Kex => kex;

	public override global::SshdSharp.Common.Kex.KexState KexState => kexState.Get();

	public override byte[] SessionId {
		get {
			// return a clone to avoid anyone changing the internal value
			return NumberUtils.IsEmpty(sessionId) ? sessionId : ((byte[])sessionId.Clone());
		}
	}

	public override Map<KexProposalOption, string> KexNegotiationResult => unmodNegotiationResult;

	public override string GetNegotiatedKexParameter(KexProposalOption paramType) {
		if (paramType == null) {
			return null;
		}
		lock (negotiationResult) {
			return negotiationResult.Get(paramType);
		}
	}

	public override ICipherInformation GetCipherInformation(bool incoming) {
		return incoming ? inCipher : outCipher;
	}

	public override ICompressionInformation GetCompressionInformation(bool incoming) {
		return incoming ? inCompression : outCompression;
	}

	public override IMacInformation GetMacInformation(bool incoming) {
		return incoming ? inMac : outMac;
	}

	/// <summary>Main input point for the MINA framework.</summary>
	/// <param name="buffer">the new buffer received</param>
	/// <exception cref="System.Exception">if an error occurs while decoding or handling the data</exception>
	/// <remarks>
	/// This method will be called each time new data is received on the socket and will append it to the input buffer
	/// before calling the <see cref="AbstractSession.Decode"/> method.
	/// </remarks>
	public virtual void MessageReceived(IReadable buffer) {
		decodeLock.Lock();
		try {
			decoderBuffer.PutBuffer(buffer);
			// One of those properties will be set by the constructor and the other
			// one should be set by the readIdentification method
			if ((clientVersion == null) || (serverVersion == null)) {
				if (ReadIdentification(decoderBuffer)) {
					decoderBuffer.Compact();
				}
				else {
					return;
				}
			}
			Decode();
		}
		finally {
			decodeLock.Unlock();
		}
	}

	/// <summary>Refresh whatever internal configuration is not <c>final</c></summary>
	protected internal virtual void RefreshConfiguration() {
		lock (random) {
			// re-keying configuration
			maxRekeyBytes = CoreModuleProperties.RekeyBytesLimit.GetRequired(this).Value;
			maxRekeyInterval = CoreModuleProperties.RekeyTimeLimit.GetRequired(this);
			maxRekyPackets = CoreModuleProperties.RekeyPacketsLimit.GetRequired(this).Value;
			// intermittent SSH_MSG_IGNORE stream padding
			ignorePacketDataLength = CoreModuleProperties.IgnoreMessageSize.GetRequired(this).Value;
			ignorePacketsFrequency = CoreModuleProperties.IgnoreMessageFrequency.GetRequired(this).Value;
			ignorePacketsVariance = CoreModuleProperties.IgnoreMessageVariance.GetRequired(this).Value;
			if (ignorePacketsVariance >= ignorePacketsFrequency) {
				ignorePacketsVariance = 0;
			}
			long countValue = CalculateNextIgnorePacketCount(random, ignorePacketsFrequency, ignorePacketsVariance);
			ignorePacketsCount.Set(countValue);
		}
	}

	/// <summary>
	/// Abstract method for processing incoming decoded packets. The given buffer will hold the decoded packet, starting
	/// from the command byte at the read position.
	/// </summary>
	/// <param name="buffer">
	/// The <see cref="Buffer"/> containing the packet - it may be re-used to generate the response once
	///                   request has been decoded
	/// </param>
	/// <exception cref="System.Exception">if an exception occurs while handling this packet.</exception>
	/// <seealso cref="AbstractSession.DoHandleMessage"/>
	protected internal virtual void HandleMessage(Buffer buffer) {
		try {
			ThreadUtils.RunAsInternal<object>(new CallableLambda<object>(() => {
				DoHandleMessage(buffer);
				return null;
			}));
		}
		catch (System.Exception e) {
			DefaultKeyExchangeFuture kexFuture = kexFutureHolder.Get();
			// if have any ongoing KEX notify it about the failure
			if (kexFuture != null) {
				kexFuture.Value = e;
			}
			if (e is System.Exception) {
				throw (System.Exception)e;
			}
			else {
				throw new RuntimeSshException(e);
			}
		}
	}

	protected internal virtual void DoHandleMessage(Buffer buffer) {
		int cmd = buffer.GetUByte();
		if (log.IsDebugEnabled()) {
			log.Debug("doHandleMessage({}) process #{} {}", this, seqi - 1, SshConstants.GetCommandMessageName(cmd));
		}
		switch (cmd) {
		case (sbyte)SshConstants.SshMsgDisconnect:
			HandleDisconnect(buffer);
			break;
		case (sbyte)SshConstants.SshMsgIgnore:
			FailStrictKex(cmd);
			HandleIgnore(buffer);
			break;
		case (sbyte)SshConstants.SshMsgUnimplemented:
			FailStrictKex(cmd);
			HandleUnimplemented(buffer);
			break;
		case (sbyte)SshConstants.SshMsgDebug:
			// Fail after handling -- by default a message will be logged, which might be helpful.
			HandleDebug(buffer);
			FailStrictKex(cmd);
			break;
		case (sbyte)SshConstants.SshMsgServiceRequest:
			FailPreKex(cmd);
			HandleServiceRequest(buffer);
			break;
		case (sbyte)SshConstants.SshMsgServiceAccept:
			FailPreKex(cmd);
			HandleServiceAccept(buffer);
			break;
		case (sbyte)SshConstants.SshMsgKexinit:
			HandleKexInit(buffer);
			break;
		case (sbyte)SshConstants.SshMsgNewkeys:
			HandleNewKeys(cmd, buffer);
			break;
		case (sbyte)KexExtensions.SshMsgExtInfo:
			FailPreKex(cmd);
			HandleKexExtension(cmd, buffer);
			break;
		case (sbyte)KexExtensions.SshMsgNewcompress:
			FailPreKex(cmd);
			HandleNewCompression(cmd, buffer);
			break;
		default:
			if ((cmd >= (sbyte)SshConstants.SshMsgKexFirst) && (cmd <= (sbyte)SshConstants.SshMsgKexLast)) {
				if (firstKexPacketFollows != null) {
					try {
						if (!HandleFirstKexPacketFollows(cmd, buffer, firstKexPacketFollows.Value)) {
							break;
						}
					}
					finally {
						firstKexPacketFollows = null;
						// avoid re-checking
					}
				}
				HandleKexMessage(cmd, buffer);
			}
			else {
				FailPreKex(cmd);
				if (currentService.Process(cmd, buffer)) {
					ResetIdleTimeout();
				}
				else {
					/*
					 * According to https://tools.ietf.org/html/rfc4253#section-11.4
					 *
					 * An implementation MUST respond to all unrecognized messages with an SSH_MSG_UNIMPLEMENTED
					 * message in the order in which the messages were received.
					 */
					if (log.IsDebugEnabled()) {
						log.Debug("process({}) Unsupported command: {}", this, SshConstants.GetCommandMessageName(cmd));
					}
					NotImplemented(cmd, buffer);
				}
			}
			break;
		}
		CheckRekey();
	}

	protected internal virtual void FailStrictKex(int cmd) {
		if (!initialKexDone && strictKex) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, SshConstants.GetCommandMessageName(cmd) + " not allowed during initial key exchange in strict KEX");
		}
	}

	protected internal virtual void FailPreKex(int cmd) {
		if (!initialKexDone) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, SshConstants.GetCommandMessageName(cmd) + " not allowed before initial key exchange is done");
		}
	}

	protected internal virtual bool HandleFirstKexPacketFollows(int cmd, Buffer buffer, bool followFlag) {
		if (!followFlag) {
			return true;
			// if 1st KEX packet does not follow then process the command
		}
		/*
		 * According to RFC4253 section 7.1:
		 *
		 * If the other party's guess was wrong, and this field was TRUE, the next packet MUST be silently ignored
		 */
		bool debugEnabled = log.IsDebugEnabled();
		foreach (KexProposalOption option in KexProposalOption.FirstKexPacketGuessMatches) {
			Map.Entry<string, string> result = ComparePreferredKexProposalOption(option);
			if (result != null) {
				if (debugEnabled) {
					log.Debug("handleFirstKexPacketFollows({})[{}] 1st follow KEX packet {} option mismatch: client={}, server={}", this, SshConstants.GetCommandMessageName(cmd), option, result.GetKey(), result.GetValue());
				}
				return false;
			}
		}
		return true;
	}

	/// <summary>Compares the specified <see cref="KexProposalOption"/> option value for client vs. server</summary>
	/// <param name="option">The option to check</param>
	/// <returns>
	/// <c>null</c> if option is equal, otherwise a key/value pair where key=client option value and
	///                value=the server-side one
	/// </returns>
	protected internal virtual Map.Entry<string, string> ComparePreferredKexProposalOption(KexProposalOption option) {
		string[] clientPreferences = GenericUtils.Split(clientProposal.Get(option), ',');
		string clientValue = GenericUtils.IsEmpty<string>(clientPreferences) ? null : clientPreferences[0];
		string[] serverPreferences = GenericUtils.Split(serverProposal.Get(option), ',');
		string serverValue = GenericUtils.IsEmpty<string>(serverPreferences) ? null : serverPreferences[0];
		if (GenericUtils.IsEmpty(Strings.Chars(clientValue)) || GenericUtils.IsEmpty(Strings.Chars(serverValue)) || (!Objects.Equals(clientValue, serverValue))) {
			return new AbstractMap.SimpleImmutableEntry<string, string>(clientValue, serverValue);
		}
		return null;
	}

	/// <summary>Send a message to put new keys into use.</summary>
	/// <returns>
	/// An <see cref="IIoWriteFuture"/> that can be used to wait and check the result of sending the packet
	/// </returns>
	/// <exception cref="System.Exception">if an error occurs sending the message</exception>
	protected internal virtual IIoWriteFuture SendNewKeys() {
		if (log.IsDebugEnabled()) {
			log.Debug("sendNewKeys({}) Send SSH_MSG_NEWKEYS", this);
		}
		PrepareNewKeys();
		Buffer buffer = CreateBuffer(SshConstants.SshMsgNewkeys, Byte.SIZE);
		IIoWriteFuture future;
		encodeLock.Lock();
		try {
			// writePacket() would also work since it would never try to queue the packet, and would never try to
			// initiate a new KEX, and thus would never try to get the kexLock monitor. If it did, we might get a
			// deadlock due to lock inversion. It seems safer to push this out directly, though.
			future = DoWritePacket(buffer);
			// Use the new settings from now on for any outgoing packet
			SetOutputEncoding();
		}
		finally {
			encodeLock.Unlock();
		}
		kexHandler.UpdateState(new RunnableLambda(() => kexState.Set(global::SshdSharp.Common.Kex.KexState.Keys)));
		ResetIdleTimeout();
		/*
		 * According to https://tools.ietf.org/html/rfc8308#section-2.4:
		 *
		 *
		 * If a client sends SSH_MSG_EXT_INFO, it MUST send it as the next packet following the client's first
		 * SSH_MSG_NEWKEYS message to the server.
		 *
		 * If a server sends SSH_MSG_EXT_INFO, it MAY send it at zero, one, or both of the following opportunities:
		 *
		 * + As the next packet following the server's first SSH_MSG_NEWKEYS.
		 */
		IKexExtensionHandler extHandler = KexExtensionHandler;
		if ((extHandler != null) && extHandler.IsKexExtensionsAvailable(this, IKexExtensionHandler.AvailabilityPhase.Newkeys)) {
			extHandler.SendKexExtensions(this, IKexExtensionHandler.KexPhase.Newkeys);
		}
		AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture> flushDone = kexHandler.TerminateKeyExchange();
		// Flush the queue asynchronously.
		int numPending = flushDone.GetKey().IntValue();
		if (numPending == 0) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleNewKeys({}) No pending packets to flush at end of KEX", this);
			}
			flushDone.GetValue().Value = Boolean.TRUE;
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("handleNewKeys({}) {} pending packets to flush at end of KEX", this, numPending);
			}
			kexHandler.FlushQueue(flushDone.GetValue());
		}
		return future;
	}

	protected internal virtual void HandleKexMessage(int cmd, Buffer buffer) {
		ValidateKexState(cmd, global::SshdSharp.Common.Kex.KexState.Run);
		bool debugEnabled = log.IsDebugEnabled();
		if (kex.Next(cmd, buffer)) {
			if (debugEnabled) {
				log.Debug("handleKexMessage({})[{}] KEX processing complete after cmd={}", this, kex.Name, cmd);
			}
			CheckKeys();
			SendNewKeys();
		}
		else {
			if (debugEnabled) {
				log.Debug("handleKexMessage({})[{}] more KEX packets expected after cmd={}", this, kex.Name, cmd);
			}
		}
	}

	protected internal virtual void HandleKexExtension(int cmd, Buffer buffer) {
		IKexExtensionHandler extHandler = KexExtensionHandler;
		int startPos = buffer.Rpos();
		if ((extHandler != null) && extHandler.HandleKexExtensionsMessage(this, buffer)) {
			return;
		}
		buffer.Rpos(startPos);
		// restore original read position
		NotImplemented(cmd, buffer);
	}

	protected internal virtual void HandleNewCompression(int cmd, Buffer buffer) {
		IKexExtensionHandler extHandler = KexExtensionHandler;
		int startPos = buffer.Rpos();
		if ((extHandler != null) && extHandler.HandleKexCompressionMessage(this, buffer)) {
			return;
		}
		buffer.Rpos(startPos);
		// restore original read position
		NotImplemented(cmd, buffer);
	}

	protected internal virtual void HandleServiceRequest(Buffer buffer) {
		string serviceName = buffer.GetString();
		HandleServiceRequest(serviceName, buffer);
	}

	protected internal virtual bool HandleServiceRequest(string serviceName, Buffer buffer) {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleServiceRequest({}) SSH_MSG_SERVICE_REQUEST '{}'", this, serviceName);
		}
		global::SshdSharp.Common.Kex.KexState state = kexState.Get();
		if (!ValidateServiceKexState(state)) {
			throw new System.InvalidOperationException("Received " + SshConstants.GetCommandMessageName((sbyte)SshConstants.SshMsgServiceRequest) + " while in KEX state=" + state);
		}
		try {
			StartService(serviceName, buffer);
		}
		catch (System.Exception e) {
			Debug("handleServiceRequest({}) Service {} rejected: {} = {}", this, serviceName, e.GetType().GetSimpleName(), e.Message, e);
			Disconnect(SshConstants.Ssh2DisconnectServiceNotAvailable, "Bad service request: " + serviceName);
			return false;
		}
		if (debugEnabled) {
			log.Debug("handleServiceRequest({}) Accepted service {}", this, serviceName);
		}
		Buffer response = CreateBuffer(SshConstants.SshMsgServiceAccept, Byte.SIZE + GenericUtils.Length(Strings.Chars(serviceName)));
		response.PutString(serviceName);
		WritePacket(response);
		return true;
	}

	protected internal virtual bool ValidateServiceKexState(global::SshdSharp.Common.Kex.KexState state) {
		if (global::SshdSharp.Common.Kex.KexState.Done.Equals(state)) {
			return true;
		}
		else if (global::SshdSharp.Common.Kex.KexState.INIT.Equals(state)) {
			// Allow service requests that were "in flight" when we sent our own KEX_INIT. We will send back the accept
			// only after KEX is done. However, we will refuse a service request before the initial KEX.
			return initialKexDone;
		}
		return false;
	}

	protected internal virtual void HandleServiceAccept(Buffer buffer) {
		HandleServiceAccept(buffer.GetString(), buffer);
	}

	protected internal virtual void HandleServiceAccept(string serviceName, Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("handleServiceAccept({}) SSH_MSG_SERVICE_ACCEPT service={}", this, serviceName);
		}
		global::SshdSharp.Common.Kex.KexState state = kexState.Get();
		if (!ValidateServiceKexState(state)) {
			throw new System.InvalidOperationException("Received " + SshConstants.GetCommandMessageName((sbyte)SshConstants.SshMsgServiceRequest) + " while in KEX state=" + state);
		}
	}

	protected internal virtual void HandleKexInit(Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("handleKexInit({}) SSH_MSG_KEXINIT", this);
		}
		ReceiveKexInit(buffer);
		DoKexNegotiation();
	}

	internal class KexStart : Sharpen.Enum {
		[Sharpen.JavaName("PEER")] public static readonly KexStart Peer = (KexStart)new KexStart().Init("PEER", 0);

		[Sharpen.JavaName("BOTH")] public static readonly KexStart Both = (KexStart)new KexStart().Init("BOTH", 1);

		[Sharpen.JavaName("ONGOING")] public static readonly KexStart Ongoing = (KexStart)new KexStart().Init("ONGOING", 2);

		private static readonly KexStart[] values_ = { Peer, Both, Ongoing };

		public static KexStart[] Values() {
			return (KexStart[])values_.Clone();
		}

		public static KexStart ValueOf(string name) {
			return (KexStart)Sharpen.Enum.ValueOf(typeof(KexStart), name);
		}
	}

	protected internal virtual void DoKexNegotiation() {
		AbstractSession.KexStart starting = kexHandler.UpdateState<AbstractSession.KexStart>(new SupplierLambda<AbstractSession.KexStart>(() => {
			if (kexState.CompareAndSet(global::SshdSharp.Common.Kex.KexState.Done, global::SshdSharp.Common.Kex.KexState.Run)) {
				kexHandler.InitNewKeyExchange();
				return AbstractSession.KexStart.Peer;
			}
			else if (kexState.CompareAndSet(global::SshdSharp.Common.Kex.KexState.INIT, global::SshdSharp.Common.Kex.KexState.Run)) {
				return AbstractSession.KexStart.Both;
			}
			return AbstractSession.KexStart.Ongoing;
		}));
		if (starting == AbstractSession.KexStart.Ongoing) {
			throw new System.InvalidOperationException("Received SSH_MSG_KEXINIT while key exchange is running");
		}
		if (starting == AbstractSession.KexStart.Peer) {
			SendKexInit();
			PerformKexNegotiation();
		}
		else {
			// starting == KexStart.BOTH: we are in the process of sending our own KEX_INIT. Do the negotiation once
			// that's done. See https://issues.apache.org/jira/browse/SSHD-1197
			//
			// However, performKexNegotiation _must_ run before the next message is read from the input. So suspend
			// reading
			// until it's done. We must not wait synchronously here as it would block the I/O thread.
			DefaultKeyExchangeFuture initFuture;
			lock (kexState) {
				initFuture = kexInitializedFuture;
				if (initFuture == null) {
					initFuture = new DefaultKeyExchangeFuture(ToString(), null);
					kexInitializedFuture = initFuture;
				}
			}
			if (initFuture.IsDone) {
				PerformKexNegotiation();
			}
			else {
				IIoSession io = IoSession;
				io.SuspendRead();
				initFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IKeyExchangeFuture>((f) => {
					System.Exception t = f.Exception;
					if (t != null) {
						io.ResumeRead();
						ExceptionCaught(t);
					}
					else {
						try {
							PerformKexNegotiation();
							io.ResumeRead();
						}
						catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
							io.ResumeRead();
							ExceptionCaught(e);
						}
					}
				}));
			}
		}
	}

	protected internal virtual void PerformKexNegotiation() {
		Map<KexProposalOption, string> result = Negotiate();
		string kexAlgorithm = result.Get(KexProposalOption.Algorithms);
		Collection<IKeyExchangeFactory> kexFactories = KeyExchangeFactories;
		IKeyExchangeFactory kexFactory = INamedResource.FindByName<IKeyExchangeFactory>(kexAlgorithm, Strings.CASE_INSENSITIVE_ORDER, kexFactories);
		ValidateUtils.CheckNotNull<IKeyExchangeFactory>(kexFactory, "Unknown negotiated KEX algorithm: %s", kexAlgorithm);
		byte[] v_s = serverVersion.GetBytes(StandardCharsets.UTF_8);
		byte[] v_c = clientVersion.GetBytes(StandardCharsets.UTF_8);
		byte[] i_s;
		byte[] i_c;
		lock (kexState) {
			i_s = ServerKexData;
			i_c = ClientKexData;
		}
		kex = kexFactory.CreateKeyExchange(this);
		kex.Init(v_s, v_c, i_s, i_c);
		lock (kexState) {
			kexInitializedFuture = null;
		}
		SignalSessionEvent(ISessionListener.Event.KexCompleted);
	}

	protected internal virtual void HandleNewKeys(int cmd, Buffer buffer) {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleNewKeys({}) SSH_MSG_NEWKEYS command={}", this, SshConstants.GetCommandMessageName(cmd));
		}
		ValidateKexState(cmd, global::SshdSharp.Common.Kex.KexState.Keys);
		// It is guaranteed that we handle the peer's SSH_MSG_NEWKEYS after having sent our own.
		// prepareNewKeys() was already called in sendNewKeys().
		//
		// From now on, use the new settings for any incoming message.
		SetInputEncoding();
		lock (kexState) {
			kexInitializedFuture = null;
		}
		initialKexDone = true;
		DefaultKeyExchangeFuture kexFuture = kexFutureHolder.Get();
		if (kexFuture != null) {
			kexFuture.Value = Boolean.TRUE;
		}
		SignalSessionEvent(ISessionListener.Event.KeyEstablished);
		kexHandler.UpdateState(new RunnableLambda(() => {
			kex = null;
			// discard and GC since KEX is completed
			kexState.Set(global::SshdSharp.Common.Kex.KexState.Done);
		}));
		lock (futureLock) {
			Sharpen.Monitors.NotifyAll(futureLock);
		}
	}

	protected internal virtual void ValidateKexState(int cmd, global::SshdSharp.Common.Kex.KexState expected) {
		global::SshdSharp.Common.Kex.KexState actual = kexState.Get();
		if (!expected.Equals(actual)) {
			throw new System.InvalidOperationException("Received KEX command=" + SshConstants.GetCommandMessageName(cmd) + " while in state=" + actual + " instead of " + expected);
		}
	}

	protected internal override ICloseable GetInnerCloseable() {
		ICloseable closer = Builder().Parallel(ToString(), GetServices()).Close(IoSession).Build();
		closer.AddCloseFutureListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((future) => ClearAttributes()));
		return closer;
	}

	protected internal override void PreClose() {
		DefaultKeyExchangeFuture initFuture;
		lock (kexState) {
			initFuture = kexInitializedFuture;
		}
		if (initFuture != null) {
			initFuture.Value = new SshException("Session closing while KEX in progress");
		}
		DefaultKeyExchangeFuture kexFuture = kexFutureHolder.Get();
		if (kexFuture != null) {
			// if have any pending KEX then notify it about the closing session
			kexFuture.Value = new SshException("Session closing while KEX in progress");
		}
		kexHandler.Shutdown();
		// if anyone waiting for global response notify them about the closing session
		bool debugEnabled = log.IsDebugEnabled();
		for (; ; ) {
			GlobalRequestFuture future = pendingGlobalRequests.PollLast();
			if (future == null) {
				break;
			}
			if (debugEnabled) {
				log.Debug("preClose({}): Session closing; failing still pending global request {}", this, future.Id);
			}
			future.Value = new SshException("Session is closing");
		}
		// Fire 'close' event
		try {
			SignalSessionClosed();
		}
		finally {
			// clear the listeners since we are closing the session (quicker GC)
			this.sessionListeners.Clear();
			this.channelListeners.Clear();
			this.tunnelListeners.Clear();
		}
		base.PreClose();
	}

	protected internal virtual List<IService> GetServices() {
		IService service = currentService.Service;
		return (service != null) ? Collections.SingletonList<IService>(service) : Collections.EmptyList<IService>();
	}

	public override T GetService<T>(System.Type clazz) {
		Collection<IService> registeredServices = GetServices();
		ValidateUtils.CheckState(GenericUtils.IsNotEmpty(registeredServices), "No registered services to look for %s", clazz.GetSimpleName());
		foreach (IService s in registeredServices) {
			if (clazz.IsInstance(s)) {
				return ((T)clazz.Cast(s));
			}
		}
		throw new System.InvalidOperationException("Attempted to access unknown service " + clazz.GetSimpleName());
	}

	protected internal override Buffer PreProcessEncodeBuffer(int cmd, Buffer buffer) {
		buffer = base.PreProcessEncodeBuffer(cmd, buffer);
		// SSHD-968 - remember global request outgoing sequence number
		LongConsumer setter = globalSequenceNumbers.Remove(buffer);
		if (setter != null) {
			setter.Accept(seqo);
		}
		return buffer;
	}

	public override IIoWriteFuture WritePacket(Buffer buffer) {
		return kexHandler.WritePacket(buffer, 0, null);
	}

	public override IIoWriteFuture WritePacket(Buffer buffer, long timeout, TimeUnit unit) {
		long timeoutMillis = unit.ToMillis(timeout);
		IIoWriteFuture writeFuture;
		try {
			long start = JavaSystem.CurrentTimeMillis();
			writeFuture = kexHandler.WritePacket(buffer, timeout, unit);
			long elapsed = JavaSystem.CurrentTimeMillis() - start;
			if (elapsed >= timeoutMillis) {
				// We just barely made it. Give it a tiny grace period.
				timeoutMillis = 1;
			}
			else {
				timeoutMillis -= elapsed;
			}
		}
		catch (InterruptedIOException e) {
			// Already timed out
			PendingWriteFuture timedOut = new PendingWriteFuture(this, buffer);
			System.Exception t = new TimeoutException("Timeout writing packet: " + timeout + " " + unit);
			t.InitCause(e);
			if (log.IsDebugEnabled()) {
				log.Debug("writePacket({}): {}", this, t.Message);
			}
			timedOut.Value = t;
			return timedOut;
		}
		if (writeFuture.IsDone) {
			// No need to schedule anything.
			return writeFuture;
		}
		global::SshdSharp.Common.Future.DefaultSshFuture<IIoWriteFuture> future = (global::SshdSharp.Common.Future.DefaultSshFuture<IIoWriteFuture>)(object)writeFuture;
		IFactoryManager factoryManager = FactoryManager;
		ScheduledExecutorService executor = factoryManager.ScheduledExecutorService;
		ScheduledFuture<object> sched = executor.Schedule(new RunnableLambda(() => {
			System.Exception t = new TimeoutException("Timeout writing packet: " + timeout + " " + unit);
			if (log.IsDebugEnabled()) {
				log.Debug("writePacket({}): {}", this, t.Message);
			}
			future.Value = t;
		}), timeoutMillis, TimeUnit.MILLISECONDS);
		future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => sched.Cancel(false)));
		return writeFuture;
	}

	// NOTE: must acquire encodeLock when calling this method
	protected internal virtual Buffer ResolveOutputPacket(Buffer buffer) {
		Buffer ignoreBuf = null;
		int ignoreDataLen = ResolveIgnoreBufferDataLength();
		if (ignoreDataLen > 0) {
			ignoreBuf = CreateBuffer(SshConstants.SshMsgIgnore, ignoreDataLen + Byte.SIZE);
			ignoreBuf.PutUInt(ignoreDataLen);
			int wpos = ignoreBuf.Wpos();
			lock (random) {
				random.Fill(ignoreBuf.Array(), wpos, ignoreDataLen);
			}
			ignoreBuf.Wpos(wpos + ignoreDataLen);
			if (log.IsDebugEnabled()) {
				log.Debug("resolveOutputPacket({}) append SSH_MSG_IGNORE message", this);
			}
		}
		int curPos = buffer.Rpos();
		byte[] data = buffer.Array();
		int cmd = data[curPos] & 0xFF;
		// usually the 1st byte is the command
		buffer = ValidateTargetBuffer<Buffer>(cmd, buffer);
		if (ignoreBuf != null) {
			ignoreBuf = Encode(ignoreBuf);
			IIoSession networkSession = IoSession;
			networkSession.WriteBuffer(ignoreBuf);
		}
		return Encode(buffer);
	}

	protected internal virtual IIoWriteFuture DoWritePacket(Buffer buffer) {
		// Synchronize all write requests as needed by the encoding algorithm
		// and also queue the write request in this synchronized block to ensure
		// packets are sent in the correct order
		encodeLock.Lock();
		try {
			Buffer packet = ResolveOutputPacket(buffer);
			IIoSession networkSession = IoSession;
			IIoWriteFuture future = networkSession.WriteBuffer(packet);
			return future;
		}
		finally {
			encodeLock.Unlock();
		}
	}

	protected internal virtual int ResolveIgnoreBufferDataLength() {
		if (!initialKexDone || (ignorePacketDataLength <= 0) || (ignorePacketsFrequency <= 0L) || (ignorePacketsVariance < 0)) {
			return 0;
		}
		long count = ignorePacketsCount.DecrementAndGet();
		if (count > 0L) {
			return 0;
		}
		lock (random) {
			count = CalculateNextIgnorePacketCount(random, ignorePacketsFrequency, ignorePacketsVariance);
			ignorePacketsCount.Set(count);
			return ignorePacketDataLength + random.Random(ignorePacketDataLength);
		}
	}

	private bool WantReply(Buffer buffer) {
		// Examine the buffer to get the want-reply flag
		int rpos = buffer.Rpos();
		buffer.GetByte();
		// Skip command
		buffer.GetString();
		// Skip request name
		bool replyFlag = buffer.GetBoolean();
		buffer.Rpos(rpos);
		// reset buffer
		return replyFlag;
	}

	public override Buffer Request(string request, Buffer buffer, long maxWaitMillis) {
		ValidateUtils.CheckTrue(maxWaitMillis > 0, "Requested timeout for " + request + " is not strictly greater than zero: " + maxWaitMillis);
		bool debugEnabled = log.IsDebugEnabled();
		bool withReply = WantReply(buffer);
		GlobalRequestFuture future = Request(buffer, request, null);
		object result;
		bool done = false;
		try {
			if (debugEnabled) {
				log.Debug("request({}) request={}, timeout={}ms", this, request, maxWaitMillis);
			}
			done = ((IWaitableFuture)future).Await(maxWaitMillis);
			result = future.Value;
		}
		catch (InterruptedIOException e) {
			throw (InterruptedIOException)(new InterruptedIOException("Interrupted while waiting for request=" + request + " result")).InitCause(e);
		}
		if (!((ICloseable)this).IsOpen()) {
			throw new System.IO.IOException("Session was closed or closing while awaiting reply for request=" + request);
		}
		if (withReply) {
			if (debugEnabled) {
				log.Debug("request({}) request={}, timeout={}ms, requestSeqNo={}, done {}, result received={}", this, request, maxWaitMillis, future.SequenceNumber, done, result is Buffer);
			}
			if (!done || result == null) {
				throw new SocketTimeoutException("No response received after " + maxWaitMillis + "ms for request=" + request);
			}
			// The operation is specified to return null if the request could be made, but got an error reply.
			// The caller cannot distinguish between SSH_MSG_UNIMPLEMENTED and SSH_MSG_REQUEST_FAILURE.
			if (result is GlobalRequestException) {
				if (debugEnabled) {
					log.Debug("request({}) request={}, requestSeqNo={}: received={}", this, request, future.SequenceNumber, SshConstants.GetCommandMessageName(((GlobalRequestException)result).Code));
				}
				return null;
			}
		}
		if (result is System.Exception) {
			throw new System.IO.IOException("Exception on request " + request, (System.Exception)result);
		}
		if (result is Buffer) {
			return (Buffer)result;
		}
		return null;
	}

	internal sealed class GlobalRequestFuture_1 : GlobalRequestFuture {
		internal GlobalRequestFuture_1(AbstractSession outer_, string base0_, GlobalRequestFuture.IReplyHandler base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		public override void OperationComplete(IIoWriteFuture future) {
			if (future.IsWritten) {
				if (log.IsDebugEnabled()) {
					log.Debug("makeGlobalRequest({})[{}] want-reply=false sent", this, Id);
				}
				Value = new ByteArrayBuffer(new byte[0]);
				GlobalRequestFuture.IReplyHandler handler = Handler;
				if (handler != null) {
					handler.Accept((sbyte)SshConstants.SshMsgRequestSuccess, Buffer);
				}
			}
			base.OperationComplete(future);
		}

		internal readonly AbstractSession outer_;
	}

	internal sealed class GlobalRequestFuture_2 : GlobalRequestFuture {
		internal GlobalRequestFuture_2(AbstractSession outer_, string base0_, GlobalRequestFuture.IReplyHandler base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		public override void OperationComplete(IIoWriteFuture future) {
			if (!future.IsWritten) {
				// If it was not written after all, make sure it's not considered pending anymore.
				outer_.pendingGlobalRequests.RemoveFirstOccurrence(this);
			}
			// Super call will fulfill the future if not written
			base.OperationComplete(future);
			if (future.IsWritten && Handler != null) {
				// Fulfill this future now. The GlobalRequestFuture can thus be used to wait for the
				// successful sending of the request, the framework will invoke the handler whenever
				// the reply arrives. The buffer cannot be obtained though the future.
				Value = null;
			}
		}

		internal readonly AbstractSession outer_;
	}

	public override GlobalRequestFuture Request(Buffer buffer, string request, GlobalRequestFuture.IReplyHandler replyHandler) {
		GlobalRequestFuture globalRequest;
		if (!WantReply(buffer)) {
			if (!((ICloseable)this).IsOpen()) {
				throw new System.IO.IOException("Global request " + request + ": session is closing or closed.");
			}
			// Fire-and-forget global requests (want-reply = false) are always allowed; we don't need to register the
			// future, nor do we have to wait for anything. Client code can wait on the returned future if it wants to
			// be sure the message has been sent.
			globalRequest = new GlobalRequestFuture_1(this, request, replyHandler);
			WritePacket(buffer).AddListener(globalRequest);
			return globalRequest;
		}
		// We do expect a reply. The packet may get queued or otherwise delayed for an unknown time. We must
		// consider this request pending only once its sequence number is known. If sending the message fails,
		// the writeFuture will set an exception on the globalRequest, or will fail it.
		globalRequest = new GlobalRequestFuture_2(this, request, replyHandler);
		if (!((ICloseable)this).IsOpen()) {
			throw new System.IO.IOException("Global request " + request + ": session is closing or closed.");
		}
		// This consumer will be invoked once before the packet actually goes out. Some servers respond to global
		// requests with SSH_MSG_UNIMPLEMENTED instead of SSH_MSG_REQUEST_FAILURE (see SSHD-968), so we need to make
		// sure we do know the sequence number.
		globalSequenceNumbers.Put(buffer, new LongConsumerLambda((seqNo) => {
			globalRequest.SequenceNumber = seqNo;
			if (log.IsDebugEnabled()) {
				log.Debug("makeGlobalRequest({})[{}] want-reply=true with seqNo={}", this, globalRequest.Id, seqNo);
			}
			// Insert at front
			pendingGlobalRequests.Push(globalRequest);
		}));
		WritePacket(buffer).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => {
			System.Exception t = f.Exception;
			if (t != null) {
				// Just in case we get an exception before preProcessEncodeBuffer was even called
				globalSequenceNumbers.Remove(buffer);
			}
		})).AddListener(globalRequest);
		// Report errors through globalRequest, fulfilling globalRequest
		return globalRequest;
	}

	protected internal override bool DoInvokeUnimplementedMessageHandler(int cmd, Buffer buffer) {
		/*
		 * SSHD-968 Some servers respond to global requests with SSH_MSG_UNIMPLEMENTED instead of
		 * SSH_MSG_REQUEST_FAILURE (as mandated by https://tools.ietf.org/html/rfc4254#section-4) so deal with it.
		 */
		if (!pendingGlobalRequests.IsEmpty() && cmd == (sbyte)SshConstants.SshMsgUnimplemented) {
			// We do have ongoing global requests.
			long msgSeqNo = buffer.RawUInt(buffer.Rpos());
			// Find the global request this applies to
			GlobalRequestFuture future = pendingGlobalRequests.Stream().Filter(new PredicateLambda<GlobalRequestFuture>((f) => f.SequenceNumber == msgSeqNo)).FindAny().OrElse(null);
			if (future != null && pendingGlobalRequests.RemoveFirstOccurrence(future)) {
				// This SSH_MSG_UNIMPLEMENTED was the reply to a global request.
				if (log.IsDebugEnabled()) {
					log.Debug("doInvokeUnimplementedMessageHandler({}) report global request={} failure for seqNo={}", this, future.Id, msgSeqNo);
				}
				GlobalRequestFuture.IReplyHandler handler = future.Handler;
				if (handler != null) {
					Buffer resultBuf = ByteArrayBuffer.GetCompactClone(buffer.Array(), buffer.Rpos(), buffer.Available());
					handler.Accept(cmd, resultBuf);
				}
				else {
					future.Value = new GlobalRequestException(cmd);
				}
				return true;
				// message handled internally
			}
			else if (future != null) {
				// The SSH_MSG_UNIMPLEMENTED was for a global request, but that request is no longer in the list: it
				// got terminated otherwise.
				return true;
			}
			if (log.IsTraceEnabled()) {
				log.Trace("doInvokeUnimplementedMessageHandler({}) SSH_MSG_UNIMPLEMENTED with message seqNo={} not for a global request", this, msgSeqNo);
			}
		}
		return base.DoInvokeUnimplementedMessageHandler(cmd, buffer);
	}

	public override Buffer CreateBuffer(byte cmd, int len) {
		if (len <= 0) {
			return PrepareBuffer(cmd, new PacketBuffer());
		}
		// Since the caller claims to know how many bytes they will need
		// increase their request to account for our headers/footers if
		// they actually send exactly this amount.
		bool etmMode = outMac != null && outMac.IsEncryptThenMac;
		int authLen = outCipher != null ? outCipher.AuthenticationTagSize : 0;
		bool authMode = authLen > 0;
		int pad = CalculatePadLength(len, outCipherSize, etmMode || authMode);
		len += SshConstants.SshPacketHeaderLen + pad + authLen;
		if (outMac != null) {
			len += outMacSize;
		}
		return PrepareBuffer(cmd, new PacketBuffer(new byte[len + Byte.SIZE], false));
	}

	public override Buffer PrepareBuffer(byte cmd, Buffer buffer) {
		buffer = ValidateTargetBuffer<Buffer>(cmd & 0xFF, buffer);
		buffer.Rpos(SshConstants.SshPacketHeaderLen);
		buffer.Wpos(SshConstants.SshPacketHeaderLen);
		buffer.PutByte(cmd);
		return buffer;
	}

	/// <summary>
	/// Makes sure that the buffer used for output is not <c>null</c> or one of the session's internal ones used for
	/// decoding and uncompressing
	/// </summary>
	/// <typeparam name="B">The <see cref="Buffer"/> type being validated</typeparam>
	/// <param name="cmd">The most likely command this buffer refers to (not guaranteed to be correct)</param>
	/// <param name="buffer">The buffer to be examined</param>
	/// <returns>The validated target instance - default same as input</returns>
	/// <exception cref="System.ArgumentException">if any of the conditions is violated</exception>
	protected internal virtual B ValidateTargetBuffer<B>(int cmd, B buffer) where B : Buffer {
		ValidateUtils.CheckNotNull<B>(buffer, "No target buffer to examine for command=%d", cmd);
		ValidateUtils.CheckTrue((object)buffer != (object)decoderBuffer, "Not allowed to use the internal decoder buffer for command=%d", cmd);
		ValidateUtils.CheckTrue((object)buffer != (object)uncompressBuffer, "Not allowed to use the internal uncompress buffer for command=%d", cmd);
		return buffer;
	}

	/// <summary>
	/// Encode a buffer into the SSH protocol. Note: This method must be called inside a <c>synchronized</c>
	/// block using <c>encodeLock</c>.
	/// </summary>
	/// <param name="buffer">the buffer to encode</param>
	/// <returns>
	/// The encoded buffer - may be different than original if input buffer does not have enough room
	///                     for <see cref="SshConstants.SshPacketHeaderLen"/>, in which case a substitute buffer will be
	///                     created and used.
	/// </returns>
	/// <exception cref="System.IO.IOException">if an exception occurs during the encoding process</exception>
	protected internal virtual Buffer Encode(Buffer buffer) {
		try {
			// Check that the packet has some free space for the header
			int curPos = buffer.Rpos();
			int cmd = buffer.RawByte(curPos) & 0xFF;
			// usually the 1st byte is an SSH opcode
			Buffer nb = PreProcessEncodeBuffer(cmd, buffer);
			if (nb != buffer) {
				buffer = nb;
				curPos = buffer.Rpos();
				int newCmd = buffer.RawByte(curPos) & 0xFF;
				if (cmd != newCmd) {
					log.Warn("encode({}) - command changed from {}[{}] to {}[{}] by pre-processor", this, cmd, SshConstants.GetCommandMessageName(cmd), newCmd, SshConstants.GetCommandMessageName(newCmd));
					cmd = newCmd;
				}
			}
			// Grab the length of the packet (excluding the 5 header bytes)
			int len = buffer.Available();
			if (log.IsDebugEnabled()) {
				log.Debug("encode({}) packet #{} sending command={}[{}] len={}", this, seqo, cmd, SshConstants.GetCommandMessageName(cmd), len);
			}
			int off = curPos - SshConstants.SshPacketHeaderLen;
			// Debug log the packet
			bool traceEnabled = log.IsTraceEnabled();
			if (traceEnabled) {
				buffer.DumpHex(SimplifiedLogger, Level.FINEST, "encode(" + this + ") packet #" + seqo, this);
			}
			// Compress the packet if needed
			if ((outCompression != null) && outCompression.IsCompressionExecuted && (IsAuthenticated || (!outCompression.IsDelayed))) {
				int oldLen = len;
				outCompression.Compress(buffer);
				len = buffer.Available();
				if (traceEnabled) {
					log.Trace("encode({}) packet #{} command={}[{}] compressed {} -> {}", this, seqo, cmd, SshConstants.GetCommandMessageName(cmd), oldLen, len);
				}
			}
			// Compute padding length
			bool etmMode = outMac != null && outMac.IsEncryptThenMac;
			int authSize = outCipher != null ? outCipher.AuthenticationTagSize : 0;
			bool authMode = authSize > 0;
			int oldLen_1 = len;
			int pad = CalculatePadLength(len, outCipherSize, etmMode || authMode);
			len += Byte.BYTES + pad;
			if (traceEnabled) {
				log.Trace("encode({}) packet #{} command={}[{}] len={}, pad={}, mac={}", this, seqo, cmd, SshConstants.GetCommandMessageName(cmd), len, pad, outMac);
			}
			// Write 5 header bytes
			buffer.Wpos(off);
			buffer.PutUInt(len);
			buffer.PutByte((byte)pad);
			// Make sure enough room for padding and then fill it
			buffer.Wpos(off + oldLen_1 + SshConstants.SshPacketHeaderLen + pad);
			lock (random) {
				random.Fill(buffer.Array(), buffer.Wpos() - pad, pad);
			}
			if (authMode) {
				int wpos = buffer.Wpos();
				buffer.Wpos(wpos + authSize);
				AeadOutgoingBuffer(buffer, off, len);
			}
			else if (etmMode) {
				// Do not encrypt the length field
				EncryptOutgoingBuffer(buffer, off + Integer.BYTES, len);
				AppendOutgoingMac(buffer, off, len);
			}
			else {
				AppendOutgoingMac(buffer, off, len);
				EncryptOutgoingBuffer(buffer, off, len + Integer.BYTES);
			}
			// Increment packet id
			seqo = (seqo + 1L) & 0x0ffffffffL;
			// Update counters used to track re-keying
			outPacketsCount.IncrementAndGet();
			outBytesCount.AddAndGet(len);
			// Make buffer ready to be read
			buffer.Rpos(off);
			return buffer;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			throw new SshException(e);
		}
	}

	protected internal virtual void AeadOutgoingBuffer(Buffer buf, int offset, int len) {
		if (outCipher == null || outCipher.AuthenticationTagSize == 0) {
			throw new System.ArgumentException("AEAD mode requires an AEAD cipher");
		}
		byte[] data = buf.Array();
		outCipher.UpdateWithAAD(data, offset, Integer.BYTES, len);
		int blocksCount = len / outCipherSize;
		outBlocksCount.AddAndGet(JavaMath.Max(1, blocksCount));
	}

	protected internal virtual void AppendOutgoingMac(Buffer buf, int offset, int len) {
		if (outMac == null) {
			return;
		}
		int l = buf.Wpos();
		// ensure enough room for MAC in outgoing buffer
		buf.Wpos(l + outMacSize);
		// Include sequence number
		outMac.UpdateUInt(seqo);
		// Include the length field in the MAC calculation
		outMac.Update(buf.Array(), offset, len + Integer.BYTES);
		// Append MAC to end of packet
		outMac.DoFinal(buf.Array(), l);
	}

	protected internal virtual void EncryptOutgoingBuffer(Buffer buf, int offset, int len) {
		if (outCipher == null) {
			return;
		}
		outCipher.Update(buf.Array(), offset, len);
		int blocksCount = len / outCipherSize;
		outBlocksCount.AddAndGet(JavaMath.Max(1, blocksCount));
	}

	/// <summary>Decode the incoming buffer and handle packets as needed.</summary>
	/// <exception cref="System.Exception">If failed to decode</exception>
	protected internal virtual void Decode() {
		// Decoding loop
		for (; ; ) {
			int authSize = inCipher != null ? inCipher.AuthenticationTagSize : 0;
			bool authMode = authSize > 0;
			int macSize = inMac != null ? inMacSize : 0;
			bool etmMode = inMac != null && inMac.IsEncryptThenMac;
			// Wait for beginning of packet
			if (decoderState == 0) {
				// The read position should always be 0 at this point because we have compacted this buffer
				System.Diagnostics.Debug.Assert(decoderBuffer.Rpos() == 0);
				/*
				 * Note: according to RFC-4253 section 6:
				 *
				 * Implementations SHOULD decrypt the length after receiving the first 8 (or cipher block size whichever
				 * is larger) bytes
				 *
				 * However, we currently do not have ciphers with a block size of less than 8 we avoid un-necessary
				 * Math.max(minBufLen, 8) for each and every packet
				 */
				int minBufLen = etmMode || authMode ? Integer.BYTES : inCipherSize;
				// If we have received enough bytes, start processing those
				if (decoderBuffer.Available() > minBufLen) {
					if (authMode) {
						// RFC 5647: packet length encoded in additional data
						inCipher.UpdateAAD(decoderBuffer.Array(), 0, Integer.BYTES);
					}
					else if ((inCipher != null) && (!etmMode)) {
						// Decrypt the first bytes so we can extract the packet length
						inCipher.Update(decoderBuffer.Array(), 0, inCipherSize);
						inBlocksCount.IncrementAndGet();
					}
					// Read packet length
					decoderLength = decoderBuffer.GetInt();
					/*
					 * Check packet length validity - we allow 8 times the minimum required packet length support in
					 * order to be aligned with some OpenSSH versions that allow up to 256k
					 */
					bool lengthOK = true;
					if ((decoderLength < SshConstants.SshPacketHeaderLen) || (decoderLength > (8 * SshConstants.SshRequiredPayloadPacketLengthSupport))) {
						log.Warn("decode({}) Error decoding packet(invalid length): {}", this, decoderLength);
						lengthOK = false;
					}
					else if (inCipher != null && ((decoderLength + ((authMode || etmMode) ? 0 : Integer.BYTES)) % inCipherSize != 0)) {
						log.Warn("decode({}) Error decoding packet(padding; not multiple of {}): {}", this, inCipherSize, decoderLength);
						lengthOK = false;
					}
					if (!lengthOK) {
						decoderBuffer.DumpHex(SimplifiedLogger, Level.FINEST, "decode(" + this + ") invalid length packet", this);
						// Mitigation against CVE-2008-5161 AKA CPNI-957037: make any disconnections due to decoding
						// errors indistinguishable from failed MAC checks.
						//
						// If we disconnect here, a client may still deduce (since it sent only one block) that the
						// length check failed. So we keep on requesting more data and fail later. OpenSSH actually
						// discards the next 256kB of data, but in fact any number of bytes will do.
						//
						// Remember the exception, continue requiring an arbitrary number of bytes, and throw the
						// exception later.
						discarding = new SshException(SshConstants.Ssh2DisconnectProtocolError, "Invalid packet length: " + decoderLength);
						decoderLength = decoderBuffer.Available() + (2 + random.Random(20)) * inCipherSize;
						// Next larger multiple of the block size
						decoderLength = ((decoderLength + (inCipherSize - 1)) / inCipherSize) * inCipherSize;
						if (!authMode && !etmMode) {
							decoderLength -= Integer.BYTES;
						}
						log.Warn("decode({}) Invalid packet length; requesting {} bytes before disconnecting", this, decoderLength - decoderBuffer.Available());
					}
					// Ok, that's good, we can go to the next step
					decoderState = 1;
				}
				else {
					// need more data
					break;
				}
				// We have received the beginning of the packet
			}
			else if (decoderState == 1) {
				// The read position should always be after reading the packet length at this point
				System.Diagnostics.Debug.Assert(decoderBuffer.Rpos() == Integer.BYTES);
				// Check if the packet has been fully received
				if (decoderBuffer.Available() >= (decoderLength + macSize + authSize)) {
					byte[] data = decoderBuffer.Array();
					if (authMode) {
						inCipher.Update(data, Integer.BYTES, decoderLength);
						int blocksCount = decoderLength / inCipherSize;
						inBlocksCount.AddAndGet(JavaMath.Max(1, blocksCount));
					}
					else if (etmMode) {
						ValidateIncomingMac(data, 0, decoderLength + Integer.BYTES);
						if (inCipher != null) {
							inCipher.Update(data, Integer.BYTES, decoderLength);
							int blocksCount = decoderLength / inCipherSize;
							inBlocksCount.AddAndGet(JavaMath.Max(1, blocksCount));
						}
					}
					else {
						/*
						 * Decrypt the remaining of the packet - skip the block we already decoded in order to extract
						 * the packet length
						 */
						if (inCipher != null) {
							int updateLen = decoderLength + Integer.BYTES - inCipherSize;
							inCipher.Update(data, inCipherSize, updateLen);
							int blocksCount = updateLen / inCipherSize;
							inBlocksCount.AddAndGet(JavaMath.Max(1, blocksCount));
						}
						ValidateIncomingMac(data, 0, decoderLength + Integer.BYTES);
					}
					// Mitigation against CVE-2008-5161 AKA CPNI-957037. But is is highly unlikely that we pass the AAD or MAC checks above.
					if (discarding != null) {
						throw new SshException(SshConstants.Ssh2DisconnectProtocolError, discarding);
					}
					// Increment incoming packet sequence number
					seqi = (seqi + 1L) & 0x0ffffffffL;
					// Get padding
					int pad = decoderBuffer.GetUByte();
					Buffer packet;
					int wpos = decoderBuffer.Wpos();
					// Decompress if needed
					if ((inCompression != null) && inCompression.IsCompressionExecuted && (IsAuthenticated || (!inCompression.IsDelayed))) {
						if (uncompressBuffer == null) {
							uncompressBuffer = new SessionWorkBuffer(this);
						}
						else {
							uncompressBuffer.ForceClear(true);
						}
						decoderBuffer.Wpos(decoderBuffer.Rpos() + decoderLength - 1 - pad);
						inCompression.Uncompress(decoderBuffer, uncompressBuffer);
						packet = uncompressBuffer;
					}
					else {
						decoderBuffer.Wpos(decoderLength + Integer.BYTES - pad);
						packet = decoderBuffer;
					}
					if (log.IsTraceEnabled()) {
						packet.DumpHex(SimplifiedLogger, Level.FINEST, "decode(" + this + ") packet #" + seqi, this);
					}
					// Update counters used to track re-keying
					inPacketsCount.IncrementAndGet();
					inBytesCount.AddAndGet(packet.Available());
					// Process decoded packet
					HandleMessage(packet);
					// Set ready to handle next packet
					decoderBuffer.Rpos(decoderLength + Integer.BYTES + macSize + authSize);
					decoderBuffer.Wpos(wpos);
					decoderBuffer.Compact();
					decoderState = 0;
				}
				else {
					// need more data
					break;
				}
			}
		}
	}

	protected internal virtual void ValidateIncomingMac(byte[] data, int offset, int len) {
		if (inMac == null) {
			return;
		}
		// Update mac with packet id
		inMac.UpdateUInt(seqi);
		// Update mac with packet data
		inMac.Update(data, offset, len);
		// Compute mac result
		inMac.DoFinal(inMacResult, 0);
		// Check the computed result with the received mac (just after the packet data)
		if (!IMac.Equals(inMacResult, 0, data, offset + len, inMacSize)) {
			throw new SshException(SshConstants.Ssh2DisconnectMacError, "MAC Error");
		}
	}

	/// <summary>
	/// Read the other side identification. This method is specific to the client or server side, but both should call
	/// <see cref="SessionHelper.DoReadIdentification"/> and store the result in the needed property.
	/// </summary>
	/// <param name="buffer">The <see cref="Buffer"/> containing the remote identification</param>
	/// <returns>
	/// <c>true</c> if the identification has been fully read or <c>false</c> if more data
	///                   is needed
	/// </returns>
	/// <exception cref="System.Exception">if an error occurs such as a bad protocol version or unsuccessful KEX was involved</exception>
	protected internal abstract bool ReadIdentification(Buffer buffer);

	/// <summary>
	/// Send the key exchange initialization packet. This packet contains random data along with our proposal.
	/// </summary>
	/// <param name="proposal">our proposal for key exchange negotiation</param>
	/// <returns>the sent packet data which must be kept for later use when deriving the session keys</returns>
	/// <exception cref="System.Exception">if an error occurred sending the packet</exception>
	protected internal virtual byte[] SendKexInit(Map<KexProposalOption, string> proposal) {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("sendKexInit({}) Send SSH_MSG_KEXINIT", this);
		}
		Buffer buffer = ((ISession)this).CreateBuffer(SshConstants.SshMsgKexinit);
		int p = buffer.Wpos();
		buffer.Wpos(p + SshConstants.MsgKexCookieSize);
		lock (random) {
			random.Fill(buffer.Array(), p, SshConstants.MsgKexCookieSize);
		}
		bool traceEnabled = log.IsTraceEnabled();
		if (traceEnabled) {
			log.Trace("sendKexInit({}) cookie={}", this, BufferUtils.ToHex(buffer.Array(), p, SshConstants.MsgKexCookieSize, ':'));
		}
		foreach (KexProposalOption paramType in KexProposalOption.VALUES) {
			string s = proposal.Get(paramType);
			if (traceEnabled) {
				log.Trace("sendKexInit({})[{}] {}", this, paramType.Description, s);
			}
			buffer.PutString(GenericUtils.TrimToEmpty(s));
		}
		buffer.PutBoolean(false);
		// first kex packet follows
		buffer.PutUInt(0L);
		// reserved (FFU)
		IReservedSessionMessagesHandler handler = ReservedSessionMessagesHandler;
		IIoWriteFuture future = (handler == null) ? null : handler.SendKexInitRequest(this, proposal, buffer);
		byte[] data = buffer.CompactData;
		if (future == null) {
			WritePacket(buffer);
		}
		else {
			if (debugEnabled) {
				log.Debug("sendKexInit({}) KEX handled by reserved messages handler", this);
			}
		}
		return data;
	}

	/// <summary>Receive the remote key exchange init message. The packet data is returned for later use.</summary>
	/// <param name="buffer">the <see cref="Buffer"/> containing the key exchange init packet</param>
	/// <param name="proposal">the remote proposal to fill</param>
	/// <returns>the packet data</returns>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	protected internal virtual byte[] ReceiveKexInit(Buffer buffer, Map<KexProposalOption, string> proposal) {
		// Recreate the packet payload which will be needed at a later time
		byte[] d = buffer.Array();
		byte[] data = new byte[buffer.Available() + 1];
		data[0] = SshConstants.SshMsgKexinit;
		int size = 6;
		int cookieStartPos = buffer.Rpos();
		JavaSystem.Arraycopy(d, cookieStartPos, data, 1, data.Length - 1);
		// Skip random cookie data
		buffer.Rpos(cookieStartPos + SshConstants.MsgKexCookieSize);
		size += SshConstants.MsgKexCookieSize;
		bool traceEnabled = log.IsTraceEnabled();
		if (traceEnabled) {
			log.Trace("receiveKexInit({}) cookie={}", this, BufferUtils.ToHex(d, cookieStartPos, SshConstants.MsgKexCookieSize, ':'));
		}
		// Read proposal
		foreach (KexProposalOption paramType in KexProposalOption.VALUES) {
			int lastPos = buffer.Rpos();
			string value = buffer.GetString();
			if (traceEnabled) {
				log.Trace("receiveKexInit({})[{}] {}", this, paramType.Description, value);
			}
			int curPos = buffer.Rpos();
			int readLen = curPos - lastPos;
			proposal.Put(paramType, value);
			size += readLen;
		}
		IKexExtensionHandler extHandler = KexExtensionHandler;
		if (extHandler != null) {
			if (traceEnabled) {
				log.Trace("receiveKexInit({}) options before handler: {}", this, proposal);
			}
			extHandler.HandleKexInitProposal(this, false, proposal);
			if (traceEnabled) {
				log.Trace("receiveKexInit({}) options after handler: {}", this, proposal);
			}
		}
		firstKexPacketFollows = buffer.GetBoolean();
		if (traceEnabled) {
			log.Trace("receiveKexInit({}) first kex packet follows: {}", this, firstKexPacketFollows);
		}
		long reserved = buffer.GetUInt();
		if (reserved != 0L) {
			if (traceEnabled) {
				log.Trace("receiveKexInit({}) non-zero reserved value: {}", this, reserved);
			}
		}
		// Return data
		byte[] dataShrinked = new byte[size];
		JavaSystem.Arraycopy(data, 0, dataShrinked, 0, size);
		return dataShrinked;
	}

	/// <summary>
	/// Prepares the new ciphers, macs and compression algorithms according to the negotiated server and client proposals
	/// and stores them in <see cref="AbstractSession.inSettings"/> and <see cref="AbstractSession.outSettings"/>. The new settings do not take effect yet; use
	/// <see cref="AbstractSession.SetInputEncoding"/> or <see cref="AbstractSession.SetOutputEncoding"/> for that.
	/// </summary>
	/// <exception cref="System.Exception">if an error occurs</exception>
	protected internal virtual void PrepareNewKeys() {
		byte[] k = kex.K;
		byte[] h = kex.H;
		IDigest hash = kex.Hash;
		bool debugEnabled = log.IsDebugEnabled();
		if (sessionId == null) {
			sessionId = ((byte[])h.Clone());
			if (debugEnabled) {
				log.Debug("prepareNewKeys({}) session ID={}", this, BufferUtils.ToHex(':', sessionId));
			}
		}
		Buffer buffer = new ByteArrayBuffer();
		buffer.PutBytes(k);
		buffer.PutRawBytes(h);
		buffer.PutByte(unchecked((byte)(0x41)));
		buffer.PutRawBytes(sessionId);
		int pos = buffer.Available();
		byte[] buf = buffer.Array();
		hash.Update(buf, 0, pos);
		byte[] iv_c2s = hash.Digest();
		int j = pos - sessionId.Length - 1;
		buf[j]++;
		hash.Update(buf, 0, pos);
		byte[] iv_s2c = hash.Digest();
		buf[j]++;
		hash.Update(buf, 0, pos);
		byte[] e_c2s = hash.Digest();
		buf[j]++;
		hash.Update(buf, 0, pos);
		byte[] e_s2c = hash.Digest();
		buf[j]++;
		hash.Update(buf, 0, pos);
		byte[] mac_c2s = hash.Digest();
		buf[j]++;
		hash.Update(buf, 0, pos);
		byte[] mac_s2c = hash.Digest();
		bool serverSession = IsServerSession;
		string value = GetNegotiatedKexParameter(KexProposalOption.S2cenc);
		ICipher s2ccipher = ValidateUtils.CheckNotNull<ICipher>(global::SshdSharp.Common.INamedFactory.Create<ICipher>(CipherFactories, value), "Unknown s2c cipher: %s", value);
		e_s2c = ResizeKey(e_s2c, s2ccipher.KdfSize, hash, k, h);
		IMac s2cmac;
		if (s2ccipher.AuthenticationTagSize == 0) {
			value = GetNegotiatedKexParameter(KexProposalOption.S2cmac);
			s2cmac = global::SshdSharp.Common.INamedFactory.Create<IMac>(MacFactories, value);
			if (s2cmac == null) {
				throw new SshException(SshConstants.Ssh2DisconnectMacError, "Unknown s2c MAC: " + value);
			}
			mac_s2c = ResizeKey(mac_s2c, s2cmac.BlockSize, hash, k, h);
			s2cmac.Init(mac_s2c);
		}
		else {
			s2cmac = null;
		}
		value = GetNegotiatedKexParameter(KexProposalOption.S2ccomp);
		ICompression s2ccomp = global::SshdSharp.Common.INamedFactory.Create<ICompression>(CompressionFactories, value);
		if (s2ccomp == null) {
			throw new SshException(SshConstants.Ssh2DisconnectCompressionError, "Unknown s2c compression: " + value);
		}
		value = GetNegotiatedKexParameter(KexProposalOption.C2senc);
		ICipher c2scipher = ValidateUtils.CheckNotNull<ICipher>(global::SshdSharp.Common.INamedFactory.Create<ICipher>(CipherFactories, value), "Unknown c2s cipher: %s", value);
		e_c2s = ResizeKey(e_c2s, c2scipher.KdfSize, hash, k, h);
		IMac c2smac;
		if (c2scipher.AuthenticationTagSize == 0) {
			value = GetNegotiatedKexParameter(KexProposalOption.C2smac);
			c2smac = global::SshdSharp.Common.INamedFactory.Create<IMac>(MacFactories, value);
			if (c2smac == null) {
				throw new SshException(SshConstants.Ssh2DisconnectMacError, "Unknown c2s MAC: " + value);
			}
			mac_c2s = ResizeKey(mac_c2s, c2smac.BlockSize, hash, k, h);
			c2smac.Init(mac_c2s);
		}
		else {
			c2smac = null;
		}
		value = GetNegotiatedKexParameter(KexProposalOption.C2scomp);
		ICompression c2scomp = global::SshdSharp.Common.INamedFactory.Create<ICompression>(CompressionFactories, value);
		if (c2scomp == null) {
			throw new SshException(SshConstants.Ssh2DisconnectCompressionError, "Unknown c2s compression: " + value);
		}
		if (serverSession) {
			outSettings = new AbstractSession.MessageCodingSettings(s2ccipher, s2cmac, s2ccomp, ICipher.Mode.Encrypt, e_s2c, iv_s2c);
			inSettings = new AbstractSession.MessageCodingSettings(c2scipher, c2smac, c2scomp, ICipher.Mode.Decrypt, e_c2s, iv_c2s);
		}
		else {
			outSettings = new AbstractSession.MessageCodingSettings(c2scipher, c2smac, c2scomp, ICipher.Mode.Encrypt, e_c2s, iv_c2s);
			inSettings = new AbstractSession.MessageCodingSettings(s2ccipher, s2cmac, s2ccomp, ICipher.Mode.Decrypt, e_s2c, iv_s2c);
		}
	}

	/// <summary>
	/// Installs the current prepared <see cref="AbstractSession.outSettings"/> so that they are effective and will be applied to any future
	/// outgoing packet. Clears <see cref="AbstractSession.outSettings"/>.
	/// </summary>
	/// <exception cref="System.Exception">on errors</exception>
	protected internal virtual void SetOutputEncoding() {
		if (strictKex) {
			if (log.IsDebugEnabled()) {
				log.Debug("setOutputEncoding({}): strict KEX resets output message sequence number from {} to 0", this, seqo);
			}
			seqo = 0;
		}
		outCipher = outSettings.GetCipher(seqo);
		outMac = outSettings.Mac;
		outCompression = outSettings.Compression;
		outSettings = null;
		outCipherSize = outCipher.CipherBlockSize;
		outMacSize = outMac != null ? outMac.BlockSize : 0;
		// TODO add support for configurable compression level
		outCompression.Init(ICompression.Type.Deflater, -1);
		maxRekeyBlocks.Set(DetermineRekeyBlockLimit(inCipherSize, outCipherSize));
		outBytesCount.Set(0L);
		outPacketsCount.Set(0L);
		outBlocksCount.Set(0L);
		lastKeyTimeValue.Set(Instant.Now());
		firstKexPacketFollows = null;
		if (log.IsDebugEnabled()) {
			log.Debug("setOutputEncoding({}): cipher {}; mac {}; compression {}; blocks limit {}", this, outCipher, outMac, outCompression, maxRekeyBlocks);
		}
	}

	/// <summary>
	/// Installs the current prepared <see cref="AbstractSession.inSettings"/> so that they are effective and will be applied to any future
	/// incoming packet. Clears <see cref="AbstractSession.inSettings"/>.
	/// </summary>
	/// <exception cref="System.Exception">on errors</exception>
	protected internal virtual void SetInputEncoding() {
		if (strictKex) {
			if (log.IsDebugEnabled()) {
				log.Debug("setInputEncoding({}): strict KEX resets input message sequence number from {} to 0", this, seqi);
			}
			seqi = 0;
		}
		inCipher = inSettings.GetCipher(seqi);
		inMac = inSettings.Mac;
		inCompression = inSettings.Compression;
		inSettings = null;
		inCipherSize = inCipher.CipherBlockSize;
		inMacSize = inMac != null ? inMac.BlockSize : 0;
		inMacResult = new byte[inMacSize];
		// TODO add support for configurable compression level
		inCompression.Init(ICompression.Type.Inflater, -1);
		maxRekeyBlocks.Set(DetermineRekeyBlockLimit(inCipherSize, outCipherSize));
		inBytesCount.Set(0L);
		inPacketsCount.Set(0L);
		inBlocksCount.Set(0L);
		lastKeyTimeValue.Set(Instant.Now());
		firstKexPacketFollows = null;
		if (log.IsDebugEnabled()) {
			log.Debug("setInputEncoding({}): cipher {}; mac {}; compression {}; blocks limit {}", this, inCipher, inMac, inCompression, maxRekeyBlocks);
		}
	}

	/// <summary>Compute the number of blocks after which we should re-key again. See RFC 4344.</summary>
	/// <param name="inCipherBlockSize">block size of the input cipher</param>
	/// <param name="outCipherBlockSize">block size of the output cipher</param>
	/// <returns>the number of block after which re-keying occur at the latest</returns>
	/// <seealso href="https://tools.ietf.org/html/rfc4344#section-3.2"/>
	protected internal virtual long DetermineRekeyBlockLimit(int inCipherBlockSize, int outCipherBlockSize) {
		// see https://tools.ietf.org/html/rfc4344#section-3.2
		// select the lowest cipher size
		long rekeyBlocksLimit = CoreModuleProperties.RekeyBlocksLimit.GetRequired(this).Value;
		if (rekeyBlocksLimit <= 0) {
			// Default per RFC 4344
			int minCipherBlockBytes = JavaMath.Min(inCipherSize, outCipherSize);
			if (minCipherBlockBytes >= 16) {
				rekeyBlocksLimit = 1L << JavaMath.Min(minCipherBlockBytes * 2, 63);
			}
			else {
				// With a block size of 8 we'd end up with 2^16. That would re-key very often.
				// RFC 4344: "If L is less than 128 [...], then, although it may be too
				// expensive to rekey every 2**(L/4) blocks, it is still advisable for SSH
				// implementations to follow the original recommendation in [RFC4253]: rekey at
				// least once for every gigabyte of transmitted data."
				//
				// Note that chacha20-poly1305 has a block size of 8. The OpenSSH recommendation
				// is: "ChaCha20 must never reuse a {key, nonce} for encryption nor may it be
				// used to encrypt more than 2^70 bytes under the same {key, nonce}. The
				// SSH Transport protocol (RFC4253) recommends a far more conservative
				// rekeying every 1GB of data sent or received. If this recommendation
				// is followed, then chacha20-poly1305@openssh.com requires no special
				// handling in this area."
				rekeyBlocksLimit = (1L << 30) / minCipherBlockBytes;
				// 1GB
			}
		}
		return rekeyBlocksLimit;
	}

	/// <summary>
	/// Send a <c>SSH_MSG_UNIMPLEMENTED</c> packet. This packet should contain the sequence id of the unsupported
	/// packet: this number is assumed to be the last packet received.
	/// </summary>
	/// <param name="cmd">The un-implemented command value</param>
	/// <param name="buffer">
	/// The <see cref="Buffer"/> that contains the command. Note: the buffer's read position is just
	///                   beyond the command.
	/// </param>
	/// <returns>
	/// An <see cref="IIoWriteFuture"/> that can be used to wait for packet write completion - <c>null</c> if
	///                   the registered <see cref="IReservedSessionMessagesHandler"/> decided to handle the command internally
	/// </returns>
	/// <exception cref="System.Exception">if an error occurred while handling the packet.</exception>
	/// <seealso cref="SessionHelper.SendNotImplemented"/>
	protected internal virtual IIoWriteFuture NotImplemented(int cmd, Buffer buffer) {
		if (DoInvokeUnimplementedMessageHandler(cmd, buffer)) {
			return null;
		}
		return SendNotImplemented(seqi - 1L);
	}

	/// <summary>
	/// Given a KEX proposal and a <see cref="KexProposalOption"/>, removes all occurrences of a value from a comma-separated
	/// value list.
	/// </summary>
	/// <param name="options"><c>Map</c> holding the Kex proposal</param>
	/// <param name="option"><see cref="KexProposalOption"/> to modify</param>
	/// <param name="toRemove">value to remove</param>
	/// <returns><c>true</c> if the option contained the value (and it was removed); <c>false</c> otherwise</returns>
	protected internal virtual bool RemoveValue(Map<KexProposalOption, string> options, KexProposalOption option, string toRemove) {
		string val = options.Get(option);
		Set<string> algorithms = new LinkedHashSet<string>(Arrays.AsList<string>(val.SplitRegex(",")));
		bool result = algorithms.Remove(toRemove);
		if (result) {
			options.Put(option, algorithms.Stream().Collect<string, object>(Collectors.Joining(Strings.Chars(","))));
		}
		return result;
	}

	/// <summary>
	/// Compute the negotiated proposals by merging the client and server proposal. The negotiated proposal will also be
	/// stored in the <see cref="AbstractSession.negotiationResult"/> property.
	/// </summary>
	/// <returns>The negotiated options <c>Map</c></returns>
	/// <exception cref="System.Exception">If negotiation failed</exception>
	protected internal virtual Map<KexProposalOption, string> Negotiate() {
		Map<KexProposalOption, string> c2sOptions = ClientKexProposals;
		Map<KexProposalOption, string> s2cOptions = ServerKexProposals;
		SignalNegotiationStart(c2sOptions, s2cOptions);
		// Make modifiable. Strict KEX flags are to be heeded only in initial KEX, and to be ignored afterwards.
		c2sOptions = new EnumMap<KexProposalOption, string>(c2sOptions);
		s2cOptions = new EnumMap<KexProposalOption, string>(s2cOptions);
		bool strictKexClient = RemoveValue(c2sOptions, KexProposalOption.Algorithms, KexExtensions.StrictKexClientExtension);
		bool strictKexServer = RemoveValue(s2cOptions, KexProposalOption.Algorithms, KexExtensions.StrictKexServerExtension);
		if (RemoveValue(c2sOptions, KexProposalOption.Algorithms, KexExtensions.StrictKexServerExtension) && !initialKexDone) {
			log.Warn("negotiate({}) client proposal contains server flag {}; will be ignored", this, KexExtensions.StrictKexServerExtension);
		}
		if (RemoveValue(s2cOptions, KexProposalOption.Algorithms, KexExtensions.StrictKexClientExtension) && !initialKexDone) {
			log.Warn("negotiate({}) server proposal contains client flag {}; will be ignored", this, KexExtensions.StrictKexClientExtension);
		}
		// Make unmodifiable again
		c2sOptions = Collections.UnmodifiableMap<KexProposalOption, string>(c2sOptions);
		s2cOptions = Collections.UnmodifiableMap<KexProposalOption, string>(s2cOptions);
		Map<KexProposalOption, string> guess = new EnumMap<KexProposalOption, string>(typeof(KexProposalOption));
		Map<KexProposalOption, string> negotiatedGuess = Collections.UnmodifiableMap<KexProposalOption, string>(guess);
		try {
			bool debugEnabled = log.IsDebugEnabled();
			bool traceEnabled = log.IsTraceEnabled();
			if (!initialKexDone) {
				strictKex = strictKexClient && strictKexServer;
				if (debugEnabled) {
					log.Debug("negotiate({}) strict KEX={} client={} server={}", this, strictKex, strictKexClient, strictKexServer);
				}
				if (strictKex && initialKexInitSequenceNumber != 1) {
					throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Strict KEX negotiated but sequence number of first KEX_INIT received is not 1: " + initialKexInitSequenceNumber);
				}
			}
			ISessionDisconnectHandler discHandler = SessionDisconnectHandler;
			IKexExtensionHandler extHandler = KexExtensionHandler;
			foreach (KexProposalOption paramType in KexProposalOption.VALUES) {
				string clientParamValue = c2sOptions.Get(paramType);
				string serverParamValue = s2cOptions.Get(paramType);
				string[] c = GenericUtils.Split(clientParamValue, ',');
				string[] s = GenericUtils.Split(serverParamValue, ',');
				if (paramType == KexProposalOption.C2smac && IsAead(guess.Get(KexProposalOption.C2senc)) || paramType == KexProposalOption.S2cmac && IsAead(guess.Get(KexProposalOption.S2cenc))) {
					// No MAC needed, so no need to negotiate. Set a value all the same, otherwise
					// SessionContext.isDataIntegrityTransport() would be complicated quite a bit.
					guess.Put(paramType, "aead");
					continue;
				}
				/*
				 * According to https://tools.ietf.org/html/rfc8308#section-2.2:
				 *
				 * Implementations MAY disconnect if the counterpart sends an incorrect (KEX extension) indicator
				 *
				 * TODO - for now we do not enforce this
				 */
				foreach (string ci in c) {
					foreach (string si in s) {
						if (ci.Equals(si)) {
							guess.Put(paramType, ci);
							break;
						}
					}
					string value = guess.Get(paramType);
					if (value != null) {
						break;
					}
				}
				// check if reached an agreement
				string value_1 = guess.Get(paramType);
				if (extHandler != null) {
					extHandler.HandleKexExtensionNegotiation(this, paramType, value_1, c2sOptions, clientParamValue, s2cOptions, serverParamValue);
				}
				if (value_1 != null) {
					if (traceEnabled) {
						log.Trace("negotiate({})[{}] guess={} (client={} / server={})", this, paramType.Description, value_1, clientParamValue, serverParamValue);
					}
					continue;
				}
				try {
					if ((discHandler != null) && discHandler.HandleKexDisconnectReason(this, c2sOptions, s2cOptions, negotiatedGuess, paramType)) {
						if (debugEnabled) {
							log.Debug("negotiate({}) ignore missing value for KEX option={}", this, paramType);
						}
						continue;
					}
				}
				catch (System.IO.IOException e) {
					// If disconnect handler throws an exception continue with the disconnect
					Debug("negotiate({}) failed ({}) to invoke disconnect handler due to mismatched KEX option={}: {}", this, e.GetType().GetSimpleName(), paramType, e.Message, e);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					// If disconnect handler throws an exception continue with the disconnect
					Debug("negotiate({}) failed ({}) to invoke disconnect handler due to mismatched KEX option={}: {}", this, e.GetType().GetSimpleName(), paramType, e.Message, e);
				}
				string message = "Unable to negotiate key exchange for " + paramType.Description + " (client: " + clientParamValue + " / server: " + serverParamValue + ")";
				// OK if could not negotiate languages
				if (KexProposalOption.S2clang.Equals(paramType) || KexProposalOption.C2slang.Equals(paramType)) {
					if (traceEnabled) {
						log.Trace("negotiate({}) {}", this, message);
					}
				}
				else {
					throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, message);
				}
			}
			/*
			 * According to https://tools.ietf.org/html/rfc8308#section-2.2:
			 *
			 * If "ext-info-c" or "ext-info-s" ends up being negotiated as a key exchange method, the parties MUST
			 * disconnect.
			 */
			string kexOption = guess.Get(KexProposalOption.Algorithms);
			if (KexExtensions.IsKexExtensionSignal.Test(kexOption)) {
				if ((discHandler != null) && discHandler.HandleKexDisconnectReason(this, c2sOptions, s2cOptions, negotiatedGuess, KexProposalOption.Algorithms)) {
					if (debugEnabled) {
						log.Debug("negotiate({}) ignore violating {} KEX option={}", this, KexProposalOption.Algorithms, kexOption);
					}
				}
				else {
					throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Illegal KEX option negotiated: " + kexOption);
				}
			}
		}
		catch (System.IO.IOException e) {
			SignalNegotiationEnd(c2sOptions, s2cOptions, negotiatedGuess, e);
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			SignalNegotiationEnd(c2sOptions, s2cOptions, negotiatedGuess, e);
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			SignalNegotiationEnd(c2sOptions, s2cOptions, negotiatedGuess, e);
			throw e;
		}
		SignalNegotiationEnd(c2sOptions, s2cOptions, negotiatedGuess, null);
		return SetNegotiationResult(guess);
	}

	private bool IsAead(string encryption) {
		global::SshdSharp.Common.INamedFactory<ICipher> factory = INamedResource.FindByName<global::SshdSharp.Common.INamedFactory<ICipher>>(encryption, new ComparatorLambda<string>((a0_, a1_) => a0_.CompareToOrdinal(a1_)), CipherFactories);
		if (factory != null) {
			if (factory is ICipherFactory) {
				return ((ICipherFactory)(object)factory).AuthenticationTagSize > 0;
			}
			ICipher cipher = factory.Create();
			return cipher != null && cipher.AuthenticationTagSize > 0;
		}
		return false;
	}

	protected internal virtual Map<KexProposalOption, string> SetNegotiationResult(Map<KexProposalOption, string> guess) {
		lock (negotiationResult) {
			if (!negotiationResult.IsEmpty()) {
				negotiationResult.Clear();
				// debug breakpoint
			}
			negotiationResult.PutAll(guess);
		}
		if (log.IsDebugEnabled()) {
			guess.ForEach(new BiConsumerLambda<KexProposalOption, string>((option, value) => log.Debug("setNegotiationResult({}) Kex: {} = {}", this, option.Description, value)));
		}
		return guess;
	}

	/// <summary>Indicates the reception of a <c>SSH_MSG_REQUEST_SUCCESS</c> message</summary>
	/// <param name="buffer">The <see cref="Buffer"/> containing the message data</param>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	protected internal virtual void RequestSuccess(Buffer buffer) {
		ResetIdleTimeout();
		// Remove at end
		GlobalRequestFuture request = pendingGlobalRequests.PollLast();
		if (request != null) {
			// use a copy of the original data in case it is re-used on return
			Buffer resultBuf = ByteArrayBuffer.GetCompactClone(buffer.Array(), buffer.Rpos(), buffer.Available());
			GlobalRequestFuture.IReplyHandler handler = request.Handler;
			if (handler != null) {
				handler.Accept((sbyte)SshConstants.SshMsgRequestSuccess, resultBuf);
			}
			else {
				request.Value = resultBuf;
			}
		}
	}

	/// <summary>Indicates the reception of a <c>SSH_MSG_REQUEST_FAILURE</c> message</summary>
	/// <param name="buffer">The <see cref="Buffer"/> containing the message data</param>
	/// <exception cref="System.Exception">If failed to handle the message</exception>
	protected internal virtual void RequestFailure(Buffer buffer) {
		ResetIdleTimeout();
		// Remove at end
		GlobalRequestFuture request = pendingGlobalRequests.PollLast();
		if (request != null) {
			GlobalRequestFuture.IReplyHandler handler = request.Handler;
			if (handler != null) {
				Buffer resultBuf = ByteArrayBuffer.GetCompactClone(buffer.Array(), buffer.Rpos(), buffer.Available());
				handler.Accept((sbyte)SshConstants.SshMsgRequestFailure, resultBuf);
			}
			else {
				request.Value = new GlobalRequestException((sbyte)SshConstants.SshMsgRequestFailure);
			}
		}
	}

	public override void AddSessionListener(ISessionListener listener) {
		ISessionListener.ValidateListener<ISessionListener>(listener);
		// avoid race conditions on notifications while session is being closed
		if (!((ICloseable)this).IsOpen()) {
			log.Warn("addSessionListener({})[{}] ignore registration while session is closing", this, listener);
			return;
		}
		if (this.sessionListeners.Add(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("addSessionListener({})[{}] registered", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("addSessionListener({})[{}] ignored duplicate", this, listener);
			}
		}
	}

	public override void RemoveSessionListener(ISessionListener listener) {
		if (listener == null) {
			return;
		}
		ISessionListener.ValidateListener<ISessionListener>(listener);
		if (this.sessionListeners.Remove(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("removeSessionListener({})[{}] removed", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("removeSessionListener({})[{}] not registered", this, listener);
			}
		}
	}

	public override ISessionListener SessionListenerProxy => sessionListenerProxy;

	public override void AddChannelListener(IChannelListener listener) {
		IChannelListener.ValidateListener<IChannelListener>(listener);
		// avoid race conditions on notifications while session is being closed
		if (!((ICloseable)this).IsOpen()) {
			log.Warn("addChannelListener({})[{}] ignore registration while session is closing", this, listener);
			return;
		}
		if (this.channelListeners.Add(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("addChannelListener({})[{}] registered", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("addChannelListener({})[{}] ignored duplicate", this, listener);
			}
		}
	}

	public override void RemoveChannelListener(IChannelListener listener) {
		if (listener == null) {
			return;
		}
		IChannelListener.ValidateListener<IChannelListener>(listener);
		if (this.channelListeners.Remove(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("removeChannelListener({})[{}] removed", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("removeChannelListener({})[{}] not registered", this, listener);
			}
		}
	}

	public override IChannelListener ChannelListenerProxy => channelListenerProxy;

	public override IPortForwardingEventListener PortForwardingEventListenerProxy => tunnelListenerProxy;

	public override void AddPortForwardingEventListener(IPortForwardingEventListener listener) {
		IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener);
		// avoid race conditions on notifications while session is being closed
		if (!((ICloseable)this).IsOpen()) {
			log.Warn("addPortForwardingEventListener({})[{}] ignore registration while session is closing", this, listener);
			return;
		}
		if (this.tunnelListeners.Add(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("addPortForwardingEventListener({})[{}] registered", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("addPortForwardingEventListener({})[{}] ignored duplicate", this, listener);
			}
		}
	}

	public override void RemovePortForwardingEventListener(IPortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener);
		if (this.tunnelListeners.Remove(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("removePortForwardingEventListener({})[{}] removed", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("removePortForwardingEventListener({})[{}] not registered", this, listener);
			}
		}
	}

	public override IKeyExchangeFuture ReExchangeKeys() {
		try {
			RequestNewKeysExchange();
		}
		catch (GeneralSecurityException e) {
			Debug("reExchangeKeys({}) failed ({}) to request new keys: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			throw ValidateUtils.InitializeExceptionCause<ProtocolException>(new ProtocolException("Failed (" + e.GetType().GetSimpleName() + ")" + " to generate keys for exchange: " + e.Message), e);
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			ExceptionUtils.RethrowAsIoException(e);
			return null;
			// actually dead code
		}
		return ValidateUtils.CheckNotNull<DefaultKeyExchangeFuture>(kexFutureHolder.Get(), "No current KEX future on state=%s", kexState);
	}

	/// <summary>Checks if a re-keying is required and if so initiates it</summary>
	/// <returns>
	/// A <see cref="IKeyExchangeFuture"/> to wait for the initiated exchange or <c>null</c> if no need to
	///                   re-key or an exchange is already in progress
	/// </returns>
	/// <exception cref="System.Exception">If failed load/generate the keys or send the request</exception>
	/// <seealso cref="AbstractSession.IsRekeyRequired"/>
	/// <seealso cref="AbstractSession.RequestNewKeysExchange"/>
	protected internal virtual IKeyExchangeFuture CheckRekey() {
		return IsRekeyRequired ? RequestNewKeysExchange() : null;
	}

	/// <summary>Initiates a new keys exchange if one not already in progress</summary>
	/// <returns>
	/// A <see cref="IKeyExchangeFuture"/> to wait for the initiated exchange or <c>null</c> if an exchange
	///                   is already in progress
	/// </returns>
	/// <exception cref="System.Exception">If failed to load/generate the keys or send the request</exception>
	protected internal virtual IKeyExchangeFuture RequestNewKeysExchange() {
		bool kexRunning = kexHandler.UpdateState<bool?>(new SupplierLambda<bool?>(() => {
			bool isRunning = !kexState.CompareAndSet(global::SshdSharp.Common.Kex.KexState.Done, global::SshdSharp.Common.Kex.KexState.INIT);
			if (!isRunning) {
				kexHandler.InitNewKeyExchange();
			}
			return Boolean.ValueOf(isRunning);
		})).BooleanValue();
		if (kexRunning) {
			if (log.IsDebugEnabled()) {
				log.Debug("requestNewKeysExchange({}) KEX state not DONE: {}", this, kexState);
			}
			return null;
		}
		log.Info("requestNewKeysExchange({}) Initiating key re-exchange", this);
		DefaultKeyExchangeFuture newFuture = new DefaultKeyExchangeFuture(ToString(), null);
		DefaultKeyExchangeFuture kexFuture = kexFutureHolder.GetAndSet(newFuture);
		if (kexFuture != null) {
			// Should actually never do anything. We don't reset the kexFuture at the end of KEX, and we do check for a
			// running KEX above. The old future should in all cases be fulfilled already.
			kexFuture.Value = new SshException("New KEX started while previous one still ongoing");
		}
		SendKexInit();
		return newFuture;
	}

	protected internal virtual bool IsRekeyRequired {
		get {
			if ((!((ICloseable)this).IsOpen()) || IsClosing || IsClosed) {
				return false;
			}
			global::SshdSharp.Common.Kex.KexState curState = kexState.Get();
			if (!global::SshdSharp.Common.Kex.KexState.Done.Equals(curState)) {
				return false;
			}
			return IsRekeyTimeIntervalExceeded || IsRekeyPacketCountsExceeded || IsRekeyBlocksCountExceeded || IsRekeyDataSizeExceeded;
		}
	}

	protected internal virtual bool IsRekeyTimeIntervalExceeded {
		get {
			if (GenericUtils.IsNegativeOrNull(maxRekeyInterval)) {
				return false;
				// disabled
			}
			Instant now = Instant.Now();
			Duration rekeyDiff = Duration.Between(lastKeyTimeValue.Get(), now);
			bool rekey = rekeyDiff.CompareTo(maxRekeyInterval) > 0;
			if (rekey) {
				if (log.IsDebugEnabled()) {
					log.Debug("isRekeyTimeIntervalExceeded({}) re-keying: last={}, now={}, diff={}, max={}", this, lastKeyTimeValue.Get(), now, rekeyDiff, maxRekeyInterval);
				}
			}
			return rekey;
		}
	}

	protected internal virtual bool IsRekeyPacketCountsExceeded {
		get {
			if (maxRekyPackets <= 0L) {
				return false;
				// disabled
			}
			bool rekey = (inPacketsCount.Get() > maxRekyPackets) || (outPacketsCount.Get() > maxRekyPackets);
			if (rekey) {
				if (log.IsDebugEnabled()) {
					log.Debug("isRekeyPacketCountsExceeded({}) re-keying: in={}, out={}, max={}", this, inPacketsCount, outPacketsCount, maxRekyPackets);
				}
			}
			return rekey;
		}
	}

	protected internal virtual bool IsRekeyDataSizeExceeded {
		get {
			if (maxRekeyBytes <= 0L) {
				return false;
			}
			bool rekey = (inBytesCount.Get() > maxRekeyBytes) || (outBytesCount.Get() > maxRekeyBytes);
			if (rekey) {
				if (log.IsDebugEnabled()) {
					log.Debug("isRekeyDataSizeExceeded({}) re-keying: in={}, out={}, max={}", this, inBytesCount, outBytesCount, maxRekeyBytes);
				}
			}
			return rekey;
		}
	}

	protected internal virtual bool IsRekeyBlocksCountExceeded {
		get {
			long maxBlocks = maxRekeyBlocks.Get();
			if (maxBlocks <= 0L) {
				return false;
			}
			bool rekey = (inBlocksCount.Get() > maxBlocks) || (outBlocksCount.Get() > maxBlocks);
			if (rekey) {
				if (log.IsDebugEnabled()) {
					log.Debug("isRekeyBlocksCountExceeded({}) re-keying: in={}, out={}, max={}", this, inBlocksCount, outBlocksCount, maxBlocks);
				}
			}
			return rekey;
		}
	}

	protected internal override string ResolveSessionKexProposal(string hostKeyTypes) {
		string proposal = base.ResolveSessionKexProposal(hostKeyTypes);
		// see https://tools.ietf.org/html/rfc8308
		IKexExtensionHandler extHandler = KexExtensionHandler;
		if ((extHandler == null) || (!extHandler.IsKexExtensionsAvailable(this, IKexExtensionHandler.AvailabilityPhase.Proposal))) {
			return proposal;
		}
		string extType = IsServerSession ? KexExtensions.ServerKexExtension : KexExtensions.ClientKexExtension;
		if (GenericUtils.IsEmpty(Strings.Chars(proposal))) {
			return extType;
		}
		else {
			return proposal + "," + extType;
		}
	}

	protected internal virtual Map<KexProposalOption, string> DoStrictKexProposal(Map<KexProposalOption, string> proposal) {
		string value = proposal.Get(KexProposalOption.Algorithms);
		string askForStrictKex = IsServerSession ? KexExtensions.StrictKexServerExtension : KexExtensions.StrictKexClientExtension;
		if (!initialKexDone) {
			// On the initial KEX, include the strict KEX flag
			if (GenericUtils.IsEmpty(Strings.Chars(value))) {
				value = askForStrictKex;
			}
			else {
				value += "," + askForStrictKex;
			}
		}
		else if (!GenericUtils.IsEmpty(Strings.Chars(value))) {
			// On subsequent KEXes, do not include ext-info-c/ext-info-s or the strict KEX flag in the proposal.
			List<string> algorithms = new ArrayList<string>(Arrays.AsList<string>(value.SplitRegex(",")));
			string extType = IsServerSession ? KexExtensions.ServerKexExtension : KexExtensions.ClientKexExtension;
			bool changed = algorithms.Remove(extType);
			changed |= algorithms.Remove(askForStrictKex);
			if (changed) {
				value = algorithms.Stream().Collect<string, object>(Collectors.Joining(Strings.Chars(",")));
			}
		}
		proposal.Put(KexProposalOption.Algorithms, value);
		return proposal;
	}

	protected internal virtual byte[] SendKexInit() {
		Map<KexProposalOption, string> proposal = DoStrictKexProposal(KexProposal);
		byte[] seed;
		lock (kexState) {
			DefaultKeyExchangeFuture initFuture = kexInitializedFuture;
			if (initFuture == null) {
				initFuture = new DefaultKeyExchangeFuture(ToString(), null);
				kexInitializedFuture = initFuture;
			}
			try {
				seed = SendKexInit(proposal);
				SetKexSeed(seed);
				initFuture.Value = Boolean.TRUE;
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				initFuture.Value = e;
				throw e;
			}
		}
		if (log.IsTraceEnabled()) {
			log.Trace("sendKexInit({}) proposal={} seed: {}", this, proposal, BufferUtils.ToHex(':', seed));
		}
		return seed;
	}

	protected internal virtual byte[] ClientKexData {
		get {
			lock (kexState) {
				return (clientKexData == null) ? null : ((byte[])clientKexData.Clone());
			}
		}
		set {
			ValidateUtils.CheckNotNullAndNotEmpty(value, "No client KEX seed");
			lock (kexState) {
				clientKexData = ((byte[])value.Clone());
			}
		}
	}

	protected internal virtual byte[] ServerKexData {
		get {
			lock (kexState) {
				return (serverKexData == null) ? null : ((byte[])serverKexData.Clone());
			}
		}
		set {
			ValidateUtils.CheckNotNullAndNotEmpty(value, "No server KEX seed");
			lock (kexState) {
				serverKexData = ((byte[])value.Clone());
			}
		}
	}

	/// <param name="seed">The result of the KEXINIT handshake - required for correct session key establishment</param>
	protected internal abstract void SetKexSeed(params byte[] seed);

	/// <summary>
	/// Indicates the the key exchange is completed and the exchanged keys can now be verified - e.g., client can verify
	/// the server's key
	/// </summary>
	/// <exception cref="System.IO.IOException">If validation failed</exception>
	protected internal abstract void CheckKeys();

	protected internal virtual byte[] ReceiveKexInit(Buffer buffer) {
		Map<KexProposalOption, string> proposal = new EnumMap<KexProposalOption, string>(typeof(KexProposalOption));
		if (!initialKexDone) {
			initialKexInitSequenceNumber = seqi;
		}
		byte[] seed;
		lock (kexState) {
			seed = ReceiveKexInit(buffer, proposal);
			ReceiveKexInit(proposal, seed);
		}
		if (log.IsTraceEnabled()) {
			log.Trace("receiveKexInit({}) proposal={} seed: {}", this, proposal, BufferUtils.ToHex(':', seed));
		}
		return seed;
	}

	protected internal abstract void ReceiveKexInit(Map<KexProposalOption, string> proposal, byte[] seed);

	/// <summary>
	/// Retrieve the SSH session from the I/O session. If the session has not been attached, an exception will be thrown
	/// </summary>
	/// <param name="ioSession">The <see cref="IIoSession"/></param>
	/// <returns>The SSH session attached to the I/O session</returns>
	/// <seealso cref="AbstractSession.GetSession"/>
	/// <exception cref="MissingAttachedSessionException">if no attached SSH session</exception>
	public static AbstractSession GetSession(IIoSession ioSession) {
		return GetSession(ioSession, false);
	}

	/// <summary>Attach an SSH <see cref="AbstractSession"/> to the I/O session</summary>
	/// <param name="ioSession">The <see cref="IIoSession"/></param>
	/// <param name="session">The SSH session to attach</param>
	/// <exception cref="MultipleAttachedSessionException">If a previous session already attached</exception>
	public static void AttachSession(IIoSession ioSession, AbstractSession session) {
		Objects.RequireNonNull<IIoSession>(ioSession, "No I/O session");
		Objects.RequireNonNull<AbstractSession>(session, "No SSH session");
		object prev = ioSession.SetAttributeIfAbsent(Session, session);
		if (prev != null) {
			throw new MultipleAttachedSessionException("Multiple attached session to " + ioSession + ": " + prev + " and " + session);
		}
	}

	/// <summary>
	/// Retrieve the session SSH from the I/O session. If the session has not been attached and <c>allowNull</c> is
	/// <c>false</c>, an exception will be thrown, otherwise a <c>null</c> will be returned.
	/// </summary>
	/// <param name="ioSession">The <see cref="IIoSession"/></param>
	/// <param name="allowNull">
	/// If <c>true</c>, a <c>null</c> value may be returned if no session
	///                                         is attached
	/// </param>
	/// <returns>the session attached to the I/O session or <c>null</c></returns>
	/// <exception cref="MissingAttachedSessionException">if no attached session and <c>allowNull=false</c></exception>
	public static AbstractSession GetSession(IIoSession ioSession, bool allowNull) {
		AbstractSession session = (AbstractSession)ioSession.GetAttribute(Session);
		if ((session == null) && (!allowNull)) {
			throw new MissingAttachedSessionException("No session attached to " + ioSession);
		}
		return session;
	}

	/// <summary>Message encoding or decoding settings as determined at the end of a key exchange.</summary>
	protected internal class MessageCodingSettings {
		internal readonly ICipher cipher;

		internal readonly IMac mac;

		internal readonly ICompression compression;

		internal readonly ICipher.Mode mode;

		internal byte[] key;

		internal byte[] iv;

		public MessageCodingSettings(ICipher cipher, IMac mac, ICompression compression, ICipher.Mode mode, byte[] key, byte[] iv) {
			this.cipher = cipher;
			this.mac = mac;
			this.compression = compression;
			this.mode = mode;
			this.key = ((byte[])key.Clone());
			this.iv = ((byte[])iv.Clone());
		}

		internal void InitCipher(long packetSequenceNumber) {
			if (key != null) {
				if (cipher.Algorithm.StartsWithOrdinal("ChaCha")) {
					BufferUtils.PutLong(packetSequenceNumber, iv, 0, iv.Length);
				}
				cipher.Init(mode, key, iv);
				key = null;
			}
		}

		/// <summary>Get the <see cref="ICipher"/>.</summary>
		/// <param name="packetSequenceNumber">
		/// SSH packet sequence number for initializing the cipher. Pass <see cref="AbstractSession.seqo"/> if
		///                              the cipher is to be used for output, <see cref="AbstractSession.seqi"/> otherwise.
		/// </param>
		/// <returns>the fully initialized cipher</returns>
		/// <exception cref="System.Exception">if the cipher cannot be initialized</exception>
		public virtual ICipher GetCipher(long packetSequenceNumber) {
			InitCipher(packetSequenceNumber);
			return cipher;
		}

		public virtual IMac Mac => mac;

		public virtual ICompression Compression => compression;
	}

	private void Init_() {
		unmodServerProposal = Collections.UnmodifiableMap<KexProposalOption, string>(serverProposal);
		unmodClientProposal = Collections.UnmodifiableMap<KexProposalOption, string>(clientProposal);
		unmodNegotiationResult = Collections.UnmodifiableMap<KexProposalOption, string>(negotiationResult);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, System.Exception> ChannelClosed {
		add => Sharpen.Events.Add(this, "ChannelClosed", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelClosed = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelClosed", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel> ChannelInitialized {
		add => Sharpen.Events.Add(this, "ChannelInitialized", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelInitialized = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelInitialized", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, System.Exception> ChannelOpenFailure {
		add => Sharpen.Events.Add(this, "ChannelOpenFailure", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenFailure = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenFailure", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel> ChannelOpenSuccess {
		add => Sharpen.Events.Add(this, "ChannelOpenSuccess", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenSuccess = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenSuccess", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, string> ChannelStateChanged {
		add => Sharpen.Events.Add(this, "ChannelStateChanged", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelStateChanged = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelStateChanged", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, System.Exception> EstablishedDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishedDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> EstablishedExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishedExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> EstablishingDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishingDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool> EstablishingExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishingExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> TearingDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TearingDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress> TearingDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TearingDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, System.Exception> TornDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TornDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> TornDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TornDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession> SessionClosed {
		add => Sharpen.Events.Add(this, "SessionClosed", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionClosed = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionClosed", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession> SessionCreated {
		add => Sharpen.Events.Add(this, "SessionCreated", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionCreated = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionCreated", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, int, string, string, bool> SessionDisconnect {
		add => Sharpen.Events.Add(this, "SessionDisconnect", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionDisconnect = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionDisconnect", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession> SessionEstablished {
		add => Sharpen.Events.Add(this, "SessionEstablished", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionEstablished = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionEstablished", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, ISessionListener.Event> SessionEvent {
		add => Sharpen.Events.Add(this, "SessionEvent", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionEvent = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionEvent", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, System.Exception> SessionException {
		add => Sharpen.Events.Add(this, "SessionException", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionException = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionException", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, Map<KexProposalOption, string>, Map<KexProposalOption, string>, Map<KexProposalOption, string>, System.Exception> SessionNegotiationEnd {
		add => Sharpen.Events.Add(this, "SessionNegotiationEnd", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationEnd = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationEnd", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, Map<KexProposalOption, string>> SessionNegotiationOptionsCreated {
		add => Sharpen.Events.Add(this, "SessionNegotiationOptionsCreated", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationOptionsCreated = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationOptionsCreated", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, Map<KexProposalOption, string>, Map<KexProposalOption, string>> SessionNegotiationStart {
		add => Sharpen.Events.Add(this, "SessionNegotiationStart", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationStart = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationStart", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, string, List<string>> SessionPeerIdentificationLine {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationLine", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationLine = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationLine", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, string, List<string>> SessionPeerIdentificationReceived {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationReceived", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationReceived = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationReceived", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, string, List<string>> SessionPeerIdentificationSend {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationSend", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationSend = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationSend", value);
	}
}
