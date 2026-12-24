using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuanLyHuyChuong
{
    internal static class DatabaseInitializer
    {
        public static void EnsureCreated()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["HuyChuongDb"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException("Chưa cấu hình HuyChuongDb trong App.config.");
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(setting.ConnectionString);
            string databaseName = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(databaseName))
            {
                throw new InvalidOperationException("Chuỗi kết nối phải có Initial Catalog.");
            }

            // Kết nối master để tạo database nếu đây là lần chạy đầu tiên.
            string escapedDatabaseName = databaseName.Replace("'", "''");
            string quotedDatabaseName = "[" + databaseName.Replace("]", "]]") + "]";

            SqlConnectionStringBuilder masterBuilder = new SqlConnectionStringBuilder(builder.ConnectionString);
            masterBuilder.InitialCatalog = "master";
            using (SqlConnection masterConnection = new SqlConnection(masterBuilder.ConnectionString))
            using (SqlCommand createDatabase = masterConnection.CreateCommand())
            {
                masterConnection.Open();
                createDatabase.CommandTimeout = 30;
                createDatabase.CommandText =
                    "IF DB_ID(N'" + escapedDatabaseName + "') IS NULL CREATE DATABASE " +
                    quotedDatabaseName + ";";
                createDatabase.ExecuteNonQuery();
            }

            // Tạo các bảng đúng cấu trúc đề bài; không xóa dữ liệu đang có.
            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                connection.Open();
                command.CommandTimeout = 30;
                command.CommandText = @"
IF OBJECT_ID(N'dbo.VanDongVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VanDongVien
    (
        MaVDV NVARCHAR(10) NOT NULL,
        TenVDV NVARCHAR(100) NOT NULL,
        GioiTinh BIT NOT NULL,
        QuocGia NVARCHAR(50) NOT NULL,
        CONSTRAINT PK_VanDongVien PRIMARY KEY (MaVDV)
    );
END;

IF OBJECT_ID(N'dbo.NoiDungThiDau', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NoiDungThiDau
    (
        MaNoiDung INT IDENTITY(1,1) NOT NULL,
        TenNoiDung NVARCHAR(100) NOT NULL,
        MonThi NVARCHAR(50) NULL,
        CONSTRAINT PK_NoiDungThiDau PRIMARY KEY (MaNoiDung)
    );
END;

IF OBJECT_ID(N'dbo.HuyChuong', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HuyChuong
    (
        MaHuyChuong INT IDENTITY(1,1) NOT NULL,
        MaVDV NVARCHAR(10) NOT NULL,
        MaNoiDung INT NOT NULL,
        LoaiHuyChuong NVARCHAR(20) NULL,
        CONSTRAINT PK_HuyChuong PRIMARY KEY (MaHuyChuong),
        CONSTRAINT FK_HuyChuong_VanDongVien FOREIGN KEY (MaVDV)
            REFERENCES dbo.VanDongVien(MaVDV),
        CONSTRAINT FK_HuyChuong_NoiDungThiDau FOREIGN KEY (MaNoiDung)
            REFERENCES dbo.NoiDungThiDau(MaNoiDung),
        CONSTRAINT UQ_HuyChuong_VDV_NoiDung UNIQUE (MaVDV, MaNoiDung),
        CONSTRAINT CK_HuyChuong_Loai CHECK
            (LoaiHuyChuong IS NULL OR LoaiHuyChuong IN (N'Vàng', N'Bạc', N'Đồng'))
    );
END;";
                command.ExecuteNonQuery();
            }
        }
    }
}
