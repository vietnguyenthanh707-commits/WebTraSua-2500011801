CREATE DATABASE [2500011801];
GO

USE [2500011801];
GO

CREATE TABLE [dbo].[TaiKhoan] (
    [MaTK] INT IDENTITY(1,1) PRIMARY KEY,
    [TenDangNhap] NVARCHAR(50) NOT NULL UNIQUE,
    [MatKhau] NVARCHAR(100) NOT NULL,
    [HoTen] NVARCHAR(100) NULL
);
GO

INSERT INTO [dbo].[TaiKhoan] ([TenDangNhap], [MatKhau], [HoTen])
VALUES (N'admin', N'123456', N'Nguyễn Thanh Việt');
GO

CREATE TABLE [dbo].[SanPham] (
    [MaSP] INT IDENTITY(1,1) PRIMARY KEY,
    [LoaiSanPham] NVARCHAR(100) NOT NULL,
    [TenSanPham] NVARCHAR(200) NOT NULL,
    [DonGia] INT NOT NULL,
    [MoTa] NVARCHAR(1000) NULL,
    [HinhAnh] NVARCHAR(200) NULL
);
GO

INSERT INTO [dbo].[SanPham] ([LoaiSanPham], [TenSanPham], [DonGia], [MoTa], [HinhAnh])
VALUES 
(N'Trà sữa', N'Trà sữa trân châu đường đen', 35000, N'Sữa tươi thanh trùng kết hợp trân châu nấu đường đen dẻo mềm thơm lừng.', N'ts-duongden.jpg'),
(N'Trà sữa', N'Trà sữa truyền thống', 30000, N'Hồng trà đậm vị pha cùng bột sữa béo ngậy, tặng kèm trân châu đen.', N'ts-truyenthong.jpg'),
(N'Trà sữa', N'Trà sữa matcha đậu đỏ', 40000, N'Bột trà xanh Nhật Bản thanh mát phủ lớp đậu đỏ ninh nhừ bùi ngọt.', N'ts-matcha.jpg'),
(N'Trà sữa', N'Trà sữa khoai môn nghiền', 38000, N'Trà sữa thơm béo hòa quyện cùng khoai môn tươi nghiền mịn tự nhiên.', N'ts-khoaimon.jpg'),
(N'Trà trái cây', N'Trà đào cam sả', 35000, N'Trà đen ủ lạnh cùng đào miếng giòn ngọt, cam vàng và hương sả dịu nhẹ.', N'tra-dao.jpg');
GO