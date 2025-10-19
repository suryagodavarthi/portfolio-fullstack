using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Models;
using PortfolioApi.Repositories;

namespace PortfolioApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IRepository<Portfolio> _repository;

        public PortfolioController(IRepository<Portfolio> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Portfolio>>> GetAll()
        {
            var portfolios = await _repository.GetAllAsync();
            return Ok(portfolios);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Portfolio>> GetById(string id)
        {
            var portfolio = await _repository.GetByIdAsync(id);
            if (portfolio == null)
                return NotFound();
            return Ok(portfolio);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Portfolio portfolio)
        {
            await _repository.CreateAsync(portfolio);
            return CreatedAtAction(nameof(GetById), new { id = portfolio.Id }, portfolio);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] Portfolio portfolio)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();
            
            await _repository.UpdateAsync(id, portfolio);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();
            
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
