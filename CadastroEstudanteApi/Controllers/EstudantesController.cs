 using CadastroEstudanteApi.Data;

using CadastroEstudanteApi.Models;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;


namespace CadastroEstudanteApi.Controllers;


[Route("api/[controller]")]

[ApiController]

public class EstudantesController : ControllerBase

{

private readonly AppDbContext _context;


public EstudantesController(AppDbContext context)

{

_context = context;

}


// 1. GET: api/Estudantes (Listar todos)

[HttpGet]

public async Task<ActionResult<IEnumerable<Estudante>>> GetEstudantes()

{

return await _context.Estudantes.ToListAsync();

}


// 2. GET: api/Estudantes/5 (Consultar por ID)

[HttpGet("{id}")]

public async Task<ActionResult<Estudante>> GetEstudante(int id)

{

var estudante = await _context.Estudantes.FindAsync(id);


if (estudante == null)

{

return NotFound("Estudante não encontrado.");

}


return estudante;

}


// 3. POST: api/Estudantes (Criar novo)

[HttpPost]

public async Task<ActionResult<Estudante>> PostEstudante(Estudante estudante)

{

_context.Estudantes.Add(estudante);

await _context.SaveChangesAsync();


return CreatedAtAction(nameof(GetEstudante), new { id = estudante.Id }, estudante);

}


// 4. PUT: api/Estudantes/5 (Atualizar)

[HttpPut("{id}")]

public async Task<IActionResult> PutEstudante(int id, Estudante estudante)

{

if (id != estudante.Id)

{

return BadRequest("O ID enviado não corresponde ao ID do objeto.");

}


_context.Entry(estudante).State = EntityState.Modified;


try

{

await _context.SaveChangesAsync();

}

catch (DbUpdateConcurrencyException)

{

if (!_context.Estudantes.Any(e => e.Id == id))

{

return NotFound();

}

else

{

throw;

}

}


return NoContent(); // Retorna 204 Sucesso (sem conteúdo)

}


// 5. DELETE: api/Estudantes/5 (Eliminar)

[HttpDelete("{id}")]

public async Task<IActionResult> DeleteEstudante(int id)

{

var estudante = await _context.Estudantes.FindAsync(id);

if (estudante == null)

{

return NotFound();

}


_context.Estudantes.Remove(estudante);

await _context.SaveChangesAsync();


return NoContent();

}

}

