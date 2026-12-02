using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace SparkleXrm.Tasks.Tests
{
    [TestClass]
    public class DeprecatedNameTests
    {
        [Obsolete("Replaced by CurrentPlugin")]
        public class ObsoletePlugin
        {
        }

        public class CurrentPlugin
        {
        }

        [TestMethod]
        [TestCategory("Unit Tests")]
        public void ApplyAddsPrefixOnce()
        {
            Assert.AreEqual("[Deprecated] Plugins.Account", DeprecatedName.Apply("Plugins.Account", true));
            Assert.AreEqual("[Deprecated] Plugins.Account", DeprecatedName.Apply("[Deprecated] Plugins.Account", true));
        }

        [TestMethod]
        [TestCategory("Unit Tests")]
        public void ApplyRemovesPrefixWhenNotDeprecated()
        {
            Assert.AreEqual("Plugins.Account", DeprecatedName.Apply("[Deprecated] Plugins.Account", false));
            Assert.AreEqual("Plugins.Account", DeprecatedName.Apply("Plugins.Account", false));
            Assert.IsNull(DeprecatedName.Apply(null, true));
        }

        [TestMethod]
        [TestCategory("Unit Tests")]
        public void IsObsoleteReadsAttributeFromMetadataLoadContext()
        {
            var path = typeof(DeprecatedNameTests).Assembly.Location;
            using (var context = Reflection.CreateContext(path))
            {
                var assembly = context.LoadFromAssemblyPath(path);

                Assert.IsTrue(DeprecatedName.IsObsolete(assembly.GetType(typeof(ObsoletePlugin).FullName, true)));
                Assert.IsFalse(DeprecatedName.IsObsolete(assembly.GetType(typeof(CurrentPlugin).FullName, true)));
            }
        }
    }
}
