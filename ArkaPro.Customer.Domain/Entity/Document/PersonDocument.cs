namespace ArkaPro.Customer.Domain.Entity.Document;

public class PersonDocument
{
    public Guid PersonId { get; private set; }
    public Person.Person? Person { get; private set; }
    public Guid DocumentId { get; private set; }
    public Document? Document { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private PersonDocument() { }

    public static PersonDocument Create(Guid personId, Document document) =>
        new()
        {
            PersonId   = personId,
            DocumentId = document.Id,
            Document   = document,
            CreatedAt  = DateTime.UtcNow,
        };
}
