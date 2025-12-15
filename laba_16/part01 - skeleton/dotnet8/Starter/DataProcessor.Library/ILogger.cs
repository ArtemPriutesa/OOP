namespace DataProcessor.Library;

public interface ILogger
{
    //тут поміняно на таск
    Task LogMessage(string message, string data);
}