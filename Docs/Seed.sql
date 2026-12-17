USE QLBH_API;


GO
INSERT  INTO dbo.policy_types (
    ma,
    ten,
    mota,
    phicoban,
    boithuongtoida,
    thoihan,
    trangthaihoatdong
)
VALUES                        ('CAR-BASIC', N'Bảo hiểm xe cơ giới cơ bản', N'Bảo vệ trách nhiệm dân sự và thiệt hại cơ bản cho xe.', 1200000, 100000000, 12, 1),
                              ('CAR-VIP', N'Bảo hiểm vật chất xe toàn diện', N'Bảo vệ toàn diện thân vỏ, thủy kích và mất cắp xe.', 4500000, 500000000, 12, 1),
                              ('HOME-BASIC', N'Bảo hiểm nhà ở an tâm', N'Bảo vệ cháy nổ và rủi ro cơ bản cho căn hộ, nhà ở.', 1800000, 200000000, 12, 1),
                              ('HOME-PLUS', N'Bảo hiểm nhà và tài sản nâng cao', N'Bảo vệ nhà ở kèm tài sản nội thất bên trong.', 3200000, 400000000, 12, 1),
                              ('HEALTH-BASIC', N'Bảo hiểm sức khỏe cơ bản', N'Chi trả viện phí nội trú và phẫu thuật cơ bản.', 1500000, 80000000, 12, 1),
                              ('HEALTH-PLUS', N'Bảo hiểm sức khỏe mở rộng', N'Bảo hiểm nội trú, ngoại trú và nha khoa toàn diện.', 2800000, 200000000, 12, 1),
                              ('TRAVEL-DOM', N'Bảo hiểm du lịch trong nước', N'Bảo vệ tai nạn, hủy chuyến cho chuyến đi nội địa.', 250000, 30000000, 3, 1),
                              ('TRAVEL-INTL', N'Bảo hiểm du lịch quốc tế', N'Hỗ trợ y tế, thất lạc hành lý và hủy chuyến toàn cầu.', 650000, 150000000, 6, 1),
                              ('LIFE-FAMILY', N'Bảo hiểm nhân thọ gia đình', N'Bảo vệ tài chính dài hạn trước rủi ro nghiêm trọng.', 5000000, 600000000, 24, 1),
                              ('ACCIDENT-OLD', N'Bảo hiểm tai nạn (gói cũ)', N'Gói bảo hiểm tai nạn cá nhân đã ngừng mở bán mới.', 500000, 40000000, 12, 0);