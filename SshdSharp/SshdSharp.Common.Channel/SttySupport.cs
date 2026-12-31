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

/// <summary>Support for stty command on unix</summary>
public sealed class SttySupport {
	[Sharpen.JavaName("DEFAULT_TERMINAL_WIDTH")] public const int DefaultTerminalWidth = 80;

	[Sharpen.JavaName("DEFAULT_TERMINAL_HEIGHT")] public const int DefaultTerminalHeight = 24;

	[Sharpen.JavaName("SSHD_STTY_COMMAND_PROP")] public const string SshdSttyCommandProp = "sshd.sttyCommand";

	[Sharpen.JavaName("DEFAULT_SSHD_STTY_COMMAND")] public const string DefaultSshdSttyCommand = "stty";

	[Sharpen.JavaName("STTY_COMMAND_HOLDER")] private static readonly AtomicReference<string> SttyCommandHolder = new AtomicReference<string>(JavaSystem.GetProperty(SshdSttyCommandProp, DefaultSshdSttyCommand));

	[Sharpen.JavaName("TTY_PROPS_HOLDER")] private static readonly AtomicReference<string> TtyPropsHolder = new AtomicReference<string>(null);

	[Sharpen.JavaName("TTY_PROPS_LAST_FETCHED_HOLDER")] private static readonly AtomicLong TtyPropsLastFetchedHolder = new AtomicLong(0L);

	private SttySupport() {
		throw new System.NotSupportedException("No instance allowed");
	}

	public static Map<PtyMode, int?> GetUnixPtyModes() {
		return ParsePtyModes(GetTtyProps());
	}

	public static Map<PtyMode, int?> ParsePtyModes(string stty) {
		Map<PtyMode, int?> modes = new EnumMap<PtyMode, int?>(typeof(PtyMode));
		foreach (PtyMode mode in PtyMode.Modes) {
			if ((mode == PtyMode.TtyOpIspeed) || (mode == PtyMode.TtyOpOspeed)) {
				// TODO ...
				continue;
			}
			string str = mode.Name().ToLowerCase(Locale.ROOT);
			// Are we looking for a character?
			if (str[0] == 'v') {
				str = str.Substring(1);
				int v = FindChar(stty, str);
				if ((v < 0) && "reprint".Equals(str)) {
					v = FindChar(stty, "rprnt");
				}
				if (v >= 0) {
					modes.Put(mode, v);
				}
			}
			else {
				int v = FindFlag(stty, str);
				if (v >= 0) {
					modes.Put(mode, v);
				}
			}
		}
		return modes;
	}

	private static int FindFlag(string stty, string name) {
		int cur = 0;
		while (cur < stty.Length) {
			int idx1 = stty.IndexOfOrdinal(name, cur);
			int idx2 = idx1 + name.Length;
			if (idx1 < 0) {
				return -1;
			}
			if ((idx1 > 0) && Character.IsLetterOrDigit(stty[idx1 - 1]) || ((idx2 < stty.Length) && Character.IsLetterOrDigit(stty[idx2]))) {
				cur = idx2;
				continue;
			}
			return idx1 == 0 ? 1 : stty[idx1 - 1] == '-' ? 0 : 1;
		}
		return -1;
	}

	private static int FindChar(string stty, string name) {
		int cur = 0;
		while (cur < stty.Length) {
			int idx1 = stty.IndexOfOrdinal(name, cur);
			int idx2 = stty.IndexOfOrdinal('=', idx1);
			int idx3 = stty.IndexOfOrdinal(';', idx1);
			if (idx1 < 0 || idx2 < 0 || idx3 < idx2) {
				// Invalid syntax
				return -1;
			}
			if (idx1 > 0 && Character.IsLetterOrDigit(stty[idx1 - 1]) || (idx2 < stty.Length && Character.IsLetterOrDigit(stty[idx2]))) {
				cur = idx1 + name.Length;
				continue;
			}
			string val = stty.SubstringTo(idx2 + 1, idx3 < 0 ? stty.Length : idx3).TrimAscii();
			if (val.Contains("undef")) {
				return -1;
			}
			if (val.Length == 2 && val[0] == '^') {
				int v = (val[1] - 'A' + 129) % 128;
				return v;
			}
			else {
				try {
					return Integer.ParseInt(val);
				}
				catch (NumberFormatException e) {
					// what else ?
				}
			}
			return -1;
		}
		return -1;
	}

	/// <summary>Returns the value of "stty size" width param.</summary>
	/// <returns>The terminal width</returns>
	/// <remarks>
	/// Note: this method caches the value from the first time it is called in order to increase speed,
	/// which means that changing to size of the terminal will not be reflected in the console.
	/// </remarks>
	public static int GetTerminalWidth() {
		try {
			int val = GetTerminalProperty("columns");
			if (val == -1) {
				val = DefaultTerminalWidth;
			}
			return val;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			return DefaultTerminalWidth;
			// debug breakpoint
		}
	}

	/// <summary>Returns the value of "stty size" height param.</summary>
	/// <returns>The terminal height</returns>
	/// <remarks>
	/// Note: this method caches the value from the first time it is called in order to increase speed,
	/// which means that changing to size of the terminal will not be reflected in the console.
	/// </remarks>
	public static int GetTerminalHeight() {
		try {
			int val = GetTerminalProperty("rows");
			if (val == -1) {
				val = DefaultTerminalHeight;
			}
			return val;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			return DefaultTerminalHeight;
			// debug breakpoint
		}
	}

	public static int GetTerminalProperty(string prop) {
		// need to be able handle both output formats:
		// speed 9600 baud; 24 rows; 140 columns;
		// and:
		// speed 38400 baud; rows = 49; columns = 111; ypixels = 0; xpixels = 0;
		for (StringTokenizer tok = new StringTokenizer(GetTtyProps(), ";\n"); tok.HasMoreTokens(); ) {
			string str = tok.NextToken().TrimAscii();
			if (str.StartsWithOrdinal(prop)) {
				int index = str.LastIndexOfOrdinal(' ');
				return Integer.ParseInt(str.Substring(index).TrimAscii());
			}
			else if (str.EndsWithOrdinal(prop)) {
				int index = str.IndexOfOrdinal(' ');
				return Integer.ParseInt(str.SubstringTo(0, index).TrimAscii());
			}
		}
		return -1;
	}

	public static string GetTtyProps() {
		// tty properties are cached so we don't have to worry too much about getting term width/height
		long now = JavaSystem.CurrentTimeMillis();
		long lastFetched = TtyPropsLastFetchedHolder.Get();
		if ((TtyPropsHolder.Get() == null) || ((now - lastFetched) > 1000L)) {
			TtyPropsHolder.Set(Stty("-a"));
			TtyPropsLastFetchedHolder.Set(JavaSystem.CurrentTimeMillis());
		}
		return TtyPropsHolder.Get();
	}

	/// <summary>Execute the stty command with the specified arguments against the current active terminal.</summary>
	/// <param name="args">The command arguments</param>
	/// <returns>The execution result</returns>
	/// <exception cref="System.IO.IOException">If failed to execute the command</exception>
	/// <exception cref="System.Threading.ThreadInterruptedException">If interrupted while awaiting command execution</exception>
	/// <seealso cref="SttySupport.Exec"/>
	public static string Stty(string args) {
		return Exec("stty " + args + " < /dev/tty").TrimAscii();
	}

	/// <summary>Execute the specified command and return the output (both stdout and stderr).</summary>
	/// <param name="cmd">The command to execute</param>
	/// <returns>The execution result</returns>
	/// <exception cref="System.IO.IOException">If failed to execute the command</exception>
	/// <exception cref="System.Threading.ThreadInterruptedException">If interrupted while awaiting command execution</exception>
	public static string Exec(string cmd) {
		return Exec("sh", "-c", cmd);
	}

	/// <summary>Execute the specified command and return the output (both stdout and stderr).</summary>
	/// <param name="cmd">The command components</param>
	/// <returns>The execution result</returns>
	/// <exception cref="System.IO.IOException">If failed to execute the command</exception>
	/// <exception cref="System.Threading.ThreadInterruptedException">If interrupted while awaiting command execution</exception>
	private static string Exec(params string[] cmd) {
		using (ByteArrayOutputStream bout = new ByteArrayOutputStream())
		{
			Process p = Runtime.GetRuntime().Exec(cmd);
			CopyStream(p.GetInputStream(), bout);
			CopyStream(p.GetErrorStream(), bout);
			p.WaitFor();
			string result = Strings.New(bout.ToByteArray(), Charset.DefaultCharset());
			return result;
		}
	}

	private static int CopyStream(InputStream @in, OutputStream bout) {
		int count = 0;
		while (true) {
			int c = @in.Read();
			if (c == -1) {
				return count;
			}
			bout.Write(c);
			count++;
		}
	}

	/// <returns>The command to use to set the terminal options.</returns>
	/// <seealso cref="SttySupport.SetSttyCommand"/>
	public static string GetSttyCommand() {
		return SttyCommandHolder.Get();
	}

	/// <param name="cmd">
	/// The command to use to set the terminal options. Defaults to <see cref="SttySupport.DefaultSshdSttyCommand"/>, or the
	///            value of the <see cref="SttySupport.SshdSttyCommandProp"/> system property if not set via this method
	/// </param>
	public static void SetSttyCommand(string cmd) {
		SttyCommandHolder.Set(cmd);
	}
}
