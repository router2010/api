namespace Log
{
    public interface ILogger
    {
        void Info(string message);
        void Warn(string message);
        void Debug(string message);
        void Error(string message);
        void Error(string message, System.Exception exception);
        void Error(System.Exception exception);
        void Fatal(string message);
        void Fatal(System.Exception exception);
    }
}
