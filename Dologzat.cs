using NUnit.Framework.Constraints;

namespace DolgozatProject
{
    public class Dologzat
    {
        private List<int> pontok;

        public Dologzat()
        {
            pontok = new List<int>();
        }

        internal List<int> Pontok { get => pontok; }


        internal void PontFelvesz(int x)
        {
            if (x < -1)
            {
                throw new ArgumentException("Túl kicsi pontszám lett megadva");
            }
            else if (x > 100)
            {
                throw new ArgumentException("Túl nagy pontszám lett megadva");
            }
            Pontok.Add(x);
        }

        internal bool MindenkiMegirta()
        {
            if (Pontok.Count == 0) throw new ArgumentException("Nincs tanulo pontok");
            if (Pontok.Contains(-1))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        internal int Bukas()
        {
            int visszaAd = 0;
            foreach (var item in Pontok)
            {
                if (item >= 0 && item < 50)
                {
                    visszaAd++;
                }
            }
            return visszaAd;
        }

        internal int Elegseges()
        {
            int visszaAd = 0;
            foreach (var item in Pontok)
            {
                if (item >= 50 && item <= 60)
                {
                    visszaAd++;
                }
            }
            return visszaAd;
        }

        internal int Kozepes()
        {
            int visszaAd = 0;
            foreach (var item in Pontok)
            {
                if (item > 60 && item <= 70)
                {
                    visszaAd++;
                }
            }
            return visszaAd;
        }

        internal int Jo()
        {
            int visszaAd = 0;
            foreach (var item in Pontok)
            {
                if (item > 70 && item <= 80)
                {
                    visszaAd++;
                }
            }
            return visszaAd;
        }

        internal int Jeles()
        {
            int visszaAd = 0;
            foreach (var item in Pontok)
            {
                if (item > 80)
                {
                    visszaAd++;
                }
            }
            return visszaAd;
        }

        internal bool Gyanus(int kivalok)
        {
            if(kivalok<0)
            {
                throw new ArgumentException("Érvénytelen kivalok szama.");
            }
            if(Jeles() > kivalok)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        internal bool Ervenytelen()
        {
            int nemirtdolozatok = 0;
            foreach (var item in Pontok)
            {
                if(item == -1)
                {
                    nemirtdolozatok++;
                }
            }
            if(nemirtdolozatok > Pontok.Count / 2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
