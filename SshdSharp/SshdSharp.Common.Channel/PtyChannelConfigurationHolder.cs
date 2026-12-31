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

[Sharpen.JavaName("PtyChannelConfigurationHolder")]
public interface IPtyChannelConfigurationHolder {
	[Sharpen.JavaName("DEFAULT_COLUMNS_COUNT")] public const int DefaultColumnsCount = 80;

	[Sharpen.JavaName("DEFAULT_ROWS_COUNT")] public const int DefaultRowsCount = 24;

	[Sharpen.JavaName("DEFAULT_WIDTH")] public const int DefaultWidth = 640;

	[Sharpen.JavaName("DEFAULT_HEIGHT")] public const int DefaultHeight = 480;

	[Sharpen.JavaName("DUMMY_PTY_TYPE")] public const string DummyPtyType = "dummy";

	[Sharpen.JavaName("WINDOWS_PTY_TYPE")] public const string WindowsPtyType = "windows";

	[Sharpen.JavaName("DEFAULT_PTY_MODES")] public static readonly Map<PtyMode, int?> DefaultPtyModes = MapEntryUtils.EnumMapBuilder.Builder<PtyMode, int?>(typeof(PtyMode)).Put(PtyMode.Isig, 1).Put(PtyMode.Icanon, 1).Put(PtyMode.Echo, 1).Put(PtyMode.Echoe, 1).Put(PtyMode.Echok, 1).Put(PtyMode.Echonl, 0).Put(PtyMode.Noflsh, 0).Immutable();

	string PtyType { get; }

	int PtyColumns { get; }

	int PtyLines { get; }

	int PtyWidth { get; }

	int PtyHeight { get; }

	Map<PtyMode, int?> PtyModes { get; }
}
