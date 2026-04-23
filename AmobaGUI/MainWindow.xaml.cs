using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace AmobaGUI
{
    public partial class MainWindow : Window
    {
        private Button[,] cellak = new Button[5, 5];
        private int lepesek = 0;

        private char[,] mintaAllapot = new char[5, 5]
        {
            { '_', '_', '_', '_', '_' },
            { '_', 'X', '_', '_', '_' },
            { '_', 'O', 'X', 'X', '_' },
            { '_', 'O', '_', 'O', '_' },
            { '_', '_', '_', '_', '_' }
        };

        public MainWindow()
        {
            InitializeComponent();
            CellakOsszerendelse();
            AllapotBetoltese(mintaAllapot);
            UpdateMentesGomb();
        }

        private void CellakOsszerendelse()
        {
            cellak[0, 0] = btn00; cellak[0, 1] = btn01; cellak[0, 2] = btn02; cellak[0, 3] = btn03; cellak[0, 4] = btn04;
            cellak[1, 0] = btn10; cellak[1, 1] = btn11; cellak[1, 2] = btn12; cellak[1, 3] = btn13; cellak[1, 4] = btn14;
            cellak[2, 0] = btn20; cellak[2, 1] = btn21; cellak[2, 2] = btn22; cellak[2, 3] = btn23; cellak[2, 4] = btn24;
            cellak[3, 0] = btn30; cellak[3, 1] = btn31; cellak[3, 2] = btn32; cellak[3, 3] = btn33; cellak[3, 4] = btn34;
            cellak[4, 0] = btn40; cellak[4, 1] = btn41; cellak[4, 2] = btn42; cellak[4, 3] = btn43; cellak[4, 4] = btn44;
        }

        private void AllapotBetoltese(char[,] allapot)
        {
            int xDb = 0, oDb = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    char c = allapot[i, j];
                    cellak[i, j].Content = c == '_' ? "" : c.ToString();
                }
            }

            lepesek = xDb + oDb;
        }

        private void Cella_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Content?.ToString() != "") return;

            string jel = (lepesek % 2 == 0) ? "X" : "O";
            btn.Content = jel;

            lepesek++;
        }

        private void Players_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateMentesGomb();
        }

        private void UpdateMentesGomb()
        {
            bool aktiv = !string.IsNullOrWhiteSpace(txtJatekos1?.Text) && !string.IsNullOrWhiteSpace(txtJatekos2?.Text) && !string.IsNullOrWhiteSpace(txtFajlNev?.Text);

            if (btnMentes != null)
            {
                btnMentes.IsEnabled = aktiv;
                btnMentes.Opacity = aktiv ? 1.0 : 0.4;
            }
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            string fajlNev = txtFajlNev.Text.Trim();

            string[] sorok = new string[6];
            sorok[0] = $"{txtJatekos1.Text};{txtJatekos2.Text}";

            for (int i = 0; i < 5; i++)
            {
                string[] sor = new string[5];

                for (int j = 0; j < 5; j++)
                {
                    string tartalom = cellak[i, j].Content?.ToString() ?? "";
                    sor[j] = string.IsNullOrEmpty(tartalom) ? "_" : tartalom;
                }
                sorok[i + 1] = string.Join(";", sor);
            }

            File.WriteAllLines(fajlNev, sorok, System.Text.Encoding.UTF8);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    cellak[i, j].Content = "";
                }
            }

            lepesek = 0;

            MessageBox.Show($"Mentés sikeres: {fajlNev}", "Mentés", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
