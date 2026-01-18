using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Services
{
    public interface IDocumentService
    {
        Task<Document> CreateDraftAsync(Document document);
        Task<Document> IssueAsync(int documentId);
        Task<Document> CancelAsync(int documentId);
        Task<Document?> GetByIdAsync(int id);
    }
}
