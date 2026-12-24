using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public class MainForm : Form
    {
        private readonly DataGridView dgvBangXepHang;
        private readonly ToolStripStatusLabel lblTrangThai;

        public MainForm()
        {
            Text = "Quản lý vận động viên và huy chương SEA Games 33";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 570);
            ClientSize = new Size(1120, 700);
            Font = UiHelper.DefaultFont;
            KeyPreview = true;

            MenuStrip menu = TaoMenu();
            StatusStrip status = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel("Sẵn sàng.");
            status.Items.Add(lblTrangThai);

            dgvBangXepHang = UiHelper.CreateReadOnlyGrid();
            dgvBangXepHang.AutoGenerateColumns = false;
            dgvBangXepHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Hang",
                DataPropertyName = "Hang",
                HeaderText = "Hạng",
                FillWeight = 55,
                MinimumWidth = 65
            });
            dgvBangXepHang.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "QuocGia",
                DataPropertyName = "QuocGia",
                HeaderText = "Quốc gia",
                FillWeight = 180,
                MinimumWidth = 120
            });
            dgvBangXepHang.Columns.Add(TaoCotSo("Vang", "Vàng"));
            dgvBangXepHang.Columns.Add(TaoCotSo("Bac", "Bạc"));
            dgvBangXepHang.Columns.Add(TaoCotSo("Dong", "Đồng"));
            dgvBangXepHang.Columns.Add(TaoCotSo("Tong", "Tổng"));

            Label lblTieuDe = UiHelper.CreateTitle("BẢNG TỔNG SẮP HUY CHƯƠNG SEA GAMES 33", 68);
            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.White
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.Controls.Add(lblTieuDe, 0, 0);
            content.Controls.Add(dgvBangXepHang, 0, 1);

            // Thứ tự Add giúp MenuStrip nằm trên, StatusStrip nằm dưới, vùng nội dung ở giữa.
            Controls.Add(content);
            Controls.Add(status);
            Controls.Add(menu);
            MainMenuStrip = menu;

            Load += delegate { TaiBangXepHang(); };
        }

        private static DataGridViewTextBoxColumn TaoCotSo(string ten, string tieuDe)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = ten,
                DataPropertyName = ten,
                HeaderText = tieuDe,
                FillWeight = 70,
                MinimumWidth = 60,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            };
        }

        private MenuStrip TaoMenu()
        {
            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem menuChucNang = new ToolStripMenuItem("Chức năng");

            ToolStripMenuItem itemF1 = new ToolStripMenuItem("Thêm nội dung thi đấu")
            {
                ShortcutKeys = Keys.F1,
                ShowShortcutKeys = true
            };
            itemF1.Click += delegate { MoFormNoiDung(); };

            ToolStripMenuItem itemF2 = new ToolStripMenuItem("Quản lý vận động viên")
            {
                ShortcutKeys = Keys.F2,
                ShowShortcutKeys = true
            };
            itemF2.Click += delegate { MoFormVanDongVien(); };

            ToolStripMenuItem itemF3 = new ToolStripMenuItem("Ghi nhận huy chương")
            {
                ShortcutKeys = Keys.F3,
                ShowShortcutKeys = true
            };
            itemF3.Click += delegate { MoFormHuyChuong(); };

            ToolStripMenuItem itemLamMoi = new ToolStripMenuItem("Làm mới bảng tổng sắp");
            itemLamMoi.Click += delegate { TaiBangXepHang(); };

            menuChucNang.DropDownItems.AddRange(new ToolStripItem[]
            {
                itemF1,
                itemF2,
                itemF3,
                new ToolStripSeparator(),
                itemLamMoi
            });
            menu.Items.Add(menuChucNang);
            return menu;
        }

        private void MoFormNoiDung()
        {
            using (FormNoiDungThiDau form = new FormNoiDungThiDau())
            {
                form.ShowDialog(this);
            }
            TaiBangXepHang();
        }

        private void MoFormVanDongVien()
        {
            using (FormVanDongVien form = new FormVanDongVien())
            {
                form.ShowDialog(this);
            }
            TaiBangXepHang();
        }

        private void MoFormHuyChuong()
        {
            using (FormGhiNhanHuyChuong form = new FormGhiNhanHuyChuong())
            {
                form.ShowDialog(this);
            }
            TaiBangXepHang();
        }

        private void TaiBangXepHang()
        {
            const string sql = @"
;WITH DSQuocGia(ThuTu, QuocGia) AS
(
    SELECT * FROM (VALUES
        (1, N'Thái Lan'),
        (2, N'Indonesia'),
        (3, N'Việt Nam'),
        (4, N'Philippines'),
        (5, N'Singapore'),
        (6, N'Malaysia'),
        (7, N'Myanmar'),
        (8, N'Lào'),
        (9, N'Brunei'),
        (10, N'Đông Timor'),
        (11, N'Campuchia')
    ) AS Q(ThuTu, QuocGia)
), ThongKe AS
(
    SELECT q.ThuTu,
           q.QuocGia,
           SUM(CASE WHEN h.LoaiHuyChuong = N'Vàng' THEN 1 ELSE 0 END) AS Vang,
           SUM(CASE WHEN h.LoaiHuyChuong = N'Bạc' THEN 1 ELSE 0 END) AS Bac,
           SUM(CASE WHEN h.LoaiHuyChuong = N'Đồng' THEN 1 ELSE 0 END) AS Dong
    FROM DSQuocGia AS q
    LEFT JOIN dbo.VanDongVien AS v ON v.QuocGia = q.QuocGia
    LEFT JOIN dbo.HuyChuong AS h ON h.MaVDV = v.MaVDV
    GROUP BY q.ThuTu, q.QuocGia
)
SELECT RANK() OVER (ORDER BY Vang DESC, Bac DESC, Dong DESC) AS Hang,
       QuocGia,
       Vang,
       Bac,
       Dong,
       (Vang + Bac + Dong) AS Tong
FROM ThongKe
ORDER BY Vang DESC, Bac DESC, Dong DESC, ThuTu;";

            try
            {
                DataTable table = Db.Query(sql);
                dgvBangXepHang.DataSource = table;
                lblTrangThai.Text = "Đã tải " + table.Rows.Count +
                    " quốc gia. Ưu tiên xếp hạng: Vàng → Bạc → Đồng; bằng cả 3 chỉ số thì đồng hạng.";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Không tải được bảng tổng sắp.";
                MessageBox.Show(
                    "Không thể tải bảng tổng sắp huy chương.\n\n" + ex.Message,
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
