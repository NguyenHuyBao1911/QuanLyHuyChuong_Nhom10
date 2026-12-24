using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public class FormVanDongVien : Form
    {
        private readonly TextBox txtMaVDV;
        private readonly TextBox txtTenVDV;
        private readonly RadioButton radNam;
        private readonly RadioButton radNu;
        private readonly ComboBox cboQuocGia;
        private readonly DataGridView dgvVanDongVien;
        private readonly Button btnLuu;
        private readonly Button btnXoa;
        private bool dangNapDuLieu;

        public FormVanDongVien()
        {
            Text = "Quản lý vận động viên";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 590);
            ClientSize = new Size(1040, 640);
            Font = UiHelper.DefaultFont;

            Label lblTieuDe = UiHelper.CreateTitle("DANH SÁCH VẬN ĐỘNG VIÊN", 62);
            lblTieuDe.Dock = DockStyle.Top;

            GroupBox group = new GroupBox
            {
                Text = "Thông tin vận động viên",
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 10, 0)
            };

            TableLayoutPanel fields = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(4, 12, 4, 4)
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));

            txtMaVDV = new TextBox { Dock = DockStyle.Fill, MaxLength = 10, Margin = new Padding(3, 5, 3, 5) };
            txtTenVDV = new TextBox { Dock = DockStyle.Fill, MaxLength = 100, Margin = new Padding(3, 5, 3, 5) };
            radNam = new RadioButton { Text = "Nam", AutoSize = true, Checked = true, Margin = new Padding(3, 9, 15, 3) };
            radNu = new RadioButton { Text = "Nữ", AutoSize = true, Margin = new Padding(3, 9, 3, 3) };
            FlowLayoutPanel genderPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            genderPanel.Controls.AddRange(new Control[] { radNam, radNu });

            cboQuocGia = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(3, 5, 3, 5)
            };
            cboQuocGia.Items.AddRange(DanhMucQuocGia.TatCa);
            if (cboQuocGia.Items.Count > 0) cboQuocGia.SelectedIndex = 0;

            fields.Controls.Add(TaoNhan("Mã VĐV:"), 0, 0);
            fields.Controls.Add(txtMaVDV, 1, 0);
            fields.Controls.Add(TaoNhan("Tên VĐV:"), 0, 1);
            fields.Controls.Add(txtTenVDV, 1, 1);
            fields.Controls.Add(TaoNhan("Giới tính:"), 0, 2);
            fields.Controls.Add(genderPanel, 1, 2);
            fields.Controls.Add(TaoNhan("Quốc gia:"), 0, 3);
            fields.Controls.Add(cboQuocGia, 1, 3);
            group.Controls.Add(fields);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 104,
                Padding = new Padding(0, 12, 0, 0),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            btnLuu = UiHelper.CreateButton("Thêm / Cập nhật", 130, 36);
            btnXoa = UiHelper.CreateButton("Xóa", 78, 36);
            Button btnLamMoi = UiHelper.CreateButton("Làm mới", 92, 36);
            btnLuu.Click += BtnLuu_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += delegate { XoaTrang(); };
            buttons.Controls.AddRange(new Control[] { btnLuu, btnXoa, btnLamMoi });
            group.Controls.Add(buttons);

            dgvVanDongVien = UiHelper.CreateReadOnlyGrid();
            dgvVanDongVien.AutoGenerateColumns = false;
            dgvVanDongVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaVDV",
                DataPropertyName = "MaVDV",
                HeaderText = "Mã VĐV",
                FillWeight = 75,
                MinimumWidth = 85
            });
            dgvVanDongVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenVDV",
                DataPropertyName = "TenVDV",
                HeaderText = "Họ tên",
                FillWeight = 150,
                MinimumWidth = 140
            });
            dgvVanDongVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGioiTinhText",
                DataPropertyName = "GioiTinhText",
                HeaderText = "Giới tính",
                FillWeight = 70,
                MinimumWidth = 75
            });
            dgvVanDongVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGioiTinh",
                DataPropertyName = "GioiTinh",
                Visible = false
            });
            dgvVanDongVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuocGia",
                DataPropertyName = "QuocGia",
                HeaderText = "Quốc gia",
                FillWeight = 95,
                MinimumWidth = 100
            });
            dgvVanDongVien.SelectionChanged += DgvVanDongVien_SelectionChanged;
            dgvVanDongVien.CellClick += DgvVanDongVien_CellClick;

            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 0, 14, 14),
                ColumnCount = 2,
                RowCount = 1
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.Controls.Add(group, 0, 0);
            content.Controls.Add(dgvVanDongVien, 1, 0);

            Controls.Add(content);
            Controls.Add(lblTieuDe);
            Load += delegate { TaiDanhSach(); };
        }

        private static Label TaoNhan(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
        }

        private void TaiDanhSach()
        {
            try
            {
                const string sql = @"
SELECT MaVDV,
       TenVDV,
       GioiTinh,
       CASE WHEN GioiTinh = 0 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhText,
       QuocGia
FROM dbo.VanDongVien
ORDER BY MaVDV;";

                dangNapDuLieu = true;
                dgvVanDongVien.DataSource = Db.Query(sql);
                dgvVanDongVien.ClearSelection();
                dgvVanDongVien.CurrentCell = null;
                dangNapDuLieu = false;
            }
            catch (Exception ex)
            {
                dangNapDuLieu = false;
                MessageBox.Show(
                    "Không thể tải danh sách vận động viên.\n\n" + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvVanDongVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvVanDongVien.Rows.Count)
            {
                dgvVanDongVien.Rows[e.RowIndex].Selected = true;
                HienThiDongDangChon();
            }
        }

        private void DgvVanDongVien_SelectionChanged(object sender, EventArgs e)
        {
            if (!dangNapDuLieu)
            {
                HienThiDongDangChon();
            }
        }

        private void HienThiDongDangChon()
        {
            if (dgvVanDongVien.CurrentRow == null || dgvVanDongVien.CurrentRow.IsNewRow)
            {
                return;
            }

            DataGridViewRow row = dgvVanDongVien.CurrentRow;
            object ma = row.Cells["colMaVDV"].Value;
            if (ma == null || ma == DBNull.Value) return;

            txtMaVDV.Text = Convert.ToString(ma);
            txtTenVDV.Text = Convert.ToString(row.Cells["colTenVDV"].Value);
            bool laNu = Convert.ToBoolean(row.Cells["colGioiTinh"].Value);
            radNu.Checked = laNu;
            radNam.Checked = !laNu;
            string quocGia = Convert.ToString(row.Cells["colQuocGia"].Value);
            cboQuocGia.SelectedItem = quocGia;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            string ma = txtMaVDV.Text.Trim();
            string ten = txtTenVDV.Text.Trim();

            if (ma.Length == 0)
            {
                MessageBox.Show("Mã vận động viên không được để trống.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaVDV.Focus();
                return;
            }
            if (ma.Length > 10)
            {
                MessageBox.Show("Mã vận động viên tối đa 10 ký tự.", "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaVDV.Focus();
                return;
            }
            if (ten.Length == 0)
            {
                MessageBox.Show("Tên vận động viên không được để trống.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenVDV.Focus();
                return;
            }
            if (cboQuocGia.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn quốc gia.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboQuocGia.Focus();
                return;
            }

            bool laNu = radNu.Checked;
            string quocGiaChon = Convert.ToString(cboQuocGia.SelectedItem);
            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.VanDongVien WITH (UPDLOCK, HOLDLOCK) WHERE MaVDV = @MaVDV)
BEGIN
    UPDATE dbo.VanDongVien
       SET TenVDV = @TenVDV,
           GioiTinh = @GioiTinh,
           QuocGia = @QuocGia
     WHERE MaVDV = @MaVDV;
    SELECT 1;
END
ELSE
BEGIN
    INSERT INTO dbo.VanDongVien(MaVDV, TenVDV, GioiTinh, QuocGia)
    VALUES(@MaVDV, @TenVDV, @GioiTinh, @QuocGia);
    SELECT 0;
END;";

            try
            {
                int ketQua;
                using (SqlConnection connection = Db.OpenConnection())
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@MaVDV", SqlDbType.NVarChar, 10).Value = ma;
                            command.Parameters.Add("@TenVDV", SqlDbType.NVarChar, 100).Value = ten;
                            command.Parameters.Add("@GioiTinh", SqlDbType.Bit).Value = laNu;
                            command.Parameters.Add("@QuocGia", SqlDbType.NVarChar, 50).Value = quocGiaChon;
                            ketQua = Convert.ToInt32(command.ExecuteScalar());
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        try { transaction.Rollback(); }
                        catch { /* Giữ nguyên lỗi gốc nếu rollback thất bại. */ }
                        throw;
                    }
                }

                MessageBox.Show(
                    ketQua == 1 ? "Cập nhật vận động viên thành công!" : "Thêm vận động viên thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                TaiDanhSach();
                XoaTrang();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thể lưu thông tin vận động viên.\n\n" + ex.Message,
                    "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi lưu vận động viên.\n\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaVDV.Text.Trim();
            if (ma.Length == 0)
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã vận động viên cần xóa.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaVDV.Focus();
                return;
            }

            try
            {
                int soHuyChuong;
                using (SqlConnection connection = Db.OpenConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT COUNT(1) FROM dbo.HuyChuong WHERE MaVDV = @MaVDV;", connection))
                {
                    command.Parameters.Add("@MaVDV", SqlDbType.NVarChar, 10).Value = ma;
                    soHuyChuong = Convert.ToInt32(command.ExecuteScalar());
                }

                if (soHuyChuong == 0)
                {
                    XoaVanDongVien(ma, false);
                    return;
                }

                DialogResult xacNhan = MessageBox.Show(
                    "Vận động viên này đang có " + soHuyChuong + " thành tích huy chương.\n" +
                    "Bạn có chắc muốn xóa vận động viên và toàn bộ huy chương liên quan không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (xacNhan == DialogResult.Yes)
                {
                    XoaVanDongVien(ma, true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa vận động viên.\n\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaVanDongVien(string ma, bool xoaCaHuyChuong)
        {
            using (SqlConnection connection = Db.OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    // Xóa bảng con trước để không vi phạm khóa ngoại.
                    if (xoaCaHuyChuong)
                    {
                        using (SqlCommand deleteMedals = new SqlCommand(
                            "DELETE FROM dbo.HuyChuong WHERE MaVDV = @MaVDV;", connection, transaction))
                        {
                            deleteMedals.Parameters.Add("@MaVDV", SqlDbType.NVarChar, 10).Value = ma;
                            deleteMedals.ExecuteNonQuery();
                        }
                    }

                    int soDong;
                    using (SqlCommand deleteAthlete = new SqlCommand(
                        "DELETE FROM dbo.VanDongVien WHERE MaVDV = @MaVDV;", connection, transaction))
                    {
                        deleteAthlete.Parameters.Add("@MaVDV", SqlDbType.NVarChar, 10).Value = ma;
                        soDong = deleteAthlete.ExecuteNonQuery();
                    }

                    if (soDong == 0)
                    {
                        throw new InvalidOperationException("Không tìm thấy vận động viên có mã " + ma + ".");
                    }

                    transaction.Commit();
                    MessageBox.Show("Xóa vận động viên thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach();
                    XoaTrang();
                }
                catch
                {
                    try { transaction.Rollback(); }
                    catch { /* Không làm mất lỗi gốc nếu rollback thất bại. */ }
                    throw;
                }
            }
        }

        private void XoaTrang()
        {
            dangNapDuLieu = true;
            txtMaVDV.Clear();
            txtTenVDV.Clear();
            radNam.Checked = true;
            if (cboQuocGia.Items.Count > 0) cboQuocGia.SelectedIndex = 0;
            dgvVanDongVien.ClearSelection();
            dgvVanDongVien.CurrentCell = null;
            dangNapDuLieu = false;
            txtMaVDV.Focus();
        }
    }
}
