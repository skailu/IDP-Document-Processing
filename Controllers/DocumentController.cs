using Microsoft.AspNetCore.Mvc;
using IDP.DocumentProcessing.API.Models;
using IDP.DocumentProcessing.API.Repositories;


namespace IDP.DocumentProcessing.API.Controllers
{

    [ApiController]
    [Route("api/document")]
    public class DocumentController : ControllerBase
    {

        private readonly IDocumentRepository _repository;


        public DocumentController(IDocumentRepository repository)
        {
            _repository = repository;
        }



        [HttpGet]
        public async Task<IActionResult> GetDocuments()
        {

            var result = await _repository.GetDocuments();

            return Ok(result);

        }



        [HttpPost]
        public async Task<IActionResult> AddDocument(Document document)
        {


            await _repository.AddDocument(document);

            return Ok("Document Saved");

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            await _repository.DeleteDocument(id);
            return Ok("Document Deleted");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(int id)
        {
            await _repository.UpdateDocument(id);

            return Ok("Document Updated");

        }
      


    }

}