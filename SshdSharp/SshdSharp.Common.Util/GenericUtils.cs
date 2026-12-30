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
public sealed class GenericUtils {
	public static readonly byte[] EMPTY_BYTE_ARRAY = new byte[] {  };

	public static readonly char[] EMPTY_CHAR_ARRAY = new char[] {  };

	public static readonly string[] EMPTY_STRING_ARRAY = new string[] {  };

	public static readonly object[] EMPTY_OBJECT_ARRAY = new object[] {  };

	public static readonly bool[] EMPTY_BOOLEAN_ARRAY = new bool[] {  };

	/*
	 * A value indicating a {@code null} value - to be used as a placeholder where {@code null}s are not allowed
	 */
	public static readonly object NULL = new object();

	/*
	 * The complement of {@link String#CASE_INSENSITIVE_ORDER}
	 */
	public static readonly Comparator<string> CASE_SENSITIVE_ORDER = new ComparatorLambda<string>((s1, s2) => {
		if (ReferenceEquals(s1, s2)) {
			return 0;
		}
		else {
			return s1.CompareToOrdinal(s2);
		}
	});

	public const string QUOTES = "\"'";

	private GenericUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static string TrimToEmpty(string s) {
		if (s == null) {
			return "";
		}
		else {
			return s.TrimAscii();
		}
	}

	public static string ReplaceWhitespaceAndTrim(string s) {
		if (s != null) {
			s = s.Replace('\t', ' ');
		}
		return TrimToEmpty(s);
	}

	/*
	 * <p>
	 * Replace a String with another String inside a larger String, for the first <code>max</code> values of the search
	 * String.
	 * </p>
	 *
	 * <p>
	 * A {@code null} reference passed to this method is a no-op.
	 * </p>
	 *
	 * @param  text text to search and replace in
	 * @param  repl String to search for
	 * @param  with String to replace with
	 * @param  max  maximum number of values to replace, or <code>-1</code> if no maximum
	 * @return      the text with any replacements processed
	 */
	public static string Replace(string text, string repl, string with, int max) {
		if ((text == null) || (repl == null) || (with == null) || (repl.Length == 0)) {
			return text;
		}
		int start = 0;
		StringBuilder buf = new StringBuilder(text.Length);
		for (int end = text.IndexOfOrdinal(repl, start); end != -1; end = text.IndexOfOrdinal(repl, start)) {
			buf.Append(text.SubstringTo(start, end)).Append(with);
			start = end + repl.Length;
			if (--max == 0) {
				break;
			}
		}
		buf.Append(text.Substring(start));
		return buf.ToString();
	}

	/*
	 * @param  s The {@link String} value to calculate the hash code on - may be {@code null}/empty in which case a
	 *           value of zero is returned
	 * @return   The calculated hash code
	 * @see      #hashCode(String, Boolean)
	 */
	public static int HashCode(string s) {
		return HashCode(s, null);
	}

	/*
	 * @param  s            The {@link String} value to calculate the hash code on - may be {@code null}/empty in which
	 *                      case a value of zero is returned
	 * @param  useUppercase Whether to convert the string to uppercase, lowercase or not at all:
	 *                      <UL>
	 *                      <LI>{@code null} - no conversion</LI>
	 *                      <LI>{@link Boolean#TRUE} - get hash code of uppercase</LI>
	 *                      <LI>{@link Boolean#FALSE} - get hash code of lowercase</LI>
	 *                      </UL>
	 * @return              The calculated hash code
	 */
	public static int HashCode(string s, bool? useUppercase) {
		if (IsEmpty(Strings.Chars(s))) {
			return 0;
		}
		else if (useUppercase == null) {
			return s.GetHashCode();
		}
		else if (useUppercase.BooleanValue()) {
			return s.ToUpperCase().GetHashCode();
		}
		else {
			return s.ToLowerCase().GetHashCode();
		}
	}

	public static int SafeCompare(string s1, string s2, bool caseSensitive) {
		if (global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<string>(s1, s2)) {
			return 0;
		}
		else if (s1 == null) {
			return +1;
			// push null(s) to end
		}
		else if (s2 == null) {
			return -1;
			// push null(s) to end
		}
		else if (caseSensitive) {
			return s1.CompareToOrdinal(s2);
		}
		else {
			return s1.CompareToIgnoreCase(s2);
		}
	}

	public static int Length(CharSequence cs) {
		return cs == null ? 0 : cs.Length();
	}

	public static bool IsEmpty(CharSequence cs) {
		return Length(cs) <= 0;
	}

	public static bool IsNotEmpty(CharSequence cs) {
		return !IsEmpty(cs);
	}

	/*
	 * <p>
	 * Checks if a CharSequence is empty (""), null or whitespace only.
	 * </p>
	 *
	 * <p>
	 * Whitespace is defined by {@link Character#isWhitespace(char)}.
	 * </p>
	 *
	 * <pre>
	 * GenericUtils.isBlank(null)      = true
	 * GenericUtils.isBlank("")        = true
	 * GenericUtils.isBlank(" ")       = true
	 * GenericUtils.isBlank("bob")     = false
	 * GenericUtils.isBlank("  bob  ") = false
	 * </pre>
	 *
	 * @param  cs the CharSequence to check, may be null
	 * @return    {@code true} if the CharSequence is null, empty or whitespace only
	 */
	public static bool IsBlank(CharSequence cs) {
		int strLen = cs != null ? cs.Length() : 0;
		if (cs == null || strLen == 0) {
			return true;
		}
		for (int i = 0; i < strLen; i++) {
			if (!Character.IsWhitespace(cs.CharAt(i))) {
				return false;
			}
		}
		return true;
	}

	public static bool IsNotBlank(CharSequence cs) {
		return !IsBlank(cs);
	}

	public static List<string> FilterToNotBlank(List<string> values) {
		return values.Stream().Filter(new PredicateLambda<string>((a0_) => IsNotBlank(Strings.Chars(a0_)))).Collect<List<string>, object>(Collectors.ToList<string>());
	}

	public static int IndexOf(CharSequence cs, char c) {
		int len = Length(cs);
		for (int pos = 0; pos < len; pos++) {
			char ch = cs.CharAt(pos);
			if (ch == c) {
				return pos;
			}
		}
		return -1;
	}

	public static int LastIndexOf(CharSequence cs, char c) {
		int len = Length(cs);
		for (int pos = len - 1; pos >= 0; pos--) {
			char ch = cs.CharAt(pos);
			if (ch == c) {
				return pos;
			}
		}
		return -1;
	}

	// a List would be better, but we want to be compatible with String.split(...)
	public static string[] Split(string s, char ch) {
		if (IsEmpty(Strings.Chars(s))) {
			return EMPTY_STRING_ARRAY;
		}
		int lastPos = 0;
		int curPos = s.IndexOfOrdinal(ch);
		if (curPos < 0) {
			return new string[] { s };
		}
		Collection<string> values = new LinkedList<string>();
		do {
			string v = s.SubstringTo(lastPos, curPos);
			values.Add(v);
			// skip separator
			lastPos = curPos + 1;
			if (lastPos >= s.Length) {
				break;
			}
			curPos = s.IndexOfOrdinal(ch, lastPos);
			if (curPos < lastPos) {
				break;
				// no more separators
			}
		} while (curPos < s.Length);
		// check if any leftovers
		if (lastPos < s.Length) {
			string v = s.Substring(lastPos);
			values.Add(v);
		}
		return values.ToArray<string>(new string[values.Size()]);
	}

	public static string Join<T>(T[] values, char ch) {
		return Join<T>(IsEmpty<T>(values) ? Collections.EmptyList<T>() : Arrays.AsList<T>(values), ch);
	}

	public static string Join<E>(Iterable<E> iter, char ch) {
		return Join<E>((iter == null) ? null : iter.Iterator(), ch);
	}

	public static string Join<E>(Iterator<E> iter, char ch) {
		if ((iter == null) || (!iter.HasNext())) {
			return "";
		}
		StringBuilder sb = new StringBuilder();
		do {
			// we already asked hasNext...
			object o = iter.Next();
			if (sb.Length() > 0) {
				sb.Append(ch);
			}
			sb.Append(Objects.ToString(o));
		} while (iter.HasNext());
		return sb.ToString();
	}

	public static string Join<T>(T[] values, CharSequence sep) {
		return Join<T>(IsEmpty<T>(values) ? Collections.EmptyList<T>() : Arrays.AsList<T>(values), sep);
	}

	public static string Join<E>(Iterable<E> iter, CharSequence sep) {
		return Join<E>((iter == null) ? null : iter.Iterator(), sep);
	}

	public static string Join<E>(Iterator<E> iter, CharSequence sep) {
		if ((iter == null) || (!iter.HasNext())) {
			return "";
		}
		StringBuilder sb = new StringBuilder();
		do {
			// we already asked hasNext...
			object o = iter.Next();
			if (sb.Length() > 0) {
				sb.Append(sep);
			}
			sb.Append(Objects.ToString(o));
		} while (iter.HasNext());
		return sb.ToString();
	}

	public static int Size<T0_>(Collection<T0_> c) {
		return (c == null) ? 0 : c.Size();
	}

	public static bool IsEmpty<T0_>(Collection<T0_> c) {
		return Size(c) <= 0;
	}

	public static bool IsNotEmpty<T0_>(Collection<T0_> c) {
		return !IsEmpty(c);
	}

	/*
	 *
	 * @param  <T> Generic element type
	 * @param  c1  First collection
	 * @param  c2  Second collection
	 * @return     {@code true} if the following holds:
	 *             <UL>
	 *             <LI>Same size - <B>Note:</B> {@code null} collections are consider equal to empty ones</LI>
	 *
	 *             <LI>First collection contains all elements of second one and vice versa</LI>
	 *             </UL>
	 */
	public static bool Equals<T>(Collection<T> c1, Collection<T> c2) {
		if (IsEmpty(c1)) {
			return IsEmpty(c2);
		}
		else if (IsEmpty(c2)) {
			return false;
		}
		return (c1.Size() == c2.Size()) && c1.ContainsAll(c2) && c2.ContainsAll(c1);
	}

	public static int Length<T>(params T[] a) {
		return (a == null) ? 0 : a.Length;
	}

	public static bool IsEmpty<T>(Iterable<T> iter) {
		if (iter == null) {
			return true;
		}
		else if (iter is Collection<object>) {
			return IsEmpty((Collection<object>)(object)iter);
		}
		else {
			return IsEmpty<T>(iter.Iterator());
		}
	}

	public static bool IsNotEmpty<T>(Iterable<T> iter) {
		return !IsEmpty<T>(iter);
	}

	public static bool IsEmpty<T>(Iterator<T> iter) {
		return (iter == null) || (!iter.HasNext());
	}

	public static bool IsNotEmpty<T>(Iterator<T> iter) {
		return !IsEmpty<T>(iter);
	}

	public static bool IsEmpty<T>(T[] a) {
		return Length<T>(a) <= 0;
	}

	public static int Length(char[] chars) {
		return (chars == null) ? 0 : chars.Length;
	}

	public static bool IsEmpty(char[] chars) {
		return Length(chars) <= 0;
	}

	/*
	 * Compares 2 character arrays - <B>Note:</B> {@code null} and empty are considered <U>equal</U>
	 *
	 * @param  c1 1st array
	 * @param  c2 2nd array
	 * @return    Negative is 1st array comes first in lexicographical order, positive if 2nd array comes first and zero
	 *            if equal
	 */
	public static int Compare(char[] c1, char[] c2) {
		int l1 = Length(c1);
		int l2 = Length(c2);
		int cmpLen = JavaMath.Min(l1, l2);
		for (int index = 0; index < cmpLen; index++) {
			char c11 = c1[index];
			char c22 = c2[index];
			int nRes = Character.Compare(c11, c22);
			if (nRes != 0) {
				return nRes;
			}
		}
		int nRes_1 = Integer.Compare(l1, l2);
		if (nRes_1 != 0) {
			return nRes_1;
		}
		return 0;
	}

	// there is no EnumSet.of(...) so we have to provide our own
	public static Set<E> Of<E>(params E[] values) where E : Sharpen.Enum {
		return Of<E>(IsEmpty<E>(values) ? Collections.EmptySet<E>() : Arrays.AsList<E>(values));
	}

	public static Set<E> Of<E>(Collection<E> values) where E : Sharpen.Enum {
		if (IsEmpty(values)) {
			return Collections.EmptySet<E>();
		}
		Set<E> result = null;
		foreach (E v in values) {
			/*
			 * A trick to compensate for the fact that we do not have the enum Class to invoke EnumSet.noneOf
			 */
			if (result == null) {
				result = EnumSet.Of<E>(v);
			}
			else {
				result.Add(v);
			}
		}
		return result;
	}

	public static int FindFirstDifferentValueIndex<T>(List<T> c1, List<T> c2) {
		return FindFirstDifferentValueIndex<T>(c1, c2, global::SshdSharp.Common.Util.Functors.UnaryEquator.DefaultEquality<T>());
	}

	public static int FindFirstDifferentValueIndex<T>(List<T> c1, List<T> c2, global::SshdSharp.Common.Util.Functors.UnaryEquator<T> equator) {
		Objects.RequireNonNull<global::SshdSharp.Common.Util.Functors.UnaryEquator<T>>(equator, "No equator provided");
		int l1 = Size(c1);
		int l2 = Size(c2);
		for (int index = 0, count = JavaMath.Min(l1, l2); index < count; index++) {
			T v1 = c1.Get(index);
			T v2 = c2.Get(index);
			if (!equator.Test(v1, v2)) {
				return index;
			}
		}
		// all common length items are equal - check length
		if (l1 < l2) {
			return l1;
		}
		else if (l2 < l1) {
			return l2;
		}
		else {
			return -1;
		}
	}

	public static int FindFirstDifferentValueIndex<T>(Iterable<T> c1, Iterable<T> c2) {
		return FindFirstDifferentValueIndex<T>(c1, c2, global::SshdSharp.Common.Util.Functors.UnaryEquator.DefaultEquality<T>());
	}

	public static int FindFirstDifferentValueIndex<T>(Iterable<T> c1, Iterable<T> c2, global::SshdSharp.Common.Util.Functors.UnaryEquator<T> equator) {
		return FindFirstDifferentValueIndex<T>(IteratorOf<T>(c1), IteratorOf<T>(c2), equator);
	}

	public static int FindFirstDifferentValueIndex<T>(Iterator<T> i1, Iterator<T> i2) {
		return FindFirstDifferentValueIndex<T>(i1, i2, global::SshdSharp.Common.Util.Functors.UnaryEquator.DefaultEquality<T>());
	}

	public static int FindFirstDifferentValueIndex<T>(Iterator<T> i1, Iterator<T> i2, global::SshdSharp.Common.Util.Functors.UnaryEquator<T> equator) {
		Objects.RequireNonNull<global::SshdSharp.Common.Util.Functors.UnaryEquator<T>>(equator, "No equator provided");
		i1 = IteratorOf<T>(i1);
		i2 = IteratorOf<T>(i2);
		for (int index = 0; ; index++) {
			if (i1.HasNext()) {
				if (i2.HasNext()) {
					T v1 = i1.Next();
					T v2 = i2.Next();
					if (!equator.Test(v1, v2)) {
						return index;
					}
				}
				else {
					return index;
				}
			}
			else if (i2.HasNext()) {
				return index;
			}
			else {
				return -1;
				// neither has a next value - both exhausted at the same time
			}
		}
	}

	public static bool ContainsAny<T>(Collection<T> coll, Iterable<T> values) {
		if (IsEmpty(coll)) {
			return false;
		}
		foreach (T v in values) {
			if (coll.Contains(v)) {
				return true;
			}
		}
		return false;
	}

	public static void ForEach<T>(Iterable<T> values, Consumer<T> consumer) {
		if (IsNotEmpty<T>(values)) {
			values.ForEach(consumer);
		}
	}

	public static List<U> Map<T, U>(Collection<T> values, Function<T, U> mapper) {
		return Stream<T>(values).Map<U>(mapper).Collect<List<U>, object>(Collectors.ToList<U>());
	}

	public static NavigableSet<U> MapSort<T, U>(Collection<T> values, Function<T, U> mapper, Comparator<U> comparator) {
		return Stream<T>(values).Map<U>(mapper).Collect<NavigableSet<U>, object>(ToSortedSet<U>(comparator));
	}

	public static Collector<T, object, NavigableSet<T>> ToSortedSet<T>(Comparator<T> comparator) {
		return Collectors.ToCollection<T, NavigableSet<T>>(new SupplierLambda<NavigableSet<T>>(() => new TreeSet<T>(comparator)));
	}

	public static global::Sharpen.Stream<T> Stream<T>(Iterable<T> values) {
		if (IsEmpty<T>(values)) {
			return global::Sharpen.Stream.Empty<T>();
		}
		else if (values is Collection<object>) {
			return ((Collection<T>)(object)values).Stream();
		}
		else {
			return StreamSupport.Stream<T>(values.Spliterator(), false);
		}
	}

	public static List<T> UnmodifiableList<T>(params T[] values) {
		return UnmodifiableList<T>(AsList<T>(values));
	}

	public static List<T> UnmodifiableList<T>(Collection<T> values) {
		if (IsEmpty(values)) {
			return Collections.EmptyList<T>();
		}
		else {
			return Collections.UnmodifiableList<T>(new ArrayList<T>(values));
		}
	}

	public static List<T> UnmodifiableList<T>(global::Sharpen.Stream<T> values) {
		return UnmodifiableList<T>(values.Collect<List<T>, object>(Collectors.ToList<T>()));
	}

	public static List<T> AsList<T>(params T[] values) {
		return IsEmpty<T>(values) ? Collections.EmptyList<T>() : Arrays.AsList<T>(values);
	}

	public static Set<T> AsSet<T>(params T[] values) {
		return new HashSet<T>(AsList<T>(values));
	}

	public static NavigableSet<V> AsSortedSet<V>(params V[] values) where V : Comparable<V> {
		return AsSortedSet<V>(Comparator.NaturalOrder<V>(), values);
	}

	public static NavigableSet<V> AsSortedSet<V>(Collection<V> values) {
		return AsSortedSet<V>((Comparator<V>)(null), values);
	}

	/*
	 * @param  <V>    The element type
	 * @param  comp   The (non-{@code null}) {@link Comparator} to use
	 * @param  values The values to be added (ignored if {@code null})
	 * @return        A {@link NavigableSet} containing the values (if any) sorted using the provided comparator
	 */
	public static NavigableSet<V> AsSortedSet<V>(Comparator<V> comp, params V[] values) {
		return AsSortedSet<V>(comp, IsEmpty<V>(values) ? Collections.EmptyList<V>() : Arrays.AsList<V>(values));
	}

	/*
	 * @param  <V>    The element type
	 * @param  comp   The (non-{@code null}) {@link Comparator} to use
	 * @param  values The values to be added (ignored if {@code null}/empty)
	 * @return        A {@link NavigableSet} containing the values (if any) sorted using the provided comparator
	 */
	public static NavigableSet<V> AsSortedSet<V>(Comparator<V> comp, Collection<V> values) {
		NavigableSet<V> set = new TreeSet<V>(comp);
		if (Size(values) > 0) {
			set.AddAll(values);
		}
		return set;
	}

	public static T FindFirstMatchingMember<T>(Predicate<T> acceptor, params T[] values) {
		return FindFirstMatchingMember<T>(acceptor, IsEmpty<T>(values) ? Collections.EmptyList<T>() : Arrays.AsList<T>(values));
	}

	public static T FindFirstMatchingMember<T>(Predicate<T> acceptor, Collection<T> values) {
		List<T> matches = SelectMatchingMembers<T>(acceptor, values);
		return IsEmpty(matches) ? default : matches.Get(0);
	}

	/*
	 * Returns a list of all the values that were accepted by a predicate
	 *
	 * @param  <T>      The type of value being evaluated
	 * @param  acceptor The {@link Predicate} to consult whether a member is selected
	 * @param  values   The values to be scanned
	 * @return          A {@link List} of all the values that were accepted by the predicate
	 */
	public static List<T> SelectMatchingMembers<T>(Predicate<T> acceptor, params T[] values) {
		return SelectMatchingMembers<T>(acceptor, IsEmpty<T>(values) ? Collections.EmptyList<T>() : Arrays.AsList<T>(values));
	}

	/*
	 * Returns a list of all the values that were accepted by a predicate
	 *
	 * @param  <T>      The type of value being evaluated
	 * @param  acceptor The {@link Predicate} to consult whether a member is selected
	 * @param  values   The values to be scanned
	 * @return          A {@link List} of all the values that were accepted by the predicate
	 */
	public static List<T> SelectMatchingMembers<T>(Predicate<T> acceptor, Collection<T> values) {
		return Stream<T>(values).Filter(acceptor).Collect<List<T>, object>(Collectors.ToList<T>());
	}

	/*
	 * @param  s The {@link CharSequence} to be checked
	 * @return   If the sequence contains any of the {@link #QUOTES} on <U>both</U> ends, then they are stripped,
	 *           otherwise nothing is done
	 * @see      #stripDelimiters(CharSequence, char)
	 */
	public static CharSequence StripQuotes(CharSequence s) {
		if (IsEmpty(s)) {
			return s;
		}
		for (int index = 0; index < QUOTES.Length; index++) {
			char delim = QUOTES[index];
			CharSequence v = StripDelimiters(s, delim);
			if (v != s) {
				// if stripped one don't continue
				return v;
			}
		}
		return s;
	}

	/*
	 * @param  s     The {@link CharSequence} to be checked
	 * @param  delim The expected delimiter
	 * @return       If the sequence contains the delimiter on <U>both</U> ends, then it is are stripped, otherwise
	 *               nothing is done
	 */
	public static CharSequence StripDelimiters(CharSequence s, char delim) {
		if (IsEmpty(s) || (s.Length() < 2)) {
			return s;
		}
		int lastPos = s.Length() - 1;
		if ((s.CharAt(0) != delim) || (s.CharAt(lastPos) != delim)) {
			return s;
		}
		else {
			return s.SubSequence(1, lastPos);
		}
	}

	/*
	 * Wraps a value into a {@link Supplier}
	 *
	 * @param  <T>   Type of value being supplied
	 * @param  value The value to be supplied
	 * @return       The supplier wrapper
	 */
	public static Supplier<T> SupplierOf<T>(T value) {
		return new SupplierLambda<T>(() => value);
	}

	/*
	 * Resolves to an always non-{@code null} iterator
	 *
	 * @param  <T>      Type of value being iterated
	 * @param  iterable The {@link Iterable} instance
	 * @return          A non-{@code null} iterator which may be empty if no iterable instance or no iterator returned
	 *                  from it
	 * @see             #iteratorOf(Iterator)
	 */
	public static Iterator<T> IteratorOf<T>(Iterable<T> iterable) {
		return IteratorOf<T>((iterable == null) ? null : iterable.Iterator());
	}

	/*
	 * @param  <B> Generic base class
	 * @param  <D> Generic child class
	 * @return     An identity {@link Function} that returns its input child class as a base class
	 */
	public static Function<D, B> Downcast<B, D>() where D : B {
		return new FunctionLambda<D, B>((t) => t);
	}

	/*
	 * Returns the first element in iterable - it has some optimization for {@link List}-s {@link Deque}-s and
	 * {@link SortedSet}s.
	 *
	 * @param  <T> Type of element
	 * @param  it  The {@link Iterable} instance - ignored if {@code null}/empty
	 * @return     first element by iteration or {@code null} if none available
	 */
	public static T Head<T>(Iterable<T> it) {
		if (it == null) {
			return default;
		}
		else if (it is Deque<object>) {
			// check before (!) instanceof List since LinkedList implements List
			Deque<T> l = (Deque<T>)(object)it;
			return !l.IsEmpty() ? l.GetFirst() : default;
		}
		else if (it is List<object>) {
			List<T> l = (List<T>)(object)it;
			return !l.IsEmpty() ? l.Get(0) : default;
		}
		else if (it is SortedSet<object>) {
			SortedSet<T> s = (SortedSet<T>)(object)it;
			return !s.IsEmpty() ? s.First() : default;
		}
		else {
			Iterator<T> iter = it.Iterator();
			return ((iter == null) || (!iter.HasNext())) ? default : iter.Next();
		}
	}

	/*
	 * Resolves to an always non-{@code null} iterator
	 *
	 * @param  <T>  Type of value being iterated
	 * @param  iter The {@link Iterator} instance
	 * @return      A non-{@code null} iterator which may be empty if no iterator instance
	 * @see         Collections#emptyIterator()
	 */
	public static Iterator<T> IteratorOf<T>(Iterator<T> iter) {
		return (iter == null) ? Collections.EmptyIterator<T>() : iter;
	}

	public static Iterable<V> WrapIterable<U, V>(Iterable<U> iter, Function<U, V> mapper) {
		return new IterableLambda<V>(() => WrapIterator<U, V>(iter, mapper));
	}

	public static Iterator<V> WrapIterator<U, V>(Iterable<U> iter, Function<U, V> mapper) {
		return WrapIterator<U, V>((iter == null) ? null : iter.Iterator(), mapper);
	}

	internal sealed class Iterator_1<U, V> : Iterator<V> {
		internal Iterator_1(Iterator<U> val_iterator, Function<U, V> val_mapper) {
			this.val_iterator = val_iterator;
			this.val_mapper = val_mapper;
		}

		public bool HasNext() {
			return val_iterator.HasNext();
		}

		public V Next() {
			U value = val_iterator.Next();
			return val_mapper.Apply(value);
		}

		internal readonly Iterator<U> val_iterator;

		internal readonly Function<U, V> val_mapper;
	}

	public static Iterator<V> WrapIterator<U, V>(Iterator<U> iter, Function<U, V> mapper) {
		Iterator<U> iterator = IteratorOf<U>(iter);
		return new Iterator_1<U, V>(iterator, mapper);
	}

	/*
	 * @param  <T>    Generic return type
	 * @param  values The source values - ignored if {@code null}
	 * @param  type   The (never @code null) type of values to select - any value whose type is assignable to this type
	 *                will be selected by the iterator.
	 * @return        The first value that matches the specified type - {@code null} if none found
	 */
	public static T SelectNextMatchingValue<T>(Iterator<object> values, System.Type type) {
		Objects.RequireNonNull<System.Type>(type, "No type selector specified");
		if (values == null) {
			return default;
		}
		while (values.HasNext()) {
			object o = values.Next();
			if (o == null) {
				continue;
			}
			System.Type t = o.GetType();
			if (type.IsAssignableFrom(t)) {
				return ((T)type.Cast(o));
			}
		}
		return default;
	}

	/*
	 * Wraps a group of {@link Supplier}s of {@link Iterable} instances into a &quot;unified&quot; {@link Iterable} of
	 * their values, in the same order as the suppliers - i.e., once the values from a specific supplier are exhausted,
	 * the next one is consulted, and so on, until all suppliers have been consulted
	 *
	 * @param  <T>       Type of value being iterated
	 * @param  providers The providers - ignored if {@code null} (i.e., return an empty iterable instance)
	 * @return           The wrapping instance
	 */
	public static Iterable<T> MultiIterableSuppliers<T>(Iterable<Supplier<Iterable<T>>> providers) {
		return new IterableLambda<T>(() => Stream<Supplier<Iterable<T>>>(providers).FlatMap<T>(new FunctionLambda<Supplier<Iterable<T>>, global::Sharpen.Stream<T>>((s) => Stream<T>(s.Get()))).Map<T>(Function.Identity<T>()).Iterator());
	}

	/*
	 * The delegate Suppliers get() method is called exactly once and the result is cached.
	 *
	 * @param  <T>      Generic type of supplied value
	 * @param  delegate The actual Supplier
	 * @return          The memoized Supplier
	 */
	public static Supplier<T> MemoizeLock<T>(Supplier<T> @delegate) {
		AtomicReference<T> value = new AtomicReference<T>();
		return new SupplierLambda<T>(() => {
			T val = value.Get();
			if (val == null) {
				lock (value) {
					val = value.Get();
					if (val == null) {
						val = Objects.RequireNonNull<T>(@delegate.Get());
						value.Set(val);
					}
				}
			}
			return val;
		});
	}

	/*
	 * Check if a duration is positive
	 *
	 * @param  d the duration
	 * @return   <code>true</code> if the duration is greater than zero
	 */
	public static bool IsPositive(Duration d) {
		return !IsNegativeOrNull(d);
	}

	/*
	 * Check if a duration is negative or zero
	 *
	 * @param  d the duration
	 * @return   <code>true</code> if the duration is negative or zero
	 */
	public static bool IsNegativeOrNull(Duration d) {
		return d.IsNegative() || d.IsZero();
	}
}
