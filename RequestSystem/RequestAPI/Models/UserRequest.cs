namespace RequestAPI.Models;

public class UserRequest
{
    public Guid          Id            { get; set; } = Guid.NewGuid();
    public string        Title         { get; set; } = string.Empty;
    public string        Description   { get; set; } = string.Empty;
    public string        AuthorName    { get; set; } = string.Empty;
    public DateTime      CreatedAt     { get; set; } = DateTime.Now;
    public DateTime?     UpdatedAt     { get; set; }
    public RequestStatus Status        { get; set; } = RequestStatus.Новая;
    public string        Priority      { get; set; } = "Обычный";
    public string?       AssignedTo    { get; set; }
    public List<string>  StatusHistory { get; set; } = new();

    public void ChangeStatus(RequestStatus newStatus)
    {
        if (newStatus == Status)
            throw new InvalidOperationException(
                $"Статус уже установлен: {Status.GetDisplayName()}.");

        if (Status == RequestStatus.Отменена)
            throw new InvalidOperationException(
                "Отменённую заявку нельзя изменить. Создайте новую.");

        StatusHistory.Add(
            $"[{DateTime.Now:dd.MM.yyyy HH:mm}] "
            + $"{Status.GetDisplayName()} - {newStatus.GetDisplayName()}");

        Status    = newStatus;
        UpdatedAt = DateTime.Now;
    }

    public override string ToString() =>
        $"[{Id.ToString()[..8]}] {Title} | {AuthorName} | "
        + $"{Priority} | {Status.GetDisplayName()}";
}