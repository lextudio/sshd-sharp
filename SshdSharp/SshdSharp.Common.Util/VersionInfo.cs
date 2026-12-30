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
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class VersionInfo : Comparable<VersionInfo> {
	private readonly int majorVersion;

	private readonly int minorVersion;

	private readonly int release;

	private readonly int buildNumber;

	public VersionInfo(int major, int minor) : this(major, minor, 0, 0) {
	}

	public VersionInfo(int major, int minor, int release, int build) {
		this.majorVersion = major;
		this.minorVersion = minor;
		this.release = release;
		this.buildNumber = build;
	}

	public int GetMajorVersion() {
		return majorVersion;
	}

	public int GetMinorVersion() {
		return minorVersion;
	}

	public int GetRelease() {
		return release;
	}

	public int GetBuildNumber() {
		return buildNumber;
	}

	public override int GetHashCode() {
		return NumberUtils.HashCode(GetMajorVersion(), GetMinorVersion(), GetRelease(), GetBuildNumber());
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		return CompareTo((VersionInfo)obj) == 0;
	}

	public virtual int CompareTo(VersionInfo o) {
		if (o == null) {
			return -1;
			// push nulls to end
		}
		if (o == this) {
			return 0;
		}
		int nRes = Integer.Compare(GetMajorVersion(), o.GetMajorVersion());
		if (nRes == 0) {
			nRes = Integer.Compare(GetMinorVersion(), o.GetMinorVersion());
		}
		if (nRes == 0) {
			nRes = Integer.Compare(GetRelease(), o.GetRelease());
		}
		if (nRes == 0) {
			nRes = Integer.Compare(GetBuildNumber(), o.GetBuildNumber());
		}
		return nRes;
	}

	public override string ToString() {
		return NumberUtils.Join('.', GetMajorVersion(), GetMinorVersion(), GetRelease(), GetBuildNumber());
	}

	/*
	 * Parses a version string - assumed to contain at most 4 non-negative components separated by a '.'. If less than 4
	 * components are found, then the rest are assumed to be zero. If more than 4 components found, then only the 1st
	 * ones are parsed.
	 *
	 * @param  version                  The version string - ignored if {@code null}/empty
	 * @return                          The parsed {@link VersionInfo} - or {@code null} if empty input
	 * @throws NumberFormatException    If failed to parse any of the components
	 * @throws IllegalArgumentException If any of the parsed components is negative
	 */
	public static VersionInfo Parse(string version) {
		string[] comps = GenericUtils.Split(version, '.');
		if (GenericUtils.IsEmpty<string>(comps)) {
			return null;
		}
		int[] values = new int[4];
		int maxValues = JavaMath.Min(comps.Length, values.Length);
		for (int index = 0; index < maxValues; index++) {
			string c = comps[index];
			int v = Integer.ParseInt(c);
			ValidateUtils.CheckTrue(v >= 0, "Invalid version component in %s", version);
			values[index] = v;
		}
		return new VersionInfo(values[0], values[1], values[2], values[3]);
	}
}
