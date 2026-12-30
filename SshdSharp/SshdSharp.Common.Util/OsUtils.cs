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
namespace SshdSharp.Common.Util;

using Sharpen;

/*
 * Operating system dependent utility methods.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class OsUtils {
	/*
	 * Property that can be used to override the reported value from {@link #getCurrentUser()}. If not set then
	 * "user.name" system property is used.
	 */
	public const string CURRENT_USER_OVERRIDE_PROP = "org.apache.sshd.currentUser";

	/*
	 * Property that can be used to override the reported value from {@link #getJavaVersion()}. If not set then
	 * "java.version" system property is used.
	 */
	public const string JAVA_VERSION_OVERRIDE_PROP = "org.apache.sshd.javaVersion";

	/*
	 * Property that can be used to override the reported value from {@link #isWin32()}. If not set then "os.name"
	 * system property is used.
	 */
	public const string OS_TYPE_OVERRIDE_PROP = "org.apache.sshd.osType";

	/*
	 * Property that can be used to override the reported value from {@link #isAndroid()}. If not set then
	 * {@link #ANDROID_DETECTION_PROPERTIES} are used to determine its value. Otherwise, it must contain the string
	 * "android" (case-insensitive).
	 *
	 * @see #ANDROID_PROPERTY_VALUE_MATCHER
	 */
	public const string ANDROID_MODE_OVERRIDE_PROP = "org.apache.sshd.androidMode";

	/*
	 * Property that can be used to override the reported value from {@link #isDalvikMachine()}. If not set then
	 * {@link #DALVIK_DETECTION_PROPERTIES} are used to determine its value. Otherwise, it must contain the string
	 * "dalvik" (case-insensitive).
	 */
	public const string DALVIK_MACHINE_OVERRIDE_PROP = "org.apache.sshd.dalvikMachine";

	public const string WINDOWS_SHELL_COMMAND_NAME = "cmd.exe";

	public const string LINUX_SHELL_COMMAND_NAME = "/bin/sh";

	public const string ROOT_USER = "root";

	public static readonly List<string> LINUX_COMMAND = Collections.UnmodifiableList<string>(Arrays.AsList<string>(LINUX_SHELL_COMMAND_NAME, "-i", "-l"));

	public static readonly List<string> WINDOWS_COMMAND = Collections.SingletonList<string>(WINDOWS_SHELL_COMMAND_NAME);

	/*
	 * System properties consulted in order to detect {@link #isAndroid() Android O/S}.
	 *
	 * @see <A HREF="https://developer.android.com/reference/java/lang/System#getProperties()">Android Developer</A>
	 */
	public static readonly List<string> ANDROID_DETECTION_PROPERTIES = Collections.UnmodifiableList<string>(Arrays.AsList<string>("java.vendor", "java.specification.vendor", "java.vm.vendor", "java.vm.specification.vendor"));

	public static readonly Predicate<string> ANDROID_PROPERTY_VALUE_MATCHER = new PredicateLambda<string>((v) => GenericUtils.TrimToEmpty(v).ToLowerCase().Contains("android"));

	/*
	 * System properties consulted in order to detect {@link #isDalvikMachine() Dalvik machine}.
	 *
	 * @see <A HREF="https://developer.android.com/reference/java/lang/System#getProperties()">Android Developer</A>
	 */
	public static readonly List<string> DALVIK_DETECTION_PROPERTIES = Collections.UnmodifiableList<string>(Arrays.AsList<string>("java.specification.name", "java.vm.name", "java.vm.specification.name"));

	public static readonly Predicate<string> DALVIK_PROPERTY_VALUE_MATCHER = new PredicateLambda<string>((v) => GenericUtils.TrimToEmpty(v).ToLowerCase().Contains("dalvik"));

	private static readonly AtomicReference<string> CURRENT_USER_HOLDER = new AtomicReference<string>(null);

	private static readonly AtomicReference<VersionInfo> JAVA_VERSION_HOLDER = new AtomicReference<VersionInfo>(null);

	private static readonly AtomicReference<string> OS_TYPE_HOLDER = new AtomicReference<string>(null);

	private static readonly AtomicReference<bool?> ANDROID_HOLDER = new AtomicReference<bool?>(null);

	private static readonly AtomicReference<bool?> DALVIK_HOLDER = new AtomicReference<bool?>(null);

	private static readonly AtomicReference<Supplier<Path>> CWD_PROVIDER_HOLDER = new AtomicReference<Supplier<Path>>();

	private OsUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * @return {@code true} if currently running on Android. <U>Note:</U> {@link #isUNIX()} is also probably
	 *         {@code true} as well, so special care must be taken in code that consults these values
	 * @see    #ANDROID_DETECTION_PROPERTIES
	 * @see    #ANDROID_MODE_OVERRIDE_PROP
	 * @see    #ANDROID_PROPERTY_VALUE_MATCHER
	 */
	public static bool IsAndroid() {
		return ResolveAndroidSettingFlag(ANDROID_HOLDER, ANDROID_MODE_OVERRIDE_PROP, ANDROID_DETECTION_PROPERTIES, ANDROID_PROPERTY_VALUE_MATCHER);
	}

	/*
	 * Override the value returned by {@link #isAndroid()} programmatically
	 *
	 * @param value Value to set if {@code null} then value is auto-detected
	 */
	public static void SetAndroid(bool? value) {
		lock (ANDROID_HOLDER) {
			ANDROID_HOLDER.Set(value);
		}
	}

	/*
	 * @return {@code true} if currently running on a Dalvik machine. <U>Note:</U> {@link #isUNIX()} and/or
	 *         {@link #isAndroid()} are also probably {@code true} as well, so special care must be taken in code that
	 *         consults these values
	 * @see    #DALVIK_DETECTION_PROPERTIES
	 * @see    #DALVIK_MACHINE_OVERRIDE_PROP
	 * @see    #DALVIK_PROPERTY_VALUE_MATCHER
	 */
	public static bool IsDalvikMachine() {
		return ResolveAndroidSettingFlag(DALVIK_HOLDER, DALVIK_MACHINE_OVERRIDE_PROP, DALVIK_DETECTION_PROPERTIES, DALVIK_PROPERTY_VALUE_MATCHER);
	}

	/*
	 * Override the value returned by {@link #isDalvikMachine()} programmatically
	 *
	 * @param value Value to set if {@code null} then value is auto-detected
	 */
	public static void SetDalvikMachine(bool? value) {
		lock (DALVIK_HOLDER) {
			DALVIK_HOLDER.Set(value);
		}
	}

	/*
	 * @return true if the host is a UNIX system (and not Windows). <U>Note:</U> this does <B>not</B> preclude
	 *         {@link #isAndroid()} or {@link #isDalvikMachine()} from being {@code true} as well.
	 */
	public static bool IsUNIX() {
		return !IsWin32() && !IsOSX();
	}

	/*
	 * @return true if the host is a OSX (and not Windows or Unix).
	 */
	public static bool IsOSX() {
		return GetOS().Contains("mac");
	}

	/*
	 * @return true if the host is Windows (and not UNIX).
	 * @see    #OS_TYPE_OVERRIDE_PROP
	 * @see    #setOS(String)
	 */
	public static bool IsWin32() {
		return GetOS().Contains("windows");
	}

	/*
	 * Can be used to enforce Win32 or Linux report from {@link #isWin32()}, {@link #isOSX()} or {@link #isUNIX()}
	 *
	 * @param os The value to set - if {@code null} then O/S type is auto-detected
	 * @see      #isWin32()
	 * @see      #isOSX()
	 * @see      #isUNIX()
	 */
	public static void SetOS(string os) {
		lock (OS_TYPE_HOLDER) {
			OS_TYPE_HOLDER.Set(os);
		}
	}

	private static bool ResolveAndroidSettingFlag(AtomicReference<bool?> flagHolder, string overrideProp, Collection<string> detectionProps, Predicate<string> detector) {
		lock (flagHolder) {
			bool? value = flagHolder.Get();
			if (value != null) {
				return value.BooleanValue();
			}
			string propValue = JavaSystem.GetProperty(overrideProp);
			if (detector.Test(propValue)) {
				flagHolder.Set(Boolean.TRUE);
				return true;
			}
			foreach (string p in detectionProps) {
				string detectionPropValue = JavaSystem.GetProperty(p);
				if (detector.Test(detectionPropValue)) {
					flagHolder.Set(Boolean.TRUE);
					return true;
				}
			}
			flagHolder.Set(Boolean.FALSE);
		}
		return false;
	}

	/*
	 * @return The resolved O/S type string if not already set (lowercase)
	 */
	private static string GetOS() {
		string typeValue;
		lock (OS_TYPE_HOLDER) {
			typeValue = OS_TYPE_HOLDER.Get();
			if (typeValue != null) {
				// is it the 1st time
				return typeValue;
			}
			string value = JavaSystem.GetProperty(OS_TYPE_OVERRIDE_PROP, JavaSystem.GetProperty("os.name"));
			typeValue = GenericUtils.TrimToEmpty(value).ToLowerCase();
			OS_TYPE_HOLDER.Set(typeValue);
		}
		return typeValue;
	}

	public static string ResolveDefaultInteractiveShellCommand() {
		return ResolveDefaultInteractiveShellCommand(IsWin32());
	}

	public static string ResolveDefaultInteractiveShellCommand(bool winOS) {
		return winOS ? WINDOWS_SHELL_COMMAND_NAME : LINUX_SHELL_COMMAND_NAME + " -i -l";
	}

	public static List<string> ResolveDefaultInteractiveCommandElements() {
		return ResolveDefaultInteractiveCommandElements(IsWin32());
	}

	public static List<string> ResolveDefaultInteractiveCommandElements(bool winOS) {
		if (winOS) {
			return WINDOWS_COMMAND;
		}
		else {
			return LINUX_COMMAND;
		}
	}

	/*
	 * @return The (C)urrent (W)orking (D)irectory {@link Path} - {@code null} if cannot resolve it. Resolution occurs
	 *         as follows:
	 *         <UL>
	 *         <LI>Consult any currently registered {@link #setCurrentWorkingDirectoryResolver(Supplier) resolver}.</LI>
	 *
	 *         <LI>If no resolver registered, then &quot;user.dir&quot; system property is consulted.</LI>
	 *         </UL>
	 * @see    #setCurrentWorkingDirectoryResolver(Supplier)
	 */
	public static Path GetCurrentWorkingDirectory() {
		Supplier<Path> cwdProvider;
		lock (CWD_PROVIDER_HOLDER) {
			cwdProvider = CWD_PROVIDER_HOLDER.Get();
		}
		if (cwdProvider != null) {
			return cwdProvider.Get();
		}
		string cwdLocal = JavaSystem.GetProperty("user.dir");
		return GenericUtils.IsBlank(Strings.Chars(cwdLocal)) ? null : Paths.Get(cwdLocal);
	}

	/*
	 * Allows the user to &quot;plug-in&quot; a resolver for the {@link #getCurrentWorkingDirectory()} method
	 *
	 * @param cwdProvider The {@link Supplier} of the (C)urrent (W)orking (D)irectory {@link Path} - if {@code null}
	 *                    then &quot;user.dir&quot; system property is consulted
	 */
	public static void SetCurrentWorkingDirectoryResolver(Supplier<Path> cwdProvider) {
		lock (CWD_PROVIDER_HOLDER) {
			CWD_PROVIDER_HOLDER.Set(cwdProvider);
		}
	}

	/*
	 * Get current user name
	 *
	 * @return Current user
	 * @see    #CURRENT_USER_OVERRIDE_PROP
	 */
	public static string GetCurrentUser() {
		string username;
		lock (CURRENT_USER_HOLDER) {
			username = CURRENT_USER_HOLDER.Get();
			if (username != null) {
				// have we already resolved it ?
				return username;
			}
			username = GetCanonicalUser(JavaSystem.GetProperty(CURRENT_USER_OVERRIDE_PROP, JavaSystem.GetProperty("user.name")));
			ValidateUtils.HasContent(username, "No username available");
			CURRENT_USER_HOLDER.Set(username);
		}
		return username;
	}

	/*
	 * Remove {@code Windows} domain and/or group prefix as well as "(User)" suffix
	 *
	 * @param  user The original username - ignored if {@code null}/empty
	 * @return      The canonical user - unchanged if {@code Unix} O/S
	 */
	public static string GetCanonicalUser(string user) {
		if (GenericUtils.IsEmpty(Strings.Chars(user))) {
			return user;
		}
		// Windows owner sometime has the domain and/or group prepended to it
		if (IsWin32()) {
			int pos = user.LastIndexOfOrdinal('\\');
			if (pos > 0) {
				user = user.Substring(pos + 1);
			}
			pos = user.IndexOfOrdinal(' ');
			if (pos > 0) {
				user = user.SubstringTo(0, pos).TrimAscii();
			}
		}
		return user;
	}

	/*
	 * Attempts to resolve canonical group name for {@code Windows}
	 *
	 * @param  group The original group name - used if not {@code null}/empty
	 * @param  user  The owner name - sometimes it contains a group name
	 * @return       The canonical group name
	 */
	public static string ResolveCanonicalGroup(string group, string user) {
		if (IsUNIX()) {
			return group;
		}
		// we reach this code only for Windows
		if (GenericUtils.IsEmpty(Strings.Chars(group))) {
			int pos = GenericUtils.IsEmpty(Strings.Chars(user)) ? -1 : user.LastIndexOfOrdinal('\\');
			return (pos > 0) ? user.SubstringTo(0, pos) : group;
		}
		int pos_1 = group.IndexOfOrdinal(' ');
		return (pos_1 < 0) ? group : group.SubstringTo(0, pos_1).TrimAscii();
	}

	/*
	 * Can be used to programmatically set the username reported by {@link #getCurrentUser()}
	 *
	 * @param username The username to set - if {@code null} then {@link #CURRENT_USER_OVERRIDE_PROP} will be consulted
	 */
	public static void SetCurrentUser(string username) {
		lock (CURRENT_USER_HOLDER) {
			CURRENT_USER_HOLDER.Set(username);
		}
	}

	/*
	 * Resolves the reported Java version by consulting {@link #JAVA_VERSION_OVERRIDE_PROP}. If not set, then
	 * &quot;java.version&quot; property is used
	 *
	 * @return The resolved {@link VersionInfo} - never {@code null}
	 * @see    #setJavaVersion(VersionInfo)
	 */
	public static VersionInfo GetJavaVersion() {
		VersionInfo version;
		lock (JAVA_VERSION_HOLDER) {
			version = JAVA_VERSION_HOLDER.Get();
			if (version != null) {
				// first time ?
				return version;
			}
			string value = JavaSystem.GetProperty(JAVA_VERSION_OVERRIDE_PROP, JavaSystem.GetProperty("java.version"));
			// e.g.: 1.7.5_30
			value = ValidateUtils.CheckNotNullAndNotEmpty(value, "No configured Java version value").Replace('_', '.');
			// clean up any non-digits - in case something like 1.6.8_25-b323
			for (int index = 0; index < value.Length; index++) {
				char ch = value[index];
				if ((ch == '.') || ((ch >= '0') && (ch <= '9'))) {
					continue;
				}
				value = value.SubstringTo(0, index);
				break;
			}
			version = ValidateUtils.CheckNotNull<VersionInfo>(VersionInfo.Parse(value), "No version parsed for %s", value);
			JAVA_VERSION_HOLDER.Set(version);
		}
		return version;
	}

	/*
	 * Set programmatically the reported Java version
	 *
	 * @param version The version - if {@code null} then it will be automatically resolved
	 */
	public static void SetJavaVersion(VersionInfo version) {
		lock (JAVA_VERSION_HOLDER) {
			JAVA_VERSION_HOLDER.Set(version);
		}
	}

	/*
	 * @param  path The original path
	 * @return      A path that can be compared with another one where case sensitivity of the underlying O/S has been
	 *              taken into account - never {@code null}
	 */
	public static string GetComparablePath(string path) {
		string p = (path == null) ? "" : path;
		return IsWin32() ? p.ToLowerCase() : p;
	}
}
