using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Mineswepeer
{
    public class Policko
    {
        public int x { get; }
        public int y { get; }
        public bool jeMina { get;}
        public Button batn;
        public TextBlock tb;
        public MainWindow m;
        public bool JeOdkryty { get; set;  }
        public bool MaVlajku { get; set;  }
        public Policko(bool jeMina, int x, int y, Grid gr, MainWindow m)
        {
            this.x = x;
            this.y = y;
            this.jeMina = jeMina;
            this.m = m;
            JeOdkryty = false;
            tb = new TextBlock();
            batn = new Button
            {
                Content = tb,
                Tag = this 
            };
            tb.FontWeight = FontWeights.Bold;
            tb.FontSize = 18;
            Grid.SetColumn(batn, x);
            Grid.SetRow(batn, y);
            gr.Children.Add(batn);
            batn.Click += Odkryj;
        }
        public static void Odkryj(object sender, RoutedEventArgs e)// jenom tuhle metodu delalo ai protoze jsem nevedel jak se prihlasit ke kliknuti
        {
            if (sender is Button kliknuteTlacitko && kliknuteTlacitko.Tag is Policko policko)
            {
                policko.OdkryjPolicko();
            }
        }

        void Switch(int cislo)
        {
            if (cislo == 0)
            {
                tb.Text = "";
                m.OdkryjVsechnaPolickaKolem(x, y);
            }
            else if (cislo == 1)
            {
                tb.Foreground = System.Windows.Media.Brushes.Red;
            }
            else if (cislo == 2)
            {
                tb.Foreground = System.Windows.Media.Brushes.Green;
            }
            else if (cislo == 3)
            {
                tb.Foreground = System.Windows.Media.Brushes.Blue;
            }
            else if (cislo == 4)
            {
                tb.Foreground = System.Windows.Media.Brushes.Purple;
            }
            else if (cislo == 5)
            {
                tb.Foreground = System.Windows.Media.Brushes.Yellow;
            }
            else if (cislo == 6)
            {
                tb.Foreground = System.Windows.Media.Brushes.RosyBrown;
            }
            else if (cislo == 7)
            {
                tb.Foreground = System.Windows.Media.Brushes.Navy;
            }
            else if (cislo == 8)
            {
                tb.Foreground = System.Windows.Media.Brushes.Gainsboro;
            }
        }
        public void OdkryjPolicko()
        {
            if (m.Odkryvani)
            {
                batn.IsEnabled = false;
                JeOdkryty = true;
                if (jeMina)
                {
                    tb.Foreground = System.Windows.Media.Brushes.Black;
                    tb.Text = "💣";
                }
                else
                {
                    int cislo = m.ZjistiMinyKolemSebe(x, y);
                    tb.Text = cislo.ToString();
                    Switch(cislo);
                }
            }
            else
            {
                if (MaVlajku)
                {
                    MaVlajku = false;
                    tb.Text = "";
                }
                else
                {
                    MaVlajku = true;
                    tb.Foreground = System.Windows.Media.Brushes.Red;
                    tb.Text = "🚩";
                }
            }
        }
    }
}
