CREATE DATABASE QLBH_API;


GO
USE QLBH_API;


GO
-- Người dùng, Xác thực & Phân quyền
CREATE TABLE users (
    id                INT            IDENTITY (1, 1) PRIMARY KEY,
    tennguoidung      VARCHAR (32)   NOT NULL UNIQUE,
    email             VARCHAR (64)   UNIQUE,
    matkhau           VARCHAR (255)  NOT NULL,
    hoten             NVARCHAR (255) NOT NULL,
    sdt               VARCHAR (10)  ,
    vaitro            VARCHAR (8)    NOT NULL CHECK (vaitro IN ('admin', 'agent', 'customer')),
    refresh_token     VARCHAR (255) ,
    han_refresh_token DATETIME2     ,
    trangthaihoatdong BIT            DEFAULT 1 NOT NULL,
    taoluc            DATETIME2      DEFAULT SYSUTCDATETIME(),
    capnhatluc        DATETIME2     
);


GO
-- Danh mục loại và gói bảo hiểm
CREATE TABLE policy_types (
    id                INT             IDENTITY (1, 1) PRIMARY KEY,
    ma                VARCHAR (32)    NOT NULL UNIQUE,
    ten               NVARCHAR (255)  NOT NULL,
    mota              NVARCHAR (MAX) ,
    phicoban          DECIMAL (18, 2) NOT NULL,
    boithuongtoida    DECIMAL (18, 2) NOT NULL,
    thoihan           INT             DEFAULT 12 NOT NULL,
    trangthaihoatdong BIT             DEFAULT 1,
    taoluc            DATETIME2       DEFAULT SYSUTCDATETIME()
);


GO
-- Hợp đồng bảo hiểm của khách
CREATE TABLE policies (
    id            INT             IDENTITY (1, 1) PRIMARY KEY,
    mahopdong     VARCHAR (64)    NOT NULL UNIQUE,
    makhachhang   INT             NOT NULL FOREIGN KEY REFERENCES users (id),
    maloaibaohiem INT             NOT NULL FOREIGN KEY REFERENCES policy_types (id),
    ngaybatdau    DATETIME2       NOT NULL,
    ngayketthuc   DATETIME2       NOT NULL,
    tongtien      DECIMAL (18, 2) NOT NULL,
    trangthai     VARCHAR (32)    DEFAULT 'dangcho', -- dangcho | hoatdong | hethan | huy
    taoluc        DATETIME2       DEFAULT SYSUTCDATETIME(),
    capnhatluc    DATETIME2      
);


GO
-- Hóa đơn theo kỳ
CREATE TABLE invoices (
    id           INT             IDENTITY (1, 1) PRIMARY KEY,
    mahoadon     VARCHAR (64)    NOT NULL UNIQUE,
    mahopdong    INT             NOT NULL FOREIGN KEY REFERENCES policies (id),
    sotien       DECIMAL (18, 2) NOT NULL,
    hanthanhtoan DATETIME2       NOT NULL,
    trangthai    VARCHAR (32)    DEFAULT 'chuathanhtoan', -- chuathanhtoan | dathanhtoan | quahan
    taoluc       DATETIME2       DEFAULT SYSUTCDATETIME()
);


GO
-- Biên lai và lịch sử giao dịch
CREATE TABLE payments (
    id            INT             IDENTITY (1, 1) PRIMARY KEY,
    mahoadon      INT             NOT NULL UNIQUE FOREIGN KEY REFERENCES invoices (id),
    pttt          VARCHAR (64)    NOT NULL, -- chuyenkhoan | vnpay | thetindung | tienmat
    magiaodich    VARCHAR (255)  ,
    sotiendatra   DECIMAL (18, 2) NOT NULL,
    ngaythanhtoan DATETIME2       DEFAULT SYSUTCDATETIME() NOT NULL,
    trangthai     VARCHAR (32)    DEFAULT 'thanhcong' -- thanhcong | thatbai | hoantien
);


GO
-- Bồi thường
CREATE TABLE claims (
    id              INT             IDENTITY (1, 1) PRIMARY KEY,
    maboithuong     VARCHAR (64)    NOT NULL UNIQUE,
    mahopdong       INT             NOT NULL FOREIGN KEY REFERENCES policies (id),
    makhachhang     INT             NOT NULL FOREIGN KEY REFERENCES users (id),
    manvphutrach    INT             NULL FOREIGN KEY REFERENCES users (id),
    ngayxayra       DATETIME2       NOT NULL,
    dexuatboithuong DECIMAL (18, 2) NOT NULL,
    boithuongthucte DECIMAL (18, 2),
    trangthai       VARCHAR (32)    DEFAULT 'danop', -- danop | choxemxet | daduyet | tuchoi | dagiaiquyet
    lydotuchoi      NVARCHAR (255) ,
    taoluc          DATETIME2       DEFAULT SYSUTCDATETIME(),
    capnhatluc      DATETIME2      
);


GO
-- Chứng từ, tài liệu đính kèm
CREATE TABLE claim_attachments (
    id            INT            IDENTITY (1, 1) PRIMARY KEY,
    maboithuong   INT            NOT NULL FOREIGN KEY REFERENCES claims (id) ON DELETE CASCADE,
    tenfilegoc    NVARCHAR (255) NOT NULL,
    tenfileluu    VARCHAR (255)  NOT NULL,
    duongdan      NVARCHAR (255) NOT NULL,
    loai          VARCHAR (128)  NOT NULL,
    kichthuocfile BIGINT         NOT NULL,
    tailenluc     DATETIME2      DEFAULT SYSUTCDATETIME()
);


GO
-- Nhật ký thay đổi
CREATE TABLE audit_logs (
    id              BIGINT         IDENTITY (1, 1) PRIMARY KEY,
    tenbang         VARCHAR (64)   NOT NULL,
    makhoachinh     INT            NOT NULL,
    hanhdong        VARCHAR (64)   NOT NULL,
    manguoithuchien INT            NULL FOREIGN KEY REFERENCES users (id),
    giatricu        NVARCHAR (MAX),
    giatrimoi       NVARCHAR (MAX),
    thoigian        DATETIME2      DEFAULT SYSUTCDATETIME()
);


GO
-- Kiểm tra Refresh Token khi làm mới phiên đăng nhập
CREATE NONCLUSTERED INDEX IX_users_refresh_token
    ON dbo.users(refresh_token) WHERE refresh_token IS NOT NULL;

-- Lọc danh sách nhân viên thẩm định hoặc khách hàng
CREATE NONCLUSTERED INDEX IX_users_vaitro
    ON dbo.users(vaitro)
    INCLUDE(hoten, email, sdt, trangthaihoatdong);


GO
-- API lấy danh sách gói đang mở bán
CREATE NONCLUSTERED INDEX IX_policy_types_trangthai
    ON dbo.policy_types(trangthaihoatdong)
    INCLUDE(ma, ten, phicoban, boithuongtoida, thoihan);


GO
-- Khóa ngoại kết nối với khách hàng
CREATE NONCLUSTERED INDEX IX_policies_makhachhang
    ON dbo.policies(makhachhang);

-- Khóa ngoại kết nối gói bảo hiểm
CREATE NONCLUSTERED INDEX IX_policies_maloaibaohiem
    ON dbo.policies(maloaibaohiem);

-- Lọc hợp đồng theo trạng thái và quét hợp đồng hết hạn
CREATE NONCLUSTERED INDEX IX_policies_trangthai_ngayketthuc
    ON dbo.policies(trangthai, ngayketthuc)
    INCLUDE(mahopdong, makhachhang, tongtien);


GO
-- Khóa ngoại kết nối hợp đồng
CREATE NONCLUSTERED INDEX IX_invoices_mahopdong
    ON dbo.invoices(mahopdong);

-- Quét các hóa đơn chưa thanh toán sắp đến hạn hoặc quá hạn
CREATE NONCLUSTERED INDEX IX_invoices_trangthai_hanthanhtoan
    ON dbo.invoices(trangthai, hanthanhtoan)
    INCLUDE(mahoadon, sotien);


GO
-- Lọc giao dịch theo phương thức và trạng thái đối soát
CREATE NONCLUSTERED INDEX IX_payments_pttt_trangthai
    ON dbo.payments(pttt, trangthai)
    INCLUDE(sotiendatra, ngaythanhtoan, magiaodich);


GO
-- Khách hàng tra cứu tiến độ các hồ sơ bồi thường đã nộp
CREATE NONCLUSTERED INDEX IX_claims_makhachhang
    ON dbo.claims(makhachhang);

-- Hợp đồng phát sinh claim
CREATE NONCLUSTERED INDEX IX_claims_mahopdong
    ON dbo.claims(mahopdong);

-- Nhân viên thẩm định lọc danh sách claim được phân công theo trạng thái
CREATE NONCLUSTERED INDEX IX_claims_manvphutrach_trangthai
    ON dbo.claims(manvphutrach, trangthai)
    INCLUDE(maboithuong, ngayxayra, dexuatboithuong, boithuongthucte);

-- Thống kê phân loại claim theo trạng thái
CREATE NONCLUSTERED INDEX IX_claims_trangthai
    ON dbo.claims(trangthai)
    INCLUDE(dexuatboithuong, boithuongthucte);


GO
-- Tải danh sách ảnh/chứng từ khi nhân viên mở chi tiết một hồ sơ bồi thường
CREATE NONCLUSTERED INDEX IX_claim_attachments_maboithuong
    ON dbo.claim_attachments(maboithuong)
    INCLUDE(tenfilegoc, duongdan, loai, kichthuocfile);


GO
-- Tra cứu toàn bộ lịch sử biến động dữ liệu theo từng bản ghi (Ví dụ: claim id = 10)
CREATE NONCLUSTERED INDEX IX_audit_logs_tenbang_makhoachinh
    ON dbo.audit_logs(tenbang, makhoachinh)
    INCLUDE(hanhdong, manguoithuchien, thoigian);

-- Tra cứu các thao tác do một người dùng cụ thể thực hiện
CREATE NONCLUSTERED INDEX IX_audit_logs_manguoithuchien
    ON dbo.audit_logs(manguoithuchien);