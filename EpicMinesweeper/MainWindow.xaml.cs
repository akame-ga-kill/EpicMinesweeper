using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace EpicMinesweeper
{
    public partial class MainWindow : Window
    {
        private MinesweeperEngine game;
        private Button[,] buttons;

        private int gamesPlayed = 0;
        private int gamesWon = 0;
        private int minesFoundTotal = 0;
        private int totalCellsOpened = 0;
        private int totalFlagsPlaced = 0;
        private int? bestTimeSeconds = null;

        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private DateTime _timerStart;
        private int _elapsedSeconds = 0;

        public MainWindow()
        {
            InitializeComponent();

            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            ApplyTheme("dark");
            UpdateMineCountLabel();
            StartGame_Click(null, null);
        }

        private void ThemeButton_Click(object sender, RoutedEventArgs e)
        {
            string tag = (sender as Button)?.Tag?.ToString() ?? "dark";
            ApplyTheme(tag);
        }

        private void Settings_Changed(object sender, SelectionChangedEventArgs e)
        {
            UpdateMineCountLabel();
        }

        private void UpdateMineCountLabel()
        {
            if (MineCountLabel == null || SizeCombo == null || MinesCombo == null) return;

            int r, c;
            GetSizeCols(out r, out c);
            double pct = GetMinePct();
            int mines = (int)(r * c * pct);

            MineCountLabel.Text = $"{mines} мін на {r * c} клітинок";
        }

        private void GetSizeCols(out int r, out int c)
        {
            switch (SizeCombo?.SelectedIndex ?? 1)
            {
                case 0: r = 9; c = 9; return;
                case 1: r = 16; c = 16; return;
                case 2: r = 16; c = 30; return;
                case 3: r = 20; c = 24; return;
                case 4: r = 24; c = 30; return;
                default: r = 16; c = 16; return;
            }
        }

        private double GetMinePct()
        {
            switch (MinesCombo?.SelectedIndex ?? 1)
            {
                case 0: return 0.10;
                case 2: return 0.20;
                default: return 0.15;
            }
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            StopTimer();
            _elapsedSeconds = 0;
            UpdateTimerUI();

            int r, c;
            GetSizeCols(out r, out c);
            game = new MinesweeperEngine(r, c, GetMinePct());
            gamesPlayed++;

            OverlayPanel.Visibility = Visibility.Collapsed;

            UpdateStatsUI();
            UpdateMineCountLabel();

            GameGrid.Rows = game.Rows;
            GameGrid.Columns = game.Cols;
            GameGrid.Children.Clear();
            GameGrid.Width = game.Cols * 32;
            GameGrid.Height = game.Rows * 32;

            buttons = new Button[game.Rows, game.Cols];

            for (int row = 0; row < game.Rows; row++)
            {
                for (int col = 0; col < game.Cols; col++)
                {
                    var btn = new Button
                    {
                        Style = (Style)FindResource("CellButtonStyle"),
                        Tag = new Point(row, col),
                        Width = 32,
                        Height = 32,
                    };
                    btn.SetResourceReference(Button.BackgroundProperty, "CellUnrevBrush");

                    btn.Click += Cell_Click;
                    btn.MouseRightButtonUp += Cell_RightClick;

                    btn.MouseEnter += (s, ev) =>
                    {
                        var pt = (Point)btn.Tag;
                        if (!game.IsRevealed[(int)pt.X, (int)pt.Y] && !game.IsFlagged[(int)pt.X, (int)pt.Y])
                            btn.SetResourceReference(Button.BackgroundProperty, "CellUnrevHovBrush");
                    };
                    btn.MouseLeave += (s, ev) =>
                    {
                        var pt = (Point)btn.Tag;
                        if (!game.IsRevealed[(int)pt.X, (int)pt.Y] && !game.IsFlagged[(int)pt.X, (int)pt.Y])
                            btn.SetResourceReference(Button.BackgroundProperty, "CellUnrevBrush");
                    };

                    buttons[row, col] = btn;
                    GameGrid.Children.Add(btn);
                }
            }

            AnimateGridIn();
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (game.GameOver) return;
            var btn = (Button)sender;
            var p = (Point)btn.Tag;
            int r = (int)p.X;
            int c = (int)p.Y;

            if (game.IsFlagged[r, c] || game.IsRevealed[r, c]) return;

            if (game.IsFirstClick)
            {
                game.PlaceMines(r, c);
                game.IsFirstClick = false;
                StartTimer();
            }

            if (game.GridData[r, c] == -1)
            {
                AnimateMineHit(btn);
                Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => GameOver(false)));
            }
            else
            {
                RevealCell(r, c);
                if (game.CheckWin()) GameOver(true);
            }
        }

        private void Cell_RightClick(object sender, MouseButtonEventArgs e)
        {
            if (game.GameOver) return;
            var btn = (Button)sender;
            var p = (Point)btn.Tag;
            int r = (int)p.X;
            int c = (int)p.Y;

            if (game.IsRevealed[r, c]) return;

            if (game.IsFlagged[r, c])
            {
                game.IsFlagged[r, c] = false;
                btn.Content = null;
                btn.SetResourceReference(Button.BackgroundProperty, "CellUnrevBrush");
                game.FlagsPlaced--;
                totalFlagsPlaced--;
                game.MinesLeft++;
                AnimateUnflag(btn);
            }
            else
            {
                game.IsFlagged[r, c] = true;
                btn.Content = MakeEmoji("🚩", 16);
                btn.SetResourceReference(Button.BackgroundProperty, "CellUnrevBrush");
                game.FlagsPlaced++;
                totalFlagsPlaced++;
                game.MinesLeft--;
                AnimateFlag(btn);
            }

            UpdateStatsUI();
        }

        private void RevealCell(int r, int c)
        {
            if (r < 0 || r >= game.Rows || c < 0 || c >= game.Cols) return;
            if (game.IsRevealed[r, c] || game.IsFlagged[r, c]) return;

            game.IsRevealed[r, c] = true;
            game.CellsOpened++;
            totalCellsOpened++;

            var btn = buttons[r, c];
            btn.IsHitTestVisible = false;
            btn.SetResourceReference(Button.BackgroundProperty, "CellRevBrush");

            int val = game.GridData[r, c];
            if (val > 0)
            {
                btn.Content = MakeNumberText(val);
                btn.FontWeight = FontWeights.Bold;
                AnimateReveal(btn);
            }
            else
            {
                AnimateReveal(btn);
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                        RevealCell(r + dr, c + dc);
                }
            }
        }

        private void RefreshRevealedCells()
        {
            if (game?.GridData == null) return;
            for (int r = 0; r < game.Rows; r++)
            {
                for (int c = 0; c < game.Cols; c++)
                {
                    if (!game.IsRevealed[r, c]) continue;
                    int val = game.GridData[r, c];
                    if (val > 0 && buttons[r, c].Content is TextBlock tb)
                    {
                        tb.Foreground = GetNumberBrush(val);
                    }
                }
            }
        }

        private TextBlock MakeNumberText(int val) => new TextBlock
        {
            Text = val.ToString(),
            FontSize = 14,
            FontWeight = FontWeights.Black,
            Foreground = GetNumberBrush(val),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        private TextBlock MakeEmoji(string emoji, double size) => new TextBlock
        {
            Text = emoji,
            FontSize = size,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        private void GameOver(bool won)
        {
            game.GameOver = true;
            StopTimer();

            if (won)
            {
                gamesWon++;
                minesFoundTotal += game.TotalMines;

                bool newRecord = false;
                if (bestTimeSeconds == null || _elapsedSeconds < bestTimeSeconds)
                {
                    bestTimeSeconds = _elapsedSeconds;
                    newRecord = true;
                }

                ShowOverlay("🏆", "Перемога!", $"Поле розміновано за {FormatTime(_elapsedSeconds)}", newRecord ? "🌟 Новий рекорд!" : "");
            }
            else
            {
                for (int r = 0; r < game.Rows; r++)
                {
                    for (int c = 0; c < game.Cols; c++)
                    {
                        if (game.GridData[r, c] == -1)
                        {
                            var b = buttons[r, c];
                            b.IsHitTestVisible = false;
                            b.Background = new SolidColorBrush(_currentTheme == "green" ? Color.FromRgb(100, 20, 10) : Color.FromRgb(120, 20, 20));
                            b.Content = MakeEmoji("💣", 16);
                        }
                    }
                }

                ShowOverlay("💥", "Поразка!", "Ви натрапили на міну!", "");
            }

            UpdateStatsUI();
        }

        private void ShowOverlay(string emoji, string title, string sub, string record)
        {
            OverlayEmoji.Text = emoji;
            OverlayTitle.Text = title;
            OverlaySubtitle.Text = sub;
            OverlayRecord.Text = record;

            OverlayPanel.Visibility = Visibility.Visible;

            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            var sx = new DoubleAnimation(0.65, 1.0, TimeSpan.FromMilliseconds(380)) { EasingFunction = ease };
            var sy = new DoubleAnimation(0.65, 1.0, TimeSpan.FromMilliseconds(380)) { EasingFunction = ease };
            var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(250));

            CardScale.BeginAnimation(ScaleTransform.ScaleXProperty, sx);
            CardScale.BeginAnimation(ScaleTransform.ScaleYProperty, sy);
            OverlayPanel.BeginAnimation(OpacityProperty, fade);
        }

        private void CloseOverlay_Click(object sender, RoutedEventArgs e)
        {
            var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(200));
            fade.Completed += (s, _) => OverlayPanel.Visibility = Visibility.Collapsed;
            OverlayPanel.BeginAnimation(OpacityProperty, fade);
        }

        private void StartTimer()
        {
            _timerStart = DateTime.Now;
            _elapsedSeconds = 0;
            _timer.Start();
        }

        private void StopTimer() => _timer.Stop();

        private void Timer_Tick(object sender, EventArgs e)
        {
            _elapsedSeconds = (int)(DateTime.Now - _timerStart).TotalSeconds;
            UpdateTimerUI();
        }

        private void UpdateTimerUI()
        {
            if (LiveTimer != null)
                LiveTimer.Text = FormatTime(_elapsedSeconds);
        }

        private static string FormatTime(int seconds)
        {
            int m = seconds / 60;
            int s = seconds % 60;
            return $"{m:D2}:{s:D2}";
        }

        private void UpdateStatsUI()
        {
            StatsGamesPlayed.Text = gamesPlayed.ToString();
            StatsGamesWon.Text = gamesWon.ToString();
            StatsMinesFound.Text = minesFoundTotal.ToString();
            StatsCellsOpened.Text = totalCellsOpened.ToString();
            StatsFlags.Text = totalFlagsPlaced.ToString();
            StatsBestTime.Text = bestTimeSeconds.HasValue ? FormatTime(bestTimeSeconds.Value) : "—";
            StatsWinRate.Text = gamesPlayed > 0 ? $"{(int)((double)gamesWon / gamesPlayed * 100)}%" : "—";

            LiveMinesLeft.Text = game.MinesLeft.ToString();
        }

        private void AnimateGridIn()
        {
            GameGrid.Opacity = 0;
            var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(350)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
            var move = new DoubleAnimation(14, 0, TimeSpan.FromMilliseconds(350)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };

            var tt = new TranslateTransform();
            GameGrid.RenderTransform = tt;
            GameGrid.BeginAnimation(OpacityProperty, fade);
            tt.BeginAnimation(TranslateTransform.YProperty, move);
        }

        private void AnimateReveal(Button btn)
        {
            btn.RenderTransformOrigin = new Point(0.5, 0.5);
            var st = btn.RenderTransform as ScaleTransform ?? new ScaleTransform(1, 1);
            btn.RenderTransform = st;

            var ease = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.4 };
            var sx = new DoubleAnimation(0.55, 1.0, TimeSpan.FromMilliseconds(300)) { EasingFunction = ease };
            var sy = new DoubleAnimation(0.55, 1.0, TimeSpan.FromMilliseconds(300)) { EasingFunction = ease };

            st.BeginAnimation(ScaleTransform.ScaleXProperty, sx);
            st.BeginAnimation(ScaleTransform.ScaleYProperty, sy);
        }

        private void AnimateFlag(Button btn)
        {
            btn.RenderTransformOrigin = new Point(0.5, 1.0);
            var tg = new TransformGroup();
            var st = new ScaleTransform(1, 1);
            var rt = new RotateTransform(0);
            tg.Children.Add(st);
            tg.Children.Add(rt);
            btn.RenderTransform = tg;

            var ease = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 2, Springiness = 5 };
            var sx = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(450)) { EasingFunction = ease };
            var sy = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(450)) { EasingFunction = ease };
            var ro = new DoubleAnimation(-25, 0, TimeSpan.FromMilliseconds(400)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };

            st.BeginAnimation(ScaleTransform.ScaleXProperty, sx);
            st.BeginAnimation(ScaleTransform.ScaleYProperty, sy);
            rt.BeginAnimation(RotateTransform.AngleProperty, ro);
        }

        private void AnimateUnflag(Button btn)
        {
            btn.RenderTransformOrigin = new Point(0.5, 0.5);
            var st = new ScaleTransform(1, 1);
            btn.RenderTransform = st;

            var sx = new DoubleAnimation(1, 0.8, TimeSpan.FromMilliseconds(100)) { AutoReverse = true };
            var sy = new DoubleAnimation(1, 0.8, TimeSpan.FromMilliseconds(100)) { AutoReverse = true };

            st.BeginAnimation(ScaleTransform.ScaleXProperty, sx);
            st.BeginAnimation(ScaleTransform.ScaleYProperty, sy);
        }

        private void AnimateMineHit(Button btn)
        {
            btn.RenderTransformOrigin = new Point(0.5, 0.5);
            var st = new ScaleTransform(1, 1);
            btn.RenderTransform = st;

            btn.Background = new SolidColorBrush(Color.FromRgb(200, 30, 30));
            btn.Content = MakeEmoji("💥", 18);

            var sx = new DoubleAnimation(1, 1.6, TimeSpan.FromMilliseconds(180));
            var sy = new DoubleAnimation(1, 1.6, TimeSpan.FromMilliseconds(180));
            sx.AutoReverse = true; sx.Duration = TimeSpan.FromMilliseconds(180);
            sy.AutoReverse = true; sy.Duration = TimeSpan.FromMilliseconds(180);

            st.BeginAnimation(ScaleTransform.ScaleXProperty, sx);
            st.BeginAnimation(ScaleTransform.ScaleYProperty, sy);

            ShakeWindow();
        }

        private void ShakeWindow()
        {
            var orig = new Point(Left, Top);
            var ease = new SineEase { EasingMode = EasingMode.EaseInOut };

            var shakeX = new DoubleAnimationUsingKeyFrames();
            int[] offsets = { 0, -8, 8, -6, 6, -4, 4, -2, 0 };
            double time = 0;
            foreach (int o in offsets)
            {
                shakeX.KeyFrames.Add(new EasingDoubleKeyFrame(orig.X + o, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(time)), ease));
                time += 40;
            }

            this.BeginAnimation(Window.LeftProperty, shakeX);
        }
    }
}