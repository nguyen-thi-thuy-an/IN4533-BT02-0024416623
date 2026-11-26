using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Đọc chuỗi kết nối từ biến môi trường hoặc appsettings.json (tránh hardcode mật khẩu lên GitHub)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("EDUHU_DB_CONN")
    ?? "Host=localhost;Port=5432;Database=eduhub;Username=postgres;Password=your_password";

// 1. GET: Xem danh sách đăng ký của một khoá học
app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId) =>
{
    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();

    // Kiểm tra khoá học có tồn tại không
    await using (var checkCmd = new NpgsqlCommand("SELECT 1 FROM courses WHERE id = @courseId", conn))
    {
        checkCmd.Parameters.AddWithValue("courseId", courseId);
        var exists = await checkCmd.ExecuteScalarAsync();
        if (exists is null)
            return Results.Problem(
                title: "Course Not Found",
                detail: $"Không tìm thấy khoá học có ID {courseId}.",
                statusCode: StatusCodes.Status404NotFound);
    }

    const string sql = """
        SELECT r.id, r.member_id, m.full_name, r.course_id, r.status, r.created_at
        FROM registrations r
        JOIN members m ON r.member_id = m.id
        WHERE r.course_id = @courseId
        ORDER BY r.id;
        """;

    await using var cmd = new NpgsqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    var results = new List<object>();
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        results.Add(new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            memberName = reader.GetString(2),
            courseId = reader.GetInt32(3),
            status = reader.GetString(4),
            createdAt = reader.GetDateTime(5)
        });
    }

    return Results.Ok(results);
});

// 2. POST: Tạo phiếu đăng ký mới
app.MapPost("/api/v1/courses/{courseId:int}/registrations", async (int courseId, CreateRegistrationRequest req) =>
{
    if (req.MemberId <= 0)
    {
        return Results.Problem(
            title: "Invalid Request",
            detail: "memberId phải là số nguyên dương.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    await using var conn = new NpgsqlConnection(connectionString);
    await conn.OpenAsync();

    const string insertSql = """
        INSERT INTO registrations (member_id, course_id, status)
        VALUES (@memberId, @courseId, 'pending')
        RETURNING id, member_id, course_id, status;
        """;

    try
    {
        await using var cmd = new NpgsqlCommand(insertSql, conn);
        cmd.Parameters.AddWithValue("memberId", req.MemberId);
        cmd.Parameters.AddWithValue("courseId", courseId);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        var created = new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            courseId = reader.GetInt32(2),
            status = reader.GetString(3)
        };

        return Results.Created($"/api/v1/registrations/{created.id}", created);
    }
    catch (PostgresException ex) when (ex.SqlState == "23505") // Lỗi vi phạm ràng buộc UNIQUE
    {
        return Results.Problem(
            type: "https://api.eduhub.example.com/errors/duplicate-registration",
            title: "Duplicate Registration",
            detail: $"Thành viên có ID {req.MemberId} đã đăng ký khoá học có ID {courseId} trước đó.",
            statusCode: StatusCodes.Status409Conflict);
    }
    catch (PostgresException ex) when (ex.SqlState == "23503") // Lỗi khoá ngoại (không tồn tại member hoặc course)
    {
        return Results.Problem(
            title: "Resource Not Found",
            detail: "Thành viên hoặc khoá học không tồn tại trong hệ thống.",
            statusCode: StatusCodes.Status404NotFound);
    }
});

app.Run("http://localhost:5000");

record CreateRegistrationRequest(int MemberId);