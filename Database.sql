/* ================================================================
   QUAN LY VAN DONG VIEN VA HUY CHUONG - SEA GAMES 33
   Chay file nay trong SQL Server Management Studio (SSMS) neu muon
   tao CSDL thu cong. Ung dung cung tu dong tao cac bang khi F5 lan dau.
   ================================================================ */

IF DB_ID(N'HUYCHUONG') IS NULL
BEGIN
    CREATE DATABASE HUYCHUONG;
END;
GO

USE HUYCHUONG;
GO

IF OBJECT_ID(N'dbo.VanDongVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VanDongVien
    (
        MaVDV NVARCHAR(10) NOT NULL,
        TenVDV NVARCHAR(100) NOT NULL,
        GioiTinh BIT NOT NULL, -- 0 = Nam, 1 = Nu
        QuocGia NVARCHAR(50) NOT NULL,
        CONSTRAINT PK_VanDongVien PRIMARY KEY (MaVDV)
    );
END;
GO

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
GO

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
END;
GO

/* Du lieu mau tuy chon:
INSERT INTO dbo.VanDongVien(MaVDV, TenVDV, GioiTinh, QuocGia)
VALUES (N'VN001', N'Nguyễn Văn A', 0, N'Việt Nam');

INSERT INTO dbo.NoiDungThiDau(TenNoiDung, MonThi)
VALUES (N'Bơi tự do 100m', N'Bơi');

INSERT INTO dbo.HuyChuong(MaVDV, MaNoiDung, LoaiHuyChuong)
VALUES (N'VN001', 1, N'Vàng');
*/
