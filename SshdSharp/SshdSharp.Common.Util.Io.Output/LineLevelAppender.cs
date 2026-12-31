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
namespace SshdSharp.Common.Util.Io.Output;

using Sharpen;
using ILineDataConsumer = SshdSharp.Common.Util.Io.ILineDataConsumer;

[Sharpen.JavaName("LineLevelAppender")]
public interface ILineLevelAppender : ILineDataConsumer, Closeable {
	/// <summary>A typical line length used in many textual standards</summary>
	[Sharpen.JavaName("TYPICAL_LINE_LENGTH")] public const int TypicalLineLength = 80;

	internal sealed class LineLevelAppender_1 : ILineLevelAppender {
		internal LineLevelAppender_1() {
		}

		public void WriteLineData(CharSequence lineData) {
			// ignored
		}

		public bool IsWriteEnabled => false;

		public void Close() {
			// do nothing
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	[Sharpen.JavaName("EMPTY")] public static readonly ILineLevelAppender Empty = new LineLevelAppender_1();

	/// <summary><c>true</c> if OK to accumulate data in work buffer</summary>
	/// <value><c>true</c> if OK to accumulate data in work buffer</value>
	bool IsWriteEnabled { get; }

	void Consume(CharSequence lineData) {
		WriteLineData(lineData);
	}

	/// <summary>Called by the implementation once end-of-line is detected.</summary>
	/// <param name="lineData">The &quot;pure&quot; line data - excluding any CR/LF(s).</param>
	/// <exception cref="System.IO.IOException">If failed to write the data</exception>
	void WriteLineData(CharSequence lineData);

	public static ILineLevelAppender Wrap(Appendable appendable) {
		return ILineLevelAppender.Wrap(appendable, new BooleanSupplierLambda(() => true));
	}

	internal sealed class LineLevelAppender_2 : ILineLevelAppender {
		internal LineLevelAppender_2(Appendable val_appendable, BooleanSupplier val_writeEnabled) {
			this.val_appendable = val_appendable;
			this.val_writeEnabled = val_writeEnabled;
		}

		/// <summary>indicates whether a line has been written</summary>
		internal bool writtenFirstLine;

		public void Close() {
			if (val_appendable is Closeable) {
				((Closeable)val_appendable).Close();
			}
		}

		public void WriteLineData(CharSequence lineData) {
			if (writtenFirstLine) {
				val_appendable.Append(Strings.Chars(JavaSystem.LineSeparator()));
			}
			val_appendable.Append(lineData);
			writtenFirstLine = true;
		}

		public bool IsWriteEnabled => val_writeEnabled.GetAsBoolean();

		public override string ToString() {
			return val_appendable.ToString();
		}

		internal readonly Appendable val_appendable;

		internal readonly BooleanSupplier val_writeEnabled;
	}

	public static ILineLevelAppender Wrap(Appendable appendable, BooleanSupplier writeEnabled) {
		Objects.RequireNonNull<Appendable>(appendable, "No appendable to wrap");
		return new LineLevelAppender_2(appendable, writeEnabled);
	}

	void ILineDataConsumer.Consume(CharSequence a0) {
		Consume(a0);
	}
}
