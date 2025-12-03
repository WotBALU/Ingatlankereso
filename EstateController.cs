using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EstatesController : ControllerBase
{
    private static List<Estate> estates = new();

    [HttpGet]
    public IEnumerable<EstateDto> GetAll() =>
        estates.Select(e => new EstateDto
        {
            Id = e.Id,
            Cim = e.Cim,
            Varos = e.Varos,
            Ar = e.Ar,
            Alapterulet = e.Alapterulet,
            HirdetesDatum = e.HirdetesDatum
        });

    [HttpGet("search")]
    public IEnumerable<EstateDto> Search([FromQuery] string city) =>
        estates.Where(e => e.Varos == city)
               .Select(e => new EstateDto
               {
                   Id = e.Id,
                   Cim = e.Cim,
                   Varos = e.Varos,
                   Ar = e.Ar,
                   Alapterulet = e.Alapterulet,
                   HirdetesDatum = e.HirdetesDatum
               });

    [HttpGet("count")]
    public int Count() => estates.Count;
}

