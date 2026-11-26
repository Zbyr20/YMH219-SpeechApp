using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Windows.Globalization;
using Windows.Media.SpeechRecognition;

namespace SpeechApp.Services
{
    /// <summary>
    /// Windows 10/11'in yerleşik konuşma tanıması (Windows.Media.SpeechRecognition, WinRT).
    /// Windows'ta konuşma dil paketi yüklü olan dilleri (Türkçe dahil) destekler.
    /// Serbest dikte için Windows Ayarlar > Gizlilik > Konuşma bölümünde
    /// "Çevrimiçi konuşma tanıma" açık olmalıdır.
    /// </summary>
    public class WindowsSpeechRecognitionService : ISpeechToTextService
    {
        // Kullanıcı çevrimiçi konuşma gizlilik bildirimini kabul etmemişse gelen HRESULT
        private const int HResultPrivacyStatementDeclined = unchecked((int)0x80045509);

        private SpeechRecognizer _recognizer;

        public string DisplayName { get { return "Windows (WinRT, Türkçe destekli)"; } }
        public bool IsListening { get; private set; }

        public event EventHandler<RecognitionResultInfo> TextRecognized;
        public event EventHandler<string> HypothesisChanged;
        public event EventHandler<string> ListeningStopped;
        public event EventHandler<int> AudioLevelChanged { add { } remove { } }   // bu motor ses seviyesi vermiyor

        public IList<string> GetLanguages()
        {
            try
            {
                var list = SpeechRecognizer.SupportedTopicLanguages.Select(l => l.LanguageTag).ToList();
                // Sistem dili listede varsa başa al (genellikle tr-TR)
                string sys = SpeechRecognizer.SystemSpeechLanguage != null ? SpeechRecognizer.SystemSpeechLanguage.LanguageTag : null;
                if (sys != null && list.Remove(sys)) list.Insert(0, sys);
                return list;
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        public async Task StartAsync(string languageTag)
        {
            if (IsListening) return;

            DisposeRecognizer();   // önceki oturumdan kalan tanıyıcı varsa temizle

            try
            {
                _recognizer = new SpeechRecognizer(new Language(languageTag));

                // Varsayılan dikte dilbilgisini derle
                SpeechRecognitionCompilationResult compile = await _recognizer.CompileConstraintsAsync();
                if (compile.Status != SpeechRecognitionResultStatus.Success)
                    throw new SpeechServiceException("Dilbilgisi derlenemedi: " + compile.Status);

                // Uzun sessizliklerde otomatik durmasın
                _recognizer.ContinuousRecognitionSession.AutoStopSilenceTimeout = TimeSpan.FromMinutes(10);
                _recognizer.ContinuousRecognitionSession.ResultGenerated += Session_ResultGenerated;
                _recognizer.ContinuousRecognitionSession.Completed += Session_Completed;
                _recognizer.HypothesisGenerated += Recognizer_HypothesisGenerated;

                await _recognizer.ContinuousRecognitionSession.StartAsync();
                IsListening = true;
            }
            catch (SpeechServiceException)
            {
                DisposeRecognizer();
                throw;
            }
            catch (Exception ex)
            {
                DisposeRecognizer();
                throw new SpeechServiceException(Describe(ex), ex);
            }
        }

        public async Task StopAsync()
        {
            if (!IsListening || _recognizer == null) return;
            try
            {
                await _recognizer.ContinuousRecognitionSession.StopAsync();   // Completed tetiklenir
            }
            catch (Exception)
            {
                // Oturum zaten kapanmış olabilir
                IsListening = false;
                DisposeRecognizer();
                RaiseStopped("Dinleme durduruldu");
            }
        }

        private void Session_ResultGenerated(SpeechContinuousRecognitionSession sender,
                                             SpeechContinuousRecognitionResultGeneratedEventArgs args)
        {
            SpeechRecognitionResult r = args.Result;
            if (r == null || string.IsNullOrWhiteSpace(r.Text)) return;
            if (r.Confidence == SpeechRecognitionConfidence.Rejected) return;

            EventHandler<RecognitionResultInfo> h = TextRecognized;
            if (h != null) h(this, new RecognitionResultInfo(r.Text, r.RawConfidence));
        }

        private void Recognizer_HypothesisGenerated(SpeechRecognizer sender, SpeechRecognitionHypothesisGeneratedEventArgs args)
        {
            EventHandler<string> h = HypothesisChanged;
            if (h != null && args.Hypothesis != null) h(this, args.Hypothesis.Text);
        }

        private void Session_Completed(SpeechContinuousRecognitionSession sender,
                                       SpeechContinuousRecognitionCompletedEventArgs args)
        {
            IsListening = false;
            string reason;
            switch (args.Status)
            {
                case SpeechRecognitionResultStatus.Success: reason = "Dinleme durduruldu"; break;
                case SpeechRecognitionResultStatus.TimeoutExceeded: reason = "Uzun süre ses gelmediği için durdu"; break;
                case SpeechRecognitionResultStatus.MicrophoneUnavailable: reason = "Mikrofon kullanılamıyor"; break;
                case SpeechRecognitionResultStatus.NetworkFailure: reason = "Ağ hatası (çevrimiçi tanıma)"; break;
                case SpeechRecognitionResultStatus.AudioQualityFailure: reason = "Ses kalitesi yetersiz"; break;
                default: reason = "Dinleme bitti: " + args.Status; break;
            }
            // Tanıyıcıyı kendi olay işleyicisi içinde Dispose etmiyoruz; sonraki StartAsync/Dispose temizler.
            RaiseStopped(reason);
        }

        private static string Describe(Exception ex)
        {
            if (ex.HResult == HResultPrivacyStatementDeclined)
                return "Windows çevrimiçi konuşma tanıma izni verilmemiş.\n" +
                       "Ayarlar > Gizlilik ve güvenlik > Konuşma > \"Çevrimiçi konuşma tanıma\" seçeneğini açın.";
            if (ex is UnauthorizedAccessException)
                return "Mikrofon erişimi reddedildi.\n" +
                       "Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünden masaüstü uygulamalarına izin verin.";
            if (ex is ArgumentException)
                return "Seçilen dil bu bilgisayarda desteklenmiyor. Windows'a ilgili konuşma dil paketini yükleyin.";
            return "Konuşma tanıma başlatılamadı (mikrofon bağlı mı?).\nAyrıntı: " + ex.Message;
        }

        private void RaiseStopped(string reason)
        {
            EventHandler<string> h = ListeningStopped;
            if (h != null) h(this, reason);
        }

        private void DisposeRecognizer()
        {
            if (_recognizer == null) return;
            try
            {
                _recognizer.ContinuousRecognitionSession.ResultGenerated -= Session_ResultGenerated;
                _recognizer.ContinuousRecognitionSession.Completed -= Session_Completed;
                _recognizer.HypothesisGenerated -= Recognizer_HypothesisGenerated;
                _recognizer.Dispose();
            }
            catch (Exception) { }
            _recognizer = null;
        }

        public void Dispose()
        {
            IsListening = false;
            DisposeRecognizer();
        }
    }
}
