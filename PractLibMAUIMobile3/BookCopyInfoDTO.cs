namespace PractLibMAUIMobile3.DTO;

public class BookCopyInfoDTO
{
    public int CopyId { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = null!;
    public string BookAuthor { get; set; } = null!;
    public bool IsAvailable { get; set; }

    public string AvailabilityStatus => IsAvailable ? "Доступна" : "Выдана";
}