using System.Text.RegularExpressions;

public class NeoPayload {
    private string dirName;

    private byte[] P_data;
    private byte[] S_data;
    private byte[] M_data;
    private byte[] V_data;
    private byte[] C_data;

    private List<string> P_List;
    private List<string> S_List;
    private List<string> M_List;
    private List<string> V_List;
    private List<string> C_List;

    public NeoPayload(string sourceDir) {
        this.dirName = sourceDir;

        P_List = GetPList(this.dirName);
        S_List = GetSList(this.dirName);
        M_List = GetMList(this.dirName);
        V_List = GetVList(this.dirName);
        C_List = GetCList(this.dirName);

        P_data = ReadFilesAsByteArray(P_List);
        S_data = ReadFilesAsByteArray(S_List);
        M_data = ReadFilesAsByteArray(M_List);
        V_data = ReadFilesAsByteArray(V_List);
        C_data = Interleave(ReadFilesAsByteArray(C_List));
    }

    private byte[] ReadFilesAsByteArray(List<string> files) {
        List<byte> data = new List<byte>();

        foreach (string f in files) {
            data.AddRange(File.ReadAllBytes(f));
        }

        return data.ToArray();
    }

    private byte[] Interleave(byte[] a) {
        List<byte> data = new List<byte>();

        int half = a.Length / 2;

        for (int i = 0; i < half; i += 2) {
            data.AddRange(a[i]);
            data.AddRange(a[i + half]);
            data.AddRange(a[i + 1]);
            data.AddRange(a[i + half + 1]);
        }

        return data.ToArray();
    }

    private List<string> GetPList(string dir) {
        Regex r = new Regex(@"[-_.][pP](\d+)");

        string[] files = Directory.GetFiles(dir).Where(f => r.IsMatch(f)).OrderBy(f => int.Parse(r.Match(f).Groups[1].Value)).ToArray();

        return files.ToList();
    }

    private List<string> GetSList(string dir) {
        Regex r = new Regex(@"[-_.][sS](\d+)");

        string[] files = Directory.GetFiles(dir).Where(f => r.IsMatch(f)).OrderBy(f => int.Parse(r.Match(f).Groups[1].Value)).ToArray();

        return files.ToList();
    }

    private List<string> GetMList(string dir) {
        Regex r = new Regex(@"[-_.][mM](\d+)");

        string[] files = Directory.GetFiles(dir).Where(f => r.IsMatch(f)).OrderBy(f => int.Parse(r.Match(f).Groups[1].Value)).ToArray();

        return files.ToList();
    }

    private List<string> GetVList(string dir) {
        Regex r = new Regex(@"[-_.][vV](\d+)");

        string[] files = Directory.GetFiles(dir).Where(f => r.IsMatch(f)).OrderBy(f => int.Parse(r.Match(f).Groups[1].Value)).ToArray();

        return files.ToList();
    }

    private List<string> GetCList(string dir) {
        List<string> odd = new List<string>();
        List<string> even = new List<string>();

        Regex r1 = new Regex(@"[-_.][cC](\d+)");
        Regex r2 = new Regex(@"[-_.][cC]\d+(.*?)\.");

        string[] files = Directory.GetFiles(dir).Where(f => r1.IsMatch(f)).OrderBy(f => int.Parse(r1.Match(f).Groups[1].Value)).ThenBy(f => r2.Match(f).Groups[1].Value).ToArray();

        for (int i = 0; i < files.Length; i++) {
            if ((i & 1) == 0) {
                odd.Add(files[i]);
            } else {
                even.Add(files[i]);
            }
        }

        return odd.Concat(even).ToList();
    }

    public UInt32 GetPSize() {
        return (UInt32)P_data.Length;
    }

    public UInt32 GetSSize() {
        return (UInt32)S_data.Length;
    }

    public UInt32 GetMSize() {
        return (UInt32)M_data.Length;
    }

    public UInt32 GetVSize() {
        return (UInt32)V_data.Length;
    }
    public UInt32 GetCSize() {
        return (UInt32)C_data.Length;
    }

    public List<string> GetFilesList() {
        return P_List.Concat(S_List).Concat(M_List).Concat(V_List).Concat(C_List).ToList();
    }

    public void Save(string fileName) {
        File.AppendAllBytes(fileName, P_data);
        File.AppendAllBytes(fileName, S_data);
        File.AppendAllBytes(fileName, M_data);
        File.AppendAllBytes(fileName, V_data);
        File.AppendAllBytes(fileName, C_data);
    }

    public bool HasPROMs() {
        return P_List.Count > 0;
    }
}