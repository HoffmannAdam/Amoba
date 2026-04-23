using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Amoba
{
    public class Allapot
    {
        public string Jatekos1 { get; set; }
        public string Jatekos2 { get; set; }
        public char[,] JatekTer { get; set; }

        public Allapot(string jatekos1, string jatekos2, char[,] jatekTer)
        {
            Jatekos1 = jatekos1;
            Jatekos2 = jatekos2;
            JatekTer = jatekTer;
        }

        public void LepesJelolese(int sor, int oszlop)
        {
            int xCount = 0, oCount = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (JatekTer[i, j] == 'X')
                    {
                        xCount++;
                    }
                    else if (JatekTer[i, j] == 'O')
                    {
                        oCount++;
                    }
                }
            }

            char jel = (xCount <= oCount) ? 'X' : 'O';
            JatekTer[sor, oszlop] = jel;
        }

        public int AllapotEllenorzese()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j <= 1; j++)
                {
                    if (JatekTer[i, j] != '_' && JatekTer[i, j] == JatekTer[i, j + 1] && JatekTer[i, j] == JatekTer[i, j + 2] && JatekTer[i, j] == JatekTer[i, j + 3])
                    {
                        return JatekTer[i, j] == 'X' ? 1 : 2;
                    }
                }
            }

            for (int j = 0; j < 5; j++)
            {
                for (int i = 0; i <= 1; i++)
                {
                    if (JatekTer[i, j] != '_' && JatekTer[i, j] == JatekTer[i + 1, j] && JatekTer[i, j] == JatekTer[i + 2, j] && JatekTer[i, j] == JatekTer[i + 3, j])
                    {
                        return JatekTer[i, j] == 'X' ? 1 : 2;
                    }
                }
            }

            for (int i = 0; i <= 1; i++)
            {
                for (int j = 0; j <= 1; j++)
                {
                    if (JatekTer[i, j] != '_' && JatekTer[i, j] == JatekTer[i + 1, j + 1] && JatekTer[i, j] == JatekTer[i + 2, j + 2] && JatekTer[i, j] == JatekTer[i + 3, j + 3])
                    {
                        return JatekTer[i, j] == 'X' ? 1 : 2;
                    }
                }
            }

            for (int i = 0; i <= 1; i++)
            {
                for (int j = 3; j < 5; j++)
                {
                    if (JatekTer[i, j] != '_' && JatekTer[i, j] == JatekTer[i + 1, j - 1] && JatekTer[i, j] == JatekTer[i + 2, j - 2] && JatekTer[i, j] == JatekTer[i + 3, j - 3])
                    {
                        return JatekTer[i, j] == 'X' ? 1 : 2;
                    }
                }
            }

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (JatekTer[i, j] == '_')
                    {
                        return -1;
                    }
                }
            }
            return 0;
        }
    }
}
