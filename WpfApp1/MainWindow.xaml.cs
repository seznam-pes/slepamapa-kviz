using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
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
using static System.Formats.Asn1.AsnWriter;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int skore = 0;
        private string spravneMesto;
        private bool rezimUpravy = false;

        List<MapPoint> points = new List<MapPoint>()
        {
            new MapPoint("Praha", 0.3529, 0.3869),
            new MapPoint("Brno", 0.6838, 0.7397),
            new MapPoint("Ostrava", 0.9059, 0.4720),
            new MapPoint("Olomouc", 0.7521, 0.5572),
        };

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LaunchQuiz();
            QuizCities();
            DrawPoints();
        }

        private void LaunchQuiz()
        {
            MessageBoxResult dr = MessageBox.Show("Ano = Kvíz, Ne = Režim úpravy mapy",
                                  "Chcete spustit kvíz?", MessageBoxButton.YesNo);
            switch (dr)
            {
                case MessageBoxResult.Yes:
                    rezimUpravy = false;
                    break;

                case MessageBoxResult.No:
                    rezimUpravy = true;
                    break;
            }

        }

        private void MapImage_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!rezimUpravy)
            {
                return;
            }
            DrawPoints();
        }

        void DrawPoints()
        {
            OverlayCanvas.Children.Clear();

            foreach (var point in points)
            {
                double x = MapImage.ActualWidth * point.XPercent;
                double y= MapImage.ActualHeight * point.YPercent;

                Button btn = new Button()
                {
                    Content = point.Name,
                    Tag = point
                };

                btn.Click += ButtonClick;

                Canvas.SetLeft(btn, x);
                Canvas.SetTop(btn, y);

                OverlayCanvas.Children.Add(btn);
            }
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            MapPoint point = btn.Tag as MapPoint;

            MessageBox.Show(point.Name);
        }
        private void MapImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!rezimUpravy)
            {
                return;
            }
            var pos = e.GetPosition(MapImage);

            double xPercent = pos.X / MapImage.ActualWidth;
            double yPercent = pos.Y / MapImage.ActualHeight;

            MessageBox.Show($"{xPercent:F4} , {yPercent:F4}");
        }

        public void QuizCities()
        {
            if (rezimUpravy)
            {
                return;
            }
            List<string> mesta = new List<string>();
            foreach(var mesto in points)
            {
                mesta.Add(mesto.Name);
            };

            var nahoda = new Random();
            int randMestoInt = nahoda.Next(mesta.Count);
            spravneMesto = mesta[randMestoInt];
            MessageBox.Show($"Najdi na mapě {spravneMesto}");

        }

        private void ButtonClick(object sender, RoutedEventArgs e)
        {
            if (!rezimUpravy)
            {
                return;
            }
            var tlacitko = sender as Button;
            string zvoleneMesto = tlacitko.Content.ToString();

            if (zvoleneMesto == spravneMesto)
            {
                skore++;
                MessageBox.Show($"Správně! Tvé skóre je nyní {skore}.");
                QuizCities();
            }

            else
            {
                MessageBox.Show($"Špatná odpověď! Tvé skóre je {skore}.");
                QuizCities();
            }
        }
    }
}