using QLGD.DAL;

namespace QLGD.BLL;

public class TaiKhoanBLL
{
    private readonly TaiKhoanDAL dal = new();

    public List<string> LayDanhSachSTK() => dal.LayTatCa().Select(x => x.STK).ToList();
    public string LayTenNH(string stk) => dal.LayTheoSTK(stk)?.TenNH ?? "";

}