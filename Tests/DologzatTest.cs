using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.Tests
{
    [TestFixture]
    internal class DologzatTest
    {
        Dologzat d;
        [SetUp]
        public void SetUp() 
        {
            d  = new Dologzat();
        }
        [Test]
        public void TulNagyPontzam()
        {
            Assert.That(() => d.PontFelvesz(101), Throws.ArgumentException);
        }
        [Test]
        public void TulKisPontzam()
        {
            Assert.That(() => d.PontFelvesz(-2), Throws.ArgumentException);
        }
        [Test]
        public void JoFelvetel()
        {
            Assert.That(() => d.PontFelvesz(10), Throws.Nothing);
        }

        [Test]
        public void MinekiMegirtaTest()
        {
            d.PontFelvesz(5);
            d.PontFelvesz(6);
            Assert.That(d.MindenkiMegirta(), Is.True);
        }
        [Test]
        public void EgyNemIrtaTest()
        {
            d.PontFelvesz(5);
            d.PontFelvesz(-1);
            Assert.That(d.MindenkiMegirta(), Is.False);
        }
        [Test]
        public void NincsDiak()
        {
            Assert.That(() => d.MindenkiMegirta(), Throws.ArgumentException);
        }


        [Test]
        public void NincsBukas()
        {
            d.PontFelvesz(55);
            Assert.That(d.Bukas(), Is.EqualTo(0));
        }

        [Test]
        public void Van1Bukas()
        {
            d.PontFelvesz(20);
            Assert.That(d.Bukas(), Is.EqualTo(1));
        }

        [Test]
        public void VanTobbBukas()
        {
            d.PontFelvesz(20);
            d.PontFelvesz(20);
            Assert.That(d.Bukas(), Is.EqualTo(2));
        }

        [Test]
        public void NincsElegseges()
        {
            d.PontFelvesz(10);
            Assert.That(d.Elegseges(), Is.EqualTo(0));
        }
        [Test]
        public void Van1Elegseges()
        {
            d.PontFelvesz(10);
            d.PontFelvesz(55);
            Assert.That(d.Elegseges(), Is.EqualTo(1));
        }
        [Test]
        public void VanTobbElegseges()
        {
            d.PontFelvesz(10);
            d.PontFelvesz(55);
            d.PontFelvesz(55);
            Assert.That(d.Elegseges(), Is.EqualTo(2));
        }

        [Test]
        public void NincsKozepes()
        {
            d.PontFelvesz(1);
            Assert.That(d.Kozepes(), Is.EqualTo(0));
        }

        [Test]
        public void Van1Kozepes()
        {
            d.PontFelvesz(1);
            d.PontFelvesz(65);
            Assert.That(d.Kozepes(), Is.EqualTo(1));
        }

        [Test]
        public void VanTobbKozepes()
        {
            d.PontFelvesz(1);
            d.PontFelvesz(66);
            d.PontFelvesz(65);
            Assert.That(d.Kozepes(), Is.EqualTo(2));
        }

        [Test]
        public void NincsJo()
        {
            d.PontFelvesz(1);
            Assert.That(d.Jo(), Is.EqualTo(0));
        }

        [Test]
        public void Van1Jo()
        {
            d.PontFelvesz(1);
            d.PontFelvesz(75);
            Assert.That(d.Jo(), Is.EqualTo(1));
        }
        [Test]
        public void TobbJo()
        {
            d.PontFelvesz(1);
            d.PontFelvesz(75);
            d.PontFelvesz(75);
            Assert.That(d.Jo(), Is.EqualTo(2));
        }

        [Test]
        public void NincsJeles()
        {
            d.PontFelvesz(1);
            Assert.That(d.Jeles(), Is.EqualTo(0));
        }
        [Test]
        public void Van1Jeles()
        {
            d.PontFelvesz(1);
            d.PontFelvesz(85);
            Assert.That(d.Jeles(), Is.EqualTo(1));
        }
        [Test]
        public void VanTobbJeles()
        {
            d.PontFelvesz(1);
            d.PontFelvesz(85);
            d.PontFelvesz(85);
            Assert.That(d.Jeles(), Is.EqualTo(2));
        }

        [Test]
        public void KisSzerloErtekBukas()
        {
            d.PontFelvesz(0);
            Assert.That(d.Bukas, Is.EqualTo(1));
        }
        [Test]
        public void NagySzerloErtekBukas()
        {
            d.PontFelvesz(50);
            Assert.That(d.Bukas, Is.EqualTo(0));
        }

        [Test]
        public void KisSzerloErtekElegseges()
        {
            d.PontFelvesz(50);
            Assert.That(d.Elegseges, Is.EqualTo(1));
        }
        [Test]
        public void NagySzerloErtekElegseges()
        {
            d.PontFelvesz(60);
            Assert.That(d.Elegseges, Is.EqualTo(1));
        }
        [Test]
        public void KisSzerloErtekKozepes()
        {
            d.PontFelvesz(60);
            Assert.That(d.Kozepes, Is.EqualTo(0));
        }
        [Test]
        public void NagySzerloErtekKozepes()
        {
            d.PontFelvesz(70);
            Assert.That(d.Kozepes, Is.EqualTo(1));
        }
        [Test]
        public void KisSzerloErtekJo()
        {
            d.PontFelvesz(70);
            Assert.That(d.Jo, Is.EqualTo(0));
        }
        [Test]
        public void NagySzerloErtekJo()
        {
            d.PontFelvesz(80);
            Assert.That(d.Jo, Is.EqualTo(1));
        }

        [Test]
        public void GyanusIgaz()
        {
            d.PontFelvesz(99);
            d.PontFelvesz(99);
            Assert.That(d.Gyanus(1), Is.True);
        }
        [Test]
        public void GyanusHamis()
        {
            d.PontFelvesz(99);
            d.PontFelvesz(99);
            Assert.That(d.Gyanus(2), Is.False);
        }
        [Test]
        public void GyanusArgument()
        {
            d.PontFelvesz(99);
            Assert.That(() => d.Gyanus(-1), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void ErvenytelenIgaz()
        {
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(67);
            Assert.That(d.Ervenytelen(), Is.True);
        }
        [Test]
        public void ErvenytelenHamis()
        {
            d.PontFelvesz(-1);
            d.PontFelvesz(67);
            d.PontFelvesz(67);
            Assert.That(d.Ervenytelen(), Is.False);
        }
        [Test]
        public void ErvenytelenHamisPont50()
        {
            d.PontFelvesz(-1);
            d.PontFelvesz(67);
            Assert.That(d.Ervenytelen(), Is.False);
        }
    }
}
