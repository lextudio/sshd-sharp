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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;

/// <summary>
/// A enum describing the tty modes according to <see href="https://tools.ietf.org/html/rfc4254#section-8">RFC 4254 -
/// section 8</see>.
/// </summary>
public class PtyMode : Sharpen.Enum {
	/////////////////////////////// Chars ////////////////////////////////////
	/// <summary>
	/// Interrupt character; 255 if none. Similarly for the other characters. Not all of these characters are supported
	/// on all systems.
	/// </summary>
	public static readonly PtyMode VINTR = (PtyMode)new PtyMode(1).Init("VINTR", 0);

	/// <summary>The quit character (sends SIGQUIT signal on POSIX systems).</summary>
	public static readonly PtyMode VQUIT = (PtyMode)new PtyMode(2).Init("VQUIT", 1);

	/// <summary>Erase the character to left of the cursor.</summary>
	public static readonly PtyMode VERASE = (PtyMode)new PtyMode(3).Init("VERASE", 2);

	/// <summary>Kill the current input line.</summary>
	public static readonly PtyMode VKILL = (PtyMode)new PtyMode(4).Init("VKILL", 3);

	/// <summary>End-of-file character (sends EOF from the terminal).</summary>
	public static readonly PtyMode VEOF = (PtyMode)new PtyMode(5).Init("VEOF", 4);

	/// <summary>End-of-line character in addition to carriage return and/or line-feed.</summary>
	public static readonly PtyMode VEOL = (PtyMode)new PtyMode(6).Init("VEOL", 5);

	/// <summary>Additional end-of-line character.</summary>
	public static readonly PtyMode VEOL2 = (PtyMode)new PtyMode(7).Init("VEOL2", 6);

	/// <summary>Continues paused output (normally control-Q).</summary>
	public static readonly PtyMode VSTART = (PtyMode)new PtyMode(8).Init("VSTART", 7);

	/// <summary>Pauses output (normally control-S).</summary>
	public static readonly PtyMode VSTOP = (PtyMode)new PtyMode(9).Init("VSTOP", 8);

	/// <summary>Suspends the current program.</summary>
	public static readonly PtyMode VSUSP = (PtyMode)new PtyMode(10).Init("VSUSP", 9);

	/// <summary>Another suspend character.</summary>
	public static readonly PtyMode VDSUSP = (PtyMode)new PtyMode(11).Init("VDSUSP", 10);

	/// <summary>Reprints the current input line.</summary>
	public static readonly PtyMode VREPRINT = (PtyMode)new PtyMode(12).Init("VREPRINT", 11);

	/// <summary>Erases a word left of cursor.</summary>
	public static readonly PtyMode VWERASE = (PtyMode)new PtyMode(13).Init("VWERASE", 12);

	/// <summary>Enter the next character typed literally, even if it is a special character</summary>
	public static readonly PtyMode VLNEXT = (PtyMode)new PtyMode(14).Init("VLNEXT", 13);

	/// <summary>Character to flush output.</summary>
	public static readonly PtyMode VFLUSH = (PtyMode)new PtyMode(15).Init("VFLUSH", 14);

	/// <summary>Switch to a different shell layer.</summary>
	public static readonly PtyMode VSWTCH = (PtyMode)new PtyMode(16).Init("VSWTCH", 15);

	/// <summary>Prints system status line (load, command, pid, etc).</summary>
	public static readonly PtyMode VSTATUS = (PtyMode)new PtyMode(17).Init("VSTATUS", 16);

	/// <summary>Toggles the flushing of terminal output.</summary>
	public static readonly PtyMode VDISCARD = (PtyMode)new PtyMode(18).Init("VDISCARD", 17);

	///////////////////////////////// I-flags ////////////////////////////////
	/// <summary>
	/// The ignore parity flag. The parameter SHOULD be 0 if this flag is FALSE, and 1 if it is TRUE.
	/// </summary>
	public static readonly PtyMode IGNPAR = (PtyMode)new PtyMode(30).Init("IGNPAR", 18);

	/// <summary>Mark parity and framing errors.</summary>
	public static readonly PtyMode PARMRK = (PtyMode)new PtyMode(31).Init("PARMRK", 19);

	/// <summary>Enable checking of parity errors.</summary>
	public static readonly PtyMode INPCK = (PtyMode)new PtyMode(32).Init("INPCK", 20);

	/// <summary>Strip 8th bit off characters.</summary>
	public static readonly PtyMode ISTRIP = (PtyMode)new PtyMode(33).Init("ISTRIP", 21);

	/// <summary>Map NL into CR on input.</summary>
	public static readonly PtyMode INLCR = (PtyMode)new PtyMode(34).Init("INLCR", 22);

	/// <summary>Ignore CR on input.</summary>
	public static readonly PtyMode IGNCR = (PtyMode)new PtyMode(35).Init("IGNCR", 23);

	/// <summary>Map CR to NL on input.</summary>
	public static readonly PtyMode ICRNL = (PtyMode)new PtyMode(36).Init("ICRNL", 24);

	/// <summary>Translate uppercase characters to lowercase.</summary>
	public static readonly PtyMode IUCLC = (PtyMode)new PtyMode(37).Init("IUCLC", 25);

	/// <summary>Enable output flow control.</summary>
	public static readonly PtyMode IXON = (PtyMode)new PtyMode(38).Init("IXON", 26);

	/// <summary>Any char will restart after stop.</summary>
	public static readonly PtyMode IXANY = (PtyMode)new PtyMode(39).Init("IXANY", 27);

	/// <summary>Enable input flow control.</summary>
	public static readonly PtyMode IXOFF = (PtyMode)new PtyMode(40).Init("IXOFF", 28);

	/// <summary>Ring bell on input queue full.</summary>
	public static readonly PtyMode IMAXBEL = (PtyMode)new PtyMode(41).Init("IMAXBEL", 29);

	public static readonly PtyMode IUTF8 = (PtyMode)new PtyMode(42).Init("IUTF8", 30);

	/////////////////////////////// L-flags //////////////////////////////////
	/// <summary>Enable signals INTR, QUIT, [D]SUSP.</summary>
	public static readonly PtyMode ISIG = (PtyMode)new PtyMode(50).Init("ISIG", 31);

	/// <summary>Canonicalize input lines.</summary>
	public static readonly PtyMode ICANON = (PtyMode)new PtyMode(51).Init("ICANON", 32);

	/// <summary>
	/// Enable input and output of uppercase characters by preceding their lowercase equivalents with &quot;\&quot;.
	/// </summary>
	public static readonly PtyMode XCASE = (PtyMode)new PtyMode(52).Init("XCASE", 33);

	/// <summary>Enable echoing.</summary>
	public static readonly PtyMode ECHO = (PtyMode)new PtyMode(53).Init("ECHO", 34);

	/// <summary>Visually erase chars.</summary>
	public static readonly PtyMode ECHOE = (PtyMode)new PtyMode(54).Init("ECHOE", 35);

	/// <summary>Kill character discards current line.</summary>
	public static readonly PtyMode ECHOK = (PtyMode)new PtyMode(55).Init("ECHOK", 36);

	/// <summary>Echo NL even if ECHO is off.</summary>
	public static readonly PtyMode ECHONL = (PtyMode)new PtyMode(56).Init("ECHONL", 37);

	/// <summary>Don't flush after interrupt.</summary>
	public static readonly PtyMode NOFLSH = (PtyMode)new PtyMode(57).Init("NOFLSH", 38);

	/// <summary>Stop background jobs from output.</summary>
	public static readonly PtyMode TOSTOP = (PtyMode)new PtyMode(58).Init("TOSTOP", 39);

	/// <summary>Enable extensions.</summary>
	public static readonly PtyMode IEXTEN = (PtyMode)new PtyMode(59).Init("IEXTEN", 40);

	/// <summary>Echo control characters as ^(Char).</summary>
	public static readonly PtyMode ECHOCTL = (PtyMode)new PtyMode(60).Init("ECHOCTL", 41);

	/// <summary>Visual erase for line kill.</summary>
	public static readonly PtyMode ECHOKE = (PtyMode)new PtyMode(61).Init("ECHOKE", 42);

	/// <summary>Retype pending input.</summary>
	public static readonly PtyMode PENDIN = (PtyMode)new PtyMode(62).Init("PENDIN", 43);

	/////////////////////////// O-flags //////////////////////////////////////
	/// <summary>Enable output processing.</summary>
	public static readonly PtyMode OPOST = (PtyMode)new PtyMode(70).Init("OPOST", 44);

	/// <summary>Convert lowercase to uppercase.</summary>
	public static readonly PtyMode OLCUC = (PtyMode)new PtyMode(71).Init("OLCUC", 45);

	/// <summary>Map NL to CR-NL.</summary>
	public static readonly PtyMode ONLCR = (PtyMode)new PtyMode(72).Init("ONLCR", 46);

	/// <summary>Translate carriage return to newline (output).</summary>
	public static readonly PtyMode OCRNL = (PtyMode)new PtyMode(73).Init("OCRNL", 47);

	/// <summary>Translate newline to carriage return-newline (output).</summary>
	public static readonly PtyMode ONOCR = (PtyMode)new PtyMode(74).Init("ONOCR", 48);

	/// <summary>Newline performs a carriage return (output).</summary>
	public static readonly PtyMode ONLRET = (PtyMode)new PtyMode(75).Init("ONLRET", 49);

	//////////////////////////////// C-flags /////////////////////////////////
	/// <summary>7 bit mode.</summary>
	public static readonly PtyMode CS7 = (PtyMode)new PtyMode(90).Init("CS7", 50);

	/// <summary>8 bit mode.</summary>
	public static readonly PtyMode CS8 = (PtyMode)new PtyMode(91).Init("CS8", 51);

	/// <summary>Parity enable.</summary>
	public static readonly PtyMode PARENB = (PtyMode)new PtyMode(92).Init("PARENB", 52);

	/// <summary>Odd parity, else even.</summary>
	public static readonly PtyMode PARODD = (PtyMode)new PtyMode(93).Init("PARODD", 53);

	/////////////////////////// Speed(s) /////////////////////////////////////
	/// <summary>Specifies the input baud rate in bits per second.</summary>
	public static readonly PtyMode TTY_OP_ISPEED = (PtyMode)new PtyMode(128).Init("TTY_OP_ISPEED", 54);

	/// <summary>Specifies the output baud rate in bits per second.</summary>
	public static readonly PtyMode TTY_OP_OSPEED = (PtyMode)new PtyMode(129).Init("TTY_OP_OSPEED", 55);

	private static readonly PtyMode[] values_ = { VINTR, VQUIT, VERASE, VKILL, VEOF, VEOL, VEOL2, VSTART, VSTOP, VSUSP, VDSUSP, VREPRINT, VWERASE, VLNEXT, VFLUSH, VSWTCH, VSTATUS, VDISCARD, IGNPAR, PARMRK, INPCK, ISTRIP, INLCR, IGNCR, ICRNL, IUCLC, IXON, IXANY, IXOFF, IMAXBEL, IUTF8, ISIG, ICANON, XCASE, ECHO, ECHOE, ECHOK, ECHONL, NOFLSH, TOSTOP, IEXTEN, ECHOCTL, ECHOKE, PENDIN, OPOST, OLCUC, ONLCR, OCRNL, ONOCR, ONLRET, CS7, CS8, PARENB, PARODD, TTY_OP_ISPEED, TTY_OP_OSPEED };

	public static PtyMode[] Values() {
		return (PtyMode[])values_.Clone();
	}

	public static PtyMode ValueOf(string name) {
		return (PtyMode)Sharpen.Enum.ValueOf(typeof(PtyMode), name);
	}

	public const byte TTY_OP_END = 0x00;

	// objects that can be used to set {@link PtyMode}s as {@code true} or {@code false}
	public static readonly int? FALSE_SETTING = 0;

	public static readonly int? TRUE_SETTING = 1;

	/// <summary>An un-modifiable <c>Set</c> of all defined <see cref="PtyMode"/>s</summary>
	public static readonly Set<PtyMode> MODES = Collections.UnmodifiableSet<PtyMode>(EnumSet.AllOf<PtyMode>(typeof(PtyMode)));

	public static readonly NavigableMap<int?, PtyMode> COMMANDS = Collections.UnmodifiableNavigableMap<int?, PtyMode>(MapEntryUtils.ToSortedMap<PtyMode, int?, PtyMode>(MODES, new FunctionLambda<PtyMode, int?>((a0_) => a0_.ToInt()), Function.Identity<PtyMode>(), Comparator.NaturalOrder<int?>()));

	/// <summary>
	/// A <c>null</c>-safe <c>ToIntFunction</c> that returns the <see cref="PtyMode.ToInt"/> value and (-1) for
	/// <c>null</c>
	/// </summary>
	public static readonly ToIntFunction<PtyMode> OPCODE_EXTRACTOR = new ToIntFunctionLambda<PtyMode>((op) => (op == null) ? -1 : op.ToInt());

	/// <summary>
	/// A <c>null</c>-safe <c>Comparator</c> of <see cref="PtyMode"/> values according to their <see cref="PtyMode.ToInt"/> value
	/// </summary>
	/// <seealso cref="PtyMode.OPCODE_EXTRACTOR"/>
	public static readonly Comparator<PtyMode> BY_OPCODE = new ComparatorLambda<PtyMode>((o1, o2) => {
		int v1 = OPCODE_EXTRACTOR.ApplyAsInt(o1);
		int v2 = OPCODE_EXTRACTOR.ApplyAsInt(o2);
		return Integer.Compare(v1, v2);
	});

	private readonly int v;

	internal PtyMode(int v) {
		this.v = v;
	}

	public virtual int ToInt() {
		return v;
	}

	/// <param name="b">The numeric value of the option</param>
	/// <returns>The matching <see cref="PtyMode"/> or <c>null</c> if no match found</returns>
	/// <seealso cref="PtyMode.ToInt"/>
	public static PtyMode FromInt(int b) {
		return COMMANDS.Get(0x00FF & b);
	}

	public static PtyMode FromName(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		foreach (PtyMode m in MODES) {
			if (name.EqualsIgnoreCase(m.Name())) {
				return m;
			}
		}
		return null;
	}

	/// <param name="options">The options to enable - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>Map</c> where all the specified <see cref="PtyMode"/>s have <see cref="PtyMode.TRUE_SETTING"/>
	/// </returns>
	public static Map<PtyMode, int?> CreateEnabledOptions(params PtyMode[] options) {
		return CreateEnabledOptions(GenericUtils.Of<PtyMode>(options));
	}

	/// <param name="options">The options to enable - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>Map</c> where all the specified <see cref="PtyMode"/>s have <see cref="PtyMode.TRUE_SETTING"/>
	/// </returns>
	public static Map<PtyMode, int?> CreateEnabledOptions(Collection<PtyMode> options) {
		if (GenericUtils.IsEmpty(options)) {
			return Collections.EmptyMap<PtyMode, int?>();
		}
		Map<PtyMode, int?> modes = new EnumMap<PtyMode, int?>(typeof(PtyMode));
		foreach (PtyMode m in options) {
			modes.Put(m, TRUE_SETTING);
		}
		return modes;
	}

	public static Set<PtyMode> ResolveEnabledOptions(Map<PtyMode, int?> modes, params PtyMode[] options) {
		return ResolveEnabledOptions(modes, GenericUtils.Of<PtyMode>(options));
	}

	/// <param name="modes">The PTY settings - ignored if <c>null</c>/empty</param>
	/// <param name="options">The options that should be enabled</param>
	/// <returns>
	/// A <c>Set</c> of all the <see cref="PtyMode"/>s that appeared in the settings and were enabled
	/// </returns>
	/// <seealso cref="PtyMode.GetBooleanSettingValue"/>
	public static Set<PtyMode> ResolveEnabledOptions(Map<PtyMode, int?> modes, Collection<PtyMode> options) {
		if (MapEntryUtils.IsEmpty(modes) || GenericUtils.IsEmpty(options)) {
			return Collections.EmptySet<PtyMode>();
		}
		Set<PtyMode> enabled = EnumSet.NoneOf<PtyMode>(typeof(PtyMode));
		foreach (PtyMode m in options) {
			if (GetBooleanSettingValue(modes, m)) {
				enabled.Add(m);
			}
		}
		return enabled;
	}

	/// <param name="modes">The current modes <c>Map</c>-ing</param>
	/// <param name="m">The required <see cref="PtyMode"/></param>
	/// <returns>
	/// <c>true</c> if all of these conditions hold:
	///               <list type="bullet">
	///               <item><description>Modes map is not <c>null</c>/empty</description></item>
	///               <item><description>Required mode setting is not <c>null</c></description></item>
	///               <item><description>The setting has a mapped value</description></item>
	///               <item><description>The mapped value is a <c>Number</c></description></item>
	///               <item><description>The <c>Number.intValue()</c> is non-zero</description></item>
	///               </list>
	/// </returns>
	/// <seealso cref="PtyMode.GetBooleanSettingValue"/>
	public static bool GetBooleanSettingValue(Map<PtyMode, int?> modes, PtyMode m) {
		if ((m == null) || MapEntryUtils.IsEmpty(modes)) {
			return false;
		}
		else {
			return GetBooleanSettingValue(modes.Get(m));
		}
	}

	/// <param name="modes">The <c>Map</c> of <see cref="PtyMode"/>s resolved by the &quot;pty-req&quot; message.</param>
	/// <param name="enablers">A <c>Collection</c> of enabler settings to be consulted</param>
	/// <param name="defaultValue">The default value to be used if no definite setting could be deduced</param>
	/// <returns>
	/// <c>true</c> if the CR mode is enabled:
	///                      <list type="bullet">
	///                      <item><description>If<c>modes</c> or <c>enablers</c> are <c>null</c>/empty then <c>defaultValue</c>
	///                      is used</description></item>
	///
	///                      <item><description>If any of the <c>enablers</c> modes are enabled then the CR mode is enabled.
	///                      </description></item>
	///
	///                      <item><description>If none of the <c>enablers</c> modes were specified then use
	///                      <c>defaultValue</c></description></item>
	///
	///                      <item><description>Otherwise (i.e., at least one or more of the <c>enablers</c> modes were specified, but
	///                      all of them said <c>no</c>) then <c>false</c>.</description></item>
	///                      </list>
	/// </returns>
	public static bool GetBooleanSettingValue(Map<PtyMode, int?> modes, Collection<PtyMode> enablers, bool defaultValue) {
		if (MapEntryUtils.IsEmpty(modes) || GenericUtils.IsEmpty(enablers)) {
			return defaultValue;
		}
		int settingsCount = 0;
		foreach (PtyMode m in enablers) {
			object v = modes.Get(m);
			if (v == null) {
				continue;
			}
			settingsCount++;
			// if any setting says yes then use it
			if (GetBooleanSettingValue(v)) {
				return true;
			}
		}
		// ALL (!) settings have said NO
		if (settingsCount > 0) {
			return false;
		}
		else {
			return defaultValue;
			// none of the settings has been found - assume default
		}
	}

	/// <param name="v">The value to be tested</param>
	/// <returns>
	/// <c>true</c> if all of these conditions hold:
	///           <list type="bullet">
	///           <item><description>The mapped value is a <c>Number</c></description></item>
	///           <item><description>The <c>Number.intValue()</c> is non-zero</description></item>
	///           </list>
	/// </returns>
	/// <seealso cref="PtyMode.GetBooleanSettingValue"/>
	public static bool GetBooleanSettingValue(object v) {
		return (v is object) && GetBooleanSettingValue(Number.IntValue(((object)v)));
	}

	/// <param name="v">The setting value</param>
	/// <returns><c>true</c> if value is non-zero</returns>
	public static bool GetBooleanSettingValue(int v) {
		return v != 0;
	}

	/// <param name="m">The <see cref="PtyMode"/></param>
	/// <returns>
	/// <c>true</c> if not <c>null</c> and one of the settings that refers to a character value - name
	///           usually starts with <c>Vxxx</c>
	/// </returns>
	public static bool IsCharSetting(PtyMode m) {
		if (m == null) {
			return false;
		}
		string name = m.Name();
		char ch = name[0];
		return (ch == 'v') || (ch == 'V');
	}
}
