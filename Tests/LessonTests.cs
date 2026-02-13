using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using Source.Data.Models;

namespace Tests
{
    public class LessonTests
    {
        [Test]
        public void Constructor_ValidData_ShouldCreateLesson()
        {

            var lesson = new Lesson("Math", "John Doe", 45);

            Assert.Multiple(() =>
            {
                Assert.That(lesson.SubjectName, Is.EqualTo("Math"));
                Assert.That(lesson.DurationInMinutes, Is.EqualTo(45));
            });
        }

        [Test]
        public void Constructor_NegativeDuration_ShouldThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Lesson("Fizyka", "Nowak", -15));
        }
        [Test]
        public void Constructor_WhenDurationNotProvided_ShouldUseDefault45Minutes()
        {
            var lesson = new Lesson("History", "Harry Smith");

            Assert.That(lesson.DurationInMinutes, Is.EqualTo(45));
        }
    }
}