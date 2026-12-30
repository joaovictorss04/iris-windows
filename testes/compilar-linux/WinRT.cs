namespace Windows.Foundation { public enum AsyncStatus { Started, Completed, Canceled, Error } public delegate void AsyncOperationCompletedHandler<T>(IAsyncOperation<T> o, AsyncStatus s); public interface IAsyncOperation<T> { AsyncOperationCompletedHandler<T> Completed { get; set; } T GetResults(); System.Exception ErrorCode { get; } void Cancel(); } }
namespace Windows.Media.SpeechRecognition { public class SpeechRecognizer { } public class SpeechRecognitionResult { } }
namespace Windows.Media.Control { public class GlobalSystemMediaTransportControlsSessionManager { } }
