using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    public class FormNoiDungThiDau : Form
    {
        private readonly TextBox txtTenNoiDung;
        private readonly TextBox txtMonThi;
        private readonly Button btnThem;

        public FormNoiDungThiDau()
        {
            Text = "Thêm mới nội dung thi đấu";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(500, 290);
            Font = UiHelper.DefaultFont;

            Label lblTieuDe = UiHelper.CreateTitle("NỘI DUNG THI ĐẤU", 54);
            lblTieuDe.Dock = DockStyle.Top;

            GroupBox group = new GroupBox
            {
                Text = "Thông tin nội dung",
                Location = new Point(24, 68),
                Size = new Size(452, 145)
            };

            Label lblTen = new Label
            {
                Text = "Tên nội dung:",
                Location = new Point(22, 35),
                AutoSize = true
            };
            txtTenNoiDung = new TextBox
            {
                Location = new Point(135, 30),
                Size = new Size(290, 27),
                MaxLength = 100
            };

            Label lblMon = new Label
            {
                Text = "Môn thi:",
                Location = new Point(22, 83),
                AutoSize = true
            };
            txtMonThi = new TextBox
            {
                Location = new Point(135, 78),
                Size = new Size(290, 27),
                MaxLength = 50
            };

            group.Controls.AddRange(new Control[] { lblTen, txtTenNoiDung, lblMon, txtMonThi });

            btnThem = UiHelper.CreateButton("Thêm mới", 120, 36);
            btnThem.Location = new Point(190, 232);
            btnThem.Click += BtnThem_Click;
            AcceptButton = btnThem;

            Controls.Add(group);
            Controls.Add(lblTieuDe);
            Controls.Add(btnThem);
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string tenNoiDung = txtTenNoiDung.Text.Trim();
            string monThi = txtMonThi.Text.Trim();

            if (tenNoiDung.Length == 0)
            {
                MessageBox.Show(
                    "Tên nội dung không được để trống.",
                    "Thiếu dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTenNoiDung.Focus();
                return;
            }

            try
            {
                const string sql = @"
INSERT INTO dbo.NoiDungThiDau(TenNoiDung, MonThi)
VALUES(@TenNoiDung, @MonThi);";

                using (SqlConnection connection = Db.OpenConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@TenNoiDung", SqlDbType.NVarChar, 100).Value = tenNoiDung;
                    command.Parameters.Add("@MonThi", SqlDbType.NVarChar, 50).Value =
                        monThi.Length == 0 ? (object)DBNull.Value : monThi;
                    command.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Thêm nội dung thi đấu thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Không thể thêm nội dung thi đấu.\n\n" + ex.Message,
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Đã xảy ra lỗi khi thêm nội dung thi đấu.\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
