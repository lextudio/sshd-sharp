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
namespace SshdSharp.Common.Channel;

using Sharpen;
using OsUtils = SshdSharp.Common.Util.OsUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PtyChannelConfigurationMutator : PtyChannelConfigurationHolder {
	void SetPtyType(string ptyType);

	void SetPtyColumns(int ptyColumns);

	void SetPtyLines(int ptyLines);

	void SetPtyWidth(int ptyWidth);

	void SetPtyHeight(int ptyHeight);

	void SetPtyModes(Map<PtyMode, int?> ptyModes);

	public static M CopyConfiguration<M>(PtyChannelConfigurationHolder src, M dst) where M : PtyChannelConfigurationMutator {
		if ((src == null) || (dst == null)) {
			return dst;
		}
		dst.SetPtyColumns(src.GetPtyColumns());
		dst.SetPtyHeight(src.GetPtyHeight());
		dst.SetPtyLines(src.GetPtyLines());
		dst.SetPtyModes(src.GetPtyModes());
		dst.SetPtyType(src.GetPtyType());
		dst.SetPtyWidth(src.GetPtyWidth());
		return dst;
	}

	/*
	 * Uses O/S detection to initialize some default PTY related values
	 *
	 * @param  <M>                  Generic {@link PtyChannelConfigurationMutator} instance
	 * @param  mutator              The mutator to update - ignored if {@code null}
	 * @return                      The updated mutator
	 * @throws IOException          If failed to access some O/S related configuration
	 * @throws InterruptedException If interrupted during access of O/S related configuration
	 */
	public static M SetupSensitiveDefaultPtyConfiguration<M>(M mutator) where M : PtyChannelConfigurationMutator {
		if (mutator == null) {
			return default;
		}
		if (OsUtils.IsUNIX()) {
			mutator.SetPtyModes(SttySupport.GetUnixPtyModes());
			mutator.SetPtyColumns(SttySupport.GetTerminalWidth());
			mutator.SetPtyLines(SttySupport.GetTerminalHeight());
		}
		else {
			mutator.SetPtyType(PtyChannelConfigurationHolder.WINDOWS_PTY_TYPE);
		}
		return mutator;
	}
}
