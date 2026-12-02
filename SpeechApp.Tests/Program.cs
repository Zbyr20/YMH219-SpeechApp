using System;
using System.IO;
using System.Text;
using SpeechApp.Services;

namespace SpeechApp.Tests
{
    /// <summary>
    /// Mini test çalıştırıcı: her test bir metot; hata fırlatırsa FAILED sayılır.
    /// Çıkış kodu: tüm testler geçerse 0, aksi halde 1 (CI için).
    /// </summary>
    internal static class Program
    {
        private static int _passed, _failed;

        // Türkçeye özgü tüm harfler — her kodlamada aynı metne dönmeli.
        private const string Turkish = "Çığ düşüşü: İstanbul'da ŞİŞLİ, ağaç, göğüs, Öğretmen, Ünye.";

        private static int Main()
        {
            Run("ESKİ okuma (Encoding.UTF8) ANSI dosyada Türkçe harfleri bozar (hatanın kanıtı)", OldBehaviour_AnsiFile_IsCorrupted);
            Run("Windows-1254 (ANSI) dosya doğru okunur", Ansi1254_IsDecodedCorrectly);
            Run("ANSI dosyada kodlama adı Windows-1254 olarak bildirilir", Ansi1254_ReportsEncodingName);
            Run("BOM'suz UTF-8 doğru okunur", Utf8NoBom_IsDecodedCorrectly);
            Run("BOM'lu UTF-8 doğru okunur ve BOM metne karışmaz", Utf8Bom_IsStripped);
            Run("Uygulamanın kendi kaydettiği dosya (UTF8Encoding(true)) geri okunur", AppSavedFile_RoundTrips);
            Run("UTF-16 LE (Not Defteri 'Unicode') doğru okunur", Utf16Le_IsDecodedCorrectly);
            Run("UTF-16 BE doğru okunur", Utf16Be_IsDecodedCorrectly);
            Run("UTF-32 LE, UTF-16 LE sanılmaz", Utf32Le_IsNotMistakenForUtf16);
            Run("Yalnızca ASCII metin UTF-8 olarak okunur", Ascii_IsUtf8);
            Run("Boş dosya boş metin verir", Empty_ReturnsEmpty);
            Run("Satır sonları (CRLF) korunur", CrLf_IsPreserved);
            Run("NUL baytlı (ikili) dosya reddedilir", Binary_IsRejected);
            Run("Bozuk UTF-16 dosya anlaşılır hata verir", BrokenUtf16_GivesClearError);
            Run("null bayt dizisi ArgumentNullException verir", Null_Throws);
            Run("ReadFile: ANSI dosya diskten doğru okunur", ReadFile_Ansi_FromDisk);
            Run("ReadFile: sınırdaki boyut kabul edilir", ReadFile_AtLimit_IsAccepted);
            Run("ReadFile: sınırı aşan dosya reddedilir (arayüz donmasın)", ReadFile_TooLarge_IsRejected);
            Run("ReadFile: olmayan dosya IOException verir (form bunu yakalar)", ReadFile_Missing_ThrowsIOException);

            Console.WriteLine();
            Console.WriteLine(_passed + " passed, " + _failed + " failed");
            return _failed == 0 ? 0 : 1;
        }

        // ================================================================ testler

        private static void OldBehaviour_AnsiFile_IsCorrupted()
        {
            byte[] ansi = TextFileDecoder.GetTurkishAnsi().GetBytes(Turkish);
            string old = Encoding.UTF8.GetString(ansi);   // eski BtnOpenTxt_Click davranışı
            Assert(old != Turkish, "eski yöntem metni doğru okumamalıydı");
            Assert(old.Contains("�"), "eski yöntem '�' üretmeliydi");
        }

        private static void Ansi1254_IsDecodedCorrectly()
        {
            byte[] ansi = TextFileDecoder.GetTurkishAnsi().GetBytes(Turkish);
            string name;
            AssertEqual(Turkish, TextFileDecoder.Decode(ansi, out name));
        }

        private static void Ansi1254_ReportsEncodingName()
        {
            string name;
            TextFileDecoder.Decode(TextFileDecoder.GetTurkishAnsi().GetBytes(Turkish), out name);
            Assert(name.StartsWith("Windows-1254"), "kodlama adı: " + name);
        }

        private static void Utf8NoBom_IsDecodedCorrectly()
        {
            string name;
            AssertEqual(Turkish, TextFileDecoder.Decode(new UTF8Encoding(false).GetBytes(Turkish), out name));
            AssertEqual("UTF-8", name);
        }

        private static void Utf8Bom_IsStripped()
        {
            string name;
            string text = TextFileDecoder.Decode(WithPreamble(new UTF8Encoding(true), Turkish), out name);
            AssertEqual(Turkish, text);
            Assert(text[0] != '﻿', "BOM metnin başında kalmamalı");
            AssertEqual("UTF-8 (BOM)", name);
        }

        private static void AppSavedFile_RoundTrips()
        {
            // BtnSaveStt_Click: File.WriteAllText(path, text, new UTF8Encoding(true))
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, Turkish, new UTF8Encoding(true));
                string name;
                AssertEqual(Turkish, TextFileDecoder.ReadFile(path, out name));
            }
            finally { File.Delete(path); }
        }

        private static void Utf16Le_IsDecodedCorrectly()
        {
            string name;
            AssertEqual(Turkish, TextFileDecoder.Decode(WithPreamble(new UnicodeEncoding(false, true), Turkish), out name));
            AssertEqual("UTF-16 LE", name);
        }

        private static void Utf16Be_IsDecodedCorrectly()
        {
            string name;
            AssertEqual(Turkish, TextFileDecoder.Decode(WithPreamble(new UnicodeEncoding(true, true), Turkish), out name));
            AssertEqual("UTF-16 BE", name);
        }

        private static void Utf32Le_IsNotMistakenForUtf16()
        {
            string name;
            AssertEqual(Turkish, TextFileDecoder.Decode(WithPreamble(new UTF32Encoding(false, true), Turkish), out name));
            AssertEqual("UTF-32 LE", name);
        }

        private static void Ascii_IsUtf8()
        {
            string name;
            AssertEqual("Hello world", TextFileDecoder.Decode(Encoding.ASCII.GetBytes("Hello world"), out name));
            AssertEqual("UTF-8", name);
        }

        private static void Empty_ReturnsEmpty()
        {
            string name;
            AssertEqual("", TextFileDecoder.Decode(new byte[0], out name));
        }

        private static void CrLf_IsPreserved()
        {
            string text = "Birinci satır\r\nİkinci satır\r\n";
            string name;
            AssertEqual(text, TextFileDecoder.Decode(TextFileDecoder.GetTurkishAnsi().GetBytes(text), out name));
        }

        private static void Binary_IsRejected()
        {
            // RIFF/WAVE başlığı gibi NUL içeren bir içerik
            byte[] wav = { 0x52, 0x49, 0x46, 0x46, 0x24, 0x00, 0x00, 0x00, 0x57, 0x41, 0x56, 0x45 };
            string name;
            Throws<SpeechServiceException>(() => TextFileDecoder.Decode(wav, out name));
        }

        private static void BrokenUtf16_GivesClearError()
        {
            // FF FE + eşi olmayan yüksek vekil (D800) → geçersiz UTF-16
            byte[] broken = { 0xFF, 0xFE, 0x00, 0xD8, 0x41, 0x00 };
            string name;
            Throws<SpeechServiceException>(() => TextFileDecoder.Decode(broken, out name));
        }

        private static void Null_Throws()
        {
            string name;
            Throws<ArgumentNullException>(() => TextFileDecoder.Decode(null, out name));
        }

        private static void ReadFile_Ansi_FromDisk()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllBytes(path, TextFileDecoder.GetTurkishAnsi().GetBytes(Turkish));
                string name;
                AssertEqual(Turkish, TextFileDecoder.ReadFile(path, out name));
            }
            finally { File.Delete(path); }
        }

        private static void ReadFile_AtLimit_IsAccepted()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllBytes(path, Filled((int)TextFileDecoder.MaxFileBytes, (byte)'a'));
                string name;
                AssertEqual((int)TextFileDecoder.MaxFileBytes, TextFileDecoder.ReadFile(path, out name).Length);
            }
            finally { File.Delete(path); }
        }

        private static void ReadFile_TooLarge_IsRejected()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllBytes(path, Filled((int)TextFileDecoder.MaxFileBytes + 1, (byte)'a'));
                string name;
                var ex = Throws<SpeechServiceException>(() => TextFileDecoder.ReadFile(path, out name));
                Assert(ex.Message.Contains("çok büyük"), "mesaj: " + ex.Message);
            }
            finally { File.Delete(path); }
        }

        private static void ReadFile_Missing_ThrowsIOException()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
            string name;
            Throws<IOException>(() => TextFileDecoder.ReadFile(path, out name));
        }

        // ================================================================ yardımcılar

        private static byte[] WithPreamble(Encoding enc, string text)
        {
            byte[] pre = enc.GetPreamble();
            byte[] body = enc.GetBytes(text);
            byte[] all = new byte[pre.Length + body.Length];
            Buffer.BlockCopy(pre, 0, all, 0, pre.Length);
            Buffer.BlockCopy(body, 0, all, pre.Length, body.Length);
            return all;
        }

        private static byte[] Filled(int length, byte value)
        {
            byte[] b = new byte[length];
            for (int i = 0; i < length; i++) b[i] = value;
            return b;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("  PASS  " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("  FAIL  " + name + "\n        " + ex.GetType().Name + ": " + ex.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void AssertEqual<T>(T expected, T actual)
        {
            if (!Equals(expected, actual))
                throw new Exception("beklenen <" + expected + ">, gelen <" + actual + ">");
        }

        private static T Throws<T>(Action action) where T : Exception
        {
            try { action(); }
            catch (T ex) { return ex; }
            catch (Exception ex) { throw new Exception("beklenen " + typeof(T).Name + ", gelen " + ex.GetType().Name + ": " + ex.Message); }
            throw new Exception("beklenen " + typeof(T).Name + ", hiçbir istisna gelmedi");
        }
    }
}
