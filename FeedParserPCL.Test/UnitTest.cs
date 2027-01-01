using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FeedParserPCL.Test {
    [TestFixture]
    public class UnitTest {
        [TestCase ("")]
        [TestCase ("<pubDate/>")]
        [TestCase ("<pubDate>not a date</pubDate>")]
        public void TestRssOptionalDate(string date) {
            var feed = "<rss version='2.0'><channel><item><title>First</title>" +
                "<description>Text</description><link>https://example.org/1</link>" + date +
                "</item><item><title>Second</title><description>More</description>" +
                "<link>https://example.org/2</link><pubDate>2019-01-01T12:00:00</pubDate>" +
                "</item></channel></rss>";
            var items = FeedParser.Parse (feed, FeedType.Rss).ToArray ();
            Assert.AreEqual (DateTime.MinValue, items[0].PublishDate);
            Assert.AreEqual (new DateTime (2019, 1, 1, 12, 0, 0), items[1].PublishDate);
        }

        [TestCase (".rss", FeedType.Rss, Result = 26, Description = "Test RSS")]
        [TestCase (".xml", FeedType.Atom, Result = 4, Description = "Test ATOM")]
        [TestCase (".rdf", FeedType.Rdf, Result = 10, Description = "Test RDF")]
        public int TestFromLocal(string extension, FeedType type) {
            var content = File.ReadAllText (Path.Combine (
                AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\File\test" + extension));
            return FeedParser.Parse (content, type).Count ();
        }
    }
}
