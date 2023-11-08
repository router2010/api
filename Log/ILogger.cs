using System;

namespace Log
{
    public interface ILogger
    {
        void Info(string message);
        void Warn(string message);
        void Debug(string message);
        void Error(string message);
        void Error(string message, Exception exception);
        void Error(Exception exception);
        void Fatal(string message);
        void Fatal(Exception exception);
    }
}
