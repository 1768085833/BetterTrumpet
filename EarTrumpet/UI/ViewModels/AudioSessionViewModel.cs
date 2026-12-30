using EarTrumpet.DataModel;
using EarTrumpet.DataModel.Audio;
using EarTrumpet.Extensions;
using EarTrumpet.UI.Helpers;
using System.Windows.Input;

namespace EarTrumpet.UI.ViewModels
{
    public class AudioSessionViewModel : BindableBase
    {
        private readonly IStreamWithVolumeControl _stream;
        private bool _isAbsMuted;

        public AudioSessionViewModel(IStreamWithVolumeControl stream)
        {
            _stream = stream;
            _stream.PropertyChanged += Stream_PropertyChanged;

            _isAbsMuted = false;

            ToggleMute = new RelayCommand(() => IsMuted = !IsMuted);
        }

        ~AudioSessionViewModel()
        {
            _stream.PropertyChanged -= Stream_PropertyChanged;
        }

        private void Stream_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            RaisePropertyChanged(e.PropertyName);
        }

        public string Id => _stream.Id;
        public virtual string DisplayName => Id;
        protected virtual bool IsDevice => false;
        public ICommand ToggleMute { get; } 
        public bool IsMuted
        {
            get => _stream.IsMuted;
            set
            {
                if (_stream.IsMuted != value)
                {
                    App.UndoService.RecordMuteChange(Id, DisplayName, IsDevice, _stream.IsMuted, value);
                    _stream.IsMuted = value;
                    OnMuteSetByUser(value);
                }
            }
        }

        public bool IsAbsMuted
        {
            get => _isAbsMuted;
            set => _isAbsMuted = value;
        }

        public int Volume
        {
            get => _stream.Volume.ToVolumeInt();
            set
            {
                var oldVol = _stream.Volume.ToVolumeInt();
                if (oldVol != value)
                {
                    App.UndoService.RecordVolumeChange(Id, DisplayName, IsDevice, oldVol, value);
                    _stream.Volume = value / 100f;
                    OnVolumeSetByUser(value);
                }
            }
        }

        /// <summary>
        /// Called after the user moved the slider through our UI. Rules that learn from
        /// the user (Remember) hook this; automatic enforcement writes go through
        /// SetVolumeWithoutUndo instead, so they never feed back into the rule.
        /// </summary>
        protected virtual void OnVolumeSetByUser(int volumePercent) { }

        /// <summary>Called after the user toggled mute through our UI.</summary>
        protected virtual void OnMuteSetByUser(bool isMuted) { }

        /// <summary>
        /// Writes the volume without recording an undo step. For automatic enforcement
        /// (persistent app rules), which can fire repeatedly and is not a user action.
        /// </summary>
        internal void SetVolumeWithoutUndo(int volumePercent)
        {
            if (_stream.Volume.ToVolumeInt() != volumePercent)
            {
                if (_stream is IAutomaticVolumeWrite automatic)
                {
                    automatic.SetVolumeAutomatically(volumePercent / 100f);
                }
                else
                {
                    _stream.Volume = volumePercent / 100f;
                }
            }
        }

        internal void SetMuteWithoutUndo(bool isMuted)
        {
            if (_stream.IsMuted != isMuted)
            {
                if (_stream is IAutomaticVolumeWrite automatic)
                {
                    automatic.SetMuteAutomatically(isMuted);
                }
                else
                {
                    _stream.IsMuted = isMuted;
                }
            }
        }

        internal bool ConsumeAutomaticVolumeChange()
        {
            return _stream is IAutomaticVolumeWrite automatic && automatic.ConsumeAutomaticVolumeChange();
        }
        public virtual float PeakValue1 => _stream.PeakValue1;
        public virtual float PeakValue2 => _stream.PeakValue2;

        public virtual void UpdatePeakValueForeground()
        {
            RaisePropertyChanged(nameof(PeakValue1));
            RaisePropertyChanged(nameof(PeakValue2));
        }
    }
}
