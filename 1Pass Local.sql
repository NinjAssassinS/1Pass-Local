-- Tạo cơ sở dữ liệu (nếu chưa có)
CREATE DATABASE PassLocal;
GO

USE PassLocal;
GO

-- Bảng Users
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(255) NOT NULL UNIQUE,
    Password NVARCHAR(1024) NOT NULL,
    Email NVARCHAR(255) NULL,
    Phone NVARCHAR(50) NULL,
    RegisterDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Bảng Categories (Phân loại mật khẩu)
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(255) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL
);
GO

-- Bảng Accounts (Lưu tài khoản của người dùng)
CREATE TABLE Accounts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Website NVARCHAR(255) NOT NULL,
    Username NVARCHAR(255) NOT NULL,
    Password NVARCHAR(1024) NOT NULL,
    Notes NVARCHAR(500) NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL,
    CategoryId INT NULL,
    CONSTRAINT FK_Accounts_Users FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_Accounts_Categories FOREIGN KEY (CategoryId)
        REFERENCES Categories(Id)
        ON DELETE SET NULL ON UPDATE CASCADE
);
GO

-- Bảng PasswordHistory (Lưu lịch sử thay đổi mật khẩu)
CREATE TABLE PasswordHistory (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL,
    OldPassword NVARCHAR(1024) NOT NULL,
    ChangedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_PasswordHistory_Accounts FOREIGN KEY (AccountId)
        REFERENCES Accounts(Id)
        ON DELETE CASCADE ON UPDATE CASCADE
);
GO

-- Bảng ActivityLogs (Ghi lại hoạt động người dùng)
CREATE TABLE ActivityLogs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Action NVARCHAR(255) NOT NULL,
    Description NVARCHAR(500) NULL,
    ActionDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_ActivityLogs_Users FOREIGN KEY (UserId)
        REFERENCES Users(Id)
        ON DELETE CASCADE ON UPDATE CASCADE
);
GO

-- Một số dữ liệu mẫu (tùy chọn)
INSERT INTO Categories (CategoryName, Description)
VALUES 
(N'Mạng xã hội', N'Tài khoản Facebook, Instagram, TikTok, ...'),
(N'Ngân hàng', N'Tài khoản ngân hàng, ví điện tử'),
(N'Công việc', N'Tài khoản công ty, email công việc');
GO






USE PassLocal;
GO

-- Thêm 20 bản ghi mẫu cho UserId = 1
INSERT INTO Accounts (Website, Username, Password, Notes, CreatedDate, UserId, CategoryId)
VALUES 
(N'facebook.com',       N'user_fb',       N'pass_fb123',       N'Tài khoản Facebook cá nhân',       GETDATE(), 1, 1),
(N'instagram.com',      N'user_ig',       N'ig@1234',          N'Tài khoản Instagram',              GETDATE(), 1, 1),
(N'tiktok.com',         N'user_tiktok',   N'tt!2345',          N'Tài khoản TikTok phụ',             GETDATE(), 1, 1),
(N'zalo.me',            N'user_zalo',     N'zalo@567',         N'Dùng cho liên lạc công việc',      GETDATE(), 1, 3),
(N'gmail.com',          N'user_gmail',    N'mail@999',         N'Email cá nhân',                    GETDATE(), 1, 3),
(N'outlook.com',        N'user_outlook',  N'work@321',         N'Email công việc',                  GETDATE(), 1, 3),
(N'vietcombank.com.vn', N'user_vcb',      N'bank@123',         N'Tài khoản ngân hàng chính',        GETDATE(), 1, 2),
(N'mbbank.com.vn',      N'user_mbb',      N'passmb@456',       N'Tài khoản MB Bank',                GETDATE(), 1, 2),
(N'shopee.vn',          N'user_shp',      N'shop@2024',        N'Tài khoản mua sắm chính',          GETDATE(), 1, NULL),
(N'lazada.vn',          N'user_lzd',      N'laz@998',          N'Tài khoản mua sắm phụ',            GETDATE(), 1, NULL),
(N'github.com',         N'user_git',      N'git@9999',         N'Tài khoản GitHub cá nhân',         GETDATE(), 1, 3),
(N'linkedin.com',       N'user_ln',       N'ln@8888',          N'Hồ sơ LinkedIn',                   GETDATE(), 1, 3),
(N'twitter.com',        N'user_tw',       N'tw@2024',          N'Tài khoản X (Twitter)',            GETDATE(), 1, 1),
(N'youtube.com',        N'user_yt',       N'yt@7777',          N'Kênh YouTube cá nhân',             GETDATE(), 1, 1),
(N'paypal.com',         N'user_pp',       N'pp@secure',        N'Tài khoản thanh toán quốc tế',     GETDATE(), 1, 2),
(N'momo.vn',            N'user_momo',     N'mm@111',           N'Ví điện tử MoMo',                  GETDATE(), 1, 2),
(N'grab.com',           N'user_grab',     N'grab@999',         N'Tài khoản Grab',                   GETDATE(), 1, NULL),
(N'vnpay.vn',           N'user_vnpay',    N'vnp@pay',          N'Tài khoản thanh toán nội địa',     GETDATE(), 1, 2),
(N'netflix.com',        N'user_nf',       N'nf@stream',        N'Tài khoản xem phim',               GETDATE(), 1, NULL),
(N'spotify.com',        N'user_sp',       N'sp@music',         N'Tài khoản nghe nhạc',              GETDATE(), 1, NULL);
GO





INSERT INTO Accounts (Website, Username, Password, Notes, UserId, CreatedDate)
VALUES
('https://oldsite1.com', 'user1', 'pass1', 'test 1', 1, DATEADD(day, -45, GETDATE())),
('https://oldsite2.com', 'user2', 'pass2', 'test 2', 1, DATEADD(day, -50, GETDATE())),
('https://oldsite3.com', 'user3', 'pass3', 'test 3', 1, DATEADD(day, -55, GETDATE())),
('https://oldsite4.com', 'user4', 'pass4', 'test 4', 1, DATEADD(day, -60, GETDATE())),
('https://oldsite5.com', 'user5', 'pass5', 'test 5', 1, DATEADD(day, -65, GETDATE())),
('https://oldsite6.com', 'user6', 'pass6', 'test 6', 1, DATEADD(day, -70, GETDATE())),
('https://oldsite7.com', 'user7', 'pass7', 'test 7', 1, DATEADD(day, -75, GETDATE())),
('https://oldsite8.com', 'user8', 'pass8', 'test 8', 1, DATEADD(day, -80, GETDATE())),
('https://oldsite9.com', 'user9', 'pass9', 'test 9', 1, DATEADD(day, -85, GETDATE())),
('https://oldsite10.com', 'user10', 'pass10', 'test 10', 1, DATEADD(day, -90, GETDATE()));



INSERT INTO Accounts (Website, Username, Password, Notes, UserId, CreatedDate)
VALUES
-- 🟢 Tài khoản hoạt động gần đây (<30 ngày)
('Google', 'active_user1', 'pass1', 'Tài khoản đang hoạt động bình thường.', 1, DATEADD(DAY, -5, GETDATE())),
('Facebook', 'active_user2', 'pass2', 'Tài khoản mới tạo.', 1, DATEADD(DAY, -10, GETDATE())),
('Twitter', 'active_user3', 'pass3', 'Đăng nhập trong tháng này.', 1, DATEADD(DAY, -25, GETDATE())),

-- 🌸 Tài khoản có mật khẩu quá hạn (>90 ngày)
('Instagram', 'pw_expired1', 'pass4', 'Mật khẩu đã cũ hơn 3 tháng.', 1, DATEADD(DAY, -110, GETDATE())),
('Reddit', 'pw_expired2', 'pass5', 'Cần đổi mật khẩu sớm.', 1, DATEADD(DAY, -150, GETDATE())),

-- 🟡 Tài khoản không hoạt động (>180 ngày)
('Netflix', 'inactive1', 'pass6', 'Không đăng nhập hơn 6 tháng.', 1, DATEADD(DAY, -200, GETDATE())),
('Amazon', 'inactive2', 'pass7', 'Không hoạt động từ lâu.', 1, DATEADD(DAY, -220, GETDATE())),
('Steam', 'inactive3', 'pass8', 'Bỏ quên tài khoản này.', 1, DATEADD(DAY, -260, GETDATE())),

-- 🔴 Tài khoản quá hạn (>365 ngày)
('Spotify', 'expired1', 'pass9', 'Không hoạt động hơn 1 năm.', 1, DATEADD(DAY, -380, GETDATE())),
('GitHub', 'expired2', 'pass10', 'Tài khoản đã không dùng trên 1 năm.', 1, DATEADD(DAY, -420, GETDATE()));


