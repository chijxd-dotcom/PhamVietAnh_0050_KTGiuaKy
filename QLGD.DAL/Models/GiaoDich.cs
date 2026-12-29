namespace QLGD.DAL.Models;

public class GiaoDich
{
    public int Id { get; set; }
    public int SoTien { get; set; }
    public string? NoiDung { get; set; }
    public string STK { get; set; } = null!;
    public TaiKhoan TaiKhoan { get; set; } = null!;
}