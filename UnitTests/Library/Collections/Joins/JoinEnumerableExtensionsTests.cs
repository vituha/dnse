using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using VS.Library.Collections.Joins;

namespace VS.Library.UT.Collections.Joins
{
	[TestFixture]
	internal sealed class JoinEnumerableExtensionsTests
	{
		// The first character is the join key.
		private static readonly string[] Outer = { "a1", "b1", "b2", "c1" };
		private static readonly string[] Inner = { "d9", "c8", "b9", "c9" };

		[Test]
		public void InnerJoin_ReturnsMatchesInOuterOrder()
		{
			Format(Outer.InnerJoin(Inner).On(Key, Key))
				.Should().Equal("b1/b9", "b2/b9", "c1/c8", "c1/c9");
		}

		[Test]
		public void LeftJoin_KeepsUnmatchedOuter()
		{
			Format(Outer.LeftJoin(Inner).On(Key, Key))
				.Should().Equal("a1/-", "b1/b9", "b2/b9", "c1/c8", "c1/c9");
		}

		[Test]
		public void RightJoin_KeepsUnmatchedInnerInInnerOrder()
		{
			Format(Outer.RightJoin(Inner).On(Key, Key))
				.Should().Equal("-/d9", "c1/c8", "b1/b9", "b2/b9", "c1/c9");
		}

		[Test]
		public void FullJoin_KeepsUnmatchedFromBothSides()
		{
			Format(Outer.FullJoin(Inner).On(Key, Key))
				.Should().Equal("a1/-", "b1/b9", "b2/b9", "c1/c8", "c1/c9", "-/d9");
		}

		[Test]
		public void CrossJoin_ReturnsEveryPair()
		{
			Format(new[] { "a1", "b1" }.CrossJoin(new[] { "c1", "d1" }))
				.Should().Equal("a1/c1", "a1/d1", "b1/c1", "b1/d1");
		}

		[Test]
		public void EmptySides_ReturnOnlyWhatTheJoinKeeps()
		{
			var none = new string[0];

			Outer.InnerJoin(none).On(Key, Key).Should().BeEmpty();
			Outer.LeftJoin(none).On(Key, Key).Should().HaveCount(Outer.Length);
			Outer.RightJoin(none).On(Key, Key).Should().BeEmpty();
			Outer.FullJoin(none).On(Key, Key).Should().HaveCount(Outer.Length);
			Outer.CrossJoin(none).Should().BeEmpty();

			none.LeftJoin(Inner).On(Key, Key).Should().BeEmpty();
			none.RightJoin(Inner).On(Key, Key).Should().HaveCount(Inner.Length);
			none.FullJoin(Inner).On(Key, Key).Should().HaveCount(Inner.Length);
		}

		[Test]
		public void KeyComparer_IsUsedForMatching()
		{
			var outer = new[] { "a", "b" };
			var inner = new[] { "A", "C" };
			Func<string, string> self = s => s;

			Format(outer.FullJoin(inner).On(self, self, StringComparer.OrdinalIgnoreCase))
				.Should().Equal("a/A", "b/-", "-/C");
			Format(outer.InnerJoin(inner).On(self, self))
				.Should().BeEmpty();
		}

		[Test]
		public void RandomData_MatchesLinqReference()
		{
			var random = new Random(12345);
			Func<int, int> key = x => x % 10;

			for (int step = 0; step < 200; step++)
			{
				int[] outer = Enumerable.Range(0, random.Next(20)).Select(i => random.Next(1, 100)).ToArray();
				int[] inner = Enumerable.Range(0, random.Next(20)).Select(i => random.Next(1, 100)).ToArray();

				var matched = outer.Join(inner, key, key, (o, i) => new JoinMatch<int, int>(o, i)).ToArray();
				var outerOnly = outer.Where(o => inner.All(i => key(i) != key(o)))
					.Select(o => new JoinMatch<int, int>(o, 0)).ToArray();
				var innerOnly = inner.Where(i => outer.All(o => key(o) != key(i)))
					.Select(i => new JoinMatch<int, int>(0, i)).ToArray();

				outer.InnerJoin(inner).On(key, key).Should().Equal(matched);
				Sorted(outer.LeftJoin(inner).On(key, key)).Should().Equal(Sorted(matched.Concat(outerOnly)));
				Sorted(outer.RightJoin(inner).On(key, key)).Should().Equal(Sorted(matched.Concat(innerOnly)));
				Sorted(outer.FullJoin(inner).On(key, key)).Should().Equal(Sorted(matched.Concat(outerOnly).Concat(innerOnly)));
			}
		}

		[Test]
		public void NullSequence_Throws()
		{
			string[] missing = null;

			Action[] actions =
			{
				() => missing.InnerJoin(Inner),
				() => Outer.InnerJoin(missing),
				() => missing.LeftJoin(Inner),
				() => Outer.LeftJoin(missing),
				() => missing.RightJoin(Inner),
				() => Outer.RightJoin(missing),
				() => missing.FullJoin(Inner),
				() => Outer.FullJoin(missing),
				() => missing.CrossJoin(Inner).ToArray(),
				() => Outer.CrossJoin(missing).ToArray()
			};

			foreach (Action action in actions)
			{
				action.ShouldThrow<ArgumentNullException>();
			}
		}

		[Test]
		public void NullKeySelector_ThrowsWhenEnumerated()
		{
			IConditionalJoin<string, string>[] joins =
			{
				Outer.InnerJoin(Inner),
				Outer.LeftJoin(Inner),
				Outer.RightJoin(Inner),
				Outer.FullJoin(Inner)
			};

			foreach (IConditionalJoin<string, string> join in joins)
			{
				Action noOuterKey = () => join.On(null, Key).ToArray();
				Action noInnerKey = () => join.On(Key, null).ToArray();

				noOuterKey.ShouldThrow<ArgumentNullException>();
				noInnerKey.ShouldThrow<ArgumentNullException>();
			}
		}

		[Test]
		public void Joins_ReadSourcesOnlyWhenEnumeratedAndOnlyOnce()
		{
			Func<CountingSequence, CountingSequence, IEnumerable<JoinMatch<string, string>>>[] joins =
			{
				(o, i) => o.InnerJoin(i).On(Key, Key),
				(o, i) => o.LeftJoin(i).On(Key, Key),
				(o, i) => o.RightJoin(i).On(Key, Key),
				(o, i) => o.FullJoin(i).On(Key, Key),
				(o, i) => o.CrossJoin(i)
			};

			foreach (var join in joins)
			{
				var outer = new CountingSequence(Outer);
				var inner = new CountingSequence(Inner);

				IEnumerable<JoinMatch<string, string>> matches = join(outer, inner);
				(outer.Enumerations + inner.Enumerations).Should().Be(0);

				matches.ToArray();
				outer.Enumerations.Should().Be(1);
				inner.Enumerations.Should().Be(1);
			}
		}

		[Test]
		public void NullKeys_MatchEachOther()
		{
			Func<string, string> noKey = s => null;

			Format(new[] { "a1" }.InnerJoin(new[] { "b1" }).On(noKey, noKey))
				.Should().Equal("a1/b1");
		}

		private static char Key(string value)
		{
			return value[0];
		}

		private static IEnumerable<string> Format(IEnumerable<JoinMatch<string, string>> matches)
		{
			return matches.Select(m => (m.Outer ?? "-") + "/" + (m.Inner ?? "-")).ToArray();
		}

		private static IEnumerable<JoinMatch<int, int>> Sorted(IEnumerable<JoinMatch<int, int>> matches)
		{
			return matches.OrderBy(m => m.Outer).ThenBy(m => m.Inner).ToArray();
		}

		private sealed class CountingSequence : IEnumerable<string>
		{
			private readonly IEnumerable<string> m_items;

			public CountingSequence(IEnumerable<string> items)
			{
				m_items = items;
			}

			public int Enumerations { get; private set; }

			public IEnumerator<string> GetEnumerator()
			{
				Enumerations++;
				return m_items.GetEnumerator();
			}

			System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}
		}
	}
}
