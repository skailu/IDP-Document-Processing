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

        public async Task DeleteDocument(int id)
        {
            var document = await _context.Documents.FindAsync(id);
            {
                if (document != null)
                {
                    _context.Documents.Remove(document);
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task<Document?> UpdateDocument(int id)
        {
            var Document = await _context.Documents.FindAsync(id);
            if(Document != null)
            {

               
                    

                await _context.SaveChangesAsync();
            }

            return Document;
        }

    }
}