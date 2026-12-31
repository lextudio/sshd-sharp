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
	public static readonly Signal HUP = (Signal)new Signal(1).Init("HUP", 0);

	public static readonly Signal INT = (Signal)new Signal(2).Init("INT", 1);

	public static readonly Signal QUIT = (Signal)new Signal(3).Init("QUIT", 2);

	public static readonly Signal ILL = (Signal)new Signal(4).Init("ILL", 3);

	public static readonly Signal TRAP = (Signal)new Signal(5).Init("TRAP", 4);

	public static readonly Signal IOT = (Signal)new Signal(6).Init("IOT", 5);

	public static readonly Signal BUS = (Signal)new Signal(7).Init("BUS", 6);

	public static readonly Signal FPE = (Signal)new Signal(8).Init("FPE", 7);

	public static readonly Signal KILL = (Signal)new Signal(9).Init("KILL", 8);

	public static readonly Signal USR1 = (Signal)new Signal(10).Init("USR1", 9);

	public static readonly Signal SEGV = (Signal)new Signal(11).Init("SEGV", 10);

	public static readonly Signal USR2 = (Signal)new Signal(12).Init("USR2", 11);

	public static readonly Signal PIPE = (Signal)new Signal(13).Init("PIPE", 12);

	public static readonly Signal ALRM = (Signal)new Signal(14).Init("ALRM", 13);

	public static readonly Signal TERM = (Signal)new Signal(15).Init("TERM", 14);

	public static readonly Signal STKFLT = (Signal)new Signal(16).Init("STKFLT", 15);

	public static readonly Signal CHLD = (Signal)new Signal(17).Init("CHLD", 16);

	public static readonly Signal CONT = (Signal)new Signal(18).Init("CONT", 17);

	public static readonly Signal STOP = (Signal)new Signal(19).Init("STOP", 18);

	public static readonly Signal TSTP = (Signal)new Signal(20).Init("TSTP", 19);

	public static readonly Signal TTIN = (Signal)new Signal(21).Init("TTIN", 20);

	public static readonly Signal TTOU = (Signal)new Signal(22).Init("TTOU", 21);

	public static readonly Signal URG = (Signal)new Signal(23).Init("URG", 22);

	public static readonly Signal XCPU = (Signal)new Signal(24).Init("XCPU", 23);

	public static readonly Signal XFSZ = (Signal)new Signal(25).Init("XFSZ", 24);

	public static readonly Signal VTALRM = (Signal)new Signal(26).Init("VTALRM", 25);

	public static readonly Signal PROF = (Signal)new Signal(27).Init("PROF", 26);

	public static readonly Signal WINCH = (Signal)new Signal(28).Init("WINCH", 27);

	public static readonly Signal IO = (Signal)new Signal(29).Init("IO", 28);

	public static readonly Signal PWR = (Signal)new Signal(30).Init("PWR", 29);

	private static readonly Signal[] values_ = { HUP, INT, QUIT, ILL, TRAP, IOT, BUS, FPE, KILL, USR1, SEGV, USR2, PIPE, ALRM, TERM, STKFLT, CHLD, CONT, STOP, TSTP, TTIN, TTOU, URG, XCPU, XFSZ, VTALRM, PROF, WINCH, IO, PWR };

	public static Signal[] Values() {
		return (Signal[])values_.Clone();
	}

	public static Signal ValueOf(string name) {
		return (Signal)Sharpen.Enum.ValueOf(typeof(Signal), name);
	}

	/// <summary>An un-modifiable <c>Set</c> of all the available <see cref="Signal"/>s</summary>
	public static readonly Set<Signal> SIGNALS = Collections.UnmodifiableSet<Signal>(EnumSet.AllOf<Signal>(typeof(Signal)));

	/// <summary>
	/// An un-modifiable case-insensitive <c>NavigableMap</c> of the names of all available <see cref="Signal"/>s
	/// </summary>
	/// <seealso cref="Signal.SIGNALS"/>
	public static readonly NavigableMap<string, Signal> NAME_LOOKUP_TABLE = Collections.UnmodifiableNavigableMap<string, Signal>(MapEntryUtils.ToSortedMap<Signal, string, Signal>(SIGNALS, new FunctionLambda<Signal, string>((a0_) => a0_.Name()), Function.Identity<Signal>(), Strings.CASE_INSENSITIVE_ORDER));

	/// <summary>
	/// An un-modifiable <c>NavigableMap</c> of the numeric values of all available <see cref="Signal"/>s
	/// </summary>
	/// <seealso cref="Signal.SIGNALS"/>
	/// <seealso cref="Signal.Numeric"/>
	public static readonly NavigableMap<int?, Signal> NUMERIC_LOOKUP_TABLE = Collections.UnmodifiableNavigableMap<int?, Signal>(MapEntryUtils.ToSortedMap<Signal, int?, Signal>(SIGNALS, new FunctionLambda<Signal, int?>((a0_) => a0_.Numeric), Function.Identity<Signal>(), Comparator.NaturalOrder<int?>()));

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
		return GenericUtils.IsEmpty(Strings.Chars(name)) ? null : NAME_LOOKUP_TABLE.Get(name);
	}

	/// <summary>Retrieves a signal value given its numeric value</summary>
	/// <param name="num">The signal's numeric value</param>
	/// <returns>The matching <see cref="Signal"/> or <c>null</c> if no match found</returns>
	/// <seealso cref="Signal.Numeric"/>
	public static Signal Get(int num) {
		return NUMERIC_LOOKUP_TABLE.Get(num);
	}
}
