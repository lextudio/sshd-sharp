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
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PtyChannelConfigurationHolder {
	public const int DEFAULT_COLUMNS_COUNT = 80;

	public const int DEFAULT_ROWS_COUNT = 24;

	public const int DEFAULT_WIDTH = 640;

	public const int DEFAULT_HEIGHT = 480;

	public const string DUMMY_PTY_TYPE = "dummy";

	public const string WINDOWS_PTY_TYPE = "windows";

	public static readonly Map<PtyMode, int?> DEFAULT_PTY_MODES = MapEntryUtils.EnumMapBuilder.Builder<PtyMode, int?>(typeof(PtyMode)).Put(PtyMode.ISIG, 1).Put(PtyMode.ICANON, 1).Put(PtyMode.ECHO, 1).Put(PtyMode.ECHOE, 1).Put(PtyMode.ECHOK, 1).Put(PtyMode.ECHONL, 0).Put(PtyMode.NOFLSH, 0).Immutable();

	string PtyType { get; }

	int PtyColumns { get; }

	int PtyLines { get; }

	int PtyWidth { get; }

	int PtyHeight { get; }

	Map<PtyMode, int?> PtyModes { get; }
}
