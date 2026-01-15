public class GameEntry {
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public string Year { get; set; }

    public GameEntry(string name, string manufacturer, string year) {
        this.Name = name;
        this.Manufacturer = manufacturer;
        this.Year = year;
    }
}