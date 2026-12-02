using System;
using System.IO;
using System.Text;

namespace SpeechApp.Services
{
    /// <summary>
    /// .txt dosyalarını doğru kodlamayla okur.
    ///
    /// Sorun: Eski Not Defteri (Windows 10 1903 öncesi) ve birçok Türkçe program metni
    /// "ANSI" yani Windows-1254 kodlamasıyla kaydeder. Bu dosyalar UTF-8 sanılarak okunursa
    /// ç, ğ, ı, İ, ö, ş, ü harfleri '�' olur ve TTS bu harfleri okuyamaz.
    ///
    /// Sıra: BOM varsa ona uy → BOM yoksa katı (hatada istisna atan) UTF-8 dene →
    /// geçersiz bayt varsa Windows-1254 (Türkçe) ile çöz.
    ///
    /// Windows Forms'a bağımlı değildir; bu yüzden SpeechApp.Tests içinde
    /// Windows olmadan da test edilir.
    /// </summary>
    public static class TextFileDecoder
    {
        /// <summary>
        /// RichTextBox ve kelime vurgulama için makul üst sınır (~1000 sayfa düz metin).
        /// Yanlışlıkla seçilen büyük bir log ya da ikili dosya arayüzü dondurmasın.
        /// </summary>
        public const long MaxFileBytes = 2 * 1024 * 1024;

        public const int TurkishAnsiCodePage = 1254;

        private static readonly Encoding StrictUtf8 = new UTF8Encoding(false, true);

        /// <summary>Dosyayı okur; hangi kodlamanın kullanıldığını <paramref name="encodingName"/> ile bildirir.</summary>
        /// <exception cref="SpeechServiceException">Dosya çok büyükse ya da metin dosyası değilse.</exception>
        /// <exception cref="IOException">Dosya okunamazsa.</exception>
        /// <exception cref="UnauthorizedAccessException">Erişim izni yoksa.</exception>
        public static string ReadFile(string path, out string encodingName)
        {
            long length = new FileInfo(path).Length;
            if (length > MaxFileBytes)
                throw new SpeechServiceException(string.Format(
                    "Dosya çok büyük ({0:0.0} MB). En fazla {1} MB'lık metin dosyaları açılabilir.",
                    length / 1024.0 / 1024.0, MaxFileBytes / 1024 / 1024));

            return Decode(File.ReadAllBytes(path), out encodingName);
        }

        /// <summary>Bayt dizisini metne çevirir (BOM → katı UTF-8 → Windows-1254).</summary>
        /// <exception cref="SpeechServiceException">İçerik metin değilse (BOM'suz dosyada NUL baytı).</exception>
        public static string Decode(byte[] bytes, out string encodingName)
        {
            if (bytes == null) throw new ArgumentNullException("bytes");

            // 1) BOM (Byte Order Mark): dosya kodlamasını kendisi söylüyor.
            //    UTF-32 LE (FF FE 00 00), UTF-16 LE'den (FF FE) önce denetlenmeli.
            if (StartsWith(bytes, 0xFF, 0xFE, 0x00, 0x00)) return Strip(bytes, 4, new UTF32Encoding(false, true, true), "UTF-32 LE", out encodingName);
            if (StartsWith(bytes, 0xEF, 0xBB, 0xBF)) return Strip(bytes, 3, new UTF8Encoding(true), "UTF-8 (BOM)", out encodingName);
            if (StartsWith(bytes, 0xFF, 0xFE)) return Strip(bytes, 2, new UnicodeEncoding(false, true, true), "UTF-16 LE", out encodingName);
            if (StartsWith(bytes, 0xFE, 0xFF)) return Strip(bytes, 2, new UnicodeEncoding(true, true, true), "UTF-16 BE", out encodingName);

            // 2) BOM yoksa ve içinde NUL varsa büyük olasılıkla metin değil (ör. .wav, .exe).
            if (Array.IndexOf(bytes, (byte)0) >= 0)
                throw new SpeechServiceException("Seçilen dosya bir metin dosyası gibi görünmüyor.");

            // 3) Katı UTF-8: tek bir geçersiz bayt bile DecoderFallbackException fırlatır.
            //    Varsayılan Encoding.UTF8 bunu sessizce '�' yapar — hatanın asıl kaynağı buydu.
            try
            {
                string text = StrictUtf8.GetString(bytes);
                encodingName = "UTF-8";
                return text;
            }
            catch (DecoderFallbackException)
            {
                // 4) UTF-8 değil → Türkçe ANSI.
                encodingName = "Windows-1254 (ANSI, Türkçe)";
                return GetTurkishAnsi().GetString(bytes);
            }
        }

        /// <summary>
        /// .NET 5+ sürümlerinde kod sayfası kodlamaları (1254 vb.) varsayılan olarak kayıtlı değildir;
        /// CodePagesEncodingProvider kaydedilmeden Encoding.GetEncoding(1254) NotSupportedException verir.
        /// </summary>
        public static Encoding GetTurkishAnsi()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);   // birden çok çağrı zararsız
            return Encoding.GetEncoding(TurkishAnsiCodePage);
        }

        private static bool StartsWith(byte[] bytes, params byte[] prefix)
        {
            if (bytes.Length < prefix.Length) return false;
            for (int i = 0; i < prefix.Length; i++)
                if (bytes[i] != prefix[i]) return false;
            return true;
        }

        private static string Strip(byte[] bytes, int bomLength, Encoding encoding, string name, out string encodingName)
        {
            encodingName = name;
            try
            {
                return encoding.GetString(bytes, bomLength, bytes.Length - bomLength);
            }
            catch (DecoderFallbackException ex)
            {
                throw new SpeechServiceException("Dosya " + name + " olarak işaretlenmiş ama içeriği bozuk.", ex);
            }
        }
    }
}
