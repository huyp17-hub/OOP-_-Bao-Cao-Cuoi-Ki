-- Cấu trúc database của hệ thống quản lý nhà trẻ/mẫu giáo (SQLite)

CREATE TABLE IF NOT EXISTS Parents (
    Id       TEXT PRIMARY KEY,
    FullName TEXT NOT NULL,
    Phone    TEXT NOT NULL,
    Address  TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Classes (
    Id          TEXT PRIMARY KEY,
    Name        TEXT NOT NULL,
    Grade       TEXT NOT NULL CHECK (Grade IN ('NhaTre', 'Mam', 'Choi', 'La')),
    TeacherName TEXT NOT NULL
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
