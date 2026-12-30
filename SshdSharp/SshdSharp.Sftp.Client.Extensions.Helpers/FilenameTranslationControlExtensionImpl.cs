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
namespace SshdSharp.Sftp.Client.Extensions.Helpers;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using FilenameTranslationControlExtension = SshdSharp.Sftp.Client.Extensions.FilenameTranslationControlExtension;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * Implements &quot;filename-translation-control&quot; extension command
 *
 * @see    <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#page-16">DRAFT 13 - page 16</A>
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class FilenameTranslationControlExtensionImpl : AbstractSftpClientExtension, FilenameTranslationControlExtension {
	public FilenameTranslationControlExtensionImpl(SftpClient client, RawSftpClient raw, Collection<string> extras) : base(SftpConstants.EXT_FILENAME_XLATE_CONTROL, client, raw, GenericUtils.IsNotEmpty(extras) && extras.Contains(SftpConstants.EXT_FILENAME_CHARSET)) {
	}

	public FilenameTranslationControlExtensionImpl(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions) : base(SftpConstants.EXT_FILENAME_XLATE_CONTROL, client, raw, MapEntryUtils.IsNotEmpty(extensions) && extensions.ContainsKey(SftpConstants.EXT_FILENAME_CHARSET)) {
	}

	public virtual void SetFilenameTranslationControl(bool doTranslate) {
		Buffer request = GetCommandBuffer(Byte.SIZE);
		request.PutBoolean(doTranslate);
		if (log.IsDebugEnabled()) {
			log.Debug("setFilenameTranslationControl({}) doTranslate={}", GetName(), doTranslate);
		}
		int id = SendExtendedCommand(request);
		Buffer response = Receive(id);
		response = CheckExtendedReplyBuffer(response);
		if (response != null) {
			throw new StreamCorruptedException("Unexpected extended reply data");
		}
	}
}
