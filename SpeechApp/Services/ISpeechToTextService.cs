using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SpeechApp.Services
{
    /// <summary>Tanınan bir cümle (zaman damgası ve güven skoruyla).</summary>
    public class RecognitionResultInfo
    {
        public DateTime Time { get; private set; }
        public string Text { get; private set; }
        /// <summary>0..1 arası güven skoru.</summary>
        public double Confidence { get; private set; }

        public RecognitionResultInfo(string text, double confidence)
        {
            Time = DateTime.Now;
            Text = text;
            Confidence = confidence;
        }

        public override string ToString()
        {
            return string.Format("[{0:HH:mm:ss}] (%{1:0}) {2}", Time, Confidence * 100, Text);
        }
    }

    /// <summary>Kullanıcıya gösterilebilecek konuşma servisi hataları.</summary>
    public class SpeechServiceException : Exception
    {
        public SpeechServiceException(string message) : base(message) { }
        public SpeechServiceException(string message, Exception inner) : base(message, inner) { }
    }

    /// <summary>
    /// Konuşmayı metne çeviren motorların ortak arayüzü.
    /// Form hangi motorla çalıştığını bilmez; sadece bu arayüzü kullanır (polimorfizm).
    /// Olaylar arka plan iş parçacığından gelebilir; form UI iş parçacığına aktarmalıdır.
    /// </summary>
    public interface ISpeechToTextService : IDisposable
    {
        /// <summary>Arayüzde gösterilecek motor adı.</summary>
        string DisplayName { get; }

        bool IsListening { get; }

        /// <summary>Motorun desteklediği dil kodları (ör. "tr-TR", "en-US").</summary>
        IList<string> GetLanguages();

        /// <summary>Mikrofonu açar ve sürekli dinlemeye başlar.</summary>
        Task StartAsync(string languageTag);

        Task StopAsync();

        /// <summary>Kesinleşmiş bir cümle tanındığında.</summary>
        event EventHandler<RecognitionResultInfo> TextRecognized;

        /// <summary>Konuşma sürerken ara tahmin (isteğe bağlı).</summary>
        event EventHandler<string> HypothesisChanged;

        /// <summary>Dinleme kendiliğinden ya da hata ile bittiğinde; parametre açıklamadır.</summary>
        event EventHandler<string> ListeningStopped;

        /// <summary>Mikrofon ses seviyesi 0..100 (motor desteklemiyorsa hiç tetiklenmez).</summary>
        event EventHandler<int> AudioLevelChanged;
    }
}
