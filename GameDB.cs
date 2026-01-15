using System.Reflection;
using System.Web;
using System.Xml.Linq;

public class GameDB {
    public static Dictionary<string, GameEntry> GetGameDB() {
        XElement games;

        var gameDict = new Dictionary<string, GameEntry>();

        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("games.xml"))
        using (StreamReader reader = new StreamReader(stream)) {
            games = XElement.Load(stream);
        }

        foreach (var e in games.Elements("game")) {
            gameDict.Add(e.Attribute("name").Value, new GameEntry(HttpUtility.HtmlDecode(e.Attribute("title").Value), HttpUtility.HtmlDecode(e.Attribute("manufacturer").Value), HttpUtility.HtmlDecode(e.Attribute("year").Value)));
        }

        return gameDict;
    }
}