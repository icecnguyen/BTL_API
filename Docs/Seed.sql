-- Du lieu mau cho QLBH_API.
-- Chay Docs/Database.sql truoc, sau do chay file nay tren SQL Server.
-- Tao dung 100 ban ghi mau, phan bo cho ca 8 bang.
-- Cac tai khoan, hash mat khau, file dinh kem va giao dich deu la du lieu gia.
-- Hash SHA-256 ben duoi chi de dien du lieu mau; thay bang password hasher
-- dang dung trong ung dung truoc khi kiem thu dang nhap.

USE QLBH_API;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Khoa cac lan chay dong thoi de tranh chen trung du lieu mau.
    DECLARE @SeedLockResult INT;

    EXEC @SeedLockResult = sys.sp_getapplock
        @Resource = N'QLBH_API:DemoSeed:v1',
        @LockMode = N'Exclusive',
        @LockOwner = N'Transaction',
        @LockTimeout = 60000;

    IF @SeedLockResult < 0
        THROW 51000, 'Khong the lay khoa de nap du lieu mau.', 1;

    -- 10 users: 1 admin, 3 agent, 6 customer.
    ;WITH SeedUsers (Username, Email, FullName, Phone, Role, CreatedAt) AS
    (
        SELECT *
        FROM (VALUES
            ('demo.admin',       'demo.admin@example.com',       N'Admin Demo',              '0900000001', 'admin',    '2026-01-02T08:00:00'),
            ('demo.agent01',    'demo.agent01@example.com',    N'Nhân viên Demo 01',      '0900000002', 'agent',    '2026-01-02T08:05:00'),
            ('demo.agent02',    'demo.agent02@example.com',    N'Nhân viên Demo 02',      '0900000003', 'agent',    '2026-01-02T08:10:00'),
            ('demo.agent03',    'demo.agent03@example.com',    N'Nhân viên Demo 03',      '0900000004', 'agent',    '2026-01-02T08:15:00'),
            ('demo.customer01', 'demo.customer01@example.com', N'Khách hàng Demo 01',     '0900000011', 'customer', '2026-01-03T08:00:00'),
            ('demo.customer02', 'demo.customer02@example.com', N'Khách hàng Demo 02',     '0900000012', 'customer', '2026-01-03T08:05:00'),
            ('demo.customer03', 'demo.customer03@example.com', N'Khách hàng Demo 03',     '0900000013', 'customer', '2026-01-03T08:10:00'),
            ('demo.customer04', 'demo.customer04@example.com', N'Khách hàng Demo 04',     '0900000014', 'customer', '2026-01-03T08:15:00'),
            ('demo.customer05', 'demo.customer05@example.com', N'Khách hàng Demo 05',     '0900000015', 'customer', '2026-01-03T08:20:00'),
            ('demo.customer06', 'demo.customer06@example.com', N'Khách hàng Demo 06',     '0900000016', 'customer', '2026-01-03T08:25:00')
        ) AS v (Username, Email, FullName, Phone, Role, CreatedAt)
    )
    INSERT INTO dbo.users
        (tennguoidung, email, matkhau, hoten, sdt, vaitro, trangthaihoatdong, taoluc)
    SELECT
        s.Username,
        s.Email,
        CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'LOCAL_ONLY_CHANGE_BEFORE_LOGIN'), 2),
        s.FullName,
        s.Phone,
        s.Role,
        1,
        CONVERT(DATETIME2(0), s.CreatedAt, 126)
    FROM SeedUsers AS s
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.users AS u
        WHERE u.tennguoidung = s.Username
    );

    -- 5 gói thuộc 5 nhóm bảo hiểm.
    ;WITH SeedPolicyTypes (Code, Name, Description, BaseFee, MaximumCompensation, TermMonths, IsActive) AS
    (
        SELECT *
        FROM (VALUES
            ('DEMO-CAR',     N'Bảo hiểm xe cơ bản',       N'Gói mẫu bảo hiểm xe cơ bản.',                CONVERT(DECIMAL(18, 2), 1200000), 100000000, 12, CONVERT(BIT, 1)),
            ('DEMO-HOME',    N'Bảo hiểm nhà an tâm',      N'Gói mẫu bảo vệ nhà ở và tài sản.',          CONVERT(DECIMAL(18, 2), 1800000), 200000000, 12, CONVERT(BIT, 1)),
            ('DEMO-HEALTH',  N'Bảo hiểm sức khỏe mở rộng',N'Gói mẫu bảo hiểm sức khỏe.',                 CONVERT(DECIMAL(18, 2), 2400000), 150000000, 12, CONVERT(BIT, 1)),
            ('DEMO-TRAVEL',  N'Bảo hiểm du lịch linh hoạt',N'Gói mẫu bảo hiểm cho chuyến đi.',          CONVERT(DECIMAL(18, 2),  400000),  50000000,  6, CONVERT(BIT, 1)),
            ('DEMO-LIFE',    N'Bảo hiểm nhân thọ gia đình',N'Gói mẫu bảo vệ tài chính gia đình.',         CONVERT(DECIMAL(18, 2), 3600000), 300000000, 12, CONVERT(BIT, 1))
        ) AS v (Code, Name, Description, BaseFee, MaximumCompensation, TermMonths, IsActive)
    )
    INSERT INTO dbo.policy_types
        (ma, ten, mota, phicoban, boithuongtoida, thoihan, trangthaihoatdong)
    SELECT
        s.Code, s.Name, s.Description, s.BaseFee, s.MaximumCompensation, s.TermMonths, s.IsActive
    FROM SeedPolicyTypes AS s
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.policy_types AS pt
        WHERE pt.ma = s.Code
    );

    -- 15 hợp đồng; khách hàng, gói, thời hạn và phí đều được nối theo mã ổn định.
    ;WITH SeedPolicies (PolicyCode, Username, PolicyTypeCode, StartsAt, EndsAt, Amount, Status) AS
    (
        SELECT *
        FROM (VALUES
            ('POL-DEMO-001', 'demo.customer01', 'DEMO-CAR',    '2026-01-10T00:00:00', '2027-01-10T00:00:00', CONVERT(DECIMAL(18, 2), 1200000), 'hoatdong'),
            ('POL-DEMO-002', 'demo.customer02', 'DEMO-CAR',    '2026-02-05T00:00:00', '2027-02-05T00:00:00', CONVERT(DECIMAL(18, 2), 1250000), 'hoatdong'),
            ('POL-DEMO-003', 'demo.customer03', 'DEMO-CAR',    '2026-03-01T00:00:00', '2027-03-01T00:00:00', CONVERT(DECIMAL(18, 2), 1300000), 'hoatdong'),
            ('POL-DEMO-004', 'demo.customer04', 'DEMO-HOME',   '2026-01-15T00:00:00', '2027-01-15T00:00:00', CONVERT(DECIMAL(18, 2), 1800000), 'hoatdong'),
            ('POL-DEMO-005', 'demo.customer05', 'DEMO-HOME',   '2026-02-15T00:00:00', '2027-02-15T00:00:00', CONVERT(DECIMAL(18, 2), 1900000), 'hoatdong'),
            ('POL-DEMO-006', 'demo.customer06', 'DEMO-HOME',   '2026-03-15T00:00:00', '2027-03-15T00:00:00', CONVERT(DECIMAL(18, 2), 2000000), 'hoatdong'),
            ('POL-DEMO-007', 'demo.customer01', 'DEMO-HEALTH', '2026-01-20T00:00:00', '2027-01-20T00:00:00', CONVERT(DECIMAL(18, 2), 2400000), 'hoatdong'),
            ('POL-DEMO-008', 'demo.customer02', 'DEMO-HEALTH', '2026-02-20T00:00:00', '2027-02-20T00:00:00', CONVERT(DECIMAL(18, 2), 2500000), 'hoatdong'),
            ('POL-DEMO-009', 'demo.customer03', 'DEMO-HEALTH', '2026-03-20T00:00:00', '2027-03-20T00:00:00', CONVERT(DECIMAL(18, 2), 2600000), 'hoatdong'),
            ('POL-DEMO-010', 'demo.customer04', 'DEMO-TRAVEL', '2026-01-25T00:00:00', '2026-07-25T00:00:00', CONVERT(DECIMAL(18, 2),  400000), 'hethan'),
            ('POL-DEMO-011', 'demo.customer05', 'DEMO-TRAVEL', '2026-02-25T00:00:00', '2026-08-25T00:00:00', CONVERT(DECIMAL(18, 2),  450000), 'hethan'),
            ('POL-DEMO-012', 'demo.customer06', 'DEMO-TRAVEL', '2026-03-25T00:00:00', '2026-09-25T00:00:00', CONVERT(DECIMAL(18, 2),  500000), 'hethan'),
            ('POL-DEMO-013', 'demo.customer01', 'DEMO-LIFE',   '2026-04-01T00:00:00', '2027-04-01T00:00:00', CONVERT(DECIMAL(18, 2), 3600000), 'hoatdong'),
            ('POL-DEMO-014', 'demo.customer03', 'DEMO-LIFE',   '2026-04-15T00:00:00', '2027-04-15T00:00:00', CONVERT(DECIMAL(18, 2), 3800000), 'hoatdong'),
            ('POL-DEMO-015', 'demo.customer06', 'DEMO-LIFE',   '2026-05-01T00:00:00', '2027-05-01T00:00:00', CONVERT(DECIMAL(18, 2), 4000000), 'hoatdong')
        ) AS v (PolicyCode, Username, PolicyTypeCode, StartsAt, EndsAt, Amount, Status)
    )
    INSERT INTO dbo.policies
        (mahopdong, makhachhang, maloaibaohiem, ngaybatdau, ngayketthuc, tongtien, trangthai)
    SELECT
        s.PolicyCode,
        u.id,
        pt.id,
        CONVERT(DATETIME2(0), s.StartsAt, 126),
        CONVERT(DATETIME2(0), s.EndsAt, 126),
        s.Amount,
        s.Status
    FROM SeedPolicies AS s
    INNER JOIN dbo.users AS u
        ON u.tennguoidung = s.Username
    INNER JOIN dbo.policy_types AS pt
        ON pt.ma = s.PolicyTypeCode
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.policies AS p
        WHERE p.mahopdong = s.PolicyCode
    );

    -- 15 hóa đơn, một hóa đơn cho mỗi hợp đồng mẫu.
    ;WITH SeedInvoices (InvoiceCode, PolicyCode, Amount, DueAt, Status, CreatedAt) AS
    (
        SELECT *
        FROM (VALUES
            ('INV-DEMO-001', 'POL-DEMO-001', CONVERT(DECIMAL(18, 2),  1200000), '2026-12-10T00:00:00', 'dathanhtoan', '2026-01-10T09:00:00'),
            ('INV-DEMO-002', 'POL-DEMO-002', CONVERT(DECIMAL(18, 2),  1250000), '2026-12-12T00:00:00', 'dathanhtoan', '2026-02-05T09:00:00'),
            ('INV-DEMO-003', 'POL-DEMO-003', CONVERT(DECIMAL(18, 2),  1300000), '2026-12-14T00:00:00', 'dathanhtoan', '2026-03-01T09:00:00'),
            ('INV-DEMO-004', 'POL-DEMO-004', CONVERT(DECIMAL(18, 2),  1800000), '2026-12-16T00:00:00', 'dathanhtoan', '2026-01-15T09:00:00'),
            ('INV-DEMO-005', 'POL-DEMO-005', CONVERT(DECIMAL(18, 2),  1900000), '2026-12-18T00:00:00', 'dathanhtoan', '2026-02-15T09:00:00'),
            ('INV-DEMO-006', 'POL-DEMO-006', CONVERT(DECIMAL(18, 2),  2000000), '2026-12-20T00:00:00', 'dathanhtoan', '2026-03-15T09:00:00'),
            ('INV-DEMO-007', 'POL-DEMO-007', CONVERT(DECIMAL(18, 2),  2400000), '2026-12-22T00:00:00', 'dathanhtoan', '2026-01-20T09:00:00'),
            ('INV-DEMO-008', 'POL-DEMO-008', CONVERT(DECIMAL(18, 2),  2500000), '2026-12-24T00:00:00', 'dathanhtoan', '2026-02-20T09:00:00'),
            ('INV-DEMO-009', 'POL-DEMO-009', CONVERT(DECIMAL(18, 2),  2600000), '2026-12-26T00:00:00', 'dathanhtoan', '2026-03-20T09:00:00'),
            ('INV-DEMO-010', 'POL-DEMO-010', CONVERT(DECIMAL(18, 2),   400000), '2026-07-25T00:00:00', 'dathanhtoan', '2026-01-25T09:00:00'),
            ('INV-DEMO-011', 'POL-DEMO-011', CONVERT(DECIMAL(18, 2),   450000), '2026-08-25T00:00:00', 'dathanhtoan', '2026-02-25T09:00:00'),
            ('INV-DEMO-012', 'POL-DEMO-012', CONVERT(DECIMAL(18, 2),   500000), '2026-09-25T00:00:00', 'dathanhtoan', '2026-03-25T09:00:00'),
            ('INV-DEMO-013', 'POL-DEMO-013', CONVERT(DECIMAL(18, 2),  3600000), '2026-12-27T00:00:00', 'dathanhtoan', '2026-04-01T09:00:00'),
            ('INV-DEMO-014', 'POL-DEMO-014', CONVERT(DECIMAL(18, 2),  3800000), '2026-12-28T00:00:00', 'dathanhtoan', '2026-04-15T09:00:00'),
            ('INV-DEMO-015', 'POL-DEMO-015', CONVERT(DECIMAL(18, 2),  4000000), '2026-12-29T00:00:00', 'dathanhtoan', '2026-05-01T09:00:00')
        ) AS v (InvoiceCode, PolicyCode, Amount, DueAt, Status, CreatedAt)
    )
    INSERT INTO dbo.invoices
        (mahoadon, mahopdong, sotien, hanthanhtoan, trangthai, taoluc)
    SELECT
        s.InvoiceCode,
        p.id,
        s.Amount,
        CONVERT(DATETIME2(0), s.DueAt, 126),
        s.Status,
        CONVERT(DATETIME2(0), s.CreatedAt, 126)
    FROM SeedInvoices AS s
    INNER JOIN dbo.policies AS p
        ON p.mahopdong = s.PolicyCode
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.invoices AS i
        WHERE i.mahoadon = s.InvoiceCode
    );

    -- 15 giao dịch thành công, dùng đủ các phương thức minh họa trong schema.
    ;WITH SeedPayments (InvoiceCode, Method, TransactionCode, Amount, PaidAt) AS
    (
        SELECT *
        FROM (VALUES
            ('INV-DEMO-001', 'chuyenkhoan', 'TXN-DEMO-001', CONVERT(DECIMAL(18, 2),  1200000), '2026-01-11T10:00:00'),
            ('INV-DEMO-002', 'vnpay',       'TXN-DEMO-002', CONVERT(DECIMAL(18, 2),  1250000), '2026-02-06T10:00:00'),
            ('INV-DEMO-003', 'thetindung',  'TXN-DEMO-003', CONVERT(DECIMAL(18, 2),  1300000), '2026-03-02T10:00:00'),
            ('INV-DEMO-004', 'tienmat',     'TXN-DEMO-004', CONVERT(DECIMAL(18, 2),  1800000), '2026-01-16T10:00:00'),
            ('INV-DEMO-005', 'chuyenkhoan', 'TXN-DEMO-005', CONVERT(DECIMAL(18, 2),  1900000), '2026-02-16T10:00:00'),
            ('INV-DEMO-006', 'vnpay',       'TXN-DEMO-006', CONVERT(DECIMAL(18, 2),  2000000), '2026-03-16T10:00:00'),
            ('INV-DEMO-007', 'thetindung',  'TXN-DEMO-007', CONVERT(DECIMAL(18, 2),  2400000), '2026-01-21T10:00:00'),
            ('INV-DEMO-008', 'tienmat',     'TXN-DEMO-008', CONVERT(DECIMAL(18, 2),  2500000), '2026-02-21T10:00:00'),
            ('INV-DEMO-009', 'chuyenkhoan', 'TXN-DEMO-009', CONVERT(DECIMAL(18, 2),  2600000), '2026-03-21T10:00:00'),
            ('INV-DEMO-010', 'vnpay',       'TXN-DEMO-010', CONVERT(DECIMAL(18, 2),   400000), '2026-02-01T10:00:00'),
            ('INV-DEMO-011', 'thetindung',  'TXN-DEMO-011', CONVERT(DECIMAL(18, 2),   450000), '2026-03-01T10:00:00'),
            ('INV-DEMO-012', 'tienmat',     'TXN-DEMO-012', CONVERT(DECIMAL(18, 2),   500000), '2026-04-01T10:00:00'),
            ('INV-DEMO-013', 'chuyenkhoan', 'TXN-DEMO-013', CONVERT(DECIMAL(18, 2),  3600000), '2026-04-02T10:00:00'),
            ('INV-DEMO-014', 'vnpay',       'TXN-DEMO-014', CONVERT(DECIMAL(18, 2),  3800000), '2026-04-16T10:00:00'),
            ('INV-DEMO-015', 'thetindung',  'TXN-DEMO-015', CONVERT(DECIMAL(18, 2),  4000000), '2026-05-02T10:00:00')
        ) AS v (InvoiceCode, Method, TransactionCode, Amount, PaidAt)
    )
    INSERT INTO dbo.payments
        (mahoadon, pttt, magiaodich, sotiendatra, ngaythanhtoan, trangthai)
    SELECT
        i.id,
        s.Method,
        s.TransactionCode,
        s.Amount,
        CONVERT(DATETIME2(0), s.PaidAt, 126),
        'thanhcong'
    FROM SeedPayments AS s
    INNER JOIN dbo.invoices AS i
        ON i.mahoadon = s.InvoiceCode
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.payments AS p
        WHERE p.mahoadon = i.id
    );

    -- 15 hồ sơ bồi thường: mỗi khách đứng tên hợp đồng tương ứng; tiền đề xuất
    -- thấp hơn quyền lợi tối đa của gói. Trạng thái mô phỏng đủ các bước xử lý.
    ;WITH SeedClaims (ClaimCode, PolicyCode, Username, AgentUsername, OccurredAt, RequestedAmount, ActualAmount, Status, RejectionReason, CreatedAt) AS
    (
        SELECT *
        FROM (VALUES
            ('CLM-DEMO-001', 'POL-DEMO-001', 'demo.customer01', 'demo.agent01', '2026-02-10T08:00:00', CONVERT(DECIMAL(18, 2),  5000000), CONVERT(DECIMAL(18, 2),  4500000), 'dagiaiquyet', CAST(NULL AS NVARCHAR(255)), '2026-02-11T09:00:00'),
            ('CLM-DEMO-002', 'POL-DEMO-002', 'demo.customer02', 'demo.agent02', '2026-03-10T08:00:00', CONVERT(DECIMAL(18, 2),  8000000), CONVERT(DECIMAL(18, 2),  7500000), 'dagiaiquyet', CAST(NULL AS NVARCHAR(255)), '2026-03-11T09:00:00'),
            ('CLM-DEMO-003', 'POL-DEMO-003', 'demo.customer03', 'demo.agent03', '2026-04-10T08:00:00', CONVERT(DECIMAL(18, 2),  6000000), CAST(NULL AS DECIMAL(18, 2)), 'danop', CAST(NULL AS NVARCHAR(255)), '2026-04-11T09:00:00'),
            ('CLM-DEMO-004', 'POL-DEMO-004', 'demo.customer04', 'demo.agent01', '2026-02-15T08:00:00', CONVERT(DECIMAL(18, 2), 12000000), CONVERT(DECIMAL(18, 2), 10000000), 'dagiaiquyet', CAST(NULL AS NVARCHAR(255)), '2026-02-16T09:00:00'),
            ('CLM-DEMO-005', 'POL-DEMO-005', 'demo.customer05', 'demo.agent02', '2026-03-15T08:00:00', CONVERT(DECIMAL(18, 2), 15000000), CAST(NULL AS DECIMAL(18, 2)), 'choxemxet', CAST(NULL AS NVARCHAR(255)), '2026-03-16T09:00:00'),
            ('CLM-DEMO-006', 'POL-DEMO-006', 'demo.customer06', 'demo.agent03', '2026-04-15T08:00:00', CONVERT(DECIMAL(18, 2), 18000000), CAST(NULL AS DECIMAL(18, 2)), 'danop', CAST(NULL AS NVARCHAR(255)), '2026-04-16T09:00:00'),
            ('CLM-DEMO-007', 'POL-DEMO-007', 'demo.customer01', 'demo.agent02', '2026-03-20T08:00:00', CONVERT(DECIMAL(18, 2), 20000000), CONVERT(DECIMAL(18, 2), 18000000), 'dagiaiquyet', CAST(NULL AS NVARCHAR(255)), '2026-03-21T09:00:00'),
            ('CLM-DEMO-008', 'POL-DEMO-008', 'demo.customer02', 'demo.agent03', '2026-04-20T08:00:00', CONVERT(DECIMAL(18, 2), 25000000), CONVERT(DECIMAL(18, 2), 20000000), 'daduyet', CAST(NULL AS NVARCHAR(255)), '2026-04-21T09:00:00'),
            ('CLM-DEMO-009', 'POL-DEMO-009', 'demo.customer03', 'demo.agent01', '2026-05-20T08:00:00', CONVERT(DECIMAL(18, 2), 30000000), CAST(NULL AS DECIMAL(18, 2)), 'choxemxet', CAST(NULL AS NVARCHAR(255)), '2026-05-21T09:00:00'),
            ('CLM-DEMO-010', 'POL-DEMO-010', 'demo.customer04', 'demo.agent02', '2026-03-01T08:00:00', CONVERT(DECIMAL(18, 2),  5000000), CONVERT(DECIMAL(18, 2),  4000000), 'dagiaiquyet', CAST(NULL AS NVARCHAR(255)), '2026-03-02T09:00:00'),
            ('CLM-DEMO-011', 'POL-DEMO-011', 'demo.customer05', 'demo.agent03', '2026-04-01T08:00:00', CONVERT(DECIMAL(18, 2),  6000000), CAST(NULL AS DECIMAL(18, 2)), 'tuchoi', N'Chứng từ mẫu chưa đáp ứng điều kiện hợp đồng.', '2026-04-02T09:00:00'),
            ('CLM-DEMO-012', 'POL-DEMO-012', 'demo.customer06', 'demo.agent01', '2026-05-01T08:00:00', CONVERT(DECIMAL(18, 2),  7000000), CAST(NULL AS DECIMAL(18, 2)), 'danop', CAST(NULL AS NVARCHAR(255)), '2026-05-02T09:00:00'),
            ('CLM-DEMO-013', 'POL-DEMO-013', 'demo.customer01', 'demo.agent03', '2026-05-01T08:00:00', CONVERT(DECIMAL(18, 2), 40000000), CONVERT(DECIMAL(18, 2), 35000000), 'dagiaiquyet', CAST(NULL AS NVARCHAR(255)), '2026-05-02T09:00:00'),
            ('CLM-DEMO-014', 'POL-DEMO-014', 'demo.customer03', 'demo.agent02', '2026-05-15T08:00:00', CONVERT(DECIMAL(18, 2), 45000000), CAST(NULL AS DECIMAL(18, 2)), 'choxemxet', CAST(NULL AS NVARCHAR(255)), '2026-05-16T09:00:00'),
            ('CLM-DEMO-015', 'POL-DEMO-015', 'demo.customer06', 'demo.agent01', '2026-06-01T08:00:00', CONVERT(DECIMAL(18, 2), 50000000), CAST(NULL AS DECIMAL(18, 2)), 'danop', CAST(NULL AS NVARCHAR(255)), '2026-06-02T09:00:00')
        ) AS v (ClaimCode, PolicyCode, Username, AgentUsername, OccurredAt, RequestedAmount, ActualAmount, Status, RejectionReason, CreatedAt)
    )
    INSERT INTO dbo.claims
        (maboithuong, mahopdong, makhachhang, manvphutrach, ngayxayra,
         dexuatboithuong, boithuongthucte, trangthai, lydotuchoi, taoluc)
    SELECT
        s.ClaimCode,
        p.id,
        customer.id,
        agent.id,
        CONVERT(DATETIME2(0), s.OccurredAt, 126),
        s.RequestedAmount,
        s.ActualAmount,
        s.Status,
        s.RejectionReason,
        CONVERT(DATETIME2(0), s.CreatedAt, 126)
    FROM SeedClaims AS s
    INNER JOIN dbo.policies AS p
        ON p.mahopdong = s.PolicyCode
    INNER JOIN dbo.users AS customer
        ON customer.tennguoidung = s.Username
       AND p.makhachhang = customer.id
    INNER JOIN dbo.users AS agent
        ON agent.tennguoidung = s.AgentUsername
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.claims AS c
        WHERE c.maboithuong = s.ClaimCode
    );

    -- 15 metadata bản đính kèm; file minh họa không được tạo trên ổ đĩa.
    ;WITH SeedAttachments (ClaimCode, OriginalName, StoredName, StoragePath, ContentType, FileSize, UploadedAt) AS
    (
        SELECT *
        FROM (VALUES
            ('CLM-DEMO-001', N'anh_hien_truong_001.jpg', 'demo_001_01.jpg', N'claims/demo/CLM-DEMO-001/anh_01.jpg', 'image/jpeg',          CONVERT(BIGINT,  845120), '2026-02-11T09:15:00'),
            ('CLM-DEMO-002', N'hoa_don_sua_xe_002.pdf',  'demo_002_01.pdf', N'claims/demo/CLM-DEMO-002/hoa_don.pdf', 'application/pdf',     CONVERT(BIGINT,  210400), '2026-03-11T09:15:00'),
            ('CLM-DEMO-003', N'giay_to_xe_003.jpg',      'demo_003_01.jpg', N'claims/demo/CLM-DEMO-003/giay_to.jpg', 'image/jpeg',          CONVERT(BIGINT,  632000), '2026-04-11T09:15:00'),
            ('CLM-DEMO-004', N'anh_tai_san_004.jpg',     'demo_004_01.jpg', N'claims/demo/CLM-DEMO-004/anh_01.jpg', 'image/jpeg',          CONVERT(BIGINT,  925600), '2026-02-16T09:15:00'),
            ('CLM-DEMO-005', N'bien_ban_005.pdf',        'demo_005_01.pdf', N'claims/demo/CLM-DEMO-005/bien_ban.pdf', 'application/pdf',    CONVERT(BIGINT,  195200), '2026-03-16T09:15:00'),
            ('CLM-DEMO-006', N'hoa_don_006.pdf',         'demo_006_01.pdf', N'claims/demo/CLM-DEMO-006/hoa_don.pdf', 'application/pdf',     CONVERT(BIGINT,  247500), '2026-04-16T09:15:00'),
            ('CLM-DEMO-007', N'ket_qua_kham_007.pdf',    'demo_007_01.pdf', N'claims/demo/CLM-DEMO-007/ket_qua.pdf', 'application/pdf',    CONVERT(BIGINT,  348700), '2026-03-21T09:15:00'),
            ('CLM-DEMO-008', N'hoa_don_dieu_tri_008.pdf','demo_008_01.pdf', N'claims/demo/CLM-DEMO-008/hoa_don.pdf', 'application/pdf',     CONVERT(BIGINT,  285000), '2026-04-21T09:15:00'),
            ('CLM-DEMO-009', N'giay_ra_vien_009.pdf',    'demo_009_01.pdf', N'claims/demo/CLM-DEMO-009/ra_vien.pdf', 'application/pdf',     CONVERT(BIGINT,  194000), '2026-05-21T09:15:00'),
            ('CLM-DEMO-010', N'xac_nhan_chuyen_di_010.pdf','demo_010_01.pdf',N'claims/demo/CLM-DEMO-010/xac_nhan.pdf','application/pdf',     CONVERT(BIGINT,  136500), '2026-03-02T09:15:00'),
            ('CLM-DEMO-011', N'hoa_don_y_te_011.pdf',    'demo_011_01.pdf', N'claims/demo/CLM-DEMO-011/hoa_don.pdf', 'application/pdf',     CONVERT(BIGINT,  182300), '2026-04-02T09:15:00'),
            ('CLM-DEMO-012', N'thu_thap_chung_tu_012.jpg','demo_012_01.jpg',N'claims/demo/CLM-DEMO-012/chung_tu.jpg', 'image/jpeg',          CONVERT(BIGINT,  721500), '2026-05-02T09:15:00'),
            ('CLM-DEMO-013', N'giay_chung_nhan_013.pdf','demo_013_01.pdf', N'claims/demo/CLM-DEMO-013/giay_cn.pdf', 'application/pdf',    CONVERT(BIGINT,  158900), '2026-05-02T09:15:00'),
            ('CLM-DEMO-014', N'hoa_don_kiem_tra_014.pdf','demo_014_01.pdf',N'claims/demo/CLM-DEMO-014/hoa_don.pdf','application/pdf',      CONVERT(BIGINT,  243100), '2026-05-16T09:15:00'),
            ('CLM-DEMO-015', N'anh_hien_truong_015.jpg', 'demo_015_01.jpg', N'claims/demo/CLM-DEMO-015/anh_01.jpg', 'image/jpeg',          CONVERT(BIGINT,  886400), '2026-06-02T09:15:00')
        ) AS v (ClaimCode, OriginalName, StoredName, StoragePath, ContentType, FileSize, UploadedAt)
    )
    INSERT INTO dbo.claim_attachments
        (maboithuong, tenfilegoc, tenfileluu, duongdan, loai, kichthuocfile, tailenluc)
    SELECT
        c.id,
        s.OriginalName,
        s.StoredName,
        s.StoragePath,
        s.ContentType,
        s.FileSize,
        CONVERT(DATETIME2(0), s.UploadedAt, 126)
    FROM SeedAttachments AS s
    INNER JOIN dbo.claims AS c
        ON c.maboithuong = s.ClaimCode
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.claim_attachments AS ca
        WHERE ca.tenfileluu = s.StoredName
    );

    -- 10 sự kiện kiểm toán minh họa; ID bản ghi được tra từ khóa nghiệp vụ,
    -- không giả định rằng cột IDENTITY bắt đầu từ 1.
    ;WITH SeedAudit (TableName, NaturalKey, ActionName, ActorUsername, OccurredAt, OldValue, NewValue) AS
    (
        SELECT *
        FROM (VALUES
            ('users',       'demo.customer01',  'DEMO_CREATE', 'demo.admin',    '2026-01-03T08:00:00', CAST(NULL AS NVARCHAR(MAX)), N'{"role":"customer","active":true}'),
            ('users',       'demo.customer02',  'DEMO_CREATE', 'demo.admin',    '2026-01-03T08:05:00', CAST(NULL AS NVARCHAR(MAX)), N'{"role":"customer","active":true}'),
            ('policy_types','DEMO-CAR',         'DEMO_CREATE', 'demo.admin',    '2026-01-04T08:00:00', CAST(NULL AS NVARCHAR(MAX)), N'{"code":"DEMO-CAR","active":true}'),
            ('policy_types','DEMO-HEALTH',      'DEMO_CREATE', 'demo.admin',    '2026-01-04T08:05:00', CAST(NULL AS NVARCHAR(MAX)), N'{"code":"DEMO-HEALTH","active":true}'),
            ('policies',    'POL-DEMO-001',     'DEMO_CREATE', 'demo.agent01', '2026-01-10T09:00:00', CAST(NULL AS NVARCHAR(MAX)), N'{"status":"hoatdong"}'),
            ('policies',    'POL-DEMO-004',     'DEMO_CREATE', 'demo.agent02', '2026-01-15T09:00:00', CAST(NULL AS NVARCHAR(MAX)), N'{"status":"hoatdong"}'),
            ('claims',      'CLM-DEMO-001',     'DEMO_UPDATE', 'demo.agent01', '2026-02-20T09:00:00', N'{"status":"danop"}', N'{"status":"dagiaiquyet"}'),
            ('claims',      'CLM-DEMO-008',     'DEMO_UPDATE', 'demo.agent03', '2026-04-25T09:00:00', N'{"status":"choxemxet"}', N'{"status":"daduyet"}'),
            ('invoices',    'INV-DEMO-001',     'DEMO_UPDATE', 'demo.admin',    '2026-01-11T10:05:00', N'{"status":"chuathanhtoan"}', N'{"status":"dathanhtoan"}'),
            ('payments',    'INV-DEMO-001',     'DEMO_CREATE', 'demo.admin',    '2026-01-11T10:00:00', CAST(NULL AS NVARCHAR(MAX)), N'{"status":"thanhcong","method":"chuyenkhoan"}')
        ) AS v (TableName, NaturalKey, ActionName, ActorUsername, OccurredAt, OldValue, NewValue)
    ),
    SeedTargets (TableName, EntityId, NaturalKey) AS
    (
        SELECT 'users', u.id, u.tennguoidung
        FROM dbo.users AS u
        WHERE u.tennguoidung LIKE 'demo.%'

        UNION ALL

        SELECT 'policy_types', pt.id, pt.ma
        FROM dbo.policy_types AS pt
        WHERE pt.ma LIKE 'DEMO-%'

        UNION ALL

        SELECT 'policies', p.id, p.mahopdong
        FROM dbo.policies AS p
        WHERE p.mahopdong LIKE 'POL-DEMO-%'

        UNION ALL

        SELECT 'claims', c.id, c.maboithuong
        FROM dbo.claims AS c
        WHERE c.maboithuong LIKE 'CLM-DEMO-%'

        UNION ALL

        SELECT 'invoices', i.id, i.mahoadon
        FROM dbo.invoices AS i
        WHERE i.mahoadon LIKE 'INV-DEMO-%'

        UNION ALL

        SELECT 'payments', payment.id, i.mahoadon
        FROM dbo.payments AS payment
        INNER JOIN dbo.invoices AS i
            ON i.id = payment.mahoadon
        WHERE i.mahoadon LIKE 'INV-DEMO-%'
    )
    INSERT INTO dbo.audit_logs
        (tenbang, makhoachinh, hanhdong, manguoithuchien, giatricu, giatrimoi, thoigian)
    SELECT
        s.TableName,
        target.EntityId,
        s.ActionName,
        actor.id,
        s.OldValue,
        s.NewValue,
        CONVERT(DATETIME2(0), s.OccurredAt, 126)
    FROM SeedAudit AS s
    INNER JOIN SeedTargets AS target
        ON target.TableName = s.TableName
       AND target.NaturalKey = s.NaturalKey
    INNER JOIN dbo.users AS actor
        ON actor.tennguoidung = s.ActorUsername
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.audit_logs AS log
        WHERE log.tenbang = s.TableName
          AND log.makhoachinh = target.EntityId
          AND log.hanhdong = s.ActionName
          AND log.manguoithuchien = actor.id
          AND log.thoigian = CONVERT(DATETIME2(0), s.OccurredAt, 126)
    );

    COMMIT TRANSACTION;

    -- Hiển thị số bản ghi mẫu để xác nhận kết quả; tổng là 100 trên database trống.
    SELECT [TableName], [SampleRows]
    FROM
    (
        SELECT 1 AS [SortOrder], N'users' AS [TableName], COUNT_BIG(*) AS [SampleRows]
        FROM dbo.users WHERE tennguoidung LIKE 'demo.%'

        UNION ALL
        SELECT 2, N'policy_types', COUNT_BIG(*)
        FROM dbo.policy_types WHERE ma LIKE 'DEMO-%'

        UNION ALL
        SELECT 3, N'policies', COUNT_BIG(*)
        FROM dbo.policies WHERE mahopdong LIKE 'POL-DEMO-%'

        UNION ALL
        SELECT 4, N'invoices', COUNT_BIG(*)
        FROM dbo.invoices WHERE mahoadon LIKE 'INV-DEMO-%'

        UNION ALL
        SELECT 5, N'payments', COUNT_BIG(*)
        FROM dbo.payments AS payment
        INNER JOIN dbo.invoices AS invoice ON invoice.id = payment.mahoadon
        WHERE invoice.mahoadon LIKE 'INV-DEMO-%'

        UNION ALL
        SELECT 6, N'claims', COUNT_BIG(*)
        FROM dbo.claims WHERE maboithuong LIKE 'CLM-DEMO-%'

        UNION ALL
        SELECT 7, N'claim_attachments', COUNT_BIG(*)
        FROM dbo.claim_attachments WHERE duongdan LIKE N'claims/demo/CLM-DEMO-%'

        UNION ALL
        SELECT 8, N'audit_logs', COUNT_BIG(*)
        FROM dbo.audit_logs WHERE hanhdong LIKE 'DEMO[_]%'

        UNION ALL
        SELECT 9, N'TOTAL', SUM(rows_per_table.SampleRows)
        FROM
        (
            SELECT COUNT_BIG(*) AS SampleRows FROM dbo.users WHERE tennguoidung LIKE 'demo.%'
            UNION ALL SELECT COUNT_BIG(*) FROM dbo.policy_types WHERE ma LIKE 'DEMO-%'
            UNION ALL SELECT COUNT_BIG(*) FROM dbo.policies WHERE mahopdong LIKE 'POL-DEMO-%'
            UNION ALL SELECT COUNT_BIG(*) FROM dbo.invoices WHERE mahoadon LIKE 'INV-DEMO-%'
            UNION ALL SELECT COUNT_BIG(*)
                FROM dbo.payments AS payment
                INNER JOIN dbo.invoices AS invoice ON invoice.id = payment.mahoadon
                WHERE invoice.mahoadon LIKE 'INV-DEMO-%'
            UNION ALL SELECT COUNT_BIG(*) FROM dbo.claims WHERE maboithuong LIKE 'CLM-DEMO-%'
            UNION ALL SELECT COUNT_BIG(*) FROM dbo.claim_attachments WHERE duongdan LIKE N'claims/demo/CLM-DEMO-%'
            UNION ALL SELECT COUNT_BIG(*) FROM dbo.audit_logs WHERE hanhdong LIKE 'DEMO[_]%'
        ) AS rows_per_table
    ) AS seed_summary
    ORDER BY [SortOrder];
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
