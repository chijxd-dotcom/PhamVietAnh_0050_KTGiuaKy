using QLGD.BLL;

namespace QLGD.GUI;

public partial class frmQuanLyGiaoDich : Form
{
    private readonly TaiKhoanBLL taiKhoanBLL = new();
    private readonly GiaoDichBLL giaoDichBLL = new();

    public frmQuanLyGiaoDich()
    {
        InitializeComponent();
        dgvGiaoDich.Columns.Clear();
        dgvGiaoDich.AutoGenerateColumns = true;
        dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
        if (cboLoaiGD.Items.Count == 0)
            cboLoaiGD.Items.AddRange(new object[] { "Nhận tiền", "Rút tiền" });
    }


    private void frmQuanLyGiaoDich_Load(object sender, EventArgs e)
    {
        cboSTK.DataSource = taiKhoanBLL.LayDanhSachSTK();
        if (cboLoaiGD.Items.Count > 0)
            cboLoaiGD.SelectedIndex = 0;

        var ds = giaoDichBLL.LayDanhSach();
        HienThi(ds);
        if (ds.Count > 0) HienChiTiet(ds[0]);
    }

    private void HienThi(List<GiaoDichView> ds)
    {
        dgvGiaoDich.DataSource = null;
        dgvGiaoDich.DataSource = ds;

        if (dgvGiaoDich.Columns.Count == 0) return;

        dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGiaoDich.Columns["Id"]!.HeaderText = "ID";
        dgvGiaoDich.Columns["LoaiGD"]!.HeaderText = "Loại GD";
        dgvGiaoDich.Columns["SoTien"]!.HeaderText = "Số Tiền";
        dgvGiaoDich.Columns["NoiDung"]!.HeaderText = "Nội Dung";
        dgvGiaoDich.Columns["STK"]!.Visible = false;

        dgvGiaoDich.Columns["Id"]!.FillWeight = 40;
        dgvGiaoDich.Columns["LoaiGD"]!.FillWeight = 90;
        dgvGiaoDich.Columns["SoTien"]!.FillWeight = 90;
        dgvGiaoDich.Columns["NoiDung"]!.FillWeight = 200;
    }


    private void dgvGiaoDich_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvGiaoDich.Rows[e.RowIndex].DataBoundItem is not GiaoDichView gd) return;
        HienChiTiet(gd);
    }

    private void HienChiTiet(GiaoDichView gd)
    {
        cboSTK.SelectedItem = gd.STK;
        cboLoaiGD.SelectedIndex = gd.LoaiGD == "Nhận tiền" ? 0 : 1;
        txtSoTien.Text = gd.SoTien.ToString();
        txtNoiDung.Text = gd.NoiDung;
    }

    private void btnThem_Click(object sender, EventArgs e)
    {
        string stk = cboSTK.SelectedItem?.ToString() ?? "";
        string loaiGD = cboLoaiGD.SelectedItem?.ToString() ?? "";

        var (ok, thongBao) = giaoDichBLL.Them(stk, loaiGD, txtSoTien.Text, txtNoiDung.Text);
        MessageBox.Show(thongBao);

        if (!ok) return;

        HienThi(giaoDichBLL.LayDanhSach());
        ResetForm();
    }

    private void ResetForm()
    {
        if (cboSTK.Items.Count > 0) cboSTK.SelectedIndex = 0;
        if (cboLoaiGD.Items.Count > 0) cboLoaiGD.SelectedIndex = 0;
        txtSoTien.Clear();
        txtNoiDung.Clear();
        txtSoTien.Focus();
    }

    private void btnThem_Click_1(object sender, EventArgs e)
    {
        string stk = cboSTK.SelectedItem?.ToString() ?? "";
        string loaiGD = cboLoaiGD.SelectedItem?.ToString() ?? "";

        var (ok, thongBao) = giaoDichBLL.Them(stk, loaiGD, txtSoTien.Text, txtNoiDung.Text);
        MessageBox.Show(thongBao);

        if (!ok) return;

        HienThi(giaoDichBLL.LayDanhSach());
        ResetForm();

    }

    private void cácGiaoDịchGửiTiềnToolStripMenuItem_Click(object sender, EventArgs e)
    {
        HienThi(giaoDichBLL.LayDanhSachGuiTien());

    }

    private void sốDưCuốiKỳToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var dsSoDu = giaoDichBLL.LayDanhSachSoDuCuoiKy();
        var lines = new List<string> { "Số dư cuối kỳ:" };
        for (int i = 0; i < dsSoDu.Count; i++)
        {
            lines.Add($"{i + 1}. TK {dsSoDu[i].STK} - SDCK: {dsSoDu[i].SoDuCuoiKy:0}");
        }
        MessageBox.Show(string.Join(Environment.NewLine, lines));

    }
}
