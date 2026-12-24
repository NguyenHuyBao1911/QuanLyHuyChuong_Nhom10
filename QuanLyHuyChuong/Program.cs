using System;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Tự tạo CSDL và các bảng ở lần chạy đầu tiên.
                DatabaseInitializer.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ứng dụng chưa kết nối được SQL Server LocalDB nên chưa thể mở.\n\n" +
                    "Cách xử lý:\n" +
                    "1. Mở Visual Studio Installer > Modify.\n" +
                    "2. Trong Individual components, cài 'SQL Server Express LocalDB'.\n" +
                    "3. Chạy lại ứng dụng.\n\n" +
                    "Nếu bạn dùng SQL Server/SQL Express khác, sửa Data Source trong App.config.\n\n" +
                    "Chi tiết lỗi: " + ex.Message,
                    "Không kết nối được cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
