using Microsoft.VisualStudio.TestTools.UnitTesting;
using HumanLibrary;

namespace HumanLibraryTests
{
    [TestClass]
    public class PersonTests
    {
        [TestMethod]
        public void CalculateBMI_CorrectValues_ReturnsExpectedResult()
        {
            
            Person person = new Person(25, "Male", 2.0, 80, "UA", "None", "Dev", "ID123");
            double result = person.CalculateBMI();
            Assert.AreEqual(20.0, result, 0.001);
        }

        [TestMethod]
        public void StudentConstructor_SetsPropertiesCorrectly()
        {
            Student st = new Student(19, "M", 1.70, 60, "UA", "-", "St", "ID", "123", "Group-A");

            Assert.AreEqual("Group-A", st.Group);
            Assert.AreEqual(19, st.Age);
        }
    }
}