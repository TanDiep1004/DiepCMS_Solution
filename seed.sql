USE DiepCMS_DB;

IF NOT EXISTS (SELECT 1 FROM Categories WHERE Id = 3001)
BEGIN
    SET IDENTITY_INSERT Categories ON;
    INSERT INTO Categories (Id, Name, Description) VALUES (3001, N'Tin tức 2026', N'Các tin tức nóng hổi về kính mắt năm 2026');
    SET IDENTITY_INSERT Categories OFF;
END

INSERT INTO Posts (Title, Content, ImageUrl, CreatedDate, CategoryId)
VALUES 
(N'Xu hướng kính mắt năm 2026: Kính râm to bản lên ngôi', N'Trong năm 2026, xu hướng thời trang mắt kính đang có sự chuyển dịch mạnh mẽ. Kính râm to bản (Oversized Sunglasses) với thiết kế hình học góc cạnh đang là sự lựa chọn hàng đầu của giới trẻ...', N'https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=800&q=80', GETDATE(), 3001),
(N'Công nghệ tròng kính đổi màu siêu tốc', N'Công nghệ tròng kính đổi màu mới ra mắt năm 2026 đã mang lại tốc độ đổi màu cực nhanh từ trong nhà ra ngoài nắng. Mắt kính không chỉ bảo vệ mắt khỏi tia UV mà còn chống lóa cực tốt...', N'https://images.unsplash.com/photo-1589828138766-0775d794cbdb?auto=format&fit=crop&w=800&q=80', GETDATE(), 3001),
(N'Bí quyết chọn gọng kính hợp khuôn mặt', N'Việc chọn gọng kính sao cho tôn lên đường nét khuôn mặt là vô cùng quan trọng. Với những khuôn mặt tròn, gọng kính vuông hoặc chữ nhật sẽ giúp tạo điểm nhấn. Năm 2026 chứng kiến sự lên ngôi của chất liệu siêu nhẹ...', N'https://images.unsplash.com/photo-1574258495973-f010dfbb5371?auto=format&fit=crop&w=800&q=80', GETDATE(), 3001);
