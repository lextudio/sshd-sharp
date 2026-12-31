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
	[Sharpen.JavaName("VINTR")] public static readonly PtyMode Vintr = (PtyMode)new PtyMode(1).Init("VINTR", 0);

	/// <summary>The quit character (sends SIGQUIT signal on POSIX systems).</summary>
	[Sharpen.JavaName("VQUIT")] public static readonly PtyMode Vquit = (PtyMode)new PtyMode(2).Init("VQUIT", 1);

	/// <summary>Erase the character to left of the cursor.</summary>
	[Sharpen.JavaName("VERASE")] public static readonly PtyMode Verase = (PtyMode)new PtyMode(3).Init("VERASE", 2);

	/// <summary>Kill the current input line.</summary>
	[Sharpen.JavaName("VKILL")] public static readonly PtyMode Vkill = (PtyMode)new PtyMode(4).Init("VKILL", 3);

	/// <summary>End-of-file character (sends EOF from the terminal).</summary>
	[Sharpen.JavaName("VEOF")] public static readonly PtyMode Veof = (PtyMode)new PtyMode(5).Init("VEOF", 4);

	/// <summary>End-of-line character in addition to carriage return and/or line-feed.</summary>
	[Sharpen.JavaName("VEOL")] public static readonly PtyMode Veol = (PtyMode)new PtyMode(6).Init("VEOL", 5);

	/// <summary>Additional end-of-line character.</summary>
	[Sharpen.JavaName("VEOL2")] public static readonly PtyMode Veol2 = (PtyMode)new PtyMode(7).Init("VEOL2", 6);

	/// <summary>Continues paused output (normally control-Q).</summary>
	[Sharpen.JavaName("VSTART")] public static readonly PtyMode Vstart = (PtyMode)new PtyMode(8).Init("VSTART", 7);

	/// <summary>Pauses output (normally control-S).</summary>
	[Sharpen.JavaName("VSTOP")] public static readonly PtyMode Vstop = (PtyMode)new PtyMode(9).Init("VSTOP", 8);

	/// <summary>Suspends the current program.</summary>
	[Sharpen.JavaName("VSUSP")] public static readonly PtyMode Vsusp = (PtyMode)new PtyMode(10).Init("VSUSP", 9);

	/// <summary>Another suspend character.</summary>
	[Sharpen.JavaName("VDSUSP")] public static readonly PtyMode Vdsusp = (PtyMode)new PtyMode(11).Init("VDSUSP", 10);

	/// <summary>Reprints the current input line.</summary>
	[Sharpen.JavaName("VREPRINT")] public static readonly PtyMode Vreprint = (PtyMode)new PtyMode(12).Init("VREPRINT", 11);

	/// <summary>Erases a word left of cursor.</summary>
	[Sharpen.JavaName("VWERASE")] public static readonly PtyMode Vwerase = (PtyMode)new PtyMode(13).Init("VWERASE", 12);

	/// <summary>Enter the next character typed literally, even if it is a special character</summary>
	[Sharpen.JavaName("VLNEXT")] public static readonly PtyMode Vlnext = (PtyMode)new PtyMode(14).Init("VLNEXT", 13);

	/// <summary>Character to flush output.</summary>
	[Sharpen.JavaName("VFLUSH")] public static readonly PtyMode Vflush = (PtyMode)new PtyMode(15).Init("VFLUSH", 14);

	/// <summary>Switch to a different shell layer.</summary>
	[Sharpen.JavaName("VSWTCH")] public static readonly PtyMode Vswtch = (PtyMode)new PtyMode(16).Init("VSWTCH", 15);

	/// <summary>Prints system status line (load, command, pid, etc).</summary>
	[Sharpen.JavaName("VSTATUS")] public static readonly PtyMode Vstatus = (PtyMode)new PtyMode(17).Init("VSTATUS", 16);

	/// <summary>Toggles the flushing of terminal output.</summary>
	[Sharpen.JavaName("VDISCARD")] public static readonly PtyMode Vdiscard = (PtyMode)new PtyMode(18).Init("VDISCARD", 17);

	///////////////////////////////// I-flags ////////////////////////////////
	/// <summary>
	/// The ignore parity flag. The parameter SHOULD be 0 if this flag is FALSE, and 1 if it is TRUE.
	/// </summary>
	[Sharpen.JavaName("IGNPAR")] public static readonly PtyMode Ignpar = (PtyMode)new PtyMode(30).Init("IGNPAR", 18);

	/// <summary>Mark parity and framing errors.</summary>
	[Sharpen.JavaName("PARMRK")] public static readonly PtyMode Parmrk = (PtyMode)new PtyMode(31).Init("PARMRK", 19);

	/// <summary>Enable checking of parity errors.</summary>
	[Sharpen.JavaName("INPCK")] public static readonly PtyMode Inpck = (PtyMode)new PtyMode(32).Init("INPCK", 20);

	/// <summary>Strip 8th bit off characters.</summary>
	[Sharpen.JavaName("ISTRIP")] public static readonly PtyMode Istrip = (PtyMode)new PtyMode(33).Init("ISTRIP", 21);

	/// <summary>Map NL into CR on input.</summary>
	[Sharpen.JavaName("INLCR")] public static readonly PtyMode Inlcr = (PtyMode)new PtyMode(34).Init("INLCR", 22);

	/// <summary>Ignore CR on input.</summary>
	[Sharpen.JavaName("IGNCR")] public static readonly PtyMode Igncr = (PtyMode)new PtyMode(35).Init("IGNCR", 23);

	/// <summary>Map CR to NL on input.</summary>
	[Sharpen.JavaName("ICRNL")] public static readonly PtyMode Icrnl = (PtyMode)new PtyMode(36).Init("ICRNL", 24);

	/// <summary>Translate uppercase characters to lowercase.</summary>
	[Sharpen.JavaName("IUCLC")] public static readonly PtyMode Iuclc = (PtyMode)new PtyMode(37).Init("IUCLC", 25);

	/// <summary>Enable output flow control.</summary>
	[Sharpen.JavaName("IXON")] public static readonly PtyMode Ixon = (PtyMode)new PtyMode(38).Init("IXON", 26);

	/// <summary>Any char will restart after stop.</summary>
	[Sharpen.JavaName("IXANY")] public static readonly PtyMode Ixany = (PtyMode)new PtyMode(39).Init("IXANY", 27);

	/// <summary>Enable input flow control.</summary>
	[Sharpen.JavaName("IXOFF")] public static readonly PtyMode Ixoff = (PtyMode)new PtyMode(40).Init("IXOFF", 28);

	/// <summary>Ring bell on input queue full.</summary>
	[Sharpen.JavaName("IMAXBEL")] public static readonly PtyMode Imaxbel = (PtyMode)new PtyMode(41).Init("IMAXBEL", 29);

	[Sharpen.JavaName("IUTF8")] public static readonly PtyMode Iutf8 = (PtyMode)new PtyMode(42).Init("IUTF8", 30);

	/////////////////////////////// L-flags //////////////////////////////////
	/// <summary>Enable signals INTR, QUIT, [D]SUSP.</summary>
	[Sharpen.JavaName("ISIG")] public static readonly PtyMode Isig = (PtyMode)new PtyMode(50).Init("ISIG", 31);

	/// <summary>Canonicalize input lines.</summary>
	[Sharpen.JavaName("ICANON")] public static readonly PtyMode Icanon = (PtyMode)new PtyMode(51).Init("ICANON", 32);

	/// <summary>
	/// Enable input and output of uppercase characters by preceding their lowercase equivalents with &quot;\&quot;.
	/// </summary>
	[Sharpen.JavaName("XCASE")] public static readonly PtyMode Xcase = (PtyMode)new PtyMode(52).Init("XCASE", 33);

	/// <summary>Enable echoing.</summary>
	[Sharpen.JavaName("ECHO")] public static readonly PtyMode Echo = (PtyMode)new PtyMode(53).Init("ECHO", 34);

	/// <summary>Visually erase chars.</summary>
	[Sharpen.JavaName("ECHOE")] public static readonly PtyMode Echoe = (PtyMode)new PtyMode(54).Init("ECHOE", 35);

	/// <summary>Kill character discards current line.</summary>
	[Sharpen.JavaName("ECHOK")] public static readonly PtyMode Echok = (PtyMode)new PtyMode(55).Init("ECHOK", 36);

	/// <summary>Echo NL even if ECHO is off.</summary>
	[Sharpen.JavaName("ECHONL")] public static readonly PtyMode Echonl = (PtyMode)new PtyMode(56).Init("ECHONL", 37);

	/// <summary>Don't flush after interrupt.</summary>
	[Sharpen.JavaName("NOFLSH")] public static readonly PtyMode Noflsh = (PtyMode)new PtyMode(57).Init("NOFLSH", 38);

	/// <summary>Stop background jobs from output.</summary>
	[Sharpen.JavaName("TOSTOP")] public static readonly PtyMode Tostop = (PtyMode)new PtyMode(58).Init("TOSTOP", 39);

	/// <summary>Enable extensions.</summary>
	[Sharpen.JavaName("IEXTEN")] public static readonly PtyMode Iexten = (PtyMode)new PtyMode(59).Init("IEXTEN", 40);

	/// <summary>Echo control characters as ^(Char).</summary>
	[Sharpen.JavaName("ECHOCTL")] public static readonly PtyMode Echoctl = (PtyMode)new PtyMode(60).Init("ECHOCTL", 41);

	/// <summary>Visual erase for line kill.</summary>
	[Sharpen.JavaName("ECHOKE")] public static readonly PtyMode Echoke = (PtyMode)new PtyMode(61).Init("ECHOKE", 42);

	/// <summary>Retype pending input.</summary>
	[Sharpen.JavaName("PENDIN")] public static readonly PtyMode Pendin = (PtyMode)new PtyMode(62).Init("PENDIN", 43);

	/////////////////////////// O-flags //////////////////////////////////////
	/// <summary>Enable output processing.</summary>
	[Sharpen.JavaName("OPOST")] public static readonly PtyMode Opost = (PtyMode)new PtyMode(70).Init("OPOST", 44);

	/// <summary>Convert lowercase to uppercase.</summary>
	[Sharpen.JavaName("OLCUC")] public static readonly PtyMode Olcuc = (PtyMode)new PtyMode(71).Init("OLCUC", 45);

	/// <summary>Map NL to CR-NL.</summary>
	[Sharpen.JavaName("ONLCR")] public static readonly PtyMode Onlcr = (PtyMode)new PtyMode(72).Init("ONLCR", 46);

	/// <summary>Translate carriage return to newline (output).</summary>
	[Sharpen.JavaName("OCRNL")] public static readonly PtyMode Ocrnl = (PtyMode)new PtyMode(73).Init("OCRNL", 47);

	/// <summary>Translate newline to carriage return-newline (output).</summary>
	[Sharpen.JavaName("ONOCR")] public static readonly PtyMode Onocr = (PtyMode)new PtyMode(74).Init("ONOCR", 48);

	/// <summary>Newline performs a carriage return (output).</summary>
	[Sharpen.JavaName("ONLRET")] public static readonly PtyMode Onlret = (PtyMode)new PtyMode(75).Init("ONLRET", 49);

	//////////////////////////////// C-flags /////////////////////////////////
	/// <summary>7 bit mode.</summary>
	[Sharpen.JavaName("CS7")] public static readonly PtyMode Cs7 = (PtyMode)new PtyMode(90).Init("CS7", 50);

	/// <summary>8 bit mode.</summary>
	[Sharpen.JavaName("CS8")] public static readonly PtyMode Cs8 = (PtyMode)new PtyMode(91).Init("CS8", 51);

	/// <summary>Parity enable.</summary>
	[Sharpen.JavaName("PARENB")] public static readonly PtyMode Parenb = (PtyMode)new PtyMode(92).Init("PARENB", 52);

	/// <summary>Odd parity, else even.</summary>
	[Sharpen.JavaName("PARODD")] public static readonly PtyMode Parodd = (PtyMode)new PtyMode(93).Init("PARODD", 53);

	/////////////////////////// Speed(s) /////////////////////////////////////
	/// <summary>Specifies the input baud rate in bits per second.</summary>
	[Sharpen.JavaName("TTY_OP_ISPEED")] public static readonly PtyMode TtyOpIspeed = (PtyMode)new PtyMode(128).Init("TTY_OP_ISPEED", 54);

	/// <summary>Specifies the output baud rate in bits per second.</summary>
	[Sharpen.JavaName("TTY_OP_OSPEED")] public static readonly PtyMode TtyOpOspeed = (PtyMode)new PtyMode(129).Init("TTY_OP_OSPEED", 55);

	private static readonly PtyMode[] values_ = { Vintr, Vquit, Verase, Vkill, Veof, Veol, Veol2, Vstart, Vstop, Vsusp, Vdsusp, Vreprint, Vwerase, Vlnext, Vflush, Vswtch, Vstatus, Vdiscard, Ignpar, Parmrk, Inpck, Istrip, Inlcr, Igncr, Icrnl, Iuclc, Ixon, Ixany, Ixoff, Imaxbel, Iutf8, Isig, Icanon, Xcase, Echo, Echoe, Echok, Echonl, Noflsh, Tostop, Iexten, Echoctl, Echoke, Pendin, Opost, Olcuc, Onlcr, Ocrnl, Onocr, Onlret, Cs7, Cs8, Parenb, Parodd, TtyOpIspeed, TtyOpOspeed };

	public static PtyMode[] Values() {
		return (PtyMode[])values_.Clone();
	}

	public static PtyMode ValueOf(string name) {
		return (PtyMode)Sharpen.Enum.ValueOf(typeof(PtyMode), name);
	}

	[Sharpen.JavaName("TTY_OP_END")] public const byte TtyOpEnd = 0x00;

	// objects that can be used to set {@link PtyMode}s as {@code true} or {@code false}
	[Sharpen.JavaName("FALSE_SETTING")] public static readonly int? FalseSetting = 0;

	[Sharpen.JavaName("TRUE_SETTING")] public static readonly int? TrueSetting = 1;

	/// <summary>An un-modifiable <c>Set</c> of all defined <see cref="PtyMode"/>s</summary>
	[Sharpen.JavaName("MODES")] public static readonly Set<PtyMode> Modes = Collections.UnmodifiableSet<PtyMode>(EnumSet.AllOf<PtyMode>(typeof(PtyMode)));

	[Sharpen.JavaName("COMMANDS")] public static readonly NavigableMap<int?, PtyMode> Commands = Collections.UnmodifiableNavigableMap<int?, PtyMode>(MapEntryUtils.ToSortedMap<PtyMode, int?, PtyMode>(Modes, new FunctionLambda<PtyMode, int?>((a0_) => a0_.ToInt()), Function.Identity<PtyMode>(), Comparator.NaturalOrder<int?>()));

	/// <summary>
	/// A <c>null</c>-safe <c>ToIntFunction</c> that returns the <see cref="PtyMode.ToInt"/> value and (-1) for
	/// <c>null</c>
	/// </summary>
	[Sharpen.JavaName("OPCODE_EXTRACTOR")] public static readonly ToIntFunction<PtyMode> OpcodeExtractor = new ToIntFunctionLambda<PtyMode>((op) => (op == null) ? -1 : op.ToInt());

	/// <summary>
	/// A <c>null</c>-safe <c>Comparator</c> of <see cref="PtyMode"/> values according to their <see cref="PtyMode.ToInt"/> value
	/// </summary>
	/// <seealso cref="PtyMode.OpcodeExtractor"/>
	[Sharpen.JavaName("BY_OPCODE")] public static readonly Comparator<PtyMode> ByOpcode = new ComparatorLambda<PtyMode>((o1, o2) => {
		int v1 = OpcodeExtractor.ApplyAsInt(o1);
		int v2 = OpcodeExtractor.ApplyAsInt(o2);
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
		return Commands.Get(0x00FF & b);
	}

	public static PtyMode FromName(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		foreach (PtyMode m in Modes) {
			if (name.EqualsIgnoreCase(m.Name())) {
				return m;
			}
		}
		return null;
	}

	/// <param name="options">The options to enable - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>Map</c> where all the specified <see cref="PtyMode"/>s have <see cref="PtyMode.TrueSetting"/>
	/// </returns>
	public static Map<PtyMode, int?> CreateEnabledOptions(params PtyMode[] options) {
		return CreateEnabledOptions(GenericUtils.Of<PtyMode>(options));
	}

	/// <param name="options">The options to enable - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>Map</c> where all the specified <see cref="PtyMode"/>s have <see cref="PtyMode.TrueSetting"/>
	/// </returns>
	public static Map<PtyMode, int?> CreateEnabledOptions(Collection<PtyMode> options) {
		if (GenericUtils.IsEmpty(options)) {
			return Collections.EmptyMap<PtyMode, int?>();
		}
		Map<PtyMode, int?> modes = new EnumMap<PtyMode, int?>(typeof(PtyMode));
		foreach (PtyMode m in options) {
			modes.Put(m, TrueSetting);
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
