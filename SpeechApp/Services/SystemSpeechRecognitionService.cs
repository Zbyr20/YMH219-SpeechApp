using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Threading.Tasks;

namespace SpeechApp.Services
{
    /// <summary>
    /// System.Speech (SAPI) ile çevrimdışı konuşma tanıma.
    /// Windows'ta yüklü "masaüstü" tanıma motorlarını kullanır; çoğu sistemde yalnızca
    /// İngilizce (en-US / en-GB) vb. bulunur. Türkçe için WindowsSpeechRecognitionService kullanın.
    /// </summary>
    public class SystemSpeechRecognitionService : ISpeechToTextService
    {
        private SpeechRecognitionEngine _engine;

        public string DisplayName { get { return "System.Speech (SAPI, çevrimdışı)"; } }
        public bool IsListening { get; private set; }

        public event EventHandler<RecognitionResultInfo> TextRecognized;
        public event EventHandler<string> HypothesisChanged;
        public event EventHandler<string> ListeningStopped;
        public event EventHandler<int> AudioLevelChanged;

        public IList<string> GetLanguages()
        {
            try
            {
                return SpeechRecognitionEngine.InstalledRecognizers()
                    .Select(r => r.Culture.Name)
                    .Distinct()
                    .ToList();
            }
            catch (Exception)
            {
                // SAPI bileşenleri yoksa boş liste dön; form kullanıcıyı bilgilendirir.
                return new List<string>();
            }
        }

        public Task StartAsync(string languageTag)
        {
            if (IsListening) return Task.FromResult(0);

            RecognizerInfo info = SpeechRecognitionEngine.InstalledRecognizers()
                .FirstOrDefault(r => string.Equals(r.Culture.Name, languageTag, StringComparison.OrdinalIgnoreCase));
            if (info == null)
                throw new SpeechServiceException(
                    "'" + languageTag + "' dili için yüklü bir SAPI tanıma motoru bulunamadı.\n" +
                    "Farklı bir dil seçin veya 'Windows (WinRT)' motorunu deneyin.");

            DisposeEngine();   // önceki oturumdan kalan motor varsa temizle

            try
            {
                _engine = new SpeechRecognitionEngine(info);
                _engine.LoadGrammar(new DictationGrammar());      // serbest dikte
                _engine.SpeechRecognized += Engine_SpeechRecognized;
                _engine.SpeechHypothesized += Engine_SpeechHypothesized;
                _engine.AudioLevelUpdated += Engine_AudioLevelUpdated;
                _engine.RecognizeCompleted += Engine_RecognizeCompleted;

                // Mikrofon yoksa burada InvalidOperationException gelir.
                _engine.SetInputToDefaultAudioDevice();
                _engine.RecognizeAsync(RecognizeMode.Multiple);
                IsListening = true;
            }
            catch (InvalidOperationException ex)
            {
                DisposeEngine();
                throw new SpeechServiceException(
                    "Mikrofona erişilemedi. Bir mikrofonun bağlı ve Windows ayarlarında etkin olduğundan emin olun.\n" +
                    "Ayrıntı: " + ex.Message, ex);
            }
            catch (Exception ex) when (!(ex is SpeechServiceException))
            {
                DisposeEngine();
                throw new SpeechServiceException("Konuşma tanıma başlatılamadı: " + ex.Message, ex);
            }

            return Task.FromResult(0);
        }

        public Task StopAsync()
        {
            if (IsListening && _engine != null)
            {
                // RecognizeAsyncStop o anki cümleyi bitirip durur; RecognizeCompleted tetiklenir.
                _engine.RecognizeAsyncStop();
            }
            return Task.FromResult(0);
        }

        private void Engine_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result == null || string.IsNullOrWhiteSpace(e.Result.Text)) return;
            EventHandler<RecognitionResultInfo> h = TextRecognized;
            if (h != null) h(this, new RecognitionResultInfo(e.Result.Text, e.Result.Confidence));
        }

        private void Engine_SpeechHypothesized(object sender, SpeechHypothesizedEventArgs e)
        {
            EventHandler<string> h = HypothesisChanged;
            if (h != null && e.Result != null) h(this, e.Result.Text);
        }

        private void Engine_AudioLevelUpdated(object sender, AudioLevelUpdatedEventArgs e)
        {
            EventHandler<int> h = AudioLevelChanged;
            if (h != null) h(this, e.AudioLevel);
        }

        private void Engine_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            IsListening = false;
            string reason = e.Error != null ? "Hata: " + e.Error.Message
                          : e.Cancelled ? "İptal edildi"
                          : "Dinleme durduruldu";
            // Motoru kendi olay işleyicisi içinde Dispose etmiyoruz; bir sonraki
            // StartAsync veya Dispose çağrısında temizlenir.

            EventHandler<string> h = ListeningStopped;
            if (h != null) h(this, reason);
        }

        private void DisposeEngine()
        {
            if (_engine == null) return;
            _engine.SpeechRecognized -= Engine_SpeechRecognized;
            _engine.SpeechHypothesized -= Engine_SpeechHypothesized;
            _engine.AudioLevelUpdated -= Engine_AudioLevelUpdated;
            _engine.RecognizeCompleted -= Engine_RecognizeCompleted;
            _engine.Dispose();
            _engine = null;
        }

        public void Dispose()
        {
            if (_engine != null)
            {
                try { _engine.RecognizeAsyncCancel(); }
                catch (InvalidOperationException) { }
            }
            DisposeEngine();
            IsListening = false;
        }
    }
}
