namespace MiniHttpServer.Abstraction;

public interface ISlug
{
    public long Id { get; set; }
    public string Slug { get; set; }
}