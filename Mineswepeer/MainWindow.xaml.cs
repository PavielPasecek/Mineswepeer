using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mineswepeer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Policko> policka;
        List<Mina> miny;
        public bool Odkryvani = true;
        public MainWindow()
        {
            InitializeComponent();
            VytvorHraciPlochu(10);
        }

        bool ProhledejMiny(int x, int y)
        {
            foreach (Mina m in miny)
            {
                if (m.x == x)
                {
                    if (m.y == y)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        void VytvorHraciPlochu(int pocetmin)
        {
            policka = new List<Policko>();
            miny = new List<Mina>();
            Miny.Text = "Počet min: " + pocetmin;
            do
            {
                int x = RandomNumberGenerator.GetInt32(10);
                int y = RandomNumberGenerator.GetInt32(10);
                bool muze = ProhledejMiny(x,y);
                if (!muze)
                {
                    miny.Add(new Mina() { x = x , y = y });
                }
            }
            while (miny.Count < pocetmin);
            for (int x = 0; x < 10; x++)
            {
                for (int y = 0; y < 10; y++)
                {
                    bool jeMina = ProhledejMiny(x,y);
                    policka.Add(new Policko(jeMina, x, y, MujGrid,this));
                }
            }

        }

        public int ZjistiMinyKolemSebe(int x, int y)
        {
            int pocet = 0;
            for (int mx = Math.Clamp(x - 1,0,10); mx < Math.Clamp(x + 2,0,10); mx++)
            {
                for (int my = Math.Clamp(y - 1, 0, 10); my < Math.Clamp(y + 2, 0, 10); my++)
                {
                    bool jeMina = ProhledejMiny(mx,my);
                    if (jeMina)
                    {
                        pocet++;
                    }
                }
            }
            return pocet;
        }

        public void OdkryjVsechnaPolickaKolem(int x, int y)
        {
            for (int mx = Math.Clamp(x - 1, 0, 10); mx < Math.Clamp(x + 2, 0, 10); mx++)
            {
                for (int my = Math.Clamp(y - 1, 0, 10); my < Math.Clamp(y + 2, 0, 10); my++)
                {
                    foreach (Policko m in policka)
                    {
                        if (m.x == mx)
                        {
                            if (m.y == my)
                            {
                                if (m.JeOdkryty == false)
                                {
                                    if (!m.jeMina)
                                    {
                                        m.OdkryjPolicko();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void Rezim_Click(object sender, RoutedEventArgs e)
        {
            Odkryvani = !Odkryvani;
            Rezim.Content = "Režim: " + (Odkryvani ? "Odkrývání" : "Vlajky");
        }
    }
}