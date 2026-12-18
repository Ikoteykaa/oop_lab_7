using oop_lab_1;
using GameProgram = oop_lab_1.Program;

namespace Test_Video_Game
{
    [TestClass]
    public sealed class Test_Program_Serialization
    {
        private List<VideoGames> _games = new();
        private string _dir = "";

        [TestInitialize]
        public void Setup()
        {
            _games = new List<VideoGames>
            {
                new VideoGames("Minecraft", GameGenre.Adventure, 4.5, new DateOnly(2011, 11, 18), 20.0),
                new VideoGames("Doom", GameGenre.Action, 4.2, new DateOnly(2016, 5, 13), 25.5),
                new VideoGames("Гра з українською назвою", GameGenre.RPG, 4.8, new DateOnly(2015, 5, 19), 30.0)
            };

            // кожен тест працює у власній тимчасовій папці
            _dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_dir);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_dir))
                Directory.Delete(_dir, true);
        }

        private string FilePath(string name) => Path.Combine(_dir, name);

        // Перевіряє, що дві ігри мають однакові головні властивості
        private static void AssertSameGame(VideoGames expected, VideoGames actual)
        {
            Assert.AreEqual(expected.Name, actual.Name);
            Assert.AreEqual(expected.Genre, actual.Genre);
            Assert.AreEqual(expected.Rating, actual.Rating, 0.0001);
            Assert.AreEqual(expected.ReleaseYear, actual.ReleaseYear);
            Assert.AreEqual(expected.Price, actual.Price, 0.0001);
        }

        // EnsureExtension

        [TestMethod]
        [DataRow("games", ".csv", "games.csv")]
        [DataRow("games.csv", ".csv", "games.csv")]
        [DataRow("GAMES.CSV", ".csv", "GAMES.CSV")]
        [DataRow("  data  ", ".json", "data.json")]
        public void EnsureExtension_Valid_ReturnsPathWithExtension(string path, string ext, string expected)
        {
            Assert.AreEqual(expected, GameProgram.EnsureExtension(path, ext));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void EnsureExtension_EmptyPath_Throws(string path)
        {
            Assert.ThrowsExactly<ArgumentException>(() => GameProgram.EnsureExtension(path, ".csv"));
        }

        // SaveToFileCsv

        [TestMethod]
        public void SaveToFileCsv_CreatesFileWithHeaderAndRows()
        {
            string path = FilePath("games.csv");

            GameProgram.SaveToFileCsv(_games, path);

            string[] lines = File.ReadAllLines(path);
            Assert.HasCount(4, lines);                       // заголовок + 3 ігри
            Assert.AreEqual(GameProgram.CsvHeader, lines[0]);
            Assert.AreEqual(_games[0].ToString(), lines[1]);
        }

        [TestMethod]
        public void SaveToFileCsv_EmptyList_WritesOnlyHeader()
        {
            string path = FilePath("empty.csv");

            GameProgram.SaveToFileCsv(new List<VideoGames>(), path);

            string[] lines = File.ReadAllLines(path);
            Assert.HasCount(1, lines);
            Assert.AreEqual(GameProgram.CsvHeader, lines[0]);
        }

        [TestMethod]
        public void SaveToFileCsv_NullList_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => GameProgram.SaveToFileCsv(null!, FilePath("x.csv")));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void SaveToFileCsv_EmptyPath_Throws(string path)
        {
            Assert.ThrowsExactly<ArgumentException>(() => GameProgram.SaveToFileCsv(_games, path));
        }

        //ReadFromFileCsv

        [TestMethod]
        public void ReadFromFileCsv_AfterSave_ReturnsSameGames()
        {
            string path = FilePath("games.csv");
            GameProgram.SaveToFileCsv(_games, path);

            List<VideoGames> loaded = GameProgram.ReadFromFileCsv(path);

            Assert.HasCount(3, loaded);
            for (int i = 0; i < _games.Count; i++)
            {
                AssertSameGame(_games[i], loaded[i]);
            }
        }

        [TestMethod]
        public void ReadFromFileCsv_HeaderIsSkipped()
        {
            string path = FilePath("header.csv");
            File.WriteAllLines(path, new[] { GameProgram.CsvHeader });

            List<VideoGames> loaded = GameProgram.ReadFromFileCsv(path);

            Assert.IsEmpty(loaded);
        }

        [TestMethod]
        public void ReadFromFileCsv_EmptyFile_ReturnsEmptyList()
        {
            string path = FilePath("nothing.csv");
            File.WriteAllText(path, "");

            Assert.IsEmpty(GameProgram.ReadFromFileCsv(path));
        }

        // "Биті" рядки: пропущені дані та невірні типи
        [TestMethod]
        [DataRow("Witcher;RPG;4.8;2015-05-19")]            // не вистачає ціни
        [DataRow("Witcher;RPG;4.8;2015-05-19;30;extra")]   // зайвий елемент
        [DataRow(";RPG;4.8;2015-05-19;30")]                // порожня назва
        [DataRow("Witcher;;4.8;2015-05-19;30")]            // порожній жанр
        [DataRow("Witcher;RPG;;2015-05-19;30")]            // порожній рейтинг
        [DataRow("Witcher;RPG;4.8;;30")]                   // порожня дата
        [DataRow("Witcher;RPG;4.8;2015-05-19;")]           // порожня ціна
        [DataRow("Witcher;Unknown;4.8;2015-05-19;30")]     // неіснуючий жанр
        [DataRow("Witcher;RPG;abc;2015-05-19;30")]         // рейтинг не число
        [DataRow("Witcher;RPG;4.8;not-a-date;30")]         // дата не дата
        [DataRow("Witcher;RPG;4.8;2015-05-19;abc")]        // ціна не число
        [DataRow("Witcher;RPG;10;2015-05-19;30")]          // рейтинг поза межами 0-5
        [DataRow("Witcher;RPG;4.8;2015-05-19;-5")]         // від'ємна ціна
        [DataRow("Witcher;RPG;4.8;2999-01-01;30")]         // дата у майбутньому
        [DataRow("just some text")]                        // взагалі не формат
        [DataRow("")]                                      // порожній рядок
        [DataRow("   ")]                                   // рядок із пробілів
        public void ReadFromFileCsv_BrokenRow_IsSkipped(string brokenRow)
        {
            string path = FilePath("broken.csv");
            File.WriteAllLines(path, new[]
            {
                GameProgram.CsvHeader,
                "Doom;Action;4.2;2016-05-13;25",
                brokenRow,
                "Minecraft;Adventure;4.5;2011-11-18;20"
            });

            List<VideoGames> loaded = GameProgram.ReadFromFileCsv(path);

            // біті рядки пропущено, коректні дві гри прочитано
            Assert.HasCount(2, loaded);
            Assert.AreEqual("Doom", loaded[0].Name);
            Assert.AreEqual("Minecraft", loaded[1].Name);
        }

        [TestMethod]
        public void ReadFromFileCsv_AllRowsBroken_ReturnsEmptyList()
        {
            string path = FilePath("allbroken.csv");
            File.WriteAllLines(path, new[]
            {
                GameProgram.CsvHeader,
                "abc",
                "Witcher;RPG;abc;2015-05-19;30",
                ";;;;"
            });

            Assert.IsEmpty(GameProgram.ReadFromFileCsv(path));
        }

        [TestMethod]
        public void ReadFromFileCsv_FileNotFound_Throws()
        {
            Assert.ThrowsExactly<FileNotFoundException>(
                () => GameProgram.ReadFromFileCsv(FilePath("missing.csv")));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void ReadFromFileCsv_EmptyPath_Throws(string path)
        {
            Assert.ThrowsExactly<ArgumentException>(() => GameProgram.ReadFromFileCsv(path));
        }

        // SaveToFileJson

        [TestMethod]
        public void SaveToFileJson_CreatesFile()
        {
            string path = FilePath("games.json");

            GameProgram.SaveToFileJson(_games, path);

            Assert.IsTrue(File.Exists(path));
        }

        [TestMethod]
        public void SaveToFileJson_UsesRenamedProperties()
        {
            string path = FilePath("games.json");

            GameProgram.SaveToFileJson(_games, path);
            string text = File.ReadAllText(path);

            Assert.IsTrue(text.Contains("\"title\""));
            Assert.IsTrue(text.Contains("\"release_date\""));
            Assert.IsTrue(text.Contains("\"price\""));
            Assert.IsFalse(text.Contains("\"Name\""));
            Assert.IsFalse(text.Contains("\"ReleaseYear\""));
        }

        [TestMethod]
        public void SaveToFileJson_DoesNotSaveIgnoredProperties()
        {
            string path = FilePath("games.json");
            _games[0].StartGame(5);
            _games[0].Publisher = "Mojang";

            GameProgram.SaveToFileJson(_games, path);
            string text = File.ReadAllText(path);

            Assert.IsFalse(text.Contains("Publisher"));
            Assert.IsFalse(text.Contains("Mojang"));
            Assert.IsFalse(text.Contains("CountPlayers"));
            Assert.IsFalse(text.Contains("IsTopTier"));
        }

        [TestMethod]
        public void SaveToFileJson_NullList_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => GameProgram.SaveToFileJson(null!, FilePath("x.json")));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void SaveToFileJson_EmptyPath_Throws(string path)
        {
            Assert.ThrowsExactly<ArgumentException>(() => GameProgram.SaveToFileJson(_games, path));
        }

        // ReadFromFileJson

        [TestMethod]
        public void ReadFromFileJson_AfterSave_ReturnsSameGames()
        {
            string path = FilePath("games.json");
            GameProgram.SaveToFileJson(_games, path);

            List<VideoGames> loaded = GameProgram.ReadFromFileJson(path);

            Assert.HasCount(3, loaded);
            for (int i = 0; i < _games.Count; i++)
            {
                AssertSameGame(_games[i], loaded[i]);
            }
        }

        [TestMethod]
        public void ReadFromFileJson_HandWrittenJson_ReadsGames()
        {
            string path = FilePath("hand.json");
            File.WriteAllText(path,
                "[{\"title\":\"Witcher\",\"genre\":\"RPG\",\"rating\":4.8,\"release_date\":\"2015-05-19\",\"price\":30}]");

            List<VideoGames> loaded = GameProgram.ReadFromFileJson(path);

            Assert.HasCount(1, loaded);
            Assert.AreEqual("Witcher", loaded[0].Name);
            Assert.AreEqual(GameGenre.RPG, loaded[0].Genre);
            Assert.AreEqual(new DateOnly(2015, 5, 19), loaded[0].ReleaseYear);
        }

        [TestMethod]
        public void ReadFromFileJson_EmptyArray_ReturnsEmptyList()
        {
            string path = FilePath("empty.json");
            File.WriteAllText(path, "[]");

            Assert.IsEmpty(GameProgram.ReadFromFileJson(path));
        }

        [TestMethod]
        public void ReadFromFileJson_NullJson_ReturnsEmptyList()
        {
            string path = FilePath("null.json");
            File.WriteAllText(path, "null");

            Assert.IsEmpty(GameProgram.ReadFromFileJson(path));
        }

        [TestMethod]
        [DataRow("це не json")]
        [DataRow("[{\"title\":")]
        [DataRow("{\"title\":\"Witcher\"}")]    // об'єкт замість масиву
        public void ReadFromFileJson_InvalidJson_Throws(string content)
        {
            string path = FilePath("bad.json");
            File.WriteAllText(path, content);

            Assert.Throws<Newtonsoft.Json.JsonException>(() => GameProgram.ReadFromFileJson(path));
        }

        [TestMethod]
        [DataRow("[{\"title\":\"Witcher\",\"genre\":\"RPG\",\"rating\":10,\"release_date\":\"2015-05-19\",\"price\":30}]")]       // рейтинг поза межами
        [DataRow("[{\"title\":\"Witcher\",\"genre\":\"RPG\",\"rating\":4.8,\"release_date\":\"2015-05-19\",\"price\":-5}]")]      // від'ємна ціна
        [DataRow("[{\"title\":\"Witcher\",\"genre\":\"Unknown\",\"rating\":4.8,\"release_date\":\"2015-05-19\",\"price\":30}]")]  // неіснуючий жанр
        [DataRow("[{\"title\":\"Witcher\",\"genre\":\"RPG\",\"rating\":4.8,\"release_date\":\"not-a-date\",\"price\":30}]")]       // погана дата
        [DataRow("[{\"title\":\"W\",\"genre\":\"RPG\",\"rating\":4.8,\"release_date\":\"2015-05-19\",\"price\":30}]")]            // назва закоротка
        public void ReadFromFileJson_InvalidValues_Throws(string content)
        {
            string path = FilePath("badvalues.json");
            File.WriteAllText(path, content);

            Assert.Throws<Newtonsoft.Json.JsonException>(() => GameProgram.ReadFromFileJson(path));
        }

        [TestMethod]
        public void ReadFromFileJson_FileNotFound_Throws()
        {
            Assert.ThrowsExactly<FileNotFoundException>(
                () => GameProgram.ReadFromFileJson(FilePath("missing.json")));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void ReadFromFileJson_EmptyPath_Throws(string path)
        {
            Assert.ThrowsExactly<ArgumentException>(() => GameProgram.ReadFromFileJson(path));
        }

        // AddGames (пункт меню 8)

        [TestMethod]
        public void AddGames_ToNonEmptyList_AddsToExisting()
        {
            var loaded = new List<VideoGames>
            {
                new VideoGames("Tetris", GameGenre.Simulator),
                new VideoGames("Portal", GameGenre.Adventure)
            };

            int added = GameProgram.AddGames(_games, loaded);

            Assert.AreEqual(2, added);
            Assert.HasCount(5, _games);
            Assert.AreEqual("Minecraft", _games[0].Name);   // старі на місці
            Assert.AreEqual("Tetris", _games[3].Name);      // нові в кінці
        }

        [TestMethod]
        public void AddGames_ToEmptyList_AddsAll()
        {
            var empty = new List<VideoGames>();

            int added = GameProgram.AddGames(empty, _games);

            Assert.AreEqual(3, added);
            Assert.HasCount(3, empty);
        }

        [TestMethod]
        public void AddGames_EmptyLoaded_ReturnsZero()
        {
            int added = GameProgram.AddGames(_games, new List<VideoGames>());

            Assert.AreEqual(0, added);
            Assert.HasCount(3, _games);
        }

        [TestMethod]
        public void AddGames_NullArguments_Throw()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => GameProgram.AddGames(null!, _games));
            Assert.ThrowsExactly<ArgumentNullException>(() => GameProgram.AddGames(_games, null!));
        }

        //  ClearGames (пункт меню 9)

        [TestMethod]
        public void ClearGames_NonEmpty_RemovesAllAndReturnsCount()
        {
            int removed = GameProgram.ClearGames(_games);

            Assert.AreEqual(3, removed);
            Assert.IsEmpty(_games);
        }

        [TestMethod]
        public void ClearGames_EmptyList_ReturnsZero()
        {
            var empty = new List<VideoGames>();

            Assert.AreEqual(0, GameProgram.ClearGames(empty));
        }

        [TestMethod]
        public void ClearGames_NullList_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => GameProgram.ClearGames(null!));
        }

        // Повний цикл зберегти -> очистити -> зчитати

        [TestMethod]
        public void SaveClearLoad_Csv_RestoresCollection()
        {
            string path = FilePath("cycle.csv");
            GameProgram.SaveToFileCsv(_games, path);
            GameProgram.ClearGames(_games);

            GameProgram.AddGames(_games, GameProgram.ReadFromFileCsv(path));

            Assert.HasCount(3, _games);
            Assert.AreEqual("Minecraft", _games[0].Name);
        }

        [TestMethod]
        public void SaveClearLoad_Json_RestoresCollection()
        {
            string path = FilePath("cycle.json");
            GameProgram.SaveToFileJson(_games, path);
            GameProgram.ClearGames(_games);

            GameProgram.AddGames(_games, GameProgram.ReadFromFileJson(path));

            Assert.HasCount(3, _games);
            Assert.AreEqual("Minecraft", _games[0].Name);
        }
    }
}