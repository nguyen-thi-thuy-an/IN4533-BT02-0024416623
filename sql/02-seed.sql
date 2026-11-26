INSERT INTO members (full_name, email) VALUES
('Nguyễn Văn An', 'an.nv@example.com'),
('Trần Thị Bình', 'binh.tt@example.com'),
('Lê Hoàng Cường', 'cuong.lh@example.com'),
('Phạm Minh Dung', 'dung.pm@example.com'),
('Hoàng Thu Hà', 'ha.ht@example.com');

INSERT INTO courses (title, capacity) VALUES
('Lập trình Back End với ASP.NET Core', 30),
('Cơ sở dữ liệu PostgreSQL Thực chiến', 25),
('Thiết kế RESTful API Chuẩn Công nghiệp', 20),
('Docker và Triển khai Ứng dụng', 15);

INSERT INTO registrations (member_id, course_id, status) VALUES
(1, 1, 'confirmed'),
(2, 1, 'confirmed'),
(3, 1, 'pending'),
(1, 2, 'confirmed'),
(4, 2, 'cancelled'),
(2, 3, 'pending');