//GameCore.cs

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;

namespace GameCore
{
    public class DifferencePoint
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class LevelData
    {
        public int Level { get; set; }
        public string Image1Path { get; set; }
        public string Image2Path { get; set; }
        public List<DifferencePoint> Differences { get; set; }
    }

    public class GameData
    {
        public List<LevelData> Levels { get; set; }
    }

    public class GameEngine
    {
        private List<Point> _differences;
        private HashSet<int> _foundIndices; 
        private int _foundCount = 0;

        public int TotalDifferences => _differences?.Count ?? 0;

        public event Action<int> OnDifferenceFound;

        public Image OriginalImage { get; private set; }
        public Image ModifiedImage { get; private set; }

        public LevelData CurrentLevelData { get; private set; }

        public void LoadImages(string difficulty, int? levelNumber = null)
        {
            string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "levels.json");
            if (!File.Exists(jsonPath))
                throw new FileNotFoundException("levels.json file not found in application folder.");

            string jsonText = File.ReadAllText(jsonPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            GameData gameData = JsonSerializer.Deserialize<GameData>(jsonText, options);

            if (gameData == null)
                throw new Exception("Failed to deserialize levels.json.");

            // Determine level number if not provided, based on difficulty
            if (!levelNumber.HasValue)
            {
                switch (difficulty)
                {
                    case "Easy": levelNumber = 1; break;
                    case "Medium": levelNumber = 3; break;
                    case "Hard": levelNumber = 5; break;
                    default: levelNumber = 1; break;
                }
            }

            LevelData level = gameData.Levels.Find(l => l.Level == levelNumber.Value);
            if (level == null)
                throw new Exception($"No level data found for level {levelNumber.Value}.");

            // Check if images exist
            if (!File.Exists(level.Image1Path) || !File.Exists(level.Image2Path))
                throw new FileNotFoundException("One or both image files specified in JSON not found.");

            OriginalImage = Image.FromFile(level.Image1Path);
            ModifiedImage = Image.FromFile(level.Image2Path);

            _differences = new List<Point>();
            _foundIndices = new HashSet<int>();
            _foundCount = 0;

            foreach (var diff in level.Differences)
            {
                _differences.Add(new Point(diff.X, diff.Y));
            }

            CurrentLevelData = level;
        }

        public bool CheckClick(Point click)
        {
            for (int i = 0; i < _differences.Count; i++)
            {
                if (_foundIndices.Contains(i))
                    continue;

                Point diffPoint = _differences[i];
                int manhattanDist = Math.Abs(click.X - diffPoint.X) + Math.Abs(click.Y - diffPoint.Y);
                if (manhattanDist <= 35)
                {
                    _foundIndices.Add(i);
                    _foundCount++;
                    OnDifferenceFound?.Invoke(_foundCount);
                    return true;
                }
            }
            return false;
        }

        public int DifferencesLeft => TotalDifferences - _foundCount;

        public bool IsGameComplete() => _foundCount >= TotalDifferences;

        public void Reset()
        {
            _foundIndices.Clear();
            _foundCount = 0;
        }
    }
}
