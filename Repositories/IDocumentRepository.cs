using IDP.DocumentProcessing.API.Models;

namespace IDP.DocumentProcessing.API.Repositories
{
    public interface IDocumentRepository
    {
        Task<List<Document>> GetDocuments();

        Task AddDocument(Document document);

        Task DeleteDocument(int id);

        Task<Document?> UpdateDocument(int id);
    }
}
