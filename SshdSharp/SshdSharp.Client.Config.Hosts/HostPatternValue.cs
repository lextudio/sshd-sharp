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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>Represents a pattern definition in the known_hosts file</summary>
public class HostPatternValue {
	private global::Sharpen.Pattern pattern;

	private int port;

	private bool negated;

	public HostPatternValue() {
	}

	public HostPatternValue(global::Sharpen.Pattern pattern, bool negated) : this(pattern, 0, negated) {
	}

	public HostPatternValue(global::Sharpen.Pattern pattern, int port, bool negated) {
		this.pattern = pattern;
		this.port = port;
		this.negated = negated;
	}

	public virtual global::Sharpen.Pattern Pattern {
		get {
			return pattern;
		}
		set {
			this.pattern = value;
		}
	}

	public virtual int Port {
		get {
			return port;
		}
		set {
			this.port = value;
		}
	}

	public virtual bool IsNegated {
		get {
			return negated;
		}
		set {
			this.negated = value;
		}
	}

	public override string ToString() {
		global::Sharpen.Pattern p = Pattern;
		string purePattern = (p == null) ? null : p.Pattern();
		StringBuilder sb = new StringBuilder(GenericUtils.Length(Strings.Chars(purePattern)) + Short.SIZE);
		if (IsNegated) {
			sb.Append(HostPatternsHolder.NEGATION_CHAR_PATTERN);
		}
		int portValue = Port;
		try {
			KnownHostHashValue.AppendHostPattern<StringBuilder>(sb, purePattern, portValue);
		}
		catch (System.IO.IOException e) {
			throw new System.InvalidOperationException("Unexpected (" + e.GetType().GetSimpleName() + ") failure" + " to append host pattern of " + purePattern + ":" + portValue + ": " + e.Message, e);
		}
		return sb.ToString();
	}
}
