# Nhật ký sử dụng AI

| Ngày | Đã hỏi AI gì | AI gợi ý gì | Đã kiểm tra và sửa gì |
|---|---|---|---|
| 09/12/2026 | Dọn repo, tạo enum, exception, entity Person/Parent/ChildProfile, GradeRules, KindergartenClass và test | AI sinh code theo đúng spec TASKS.md: enum có extension ToVietnamese, DomainException kế thừa Exception có RuleCode, entity có validate đầu vào, quan hệ hai chiều Parent–Child, KindergartenClass kiểm tra BR01-BR03 khi Enroll | Đã chạy dotnet build (0 warning) và dotnet test (30 test passed). Kiểm tra logic biên tuổi, sĩ số, dị ứng case-insensitive, thứ tự con theo ngày sinh đều đúng spec |
