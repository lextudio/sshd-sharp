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
namespace SshdSharp.Server;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;

/// <summary>System signals definition that the shell can receive.</summary>
public class Signal : Sharpen.Enum {
	[Sharpen.JavaName("HUP")] public static readonly Signal Hup = (Signal)new Signal(1).Init("HUP", 0);

	[Sharpen.JavaName("INT")] public static readonly Signal Int = (Signal)new Signal(2).Init("INT", 1);

	[Sharpen.JavaName("QUIT")] public static readonly Signal Quit = (Signal)new Signal(3).Init("QUIT", 2);

	[Sharpen.JavaName("ILL")] public static readonly Signal Ill = (Signal)new Signal(4).Init("ILL", 3);

	[Sharpen.JavaName("TRAP")] public static readonly Signal Trap = (Signal)new Signal(5).Init("TRAP", 4);

	[Sharpen.JavaName("IOT")] public static readonly Signal Iot = (Signal)new Signal(6).Init("IOT", 5);

	[Sharpen.JavaName("BUS")] public static readonly Signal Bus = (Signal)new Signal(7).Init("BUS", 6);

	[Sharpen.JavaName("FPE")] public static readonly Signal Fpe = (Signal)new Signal(8).Init("FPE", 7);

	[Sharpen.JavaName("KILL")] public static readonly Signal Kill = (Signal)new Signal(9).Init("KILL", 8);

	[Sharpen.JavaName("USR1")] public static readonly Signal Usr1 = (Signal)new Signal(10).Init("USR1", 9);

	[Sharpen.JavaName("SEGV")] public static readonly Signal Segv = (Signal)new Signal(11).Init("SEGV", 10);

	[Sharpen.JavaName("USR2")] public static readonly Signal Usr2 = (Signal)new Signal(12).Init("USR2", 11);

	[Sharpen.JavaName("PIPE")] public static readonly Signal Pipe = (Signal)new Signal(13).Init("PIPE", 12);

	[Sharpen.JavaName("ALRM")] public static readonly Signal Alrm = (Signal)new Signal(14).Init("ALRM", 13);

	[Sharpen.JavaName("TERM")] public static readonly Signal Term = (Signal)new Signal(15).Init("TERM", 14);

	[Sharpen.JavaName("STKFLT")] public static readonly Signal Stkflt = (Signal)new Signal(16).Init("STKFLT", 15);

	[Sharpen.JavaName("CHLD")] public static readonly Signal Chld = (Signal)new Signal(17).Init("CHLD", 16);

	[Sharpen.JavaName("CONT")] public static readonly Signal Cont = (Signal)new Signal(18).Init("CONT", 17);

	[Sharpen.JavaName("STOP")] public static readonly Signal Stop = (Signal)new Signal(19).Init("STOP", 18);

	[Sharpen.JavaName("TSTP")] public static readonly Signal Tstp = (Signal)new Signal(20).Init("TSTP", 19);

	[Sharpen.JavaName("TTIN")] public static readonly Signal Ttin = (Signal)new Signal(21).Init("TTIN", 20);

	[Sharpen.JavaName("TTOU")] public static readonly Signal Ttou = (Signal)new Signal(22).Init("TTOU", 21);

	[Sharpen.JavaName("URG")] public static readonly Signal Urg = (Signal)new Signal(23).Init("URG", 22);

	[Sharpen.JavaName("XCPU")] public static readonly Signal Xcpu = (Signal)new Signal(24).Init("XCPU", 23);

	[Sharpen.JavaName("XFSZ")] public static readonly Signal Xfsz = (Signal)new Signal(25).Init("XFSZ", 24);

	[Sharpen.JavaName("VTALRM")] public static readonly Signal Vtalrm = (Signal)new Signal(26).Init("VTALRM", 25);

	[Sharpen.JavaName("PROF")] public static readonly Signal Prof = (Signal)new Signal(27).Init("PROF", 26);

	[Sharpen.JavaName("WINCH")] public static readonly Signal Winch = (Signal)new Signal(28).Init("WINCH", 27);

	[Sharpen.JavaName("IO")] public static readonly Signal Io = (Signal)new Signal(29).Init("IO", 28);

	[Sharpen.JavaName("PWR")] public static readonly Signal Pwr = (Signal)new Signal(30).Init("PWR", 29);

	private static readonly Signal[] values_ = { Hup, Int, Quit, Ill, Trap, Iot, Bus, Fpe, Kill, Usr1, Segv, Usr2, Pipe, Alrm, Term, Stkflt, Chld, Cont, Stop, Tstp, Ttin, Ttou, Urg, Xcpu, Xfsz, Vtalrm, Prof, Winch, Io, Pwr };

	public static Signal[] Values() {
		return (Signal[])values_.Clone();
	}

	public static Signal ValueOf(string name) {
		return (Signal)Sharpen.Enum.ValueOf(typeof(Signal), name);
	}

	/// <summary>An un-modifiable <c>Set</c> of all the available <see cref="Signal"/>s</summary>
	[Sharpen.JavaName("SIGNALS")] public static readonly Set<Signal> Signals = Collections.UnmodifiableSet<Signal>(EnumSet.AllOf<Signal>(typeof(Signal)));

	/// <summary>
	/// An un-modifiable case-insensitive <c>NavigableMap</c> of the names of all available <see cref="Signal"/>s
	/// </summary>
	/// <seealso cref="Signal.Signals"/>
	[Sharpen.JavaName("NAME_LOOKUP_TABLE")] public static readonly NavigableMap<string, Signal> NameLookupTable = Collections.UnmodifiableNavigableMap<string, Signal>(MapEntryUtils.ToSortedMap<Signal, string, Signal>(Signals, new FunctionLambda<Signal, string>((a0_) => a0_.Name()), Function.Identity<Signal>(), Strings.CASE_INSENSITIVE_ORDER));

	/// <summary>
	/// An un-modifiable <c>NavigableMap</c> of the numeric values of all available <see cref="Signal"/>s
	/// </summary>
	/// <seealso cref="Signal.Signals"/>
	/// <seealso cref="Signal.Numeric"/>
	[Sharpen.JavaName("NUMERIC_LOOKUP_TABLE")] public static readonly NavigableMap<int?, Signal> NumericLookupTable = Collections.UnmodifiableNavigableMap<int?, Signal>(MapEntryUtils.ToSortedMap<Signal, int?, Signal>(Signals, new FunctionLambda<Signal, int?>((a0_) => a0_.Numeric), Function.Identity<Signal>(), Comparator.NaturalOrder<int?>()));

	private readonly int numeric;

	internal Signal(int numeric) {
		this.numeric = numeric;
	}

	/// <summary>The signal's numeric value</summary>
	/// <value>The signal's numeric value</value>
	public virtual int Numeric => numeric;

	/// <summary>Retrieves a signal value given its name</summary>
	/// <param name="name">The signal's name (case insensitive) - ignored if <c>null</c>/empty</param>
	/// <returns>The matching <see cref="Signal"/> or <c>null</c> if no match found</returns>
	public static Signal Get(string name) {
		return GenericUtils.IsEmpty(Strings.Chars(name)) ? null : NameLookupTable.Get(name);
	}

	/// <summary>Retrieves a signal value given its numeric value</summary>
	/// <param name="num">The signal's numeric value</param>
	/// <returns>The matching <see cref="Signal"/> or <c>null</c> if no match found</returns>
	/// <seealso cref="Signal.Numeric"/>
	public static Signal Get(int num) {
		return NumericLookupTable.Get(num);
	}
}
