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

[Sharpen.JavaName("PtyChannelConfigurationMutator")]
public interface IPtyChannelConfigurationMutator : IPtyChannelConfigurationHolder {
	void SetPtyType(string ptyType);

	void SetPtyColumns(int ptyColumns);

	void SetPtyLines(int ptyLines);

	void SetPtyWidth(int ptyWidth);

	void SetPtyHeight(int ptyHeight);

	void SetPtyModes(Map<PtyMode, int?> ptyModes);

	public static M CopyConfiguration<M>(IPtyChannelConfigurationHolder src, M dst) where M : IPtyChannelConfigurationMutator {
		if ((src == null) || (dst == null)) {
			return dst;
		}
		dst.SetPtyColumns(src.PtyColumns);
		dst.SetPtyHeight(src.PtyHeight);
		dst.SetPtyLines(src.PtyLines);
		dst.SetPtyModes(src.PtyModes);
		dst.SetPtyType(src.PtyType);
		dst.SetPtyWidth(src.PtyWidth);
		return dst;
	}

	/// <summary>Uses O/S detection to initialize some default PTY related values</summary>
	/// <typeparam name="M">Generic <see cref="IPtyChannelConfigurationMutator"/> instance</typeparam>
	/// <param name="mutator">The mutator to update - ignored if <c>null</c></param>
	/// <returns>The updated mutator</returns>
	/// <exception cref="System.IO.IOException">If failed to access some O/S related configuration</exception>
	/// <exception cref="System.Threading.ThreadInterruptedException">If interrupted during access of O/S related configuration</exception>
	public static M SetupSensitiveDefaultPtyConfiguration<M>(M mutator) where M : IPtyChannelConfigurationMutator {
		if (mutator == null) {
			return default;
		}
		if (OsUtils.IsUNIX()) {
			mutator.SetPtyModes(SttySupport.GetUnixPtyModes());
			mutator.SetPtyColumns(SttySupport.GetTerminalWidth());
			mutator.SetPtyLines(SttySupport.GetTerminalHeight());
		}
		else {
			mutator.SetPtyType(IPtyChannelConfigurationHolder.WindowsPtyType);
		}
		return mutator;
	}
}
