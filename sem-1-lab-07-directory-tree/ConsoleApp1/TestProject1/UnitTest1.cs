
using System;
using NUnit.Framework;

namespace sem_1_lab_07.Tests
{
    [TestFixture]
    public class TreeBuilderTests
    {
        [Test]
        public void BuildTree_CreatesCorrectTree()
        {
            string[] lines =
            {
                "A",
                "",
                "BEGIN B",
                "BEGIN C",
                "END",
                "",
                "BEGIN D",
                "END",
                "END",
                "",
                "BEGIN E",
                "END"
            };

            string expected =
                "A" + Environment.NewLine +
                "├─B" + Environment.NewLine +
                "│ ├─C" + Environment.NewLine +
                "│ └─D" + Environment.NewLine +
                "└─E" + Environment.NewLine;

            string actual = Program.BuildTree(lines);

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void BuildTree_HandlesNestedDirectories()
        {
            string[] lines =
            {
                "A",
                "BEGIN B",
                "BEGIN C",
                "BEGIN D",
                "END",
                "END",
                "END"
            };

            string expected =
                "A" + Environment.NewLine +
                "└─B" + Environment.NewLine +
                "  └─C" + Environment.NewLine +
                "    └─D" + Environment.NewLine;

            string actual = Program.BuildTree(lines);

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void BuildTree_HandlesSeveralDirectories()
        {
            string[] lines =
            {
                "A",
                "BEGIN B",
                "END",
                "BEGIN C",
                "END",
                "BEGIN D",
                "END"
            };

            string expected =
                "A" + Environment.NewLine +
                "├─B" + Environment.NewLine +
                "├─C" + Environment.NewLine +
                "└─D" + Environment.NewLine;

            string actual = Program.BuildTree(lines);

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void BuildTree_HandlesEmptyLines()
        {
            string[] lines =
            {
                "A",
                "",
                "",
                "BEGIN B",
                "",
                "END"
            };

            string expected =
                "A" + Environment.NewLine +
                "└─B" + Environment.NewLine;

            string actual = Program.BuildTree(lines);

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void BuildTree_ThrowsExceptionForEmptyArray()
        {
            string[] lines = { };

            Assert.Throws<ArgumentException>(() =>
                Program.BuildTree(lines));
        }

        [Test]
        public void BuildTree_ThrowsExceptionForNull()
        {
            Assert.Throws<ArgumentException>(() =>
                Program.BuildTree(null));
        }

        [Test]
        public void BuildTree_CanBeCalledSeveralTimes()
        {
            string[] firstLines =
            {
                "A",
                "BEGIN B",
                "END"
            };

            string[] secondLines =
            {
                "X",
                "BEGIN Y",
                "END"
            };

            string firstResult = Program.BuildTree(firstLines);
            string secondResult = Program.BuildTree(secondLines);

            string expected =
                "X" + Environment.NewLine +
                "└─Y" + Environment.NewLine;

            Assert.That(secondResult, Is.EqualTo(expected));
        }
    }
}
