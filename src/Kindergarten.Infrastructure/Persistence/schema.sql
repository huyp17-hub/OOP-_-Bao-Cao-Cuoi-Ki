-- Cấu trúc database của hệ thống quản lý nhà trẻ/mẫu giáo (SQLite)

CREATE TABLE IF NOT EXISTS Parents (
    Id       TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    Phone    TEXT NOT NULL,
    Address  TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Teachers (
    Id            TEXT PRIMARY KEY,
    FullName      TEXT NOT NULL,
    Qualification TEXT NOT NULL,
    PhoneNumber   TEXT NOT NULL
);

-- TeacherId rỗng nghĩa là lớp chưa phân công giáo viên trong danh sách
CREATE TABLE IF NOT EXISTS Classes (
    Id          TEXT PRIMARY KEY,
    Name        TEXT NOT NULL,
    Grade       TEXT NOT NULL CHECK (Grade IN ('NhaTre', 'Mam', 'Choi', 'La')),
    TeacherName TEXT NOT NULL,
    TeacherId   TEXT REFERENCES Teachers (Id)
);

-- ClassId rỗng nghĩa là trẻ chưa được xếp lớp
CREATE TABLE IF NOT EXISTS Children (
    Id                  TEXT PRIMARY KEY,
    FullName            TEXT NOT NULL,
    DateOfBirth         TEXT NOT NULL,
    Gender              TEXT NOT NULL CHECK (Gender IN ('Male', 'Female')),
    IsPolicyBeneficiary INTEGER NOT NULL CHECK (IsPolicyBeneficiary IN (0, 1)),
    ParentId            TEXT NOT NULL REFERENCES Parents (Id),
    ClassId             TEXT REFERENCES Classes (Id)
);

CREATE TABLE IF NOT EXISTS ChildAllergies (
    ChildId  TEXT NOT NULL REFERENCES Children (Id),
    Allergen TEXT NOT NULL,
    PRIMARY KEY (ChildId, Allergen)
);

-- Mỗi trẻ mỗi ngày chỉ có một phiếu
CREATE TABLE IF NOT EXISTS HealthChecks (
    ChildId     TEXT NOT NULL REFERENCES Children (Id),
    Date        TEXT NOT NULL,
    Temperature REAL NOT NULL CHECK (Temperature BETWEEN 34 AND 43),
    Weight      REAL NOT NULL CHECK (Weight > 0 AND Weight <= 50),
    Note        TEXT,
    PRIMARY KEY (ChildId, Date)
);

-- Mỗi trẻ mỗi ngày điểm danh một lần
CREATE TABLE IF NOT EXISTS Attendance (
    ChildId   TEXT NOT NULL REFERENCES Children (Id),
    Date      TEXT NOT NULL,
    IsPresent INTEGER NOT NULL CHECK (IsPresent IN (0, 1)),
    Reason    TEXT,
    PRIMARY KEY (ChildId, Date)
);

-- Hóa đơn học phí, số tiền lưu dạng chữ để giữ đúng giá trị decimal
CREATE TABLE IF NOT EXISTS Invoices (
    ChildId        TEXT NOT NULL REFERENCES Children (Id),
    Month          TEXT NOT NULL,
    IsPaid         INTEGER NOT NULL CHECK (IsPaid IN (0, 1)),
    BaseFee        TEXT NOT NULL,
    MealFee        TEXT NOT NULL,
    TotalRate      TEXT NOT NULL,
    DiscountAmount TEXT NOT NULL,
    Total          TEXT NOT NULL,
    PRIMARY KEY (ChildId, Month)
);

CREATE TABLE IF NOT EXISTS InvoiceDiscounts (
    ChildId TEXT NOT NULL,
    Month   TEXT NOT NULL,
    Name    TEXT NOT NULL,
    Rate    TEXT NOT NULL,
    Amount  TEXT NOT NULL,
    PRIMARY KEY (ChildId, Month, Name),
    FOREIGN KEY (ChildId, Month) REFERENCES Invoices (ChildId, Month)
);

CREATE TABLE IF NOT EXISTS Menus (
    Date TEXT PRIMARY KEY
);

CREATE TABLE IF NOT EXISTS Dishes (
    MenuDate TEXT NOT NULL REFERENCES Menus (Date),
    Meal     TEXT NOT NULL CHECK (Meal IN ('Breakfast', 'Lunch', 'Snack')),
    Name     TEXT NOT NULL,
    Calories REAL NOT NULL CHECK (Calories >= 0),
    PRIMARY KEY (MenuDate, Meal, Name)
);

CREATE TABLE IF NOT EXISTS DishAllergens (
    MenuDate TEXT NOT NULL,
    Meal     TEXT NOT NULL,
    DishName TEXT NOT NULL,
    Allergen TEXT NOT NULL,
    PRIMARY KEY (MenuDate, Meal, DishName, Allergen),
    FOREIGN KEY (MenuDate, Meal, DishName) REFERENCES Dishes (MenuDate, Meal, Name)
);
