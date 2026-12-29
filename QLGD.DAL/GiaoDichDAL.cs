using QLGD.DAL.Models;

namespace QLGD.DAL;

public class GiaoDichDAL
{
    public List<GiaoDich> LayTatCa()
    {
        using var db = new QLTKContext();
        return db.GiaoDiches.ToList();
    }
    public List<GiaoDich> LayTheoSTK(string stk)
    {
        using var db = new QLTKContext();
        return db.GiaoDiches.Where(x => x.STK == stk).ToList();
    }

    public void Them(GiaoDich gd)
    {
        using var db = new QLTKContext();
        db.GiaoDiches.Add(gd);
        db.SaveChanges();
    }
    public List<GiaoDich> LayGiaoDichGuiTien()
    {
        using var db = new QLTKContext();
        return db.GiaoDiches.Where(x => x.SoTien > 0).ToList();
    }

}