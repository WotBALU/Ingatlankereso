public class Estate
{
    public int Id { get; set; }
    public string Cim { get; set; } = string.Empty;
    public string Varos { get; set; } = string.Empty;
    public decimal Ar { get; set; }
    public int Alapterulet { get; set; }
    public DateTime HirdetesDatum { get; set; }
    public string TulajdonosNeve { get; set; } = string.Empty;
}

public class EstateDto
{
    public int Id { get; set; }
    public string Cim { get; set; } = string.Empty;
    public string Varos { get; set; } = string.Empty;
    public decimal Ar { get; set; }
    public int Alapterulet { get; set; }
    public DateTime HirdetesDatum { get; set; }
}
