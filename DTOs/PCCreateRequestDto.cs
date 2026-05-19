namespace PJATK_APBD_Cw7_s33742.DTOs;

public class PCCreateRequestDto
{
    public string Name { get; set; } = null!;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}