using System;
using System.Collections.Generic;

class BirthdayMoonCs
{
    // ==== Pengaturan ====
    static bool USE_COLOR = true; // set false kalau warna tidak didukung
    static string nama = "Kak Mundi";
    static string panggilan = "Moon / Bulan";

    // ==== Warna ANSI ====
    static string C(string code) => USE_COLOR ? $"\u001B[{code}m" : "";
    const string RESET = "\u001B[0m";

    static List<string> WrapText(string s, int width)
    {
        var outLines = new List<string>();
        var words = s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var line = "";
        foreach (var w in words)
        {
            if (line.Length == 0) line = w;
            else if (line.Length + 1 + w.Length > width)
            {
                outLines.Add(line);
                line = w;
            }
            else line += " " + w;
        }
        if (line.Length > 0) outLines.Add(line);
        if (outLines.Count == 0) outLines.Add("");
        return outLines;
    }

    static void PrintFramed(List<string> lines, int pad, char border)
    {
        int max = 0;
        foreach (var l in lines) if (l.Length > max) max = l.Length;
        int w = max + pad * 2;
        string top = new string(border, w + 4);
        Console.WriteLine($"{C("1;36")}{top}{RESET}");
        foreach (var l in lines)
        {
            int left = pad + (max - l.Length) / 2;
            int right = w - left - l.Length;
            Console.WriteLine($"{C("1;36")}{border} {RESET}" +
                              new string(' ', left) + l + new string(' ', right) +
                              $"{C("1;36")} {border}{RESET}");
        }
        Console.WriteLine($"{C("1;36")}{top}{RESET}");
    }

    static void PrintBanner()
    {
        string[] art = {
            "        _..._       ",
            "     .-`     `-.    ",
            "   .`  .-'''-.  `.  ",
            "  /   /  _   _\\  \\ ",
            " ;   |  ( ) ( ) |  ;",
            " |   |   ___     |  |",
            " ;   |  (___)    |  ;",
            "  \\   \\         /  / ",
            "   `.  `-.___.-'  .` ",
            "     `-._______.-`   "
        };
        foreach (var row in art) Console.WriteLine($"{C("1;33")}{row}{RESET}");
        Console.WriteLine();
    }

    static void Main()
    {
        var rng = new Random();

        var bullets = new List<string> {
            "Semoga hidupmu seperti fase bulan: sabit sampai purnama—tetap bikin orang menengadah kagum.",
            "Upgrade usia sukses: umur_baru = umur_lama + 1; // auto nambah tawa dan rezeki.",
            "Tetap jadi satelit persahabatan paling setia—nggak pernah keluar dari orbit yang sayang padamu.",
            "Kalau ada 'gerhana', anggap itu cuma bayangan lewat. Setelah itu bersinar lagi lebih terang!",
            "Rezeki seterang purnama, ide seliar meteor, hati seteduh malam berbulan."
        };

        var punch = new List<string> {
            "Terima kasih sudah jadi kakak onlen-ku—hadir di chat seperti gravitasi yang menenangkan. 🤝",
            "Semoga notifikasi darimu selalu muncul pas lagi butuh semangat. 📲",
            "Kalau bahagia itu gravitasi, kamu pusat orbit-nya. 🌚",
            "Semoga mimpimu mendarat mulus—tanpa roket cadangan! 🚀",
            "Namamu Bulan, tapi vibe-mu bintang lima. ✨"
        };

        // Shuffle sederhana
        void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
        Shuffle(bullets);
        Shuffle(punch);

        PrintBanner();

        var title = new List<string> {
            "SELAMAT ULANG TAHUN",
            $"{nama} ({panggilan})"
        };
        PrintFramed(title, 3, '#');
        Console.WriteLine();

        var body = new List<string>();
        body.AddRange(WrapText($"Halo {nama}—alias {panggilan}! Ini paket ucapan edisi kosmik khusus untukmu:", 66));
        body.Add("");
        for (int i = 0; i < Math.Min(3, bullets.Count); i++)
            body.AddRange(WrapText("• " + bullets[i], 66));
        body.Add("");
        body.AddRange(WrapText(punch[0], 66));
        body.Add("");
        body.AddRange(WrapText($"Tetap jadi cahaya di malam siapa pun, dengan cara yang cuma kamu punya. HBD, {nama}! 🎂🌕", 66));

        PrintFramed(body, 2, '*');
        Console.WriteLine();
        Console.WriteLine($"{C("2;37")}(dibuat dengan cinta dan C#){RESET}");
    }
}
