public class Program {
    public static void Main(string[] args) {
        Console.WriteLine("mkneo v1.0 - Convert your Neo Geo roms to .NEO format");
        Console.WriteLine("(c) 2026 - Bruno Freitas - bruno@brunofreitas.com\n");

        if (args.Length != 2) {
            Console.WriteLine("Usage: mkneo <unzipped_game_dir> <output_dir>\n");
            Console.WriteLine("Note: Alternatively you can pass a directory containing several unzipped games\nsub-directories as <unzipped_game_dir> for batch processing.");
            return;
        }

        var gameDB = GameDB.GetGameDB();

        string inputDir = args[0];

        string outputDir = args[1];

        var dirs = Directory.GetDirectories(inputDir);

        if (dirs.Length > 0) {
            Console.WriteLine("Informed input directory contains sub-directories. Iterating through them...");

            foreach (string d in dirs) {
                convertToNeo(d, outputDir, gameDB);
            }
        } else {
            convertToNeo(inputDir, outputDir, gameDB);
        }
    }

    public static void convertToNeo(string gameDir, string outputDir, Dictionary<string, GameEntry> gameDb) {
        gameDir = gameDir.TrimEnd('/', '\\');

        Console.WriteLine("Processing directory: {0}", gameDir);

        if (!Directory.Exists(gameDir)) {
            Console.WriteLine("Informed path ({0}) is not a directory. Skipping...", gameDir);
            return;
        }

        NeoPayload p = new NeoPayload(gameDir);

        if (!p.HasPROMs()) {
            Console.WriteLine("No P-ROM found. Skipping...");
            return;
        }

        string gameId = Path.GetFileName(gameDir);

        GameEntry gameData = gameDb.GetValueOrDefault(gameId, null);

        string gameName = gameData == null ? gameId : gameData.Name;
        string gameManu = gameData == null ? "Unknown" : gameData.Manufacturer;
        string gameYear = gameData == null ? "1990" : gameData.Year;

        NeoHeader h = new NeoHeader(gameName, gameManu, Genre.Other, uint.Parse(gameYear));

        Console.WriteLine("Ordered files list: ");

        foreach (string f in p.GetFilesList()) {
            Console.WriteLine(Path.GetFileName(f));
        }

        h.PSize = p.GetPSize();
        h.SSize = p.GetSSize();
        h.MSize = p.GetMSize();
        h.V1Size = p.GetVSize();
        h.CSize = p.GetCSize();

        string outputfilename = outputDir.TrimEnd('/', '\\') + Path.DirectorySeparatorChar + String.Format("{0} ({1})", gameName.Replace("/", "-"), gameId) + ".neo";

        Console.WriteLine("Saving header...");
        h.Save(outputfilename);

        Console.WriteLine("Saving payload...");
        p.Save(outputfilename);

        Console.WriteLine("'{0}' saved successfully!", outputfilename);
    }
}