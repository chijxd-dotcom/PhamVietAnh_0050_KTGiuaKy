using QLGD.DAL.Models;

namespace QLGD.DAL;

public class TaiKhoanDAL
{
    public List<TaiKhoan> LayTatCa()
    {
        using var db = new QLTKContext();
        return db.TaiKhoans.ToList();
    }
    public TaiKhoan? LayTheoSTK(string stk)
    {
        using var db = new QLTKContext();
        return db.TaiKhoans.FirstOrDefault(x => x.STK == stk);
    }

}