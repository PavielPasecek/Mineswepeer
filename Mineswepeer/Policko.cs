using System;
using System.Collections.Generic;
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

        public void OdkryjPolicko()
        {
            batn.IsEnabled = false;
            JeOdkryty = true;

            if (jeMina)
            {
                tb.Text = "💣";
            }
            else
            {
                int cislo = m.ZjistiMinyKolemSebe(x, y);
                tb.Text = cislo.ToString();
                if (cislo == 0)
                {
                    m.OdkryjVsechnaPolickaKolem(x,y);
                }
            }
        }
    }
}
