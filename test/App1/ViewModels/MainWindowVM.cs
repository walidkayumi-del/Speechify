using App1.Models.Interfaces;
using App1.ViewModels.CommandVM;
using Microsoft.UI.Dispatching;
using System;
using System.Windows.Input;

namespace App1.ViewModels
{
    public class MainWindowVM: ViewModelBaseVM
    {
        private string _TextMessage;
        private string _Status;
        private readonly IAudioToTextVoskModel _audioToTextVoskModel;

        private const string _startRecordingStatus = "I am listening...";
        private const string _stopRecordingStatus = "I have stopped listening";
        private const string _statusInitialisation = "Ready to Listen.";

        public MainWindowVM(IAudioToTextVoskModel audioToTextVoskModel, DispatcherQueue dispatcherQueue)
        {
            _audioToTextVoskModel =
                audioToTextVoskModel ?? throw new ArgumentNullException(nameof(audioToTextVoskModel));
            _ = dispatcherQueue ?? throw new ArgumentNullException(nameof(dispatcherQueue));

            Status = _statusInitialisation;
            _audioToTextVoskModel.TextHasChanged += (s, a) =>
            {
                if (string.IsNullOrEmpty(a.Text))
                {
                    throw new ArgumentNullException(nameof(a.Text));
                }

                dispatcherQueue.TryEnqueue(() =>
                {
                    if (string.IsNullOrEmpty(TextMessage))
                    {
                        TextMessage = a.Text;
                    }
                    else
                    {
                        TextMessage += $". {a.Text}";
                    }
                });
            };
        }

        public string TextMessage
        {
            get => _TextMessage;
            set
            {
                if (Equals(_TextMessage, value))
                {
                    return;
                }
                _TextMessage = value;
                OnPropertyChanged();
            }
        }

        public string Status
        {
            get => _Status;
            set
            {
                if (Equals(_Status, value))
                {
                    return;
                }
                _Status = value;
                OnPropertyChanged();
            }
        }

        public ICommand StartRecording
        {
            get => new RelayCommand((obj) =>
            {
                Status = _startRecordingStatus;
                _audioToTextVoskModel.Start();
            });
        }

        public ICommand StopRecording
        {
            get => new RelayCommand((obj) =>
            {
                Status = _stopRecordingStatus;
                _audioToTextVoskModel.Stop();
            });
        }

    }
}
