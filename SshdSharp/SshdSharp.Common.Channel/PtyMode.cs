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

/*
 * A enum describing the tty modes according to <a href="https://tools.ietf.org/html/rfc4254#section-8">RFC 4254 -
 * section 8</a>.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PtyMode : Sharpen.Enum {
	/////////////////////////////// Chars ////////////////////////////////////
	/*
	 * Interrupt character; 255 if none. Similarly for the other characters. Not all of these characters are supported
	 * on all systems.
	 */
	public static readonly PtyMode VINTR = (PtyMode)new PtyMode(1).Init("VINTR", 0);

	/*
	 * The quit character (sends SIGQUIT signal on POSIX systems).
	 */
	public static readonly PtyMode VQUIT = (PtyMode)new PtyMode(2).Init("VQUIT", 1);

	/*
	 * Erase the character to left of the cursor.
	 */
	public static readonly PtyMode VERASE = (PtyMode)new PtyMode(3).Init("VERASE", 2);

	/*
	 * Kill the current input line.
	 */
	public static readonly PtyMode VKILL = (PtyMode)new PtyMode(4).Init("VKILL", 3);

	/*
	 * End-of-file character (sends EOF from the terminal).
	 */
	public static readonly PtyMode VEOF = (PtyMode)new PtyMode(5).Init("VEOF", 4);

	/*
	 * End-of-line character in addition to carriage return and/or line-feed.
	 */
	public static readonly PtyMode VEOL = (PtyMode)new PtyMode(6).Init("VEOL", 5);

	/*
	 * Additional end-of-line character.
	 */
	public static readonly PtyMode VEOL2 = (PtyMode)new PtyMode(7).Init("VEOL2", 6);

	/*
	 * Continues paused output (normally control-Q).
	 */
	public static readonly PtyMode VSTART = (PtyMode)new PtyMode(8).Init("VSTART", 7);

	/*
	 * Pauses output (normally control-S).
	 */
	public static readonly PtyMode VSTOP = (PtyMode)new PtyMode(9).Init("VSTOP", 8);

	/*
	 * Suspends the current program.
	 */
	public static readonly PtyMode VSUSP = (PtyMode)new PtyMode(10).Init("VSUSP", 9);

	/*
	 * Another suspend character.
	 */
	public static readonly PtyMode VDSUSP = (PtyMode)new PtyMode(11).Init("VDSUSP", 10);

	/*
	 * Reprints the current input line.
	 */
	public static readonly PtyMode VREPRINT = (PtyMode)new PtyMode(12).Init("VREPRINT", 11);

	/*
	 * Erases a word left of cursor.
	 */
	public static readonly PtyMode VWERASE = (PtyMode)new PtyMode(13).Init("VWERASE", 12);

	/*
	 * Enter the next character typed literally, even if it is a special character
	 */
	public static readonly PtyMode VLNEXT = (PtyMode)new PtyMode(14).Init("VLNEXT", 13);

	/*
	 * Character to flush output.
	 */
	public static readonly PtyMode VFLUSH = (PtyMode)new PtyMode(15).Init("VFLUSH", 14);

	/*
	 * Switch to a different shell layer.
	 */
	public static readonly PtyMode VSWTCH = (PtyMode)new PtyMode(16).Init("VSWTCH", 15);

	/*
	 * Prints system status line (load, command, pid, etc).
	 */
	public static readonly PtyMode VSTATUS = (PtyMode)new PtyMode(17).Init("VSTATUS", 16);

	/*
	 * Toggles the flushing of terminal output.
	 */
	public static readonly PtyMode VDISCARD = (PtyMode)new PtyMode(18).Init("VDISCARD", 17);

	///////////////////////////////// I-flags ////////////////////////////////
	/*
	 * The ignore parity flag. The parameter SHOULD be 0 if this flag is FALSE, and 1 if it is TRUE.
	 */
	public static readonly PtyMode IGNPAR = (PtyMode)new PtyMode(30).Init("IGNPAR", 18);

	/*
	 * Mark parity and framing errors.
	 */
	public static readonly PtyMode PARMRK = (PtyMode)new PtyMode(31).Init("PARMRK", 19);

	/*
	 * Enable checking of parity errors.
	 */
	public static readonly PtyMode INPCK = (PtyMode)new PtyMode(32).Init("INPCK", 20);

	/*
	 * Strip 8th bit off characters.
	 */
	public static readonly PtyMode ISTRIP = (PtyMode)new PtyMode(33).Init("ISTRIP", 21);

	/*
	 * Map NL into CR on input.
	 */
	public static readonly PtyMode INLCR = (PtyMode)new PtyMode(34).Init("INLCR", 22);

	/*
	 * Ignore CR on input.
	 */
	public static readonly PtyMode IGNCR = (PtyMode)new PtyMode(35).Init("IGNCR", 23);

	/*
	 * Map CR to NL on input.
	 */
	public static readonly PtyMode ICRNL = (PtyMode)new PtyMode(36).Init("ICRNL", 24);

	/*
	 * Translate uppercase characters to lowercase.
	 */
	public static readonly PtyMode IUCLC = (PtyMode)new PtyMode(37).Init("IUCLC", 25);

	/*
	 * Enable output flow control.
	 */
	public static readonly PtyMode IXON = (PtyMode)new PtyMode(38).Init("IXON", 26);

	/*
	 * Any char will restart after stop.
	 */
	public static readonly PtyMode IXANY = (PtyMode)new PtyMode(39).Init("IXANY", 27);

	/*
	 * Enable input flow control.
	 */
	public static readonly PtyMode IXOFF = (PtyMode)new PtyMode(40).Init("IXOFF", 28);

	/*
	 * Ring bell on input queue full.
	 */
	public static readonly PtyMode IMAXBEL = (PtyMode)new PtyMode(41).Init("IMAXBEL", 29);

	/*
	 * @see <A HREF="https://tools.ietf.org/html/rfc8160">IUTF8 Terminal Mode in Secure Shell</A>
	 */
	public static readonly PtyMode IUTF8 = (PtyMode)new PtyMode(42).Init("IUTF8", 30);

	/////////////////////////////// L-flags //////////////////////////////////
	/*
	 * Enable signals INTR, QUIT, [D]SUSP.
	 */
	public static readonly PtyMode ISIG = (PtyMode)new PtyMode(50).Init("ISIG", 31);

	/*
	 * Canonicalize input lines.
	 */
	public static readonly PtyMode ICANON = (PtyMode)new PtyMode(51).Init("ICANON", 32);

	/*
	 * Enable input and output of uppercase characters by preceding their lowercase equivalents with &quot;\&quot;.
	 */
	public static readonly PtyMode XCASE = (PtyMode)new PtyMode(52).Init("XCASE", 33);

	/*
	 * Enable echoing.
	 */
	public static readonly PtyMode ECHO = (PtyMode)new PtyMode(53).Init("ECHO", 34);

	/*
	 * Visually erase chars.
	 */
	public static readonly PtyMode ECHOE = (PtyMode)new PtyMode(54).Init("ECHOE", 35);

	/*
	 * Kill character discards current line.
	 */
	public static readonly PtyMode ECHOK = (PtyMode)new PtyMode(55).Init("ECHOK", 36);

	/*
	 * Echo NL even if ECHO is off.
	 */
	public static readonly PtyMode ECHONL = (PtyMode)new PtyMode(56).Init("ECHONL", 37);

	/*
	 * Don't flush after interrupt.
	 */
	public static readonly PtyMode NOFLSH = (PtyMode)new PtyMode(57).Init("NOFLSH", 38);

	/*
	 * Stop background jobs from output.
	 */
	public static readonly PtyMode TOSTOP = (PtyMode)new PtyMode(58).Init("TOSTOP", 39);

	/*
	 * Enable extensions.
	 */
	public static readonly PtyMode IEXTEN = (PtyMode)new PtyMode(59).Init("IEXTEN", 40);

	/*
	 * Echo control characters as ^(Char).
	 */
	public static readonly PtyMode ECHOCTL = (PtyMode)new PtyMode(60).Init("ECHOCTL", 41);

	/*
	 * Visual erase for line kill.
	 */
	public static readonly PtyMode ECHOKE = (PtyMode)new PtyMode(61).Init("ECHOKE", 42);

	/*
	 * Retype pending input.
	 */
	public static readonly PtyMode PENDIN = (PtyMode)new PtyMode(62).Init("PENDIN", 43);

	/////////////////////////// O-flags //////////////////////////////////////
	/*
	 * Enable output processing.
	 */
	public static readonly PtyMode OPOST = (PtyMode)new PtyMode(70).Init("OPOST", 44);

	/*
	 * Convert lowercase to uppercase.
	 */
	public static readonly PtyMode OLCUC = (PtyMode)new PtyMode(71).Init("OLCUC", 45);

	/*
	 * Map NL to CR-NL.
	 */
	public static readonly PtyMode ONLCR = (PtyMode)new PtyMode(72).Init("ONLCR", 46);

	/*
	 * Translate carriage return to newline (output).
	 */
	public static readonly PtyMode OCRNL = (PtyMode)new PtyMode(73).Init("OCRNL", 47);

	/*
	 * Translate newline to carriage return-newline (output).
	 */
	public static readonly PtyMode ONOCR = (PtyMode)new PtyMode(74).Init("ONOCR", 48);

	/*
	 * Newline performs a carriage return (output).
	 */
	public static readonly PtyMode ONLRET = (PtyMode)new PtyMode(75).Init("ONLRET", 49);

	//////////////////////////////// C-flags /////////////////////////////////
	/*
	 * 7 bit mode.
	 */
	public static readonly PtyMode CS7 = (PtyMode)new PtyMode(90).Init("CS7", 50);

	/*
	 * 8 bit mode.
	 */
	public static readonly PtyMode CS8 = (PtyMode)new PtyMode(91).Init("CS8", 51);

	/*
	 * Parity enable.
	 */
	public static readonly PtyMode PARENB = (PtyMode)new PtyMode(92).Init("PARENB", 52);

	/*
	 * Odd parity, else even.
	 */
	public static readonly PtyMode PARODD = (PtyMode)new PtyMode(93).Init("PARODD", 53);

	/////////////////////////// Speed(s) /////////////////////////////////////
	/*
	 * Specifies the input baud rate in bits per second.
	 */
	public static readonly PtyMode TTY_OP_ISPEED = (PtyMode)new PtyMode(128).Init("TTY_OP_ISPEED", 54);

	/*
	 * Specifies the output baud rate in bits per second.
	 */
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

	/*
	 * An un-modifiable {@link Set} of all defined {@link PtyMode}s
	 */
	public static readonly Set<PtyMode> MODES = Collections.UnmodifiableSet<PtyMode>(EnumSet.AllOf<PtyMode>(typeof(PtyMode)));

	public static readonly NavigableMap<int?, PtyMode> COMMANDS = Collections.UnmodifiableNavigableMap<int?, PtyMode>(MapEntryUtils.ToSortedMap<PtyMode, int?, PtyMode>(MODES, new FunctionLambda<PtyMode, int?>((a0_) => a0_.ToInt()), Function.Identity<PtyMode>(), Comparator.NaturalOrder<int?>()));

	/*
	 * A {@code null}-safe {@link ToIntFunction} that returns the {@link PtyMode#toInt()} value and (-1) for
	 * {@code null}
	 */
	public static readonly ToIntFunction<PtyMode> OPCODE_EXTRACTOR = new ToIntFunctionLambda<PtyMode>((op) => (op == null) ? -1 : op.ToInt());

	/*
	 * A {@code null}-safe {@link Comparator} of {@link PtyMode} values according to their {@link PtyMode#toInt()} value
	 *
	 * @see #OPCODE_EXTRACTOR
	 */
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

	/*
	 * @param  b The numeric value of the option
	 * @return   The matching {@link PtyMode} or {@code null} if no match found
	 * @see      #toInt()
	 */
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

	/*
	 * @param  options The options to enable - ignored if {@code null}/empty
	 * @return         A {@link Map} where all the specified {@link PtyMode}s have {@link #TRUE_SETTING}
	 */
	public static Map<PtyMode, int?> CreateEnabledOptions(params PtyMode[] options) {
		return CreateEnabledOptions(GenericUtils.Of<PtyMode>(options));
	}

	/*
	 * @param  options The options to enable - ignored if {@code null}/empty
	 * @return         A {@link Map} where all the specified {@link PtyMode}s have {@link #TRUE_SETTING}
	 */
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

	/*
	 * @param  modes   The PTY settings - ignored if {@code null}/empty
	 * @param  options The options that should be enabled
	 * @return         A {@link Set} of all the {@link PtyMode}s that appeared in the settings and were enabled
	 * @see            #getBooleanSettingValue(Map, PtyMode)
	 */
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

	/*
	 * @param  modes The current modes {@link Map}-ing
	 * @param  m     The required {@link PtyMode}
	 * @return       {@code true} if <U>all</U> of these conditions hold:</BR>
	 *               <UL>
	 *               <LI>Modes map is not {@code null}/empty</LI>
	 *               <LI>Required mode setting is not {@code null}</LI>
	 *               <LI>The setting has a mapped value</LI>
	 *               <LI>The mapped value is a {@link Number}</LI>
	 *               <LI>The {@link Number#intValue()} is non-zero</LI>
	 *               </UL>
	 * @see          #getBooleanSettingValue(Object)
	 */
	public static bool GetBooleanSettingValue(Map<PtyMode, int?> modes, PtyMode m) {
		if ((m == null) || MapEntryUtils.IsEmpty(modes)) {
			return false;
		}
		else {
			return GetBooleanSettingValue(modes.Get(m));
		}
	}

	/*
	 * @param  modes        The {@link Map} of {@link PtyMode}s resolved by the &quot;pty-req&quot; message.
	 * @param  enablers     A {@link Collection} of enabler settings to be consulted
	 * @param  defaultValue The default value to be used if no definite setting could be deduced
	 * @return              {@code true} if the CR mode is enabled:</BR>
	 *                      <UL>
	 *                      <LI>If<tt>modes</tt> or <tt>enablers</tt> are {@code null}/empty then <tt>defaultValue</tt>
	 *                      is used</LI>
	 *
	 *                      <LI>If <U>any</U> of the <tt>enablers</tt> modes are enabled then the CR mode is enabled.
	 *                      </LI>
	 *
	 *                      <LI>If <U>none</U> of the <tt>enablers</tt> modes were specified then use
	 *                      <tt>defaultValue</tt></LI>
	 *
	 *                      <LI>Otherwise (i.e., at least one or more of the <tt>enablers</tt> modes were specified, but
	 *                      <U>all</U> of them said {@code no}) then {@code false}.</LI>
	 *                      </UL>
	 */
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

	/*
	 * @param  v The value to be tested
	 * @return   {@code true} if <U>all</U> of these conditions hold:</BR>
	 *           <UL>
	 *           <LI>The mapped value is a {@link Number}</LI>
	 *           <LI>The {@link Number#intValue()} is non-zero</LI>
	 *           </UL>
	 * @see      #getBooleanSettingValue(int)
	 */
	public static bool GetBooleanSettingValue(object v) {
		return (v is object) && GetBooleanSettingValue(Number.IntValue(((object)v)));
	}

	/*
	 * @param  v The setting value
	 * @return   {@code true} if value is non-zero
	 */
	public static bool GetBooleanSettingValue(int v) {
		return v != 0;
	}

	/*
	 * @param  m The {@link PtyMode}
	 * @return   {@code true} if not {@code null} and one of the settings that refers to a character value - name
	 *           usually starts with {@code Vxxx}
	 */
	public static bool IsCharSetting(PtyMode m) {
		if (m == null) {
			return false;
		}
		string name = m.Name();
		char ch = name[0];
		return (ch == 'v') || (ch == 'V');
	}
}
