using QLGD.DAL;
using QLGD.DAL.Models;

namespace QLGD.BLL;

public class GiaoDichView
{
    public int Id { get; set; }
    public string LoaiGD { get; set; } = "";
    public int SoTien { get; set; }
    public string? NoiDung { get; set; }
    public string STK { get; set; } = "";
}

public class GiaoDichBLL
{
    private readonly GiaoDichDAL dal = new();
    private readonly TaiKhoanDAL taiKhoanDAL = new();

    public List<GiaoDichView> LayDanhSach() => dal.LayTatCa().Select(x => new GiaoDichView
    {
        Id = x.Id,
        LoaiGD = x.SoTien > 0 ? "Nhận tiền" : "Rút tiền",
        SoTien = Math.Abs(x.SoTien),
        NoiDung = x.NoiDung,
        STK = x.STK
    }).ToList();

    public decimal TinhSoDuCuoiKy(string stk)
    {
        var tk = taiKhoanDAL.LayTheoSTK(stk);
        if (tk == null) return 0;

        decimal tongGD = dal.LayTheoSTK(stk).Sum(x => (decimal)x.SoTien);
        return tk.SoDuDauKy + tongGD;
    }

    public (bool ok, string thongBao) Them(string stk, string loaiGD, string soTienText, string? noiDung)
    {
        if (!int.TryParse(soTienText.Trim(), out int soTien) || soTien < 1 || soTien > 100000000)
            return (false, "Vui lòng nhập số tiền từ 1-100000000!");

        bool laRutTien = loaiGD == "Rút tiền";
        if (laRutTien && soTien > TinhSoDuCuoiKy(stk))
            return (false, "Tài khoản không đủ số tiền để rút!");

        var gd = new GiaoDich
        {
            STK = stk,
            SoTien = laRutTien ? -soTien : soTien,
            NoiDung = string.IsNullOrWhiteSpace(noiDung) ? null : noiDung.Trim()
        };

        dal.Them(gd);
        return (true, "Thêm mới giao dịch thành công!");
    }
    public List<GiaoDichView> LayDanhSachGuiTien() => dal.LayGiaoDichGuiTien().Select(x => new GiaoDichView
    {
        Id = x.Id,
        LoaiGD = "Nhận tiền",
        SoTien = x.SoTien,
        NoiDung = x.NoiDung,
        STK = x.STK
    }).ToList();

    public List<(string STK, decimal SoDuCuoiKy)> LayDanhSachSoDuCuoiKy()
    {
        var dsTK = taiKhoanDAL.LayTatCa();
        var dsGD = dal.LayTatCa();

        return dsTK.Select(tk =>
        {
            decimal tongGD = dsGD.Where(gd => gd.STK == tk.STK).Sum(gd => (decimal)gd.SoTien);
            return (tk.STK, tk.SoDuDauKy + tongGD);
        }).ToList();
    }
    public class GiaoDichSaoKe
    {
        public int Id { get; set; }
        public int SoTien { get; set; }
        public string? NoiDung { get; set; }
    }
    public List<GiaoDichSaoKe> LaySaoKeTheoSTK(string stk) => dal.LayTheoSTK(stk).Select(x => new GiaoDichSaoKe
    {
        Id = x.Id,
        SoTien = x.SoTien,   // giữ nguyên dấu âm/dương gốc từ DB
        NoiDung = x.NoiDung
    }).ToList();


}
