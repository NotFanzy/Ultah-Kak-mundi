import java.util.*;

public class BirthdayMoon {
    // ==== Pengaturan ====
    static boolean USE_COLOR = true; // set false kalau warna tidak didukung terminal
    static String nama = "Kak Mundi";
    static String panggilan = "Moon / Bulan";

    // ==== Warna ANSI ====
    static String C(String code) { return USE_COLOR ? "\u001B[" + code + "m" : ""; }
    static final String RESET = "\u001B[0m";

    static List<String> wrapText(String s, int width) {
        List<String> out = new ArrayList<>();
        String[] words = s.split("\\s+");
        StringBuilder line = new StringBuilder();
        for (String w : words) {
            if (line.length() == 0) {
                line.append(w);
            } else if (line.length() + 1 + w.length() > width) {
                out.add(line.toString());
                line = new StringBuilder(w);
            } else {
                line.append(' ').append(w);
            }
        }
        if (line.length() > 0) out.add(line.toString());
        if (out.isEmpty()) out.add("");
        return out;
    }

    static void printFramed(List<String> lines, int pad, char border) {
        int max = 0;
        for (String l : lines) max = Math.max(max, l.length());
        int w = max + pad * 2;
        String top = String.valueOf(border).repeat(w + 4);
        System.out.println(C("1;36") + top + RESET);
        for (String l : lines) {
            int left = pad + (max - l.length()) / 2;
            int right = w - left - l.length();
            System.out.println(C("1;36") + border + " " + RESET
                    + " ".repeat(left) + l + " ".repeat(right)
                    + C("1;36") + " " + border + RESET);
        }
        System.out.println(C("1;36") + top + RESET);
    }

    static void printBanner() {
        String[] art = {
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
        for (String row : art) System.out.println(C("1;33") + row + RESET);
        System.out.println();
    }

    public static void main(String[] args) {
        Random rng = new Random();

        List<String> bullets = new ArrayList<>(Arrays.asList(
            "Semoga hidupmu seperti fase bulan: sabit sampai purnama—tetap bikin orang menengadah kagum.",
            "Upgrade usia sukses: umur_baru = umur_lama + 1; // auto nambah tawa dan rezeki.",
            "Tetap jadi satelit persahabatan paling setia—nggak pernah keluar dari orbit yang sayang padamu.",
            "Kalau ada 'gerhana', anggap saja itu bayangan lewat. Setelah itu bersinar lagi lebih terang!",
            "Rezeki seterang purnama, ide seliar meteor, hati seteduh malam berbulan."
        ));

        List<String> punch = new ArrayList<>(Arrays.asList(
            "Terima kasih sudah jadi kakak onlen-ku—hadir di chat seperti gravitasi yang menenangkan. 🤝",
            "Semoga notifikasi darimu selalu muncul pas lagi butuh semangat. 📲",
            "Kalau bahagia itu gravitasi, kamu pusat orbit-nya. 🌚",
            "Semoga mimpimu mendarat mulus—tanpa perlu roket cadangan! 🚀",
            "Namamu Bulan, tapi vibe-mu bintang lima. ✨"
        ));

        Collections.shuffle(bullets, rng);
        Collections.shuffle(punch, rng);

        printBanner();

        List<String> title = Arrays.asList(
            "SELAMAT ULANG TAHUN",
            nama + " (" + panggilan + ")"
        );
        printFramed(title, 3, '#');
        System.out.println();

        List<String> body = new ArrayList<>();
        body.addAll(wrapText("Halo " + nama + "—alias " + panggilan + "! Ini paket ucapan edisi kosmik khusus untukmu:", 66));
        body.add("");
        for (int i = 0; i < Math.min(3, bullets.size()); i++) {
            body.addAll(wrapText("• " + bullets.get(i), 66));
        }
        body.add("");
        body.addAll(wrapText(punch.get(0), 66));
        body.add("");
        body.addAll(wrapText("Tetap jadi cahaya di malam siapa pun, dengan cara yang cuma kamu punya. HBD, " + nama + "! 🎂🌕", 66));

        printFramed(body, 2, '*');
        System.out.println();
        System.out.println(C("2;37") + "(dibuat dengan cinta dan Java)" + RESET);
    }
}
