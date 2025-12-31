using App1.Models.EventArgs;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Text.Json;
using App1.Models.Interfaces;
using Vosk;

public sealed class AudioToTextVoskModel : IDisposable, IAudioToTextVoskModel
{
    private readonly string _modelPath;
    private Model? _model;
    private VoskRecognizer? _recognizer;

    private WasapiCapture? _capture;
    private readonly WaveFormat _targetFormat = new WaveFormat(16000, 16, 1);

    public event EventHandler<TextEventArgs> TextHasChanged; 
    public event EventHandler<string>? PartialTextAvailable;

    public AudioToTextVoskModel(string modelPath)
    {
        _modelPath = modelPath ?? throw new ArgumentNullException(nameof(modelPath));
    }

    public void Start()
    {
        // Initialize Vosk
        if (_model == null)
        {
            Vosk.Vosk.SetLogLevel(0); // optional: reduce logging
            _model = new Model(_modelPath);
            _recognizer = new VoskRecognizer(_model, 16000.0f);
            _recognizer.SetWords(true); // optional: include word timings
        }

        // Initialize microphone capture (WASAPI shared mode)
        if (_capture == null)
        {
            var device = WasapiCapture.GetDefaultCaptureDevice();
            _capture = new WasapiCapture(device)
            {
                WaveFormat = _targetFormat
            };
            _capture.DataAvailable += OnDataAvailable;
            _capture.RecordingStopped += OnRecordingStopped;
        }

        _capture.StartRecording();
    }

    public void Stop()
    {
        _capture?.StopRecording();
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (_recognizer == null) return;

        // Feed PCM16 mono bytes to Vosk
        bool utteranceEnded = _recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded);
        if (utteranceEnded)
        {
            var json = _recognizer.Result();
            var test = ExtractText(json);
            OnTextHasChanged(test);
        }
        else
        {
            var json = _recognizer.PartialResult();
            PartialTextAvailable?.Invoke(this, ExtractPartial(json));
        }
    }

    private void OnRecordingStopped(object? sender, StoppedEventArgs e)
    {
        if (_recognizer == null) return;

        var finalJson = _recognizer.FinalResult();
        if (!string.IsNullOrWhiteSpace(finalJson))
        {
            var test = ExtractText(finalJson);
            OnTextHasChanged(test);
        }
    }

    // Helpers: pull "text" / "partial" fields from Vosk JSON (safe fallback to raw json)
    private static string ExtractText(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("text", out var text)
                ? (text.GetString() ?? json)
                : json;
        }
        catch { return json; }
    }

    private static string ExtractPartial(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("partial", out var text)
                ? (text.GetString() ?? json)
                : json;
        }
        catch { return json; }
    }

    private void OnTextHasChanged(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        TextHasChanged?.Invoke(this, new TextEventArgs(text));
    }

    public void Dispose()
    {
        _capture?.Dispose();
        _recognizer?.Dispose();
        _model?.Dispose();
    }
}
