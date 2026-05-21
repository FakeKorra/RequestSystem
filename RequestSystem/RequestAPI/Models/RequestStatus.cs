namespace RequestAPI.Models;

public enum RequestStatus
{
    Новая     = 0,
    ВРаботе   = 1,
    Выполнена = 2,
    Отменена  = 3
}

public static class RequestStatusExtensions
{
    public static string GetDisplayName(this RequestStatus status) =>
        status switch
        {
            RequestStatus.Новая     => "Новая",
            RequestStatus.ВРаботе   => "В работе",
            RequestStatus.Выполнена => "Выполнена",
            RequestStatus.Отменена  => "Отменена",
            _                       => status.ToString()
        };
}