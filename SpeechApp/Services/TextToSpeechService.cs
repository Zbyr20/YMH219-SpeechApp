using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;

namespace SpeechApp.Services
{
    public enum TtsState
    {
        Ready,
        Speaking,
        Paused
    }

    /// <summary>Okunan kelimenin metin içindeki konumu (vurgulama için).</summary>
    public class WordProgress
    {
        public int Position { get; private set; }
        public int Length { get; private set; }

        public WordProgress(int position, int length)
        {
            Position = position;
            Length = length;
        }
    }

    /// <summary>
    /// System.Speech.Synthesis.SpeechSynthesizer sınıfını sarmalar.
    /// Form doğrudan SpeechSynthesizer ile uğraşmaz; okuma, duraklatma, ses seçimi gibi
    /// işler bu sınıfın metotlarıyla yapılır.
    /// </summary>
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synth;

        public event EventHandler<TtsState> StateChanged;
        public event EventHandler<WordProgress> WordSpoken;
        /// <summary>Okuma bittiğinde; parametre true ise iptal edildi.</summary>
        public event EventHandler<bool> SpeakCompleted;

        public TextToSpeechService()
        {
            try
            {
                _synth = new SpeechSynthesizer();
                _synth.SetOutputToDefaultAudioDevice();
            }
            catch (Exception ex)
            {
                throw new SpeechServiceException(
                    "Metin okuma motoru başlatılamadı. Ses çıkış aygıtını kontrol edin.\nAyrıntı: " + ex.Message, ex);
            }

            _synth.StateChanged += (s, e) => Raise(StateChanged, Convert(e.State));
            _synth.SpeakProgress += (s, e) => Raise(WordSpoken, new WordProgress(e.CharacterPosition, e.CharacterCount));
            _synth.SpeakCompleted += (s, e) => Raise(SpeakCompleted, e.Cancelled);
        }

        public TtsState State
        {
            get { return Convert(_synth.State); }
        }

        /// <summary>-10 (yavaş) .. 10 (hızlı)</summary>
        public int Rate
        {
            get { return _synth.Rate; }
            set { _synth.Rate = Math.Max(-10, Math.Min(10, value)); }
        }

        /// <summary>0 .. 100</summary>
        public int Volume
        {
            get { return _synth.Volume; }
            set { _synth.Volume = Math.Max(0, Math.Min(100, value)); }
        }

        public string CurrentVoice
        {
            get { return _synth.Voice != null ? _synth.Voice.Name : null; }
        }

        /// <summary>Etkin seslerin "Ad (dil)" biçiminde listesi.</summary>
        public IList<VoiceItem> GetVoices()
        {
            return _synth.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => new VoiceItem(v.VoiceInfo.Name, v.VoiceInfo.Culture.Name, v.VoiceInfo.Gender.ToString()))
                .ToList();
        }

        public void SelectVoice(string name)
        {
            try
            {
                _synth.SelectVoice(name);
            }
            catch (ArgumentException ex)
            {
                throw new SpeechServiceException("Ses seçilemedi: " + name, ex);
            }
        }

        /// <summary>Metni eşzamansız okur (arayüz donmaz).</summary>
        public void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new SpeechServiceException("Okunacak metin boş.");

            Stop();
            _synth.SpeakAsync(text);
        }

        public void Pause()
        {
            if (_synth.State == SynthesizerState.Speaking) _synth.Pause();
        }

        public void Resume()
        {
            if (_synth.State == SynthesizerState.Paused) _synth.Resume();
        }

        public void Stop()
        {
            // Duraklatılmış bir okuma iptal edilmeden önce devam ettirilmelidir,
            // aksi halde iptal isteği beklemede kalabilir.
            if (_synth.State == SynthesizerState.Paused) _synth.Resume();
            _synth.SpeakAsyncCancelAll();
        }

        /// <summary>Metni hoparlör yerine bir .wav dosyasına kaydeder.</summary>
        public void SaveToWave(string text, string path)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new SpeechServiceException("Kaydedilecek metin boş.");

            using (var fileSynth = new SpeechSynthesizer())
            {
                if (CurrentVoice != null) fileSynth.SelectVoice(CurrentVoice);
                fileSynth.Rate = Rate;
                fileSynth.Volume = Volume;
                fileSynth.SetOutputToWaveFile(path);
                fileSynth.Speak(text);
                fileSynth.SetOutputToNull();
            }
        }

        private static TtsState Convert(SynthesizerState s)
        {
            switch (s)
            {
                case SynthesizerState.Speaking: return TtsState.Speaking;
                case SynthesizerState.Paused: return TtsState.Paused;
                default: return TtsState.Ready;
            }
        }

        private void Raise<T>(EventHandler<T> handler, T arg)
        {
            if (handler != null) handler(this, arg);
        }

        public void Dispose()
        {
            try { Stop(); }
            catch (Exception) { }
            _synth.Dispose();
        }
    }

    /// <summary>ComboBox'ta gösterilen ses bilgisi.</summary>
    public class VoiceItem
    {
        public string Name { get; private set; }
        public string Culture { get; private set; }
        public string Gender { get; private set; }

        public VoiceItem(string name, string culture, string gender)
        {
            Name = name;
            Culture = culture;
            Gender = gender;
        }

        public override string ToString()
        {
            return Name + " (" + Culture + ", " + Gender + ")";
        }
    }
}
