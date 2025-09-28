//ProjectMain.cs

using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using GameCore;
using GameFeatures;
using NAudio.Wave;
namespace SpotTheDifferenceApp
{
    public partial class MainForm : Form
    {
        private GameEngine _engine = new GameEngine();
        private DifficultyManager _difficultyManager = new DifficultyManager();
        private TimeModeManager _timeMode = new TimeModeManager();
        private AttemptModeManager _attemptMode = new AttemptModeManager();


        private string _mode = "Time";
        private int _selectedLevel = 1;

        private GameData _gameData;

        // For fullscreen toggling
        private bool _isFullscreen = false;
        private FormBorderStyle _oldFormBorderStyle;
        private Rectangle _oldBounds;

        public MainForm()
        {
            InitializeComponent();
            SetupEvents();


            btnStart.Click += startButton_Click;
            btnReset.Click += btnReset_Click;
            btnNextLevel.Click += btnNextLevel_Click;
            btnFullScreen.Click += btnFullScreen_Click;
            pbModified.MouseClick += modifiedBox_MouseClick;

            cmbDifficulty.SelectedIndex = 0;
            cmbMode.SelectedIndex = 0;

            LoadLevelsForSelector();

            // Enable form key preview and listen for F11 key
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                ToggleFullScreen();
                e.Handled = true;
            }
        }

        private void ToggleFullScreen()
        {
            if (!_isFullscreen)
            {
                _oldFormBorderStyle = this.FormBorderStyle;
                _oldBounds = this.Bounds;

                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Normal; // reset first
                this.Bounds = Screen.FromControl(this).Bounds;
                this.TopMost = true;

                _isFullscreen = true;
            }
            else
            {
                this.FormBorderStyle = _oldFormBorderStyle;
                this.Bounds = _oldBounds;
                this.WindowState = FormWindowState.Normal;
                this.TopMost = false;

                _isFullscreen = false;
            }
        }

        private void btnFullScreen_Click(object sender, EventArgs e)
        {
            ToggleFullScreen();
        }

        private void LoadLevelsForSelector()
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "levels.json");
                if (!File.Exists(jsonPath))
                {
                    MessageBox.Show("levels.json file not found.");
                    return;
                }

                string jsonText = File.ReadAllText(jsonPath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _gameData = JsonSerializer.Deserialize<GameData>(jsonText, options);

                if (_gameData == null)
                    return;

                cmbLevelSelector.Items.Clear();
                foreach (var level in _gameData.Levels)
                {
                    cmbLevelSelector.Items.Add("Level " + level.Level);
                }

                if (cmbLevelSelector.Items.Count > 0)
                    cmbLevelSelector.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load levels: " + ex.Message);
            }
        }

        private void SetupEvents()
        {
            _engine.OnDifferenceFound += (count) =>
            {
                int left = _engine.DifferencesLeft;
                lblScore.Text = "Differences Left: " + left;

            };

            _timeMode.OnTimeTick += (sec) => lblTime.Text = "Time Left: " + sec + "s";
            _timeMode.OnTimeUp += () =>
            {
                PlaySound("lose.wav");
                MessageBox.Show("Time's up! You lost.", "Game Over");
                ShowNextLevelButton(false);
                EndGame();
            };

            _attemptMode.OnAttemptUsed += (left) => lblAttempts.Text = "Attempts Left: " + left;
            _attemptMode.OnAttemptsExhausted += () =>
            {
                PlaySound("lose.wav"); 
                MessageBox.Show("No more attempts! You lost.", "Game Over");
                ShowNextLevelButton(false);
                EndGame();
            };
        }


        private int GetTimeForDifficulty(string difficulty)
        {
            switch (difficulty)
            {
                case "Easy":
                    return 60;
                case "Medium":
                    return 45;
                case "Hard":
                    return 30;
                default:
                    return 60;
            }
        }

        private int GetAttemptsForDifficulty(string difficulty)
        {
            switch (difficulty)
            {
                case "Easy":
                    return 5;
                case "Medium":
                    return 3;
                case "Hard":
                    return 1;
                default:
                    return 5;
            }
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            if (cmbDifficulty.SelectedItem == null || cmbMode.SelectedItem == null || cmbLevelSelector.SelectedItem == null)
            {
                MessageBox.Show("Please select difficulty, mode, and level.", "Input Missing");
                return;
            }

            _difficultyManager.SetDifficulty(cmbDifficulty.SelectedItem.ToString());
            _mode = cmbMode.SelectedItem.ToString();

            _selectedLevel = cmbLevelSelector.SelectedIndex >= 0 ? _gameData.Levels[cmbLevelSelector.SelectedIndex].Level : 1;

            try
            {
                _engine.LoadImages(_difficultyManager.CurrentDifficulty, _selectedLevel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading images: " + ex.Message, "File Error");
                return;
            }

            pbOriginal.Image = _engine.OriginalImage;
            pbModified.Image = _engine.ModifiedImage;
            pbModified.Enabled = true;

            _engine.Reset();

            lblScore.Text = "Differences Left: " + _engine.TotalDifferences;
            lblTime.Text = "Time Left: -";
            lblAttempts.Text = "Attempts Left: -";

            ShowNextLevelButton(false);

            if (_mode == "Time")
            {
                lblAttempts.Text = "Attempts Left: -";
                _attemptMode.SetAttempts(0);
                int time = GetTimeForDifficulty(_difficultyManager.CurrentDifficulty);
                _timeMode.Start(time);
                lblTime.Text = "Time Left: " + time + "s";
            }
            else if (_mode == "Attempt")
            {
                lblTime.Text = "Time Left: -";
                _timeMode.Stop();
                int attempts = GetAttemptsForDifficulty(_difficultyManager.CurrentDifficulty);
                _attemptMode.SetAttempts(attempts);
                lblAttempts.Text = "Attempts Left: " + attempts;
            }


        }

        private async void modifiedBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (_engine.IsGameComplete())
                return;

            bool found = _engine.CheckClick(e.Location);

         
            DrawCircleOnImage(pbModified, e.Location, found ? Color.Green : Color.Red);
            PlaySound(found ? "correct_click.wav" : "wrong_click.wav");

            
            await Task.Delay(1); 

            
            if (_engine.IsGameComplete())
            {
                PlaySound("win.wav"); 
                await Task.Delay(1); 
                MessageBox.Show("Congratulations! You found all differences!", "Victory");
                ShowNextLevelButton(true);
                EndGame();
            }
            else if (!found && _mode == "Attempt")
            {
                _attemptMode.UseAttempt();
            }
        }




        private void EndGame()
        {
            pbModified.Enabled = false;
            _timeMode.Stop();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (cmbDifficulty.SelectedItem == null || cmbMode.SelectedItem == null || cmbLevelSelector.SelectedItem == null)
            {
                MessageBox.Show("Please select difficulty, mode, and level before resetting.", "Input Missing");
                return;
            }

            _difficultyManager.SetDifficulty(cmbDifficulty.SelectedItem.ToString());
            _mode = cmbMode.SelectedItem.ToString();
            _selectedLevel = cmbLevelSelector.SelectedIndex >= 0 ? _gameData.Levels[cmbLevelSelector.SelectedIndex].Level : 1;

            try
            {
                _engine.LoadImages(_difficultyManager.CurrentDifficulty, _selectedLevel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading images: " + ex.Message, "File Error");
                return;
            }

            pbOriginal.Image = _engine.OriginalImage;
            pbModified.Image = _engine.ModifiedImage;
            pbModified.Enabled = true;

            _engine.Reset();

            lblScore.Text = "Differences Left: " + _engine.TotalDifferences;
            lblTime.Text = "Time Left: -";
            lblAttempts.Text = "Attempts Left: -";

            ShowNextLevelButton(false);

            if (_mode == "Time")
            {
                lblAttempts.Text = "Attempts Left: -";
                _attemptMode.SetAttempts(0);
                int time = GetTimeForDifficulty(_difficultyManager.CurrentDifficulty);
                _timeMode.Start(time);
                lblTime.Text = "Time Left: " + time + "s";
            }
            else if (_mode == "Attempt")
            {
                lblTime.Text = "Time Left: -";
                _timeMode.Stop();
                int attempts = GetAttemptsForDifficulty(_difficultyManager.CurrentDifficulty);
                _attemptMode.SetAttempts(attempts);
                lblAttempts.Text = "Attempts Left: " + attempts;
            }
        }

        private void ShowNextLevelButton(bool show)
        {
            btnNextLevel.Visible = show;
            btnNextLevel.Enabled = show;
        }

        private void btnNextLevel_Click(object sender, EventArgs e)
        {
            int currentIndex = cmbLevelSelector.SelectedIndex;
            if (currentIndex < cmbLevelSelector.Items.Count - 1)
            {
                cmbLevelSelector.SelectedIndex = currentIndex + 1;
                StartLevelFromSelector();
            }
            else
            {
                MessageBox.Show("This is the last level!", "Info");
                ShowNextLevelButton(false);
            }
        }

        private void StartLevelFromSelector()
        {
            _difficultyManager.SetDifficulty(cmbDifficulty.SelectedItem.ToString());
            _mode = cmbMode.SelectedItem.ToString();

            _selectedLevel = cmbLevelSelector.SelectedIndex >= 0 ? _gameData.Levels[cmbLevelSelector.SelectedIndex].Level : 1;

            try
            {
                _engine.LoadImages(_difficultyManager.CurrentDifficulty, _selectedLevel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading images: " + ex.Message, "File Error");
                return;
            }

            pbOriginal.Image = _engine.OriginalImage;
            pbModified.Image = _engine.ModifiedImage;
            pbModified.Enabled = true;

            _engine.Reset();

            lblScore.Text = "Differences Left: " + _engine.TotalDifferences;
            lblTime.Text = "Time Left: -";
            lblAttempts.Text = "Attempts Left: -";

            ShowNextLevelButton(false);

            if (_mode == "Time")
            {
                lblAttempts.Text = "Attempts Left: -";
                _attemptMode.SetAttempts(0);
                int time = GetTimeForDifficulty(_difficultyManager.CurrentDifficulty);
                _timeMode.Start(time);
                lblTime.Text = "Time Left: " + time + "s";
            }
            else if (_mode == "Attempt")
            {
                lblTime.Text = "Time Left: -";
                _timeMode.Stop();
                int attempts = GetAttemptsForDifficulty(_difficultyManager.CurrentDifficulty);
                _attemptMode.SetAttempts(attempts);
                lblAttempts.Text = "Attempts Left: " + attempts;
            }
        }


        ////////////////////////////////

        private void DrawCircleOnImage(PictureBox pictureBox, Point clickPoint, Color color)
        {
            if (pictureBox.Image == null)
                return;

            // Create a new bitmap to draw on
            Bitmap modifiedImage = new Bitmap(pictureBox.Image);
            using (Graphics g = Graphics.FromImage(modifiedImage))
            {
                
                int radius = 25; 
                g.DrawEllipse(new Pen(color, 7), clickPoint.X - radius, clickPoint.Y - radius, radius * 2, radius * 2);
            }

            
            pictureBox.Image = modifiedImage;
        }

        ////////////////////////////
        private void PlaySound(string soundFileName)
        {
            try
            {
                string soundFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "sounds", soundFileName);

                if (!File.Exists(soundFilePath))
                {
                    MessageBox.Show($"Sound file not found: {soundFilePath}");
                    return;
                }

                using (var audioFile = new AudioFileReader(soundFilePath))
                using (var outputDevice = new WaveOutEvent())
                {
                    outputDevice.Init(audioFile);
                    outputDevice.Play();
                    while (outputDevice.PlaybackState == PlaybackState.Playing)
                    {
                        System.Threading.Thread.Sleep(10); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error playing sound: " + ex.Message);
            }
        }





    }
}
