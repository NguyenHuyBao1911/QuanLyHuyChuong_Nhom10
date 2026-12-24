using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public class FormGhiNhanHuyChuong : Form
    {
        private readonly ComboBox cboVanDongVien;
        private readonly ComboBox cboNoiDung;
        private readonly ComboBox cboHuyChuong;
        private readonly TextBox txtQuocGia;
        private readonly TextBox txtMonThi;
        private readonly Button btnThem;

        public FormGhiNhanHuyChuong()
        {
            Text = "Ghi nhận huy chương";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(650, 430);
            Font = UiHelper.DefaultFont;

            Label lblTieuDe = UiHelper.CreateTitle("THÀNH TÍCH HUY CHƯƠNG", 58);
            lblTieuDe.Dock = DockStyle.Top;

            GroupBox group = new GroupBox
            {
                Text = "Ghi nhận huy chương",
                Location = new Point(24, 70),
                Size = new Size(602, 280)
            };

            cboVanDongVien = new ComboBox
            {
                Location = new Point(150, 42),
                Size = new Size(260, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            txtQuocGia = new TextBox
            {
                Location = new Point(492, 42),
                Size = new Size(83, 27),
                ReadOnly = true,
                BackColor = SystemColors.Control
            };

            cboNoiDung = new ComboBox
            {
                Location = new Point(150, 112),
                Size = new Size(260, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            txtMonThi = new TextBox
            {
                Location = new Point(492, 112),
                Size = new Size(83, 27),
                ReadOnly = true,
                BackColor = SystemColors.Control
            };

            cboHuyChuong = new ComboBox
            {
                Location = new Point(150, 182),
                Size = new Size(260, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboHuyChuong.Items.AddRange(new object[] { "Vàng", "Bạc", "Đồng" });
            cboHuyChuong.SelectedIndex = 0;

            group.Controls.AddRange(new Control[]
            {
                TaoNhan("Vận động viên:", 47), cboVanDongVien,
                TaoNhan("Quốc tịch:", 47, 410), txtQuocGia,
                TaoNhan("Nội dung thi đấu:", 117), cboNoiDung,
                TaoNhan("Môn thi:", 117, 410), txtMonThi,
                TaoNhan("Huy chương:", 187), cboHuyChuong
            });

            btnThem = UiHelper.CreateButton("Thêm mới", 120, 38);
            btnThem.Location = new Point(265, 365);
            btnThem.Click += BtnThem_Click;
            AcceptButton = btnThem;

            Controls.Add(group);
            Controls.Add(lblTieuDe);
            Controls.Add(btnThem);

            cboVanDongVien.SelectedIndexChanged += CboVanDongVien_SelectedIndexChanged;
            cboNoiDung.SelectedIndexChanged += CboNoiDung_SelectedIndexChanged;
            Load += delegate { TaiDuLieuComboBox(); };
        }

        private static Label TaoNhan(string text, int y, int x = 20)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private void TaiDuLieuComboBox()
        {
            try
            {
                DataTable dsVDV = Db.Query(@"
SELECT MaVDV,
       TenVDV,
       QuocGia,
       TenVDV + N' (' + MaVDV + N')' AS TenHienThi
FROM dbo.VanDongVien
ORDER BY TenVDV;");

                cboVanDongVien.DataSource = dsVDV;
                cboVanDongVien.DisplayMember = "TenHienThi";
                cboVanDongVien.ValueMember = "MaVDV";
                cboVanDongVien.SelectedIndex = -1;

                DataTable dsNoiDung = Db.Query(@"
SELECT MaNoiDung, TenNoiDung, MonThi
FROM dbo.NoiDungThiDau
ORDER BY TenNoiDung;");

                cboNoiDung.DataSource = dsNoiDung;
                cboNoiDung.DisplayMember = "TenNoiDung";
                cboNoiDung.ValueMember = "MaNoiDung";
                cboNoiDung.SelectedIndex = -1;

                cboHuyChuong.SelectedIndex = 0;
                txtQuocGia.Clear();
                txtMonThi.Clear();

                if (dsVDV.Rows.Count == 0 || dsNoiDung.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Cần có ít nhất 1 vận động viên và 1 nội dung thi đấu trước khi ghi nhận huy chương.",
                        "Chưa có dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu cho biểu mẫu huy chương.\n\n" + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CboVanDongVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView row = cboVanDongVien.SelectedItem as DataRowView;
            txtQuocGia.Text = row == null ? string.Empty : Convert.ToString(row["QuocGia"]);
        }

        private void CboNoiDung_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView row = cboNoiDung.SelectedItem as DataRowView;
            if (row == null || row["MonThi"] == DBNull.Value)
            {
                txtMonThi.Clear();
            }
            else
            {
                txtMonThi.Text = Convert.ToString(row["MonThi"]);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (cboVanDongVien.SelectedValue == null || cboVanDongVien.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn vận động viên.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVanDongVien.Focus();
                return;
            }
            if (cboNoiDung.SelectedValue == null || cboNoiDung.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn nội dung thi đấu.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNoiDung.Focus();
                return;
            }
            if (cboHuyChuong.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại huy chương.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboHuyChuong.Focus();
                return;
            }

            string maVDV = Convert.ToString(cboVanDongVien.SelectedValue);
            int maNoiDung = Convert.ToInt32(cboNoiDung.SelectedValue);
            string loaiHuyChuong = Convert.ToString(cboHuyChuong.SelectedItem);

            try
            {
                using (SqlConnection connection = Db.OpenConnection())
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        const string sqlKiemTra = @"
SELECT COUNT(1)
FROM dbo.HuyChuong
WHERE MaVDV = @MaVDV AND MaNoiDung = @MaNoiDung;";

                        int daCoThanhTich;
                        using (SqlCommand check = new SqlCommand(sqlKiemTra, connection, transaction))
                        {
                            check.Parameters.Add("@MaVDV", SqlDbType.NVarChar, 10).Value = maVDV;
                            check.Parameters.Add("@MaNoiDung", SqlDbType.Int).Value = maNoiDung;
                            daCoThanhTich = Convert.ToInt32(check.ExecuteScalar());
                        }

                        if (daCoThanhTich > 0)
                        {
                            transaction.Rollback();
                            MessageBox.Show(
                                "Vận động viên này đã có huy chương ở nội dung thi đấu đã chọn.\n" +
                                "Mỗi vận động viên chỉ được ghi nhận 1 loại huy chương cho mỗi nội dung.",
                                "Trùng thành tích",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        const string sqlThem = @"
INSERT INTO dbo.HuyChuong(MaVDV, MaNoiDung, LoaiHuyChuong)
VALUES(@MaVDV, @MaNoiDung, @LoaiHuyChuong);";
                        using (SqlCommand insert = new SqlCommand(sqlThem, connection, transaction))
                        {
                            insert.Parameters.Add("@MaVDV", SqlDbType.NVarChar, 10).Value = maVDV;
                            insert.Parameters.Add("@MaNoiDung", SqlDbType.Int).Value = maNoiDung;
                            insert.Parameters.Add("@LoaiHuyChuong", SqlDbType.NVarChar, 20).Value = loaiHuyChuong;
                            insert.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        try { transaction.Rollback(); }
                        catch { /* Giữ nguyên lỗi phát sinh ban đầu. */ }
                        throw;
                    }
                }

                MessageBox.Show("Thêm thành tích huy chương thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "Vận động viên này đã có thành tích ở nội dung thi đấu đã chọn.",
                        "Trùng thành tích",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Không thể ghi nhận huy chương.\n\n" + ex.Message,
                        "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể ghi nhận huy chương.\n\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
