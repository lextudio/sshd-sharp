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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PtyChannelConfiguration : PtyChannelConfigurationMutator {
	private string ptyType;

	private int ptyColumns = PtyChannelConfigurationHolder.DEFAULT_COLUMNS_COUNT;

	private int ptyLines = PtyChannelConfigurationHolder.DEFAULT_ROWS_COUNT;

	private int ptyWidth = PtyChannelConfigurationHolder.DEFAULT_WIDTH;

	private int ptyHeight = PtyChannelConfigurationHolder.DEFAULT_HEIGHT;

	private Map<PtyMode, int?> ptyModes = new EnumMap<PtyMode, int?>(typeof(PtyMode));

	public PtyChannelConfiguration() {
		ptyModes.PutAll(PtyChannelConfigurationHolder.DEFAULT_PTY_MODES);
	}

	public virtual string GetPtyType() {
		return ptyType;
	}

	public virtual void SetPtyType(string ptyType) {
		this.ptyType = ptyType;
	}

	public virtual int GetPtyColumns() {
		return ptyColumns;
	}

	public virtual void SetPtyColumns(int ptyColumns) {
		this.ptyColumns = ptyColumns;
	}

	public virtual int GetPtyLines() {
		return ptyLines;
	}

	public virtual void SetPtyLines(int ptyLines) {
		this.ptyLines = ptyLines;
	}

	public virtual int GetPtyWidth() {
		return ptyWidth;
	}

	public virtual void SetPtyWidth(int ptyWidth) {
		this.ptyWidth = ptyWidth;
	}

	public virtual int GetPtyHeight() {
		return ptyHeight;
	}

	public virtual void SetPtyHeight(int ptyHeight) {
		this.ptyHeight = ptyHeight;
	}

	public virtual Map<PtyMode, int?> GetPtyModes() {
		return ptyModes;
	}

	public virtual void SetPtyModes(Map<PtyMode, int?> ptyModes) {
		this.ptyModes = ptyModes;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[type=" + GetPtyType() + ", lines=" + GetPtyLines() + ", columns=" + GetPtyColumns() + ", height=" + GetPtyHeight() + ", width=" + GetPtyWidth() + ", modes=" + GetPtyModes() + "]";
	}
}
