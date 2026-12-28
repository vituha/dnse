using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using VS.Library.Collections.Specialized;

namespace VS.Library.UT.Collections.Specialized
{
    [TestFixture]
    internal sealed class BulkEditListTests
    {
        [Test]
        public void BasicTest()
        {
            int[] startArray = Enumerable.Range(1, 20).ToArray();
            var maxValue = startArray[startArray.Length - 1];

            var list = new BulkEditList<int>();

            list.AddRange(startArray);
            list.Add(maxValue + 1);

            CollectionAssert.AreEqual(startArray.Concat(new[] { maxValue + 1 }), list.ToArray());
        }

        [Test]
        public void EnumerationAndSearch_SeeEveryAddedItem()
        {
            var expected = new List<int>();
            var list = new BulkEditList<int>();

            for (int i = 0; i < 100; i++)
            {
                list.Add(i);
                expected.Add(i);
                AssertSameContent(expected, list);
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(5)]
        [TestCase(6)]
        public void Insert_KeepsExistingItems(int index)
        {
            var expected = new List<int>();
            var list = new BulkEditList<int>();
            for (int i = 0; i < 6; i++)
            {
                list.Add(i);
                expected.Add(i);
            }

            list.Insert(index, 99);
            expected.Insert(index, 99);

            AssertSameContent(expected, list);
        }

        [Test]
        public void RandomOperations_MatchList()
        {
            var rnd = new Random(12345);
            var expected = new List<int>();
            var list = new BulkEditList<int>();
            int next = 0;

            for (int step = 0; step < 2000; step++)
            {
                int index = rnd.Next(expected.Count + 1);
                switch (expected.Count > 300 ? 3 : rnd.Next(4))
                {
                    case 0:
                        list.Add(next);
                        expected.Add(next);
                        next++;
                        break;
                    case 1:
                        list.Insert(index, next);
                        expected.Insert(index, next);
                        next++;
                        break;
                    case 2:
                        int[] items = Enumerable.Range(next, rnd.Next(1, 20)).ToArray();
                        list.InsertRange(index, items);
                        expected.InsertRange(index, items);
                        next += items.Length;
                        break;
                    case 3:
                        int count = rnd.Next(expected.Count - index + 1);
                        list.RemoveRange(index, count);
                        expected.RemoveRange(index, count);
                        break;
                }

                AssertSameContent(expected, list);
            }
        }

        private static void AssertSameContent(List<int> expected, BulkEditList<int> actual)
        {
            var enumerated = new List<int>();
            foreach (int item in actual)
            {
                enumerated.Add(item);
            }

            CollectionAssert.AreEqual(expected, enumerated);
            CollectionAssert.AreEqual(expected, Enumerable.Range(0, actual.Count).Select(i => actual[i]));
            foreach (int i in new[] { 0, expected.Count / 2, expected.Count - 1 })
            {
                if (i >= 0 && i < expected.Count)
                {
                    Assert.AreEqual(i, actual.IndexOf(expected[i]));
                }
            }
        }

        [Test]
        public void MassAddTest_BulkList()
        {
            var list = new BulkEditList<int>();

            for (int i = 0; i < 100; i++)
            {
                list.AddRange(Enumerable.Range(1, 1000));
            }

            Assert.AreEqual(100000, list.Count);
        }

        [Test]
        public void MassAddTest_List()
        {
            var list = new List<int>();

            for (int i = 0; i < 100; i++)
            {
                list.AddRange(Enumerable.Range(1, 1000));
            }

            Assert.AreEqual(100000, list.Count);
        }

        [Test]
        public void MassInsertTest_BulkList()
        {
            var list = new BulkEditList<int>();

            for (int i = 0; i < 100; i++)
            {
                list.InsertRange(0, Enumerable.Range(1, 1000));
            }

            Assert.AreEqual(100000, list.Count);
        }

        [Test]
        public void MassInsertTest_List()
        {
            var list = new List<int>();

            for (int i = 0; i < 100; i++)
            {
                list.InsertRange(0, Enumerable.Range(1, 1000));
            }

            Assert.AreEqual(100000, list.Count);
        }

        [Test]
        public void MassInsertOrAddTest_BulkList()
        {
            var rnd = new Random();
            var list = new BulkEditList<int>();

            list.AddRange(Enumerable.Range(1, 10000));
            for (int i = 0; i < 1000; i++)
            {
                switch (rnd.Next() % 4)
                {
                    case 0:
                        list.AddRange(Enumerable.Range(1, 1000));
                        break;
                    case 1:
                        list.InsertRange(0, Enumerable.Range(1, 1000));
                        break;
                    case 2:
                        list.RemoveRange(500);
                        break;
                    case 3:
                        list.RemoveRange(0, 500);
                        break;
                }
            }

            Assert.AreEqual(1, 1);
        }

        [Test]
        public void MassInsertOrAddTest_List()
        {
            var rnd = new Random();
            var list = new List<int>();

            list.AddRange(Enumerable.Range(1, 10000));
            for (int i = 0; i < 1000; i++)
            {
                switch (rnd.Next() % 4)
                {
                    case 0:
                        list.AddRange(Enumerable.Range(1, 1000));
                        break;
                    case 1:
                        list.InsertRange(0, Enumerable.Range(1, 1000));
                        break;
                    case 2:
                        list.RemoveRange(list.Count - 500, 500);
                        break;
                    case 3:
                        list.RemoveRange(0, 500);
                        break;
                }
            }

            Assert.AreEqual(1, 1);
        }
    }
}
