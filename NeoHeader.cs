using System.Runtime.InteropServices;
using System.Text;

[StructLayout(LayoutKind.Sequential)]
public class NeoHeader {
    public byte header1, header2, header3, version;
    public UInt32 PSize, SSize, MSize, V1Size, V2Size, CSize;
    public UInt32 Year;
    public UInt32 Genre;
    public UInt32 Screenshot;
    public UInt32 NGH;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 33)]
    public byte[] Name;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
    public byte[] Manu;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 418)]
    public byte[] Filler;

    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3584)]
    public byte[] Filler2;

    public NeoHeader() {
        this.header1 = (byte)'N';
        this.header2 = (byte)'E';
        this.header3 = (byte)'O';

        this.version = 0x01;

        this.Name = new byte[33];
        this.Manu = new byte[17];

        this.Filler = new byte[418];
        this.Filler2 = new byte[3584];
    }

    public NeoHeader(string name, string manufacturer, Genre g, UInt32 year) : this() {
        Encoding.ASCII.GetBytes(name.Substring(0, Math.Min(name.Length, 33))).CopyTo(this.Name, 0);
        Encoding.ASCII.GetBytes(manufacturer.Substring(0, Math.Min(manufacturer.Length, 17))).CopyTo(this.Manu, 0);
        this.Genre = (byte)g;
        this.Year = year;
    }

    public void Save(string fileName) {
        int size = Marshal.SizeOf(typeof(NeoHeader));
        byte[] arr = new byte[size];
        IntPtr ptr = Marshal.AllocHGlobal(size);

        try {
            Marshal.StructureToPtr(this, ptr, true);
            Marshal.Copy(ptr, arr, 0, size);
            File.WriteAllBytes(fileName, arr);
        }
        finally {
            Marshal.FreeHGlobal(ptr);
        }
    }
}

public enum Genre : byte { Other, Action, BeatEmUp, Sports, Driving, Platformer, Mahjong, Shooter, Quiz, Fighting, Puzzle };