namespace QLGD.DAL.Models;

public class TaiKhoan
{
    public string STK { get; set; } = null!;
    public string TenNH { get; set; } = null!;
    public decimal SoDuDauKy { get; set; }
    public ICollection<GiaoDich> GiaoDiches { get; set; } = new List<GiaoDich>();
}