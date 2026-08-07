using Microsoft.EntityFrameworkCore;
using IDP.DocumentProcessing.API.Data;
using IDP.DocumentProcessing.API.Models;

namespace IDP.DocumentProcessing.API.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {

        private readonly IDPDbContext _context;


        public DocumentRepository(IDPDbContext context)
        {
            _context = context;
        }


        public async Task<List<Document>> GetDocuments()
        {
            return await _context.Documents.ToListAsync();
        }



        public async Task AddDocument(Document document)
        {
            await _context.Documents.AddAsync(document);

            await _context.SaveChangesAsync();
        }

    }
}