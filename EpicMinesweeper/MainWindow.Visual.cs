using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace EpicMinesweeper
{
    public partial class MainWindow : Window
    {
        private string _currentTheme = "dark";

        private void ApplyTheme(string theme)
        {
            _currentTheme = theme;

            switch (theme)
            {
                case "light":
                    SetColor("BgBrush", Color.FromRgb(235, 235, 245));
                    SetColor("PanelBrush", Color.FromRgb(255, 255, 255));
                    SetColor("PanelBorderBrush", Color.FromRgb(200, 200, 220));
                    SetColor("TextBrush", Color.FromRgb(20, 20, 35));
                    SetColor("TextMutedBrush", Color.FromRgb(90, 90, 115));
                    SetColor("AccentBrush", Color.FromRgb(30, 100, 220));
                    SetColor("AccentHoverBrush", Color.FromRgb(10, 75, 190));
                    SetColor("CellUnrevBrush", Color.FromRgb(205, 208, 230));
                    SetColor("CellUnrevHovBrush", Color.FromRgb(175, 185, 215));
                    SetColor("CellRevBrush", Color.FromRgb(230, 232, 245));
                    SetColor("CellBorderBrush", Color.FromRgb(185, 188, 210));
                    SetColor("StatCardBrush", Color.FromRgb(244, 244, 250));
                    SetColor("SeparatorBrush", Color.FromRgb(210, 210, 225));
                    DrawTextureCanvas(theme);
                    break;

                case "green":
                    SetColor("BgBrush", Color.FromRgb(14, 30, 14));
                    SetColor("PanelBrush", Color.FromRgb(18, 40, 18));
                    SetColor("PanelBorderBrush", Color.FromRgb(35, 75, 35));
                    SetColor("TextBrush", Color.FromRgb(195, 235, 185));
                    SetColor("TextMutedBrush", Color.FromRgb(110, 165, 100));
                    SetColor("AccentBrush", Color.FromRgb(80, 185, 90));
                    SetColor("AccentHoverBrush", Color.FromRgb(55, 155, 65));
                    SetColor("CellUnrevBrush", Color.FromRgb(30, 68, 28));
                    SetColor("CellUnrevHovBrush", Color.FromRgb(50, 110, 48));
                    SetColor("CellRevBrush", Color.FromRgb(16, 36, 14));
                    SetColor("CellBorderBrush", Color.FromRgb(50, 110, 45));
                    SetColor("StatCardBrush", Color.FromRgb(18, 42, 16));
                    SetColor("SeparatorBrush", Color.FromRgb(35, 75, 30));
                    DrawTextureCanvas(theme);
                    break;

                default:
                    SetColor("BgBrush", Color.FromRgb(15, 15, 19));
                    SetColor("PanelBrush", Color.FromRgb(26, 26, 36));
                    SetColor("PanelBorderBrush", Color.FromRgb(46, 46, 66));
                    SetColor("TextBrush", Color.FromRgb(232, 232, 240));
                    SetColor("TextMutedBrush", Color.FromRgb(106, 106, 136));
                    SetColor("AccentBrush", Color.FromRgb(74, 126, 255));
                    SetColor("AccentHoverBrush", Color.FromRgb(107, 150, 255));
                    SetColor("CellUnrevBrush", Color.FromRgb(37, 37, 53));
                    SetColor("CellUnrevHovBrush", Color.FromRgb(55, 55, 85));
                    SetColor("CellRevBrush", Color.FromRgb(20, 20, 30));
                    SetColor("CellBorderBrush", Color.FromRgb(58, 58, 85));
                    SetColor("StatCardBrush", Color.FromRgb(22, 22, 31));
                    SetColor("SeparatorBrush", Color.FromRgb(46, 46, 66));
                    DrawTextureCanvas(theme);
                    break;
            }

            UpdateThemeButtonStyles();
            if (buttons != null) RefreshRevealedCells();
        }

        private void SetColor(string key, Color color)
        {
            Resources[key] = new SolidColorBrush(color);
        }

        private void UpdateThemeButtonStyles()
        {
            var accent = (SolidColorBrush)FindResource("AccentBrush");
            var panel = (SolidColorBrush)FindResource("PanelBorderBrush");
            var textM = (SolidColorBrush)FindResource("TextMutedBrush");

            SetThemeBtn(BtnThemeDark, "dark", accent, panel, textM);
            SetThemeBtn(BtnThemeLight, "light", accent, panel, textM);
            SetThemeBtn(BtnThemeGreen, "green", accent, panel, textM);
        }

        private void SetThemeBtn(Button btn, string themeId, SolidColorBrush accent, SolidColorBrush border, SolidColorBrush textMuted)
        {
            bool active = _currentTheme == themeId;
            btn.Background = active ? accent : Brushes.Transparent;
            btn.Foreground = active ? Brushes.White : textMuted;
            btn.BorderBrush = active ? accent : border;
            btn.BorderThickness = new Thickness(1);
        }

        private void DrawTextureCanvas(string theme)
        {
            ThemeTextureCanvas.Children.Clear();
            if (theme != "green") return;

            var rand = new Random(42);
            for (int i = 0; i < 120; i++)
            {
                double x = rand.NextDouble() * 2000;
                double y = rand.NextDouble() * 1200;
                double h = 18 + rand.NextDouble() * 28;
                double w = 1 + rand.NextDouble() * 1.5;
                byte gr = (byte)(30 + rand.Next(40));

                var line = new Line
                {
                    X1 = x,
                    Y1 = y,
                    X2 = x + (rand.NextDouble() - 0.5) * 6,
                    Y2 = y - h,
                    Stroke = new SolidColorBrush(Color.FromArgb(55, 20, (byte)(gr + 80), 20)),
                    StrokeThickness = w,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                };
                ThemeTextureCanvas.Children.Add(line);
            }

            for (int i = 0; i < 30; i++)
            {
                double x = rand.NextDouble() * 2000;
                double y = rand.NextDouble() * 1200;
                var dot = new Ellipse
                {
                    Width = 3,
                    Height = 3,
                    Fill = new SolidColorBrush(Color.FromArgb(60, 80, 200, 80)),
                };
                Canvas.SetLeft(dot, x);
                Canvas.SetTop(dot, y);
                ThemeTextureCanvas.Children.Add(dot);
            }
        }

        private Brush GetNumberBrush(int val)
        {
            switch (_currentTheme)
            {
                case "light":
                    switch (val)
                    {
                        case 1: return new SolidColorBrush(Color.FromRgb(0, 90, 200));
                        case 2: return new SolidColorBrush(Color.FromRgb(0, 140, 40));
                        case 3: return new SolidColorBrush(Color.FromRgb(200, 30, 30));
                        case 4: return new SolidColorBrush(Color.FromRgb(100, 0, 160));
                        case 5: return new SolidColorBrush(Color.FromRgb(160, 50, 0));
                        case 6: return new SolidColorBrush(Color.FromRgb(0, 140, 160));
                        case 7: return new SolidColorBrush(Color.FromRgb(160, 0, 80));
                        default: return new SolidColorBrush(Color.FromRgb(60, 60, 60));
                    }
                case "green":
                    switch (val)
                    {
                        case 1: return new SolidColorBrush(Color.FromRgb(120, 230, 100));
                        case 2: return new SolidColorBrush(Color.FromRgb(200, 240, 100));
                        case 3: return new SolidColorBrush(Color.FromRgb(255, 160, 60));
                        case 4: return new SolidColorBrush(Color.FromRgb(255, 100, 100));
                        case 5: return new SolidColorBrush(Color.FromRgb(255, 80, 180));
                        case 6: return new SolidColorBrush(Color.FromRgb(100, 230, 230));
                        case 7: return new SolidColorBrush(Color.FromRgb(210, 180, 255));
                        default: return new SolidColorBrush(Color.FromRgb(220, 220, 200));
                    }
                default:
                    switch (val)
                    {
                        case 1: return new SolidColorBrush(Color.FromRgb(88, 196, 248));
                        case 2: return new SolidColorBrush(Color.FromRgb(123, 230, 123));
                        case 3: return new SolidColorBrush(Color.FromRgb(255, 123, 123));
                        case 4: return new SolidColorBrush(Color.FromRgb(181, 155, 255));
                        case 5: return new SolidColorBrush(Color.FromRgb(255, 159, 123));
                        case 6: return new SolidColorBrush(Color.FromRgb(123, 220, 255));
                        case 7: return new SolidColorBrush(Color.FromRgb(255, 179, 222));
                        default: return new SolidColorBrush(Color.FromRgb(224, 224, 224));
                    }
            }
        }
    }
}