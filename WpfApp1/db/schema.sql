CREATE DATABASE Guyda_StroyMaterials;
GO

USE Guyda_StroyMaterials;
GO

CREATE TABLE UserRole (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE [User] (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    RoleID INT NOT NULL,
    FullName NVARCHAR(350) NOT NULL,
    Login NVARCHAR(150) NOT NULL,
    Password NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_User_UserRole FOREIGN KEY (RoleID) REFERENCES UserRole(ID)
);

CREATE TABLE ProductCategory (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL
);

CREATE TABLE Manufacturer (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL
);

CREATE TABLE Supplier (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL
);

CREATE TABLE Product (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Article NVARCHAR(150) NOT NULL,
    Name NVARCHAR(250) NOT NULL,
    UnitOfMeasurement NVARCHAR(50) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    SupplierID INT NOT NULL,
    ManufacturerID INT NOT NULL,
    CategoryID INT NOT NULL,
    Discount INT NOT NULL,
    Quantity INT NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Image NVARCHAR(150) NULL,
    CONSTRAINT FK_Product_Supplier FOREIGN KEY (SupplierID) REFERENCES Supplier(ID),
    CONSTRAINT FK_Product_Manufacturer FOREIGN KEY (ManufacturerID) REFERENCES Manufacturer(ID),
    CONSTRAINT FK_Product_ProductCategory FOREIGN KEY (CategoryID) REFERENCES ProductCategory(ID)
);

CREATE TABLE PickUpPoint (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Address NVARCHAR(350) NOT NULL
);

CREATE TABLE StatusOrder (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE [Order] (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NULL,
    PickUpPointID INT NOT NULL,
    UserID INT NOT NULL,
    Code NVARCHAR(50) NOT NULL,
    StatusID INT NOT NULL,
    CONSTRAINT FK_Order_PickUpPoint FOREIGN KEY (PickUpPointID) REFERENCES PickUpPoint(ID),
    CONSTRAINT FK_Order_User FOREIGN KEY (UserID) REFERENCES [User](ID),
    CONSTRAINT FK_Order_StatusOrder FOREIGN KEY (StatusID) REFERENCES StatusOrder(ID)
);

CREATE TABLE OrderProduct (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    CountProduct INT NOT NULL,
    CONSTRAINT FK_OrderProduct_Order FOREIGN KEY (OrderID) REFERENCES [Order](ID),
    CONSTRAINT FK_OrderProduct_Product FOREIGN KEY (ProductID) REFERENCES Product(ID)
);
GO

INSERT INTO UserRole (Name) VALUES
(N'Администратор'),
(N'Менеджер'),
(N'Авторизированный клиент');

INSERT INTO [User] (RoleID, FullName, Login, Password) VALUES
(1, N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67'),
(1, N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG'),
(1, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
(2, N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp'),
(2, N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
(2, N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
(3, N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
(3, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
(3, N'Никифорова Весения Николаевна', N'1qz4kw@mail.com', N'gynQMT'),
(3, N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');

INSERT INTO ProductCategory (Name) VALUES
(N'Общестроительные материалы'),
(N'Стеновые и фасадные материалы'),
(N'Сухие строительные смеси и гидроизоляция'),
(N'Ручной инструмент'),
(N'Защита лица, глаз, головы');

INSERT INTO Manufacturer (Name) VALUES
(N'М500'),
(N'Изостронг'),
(N'Knauf'),
(N'MixMaster'),
(N'ЛСР'),
(N'ВОЛМА'),
(N'Vinylon'),
(N'Павловский завод'),
(N'Weber'),
(N'Hesler'),
(N'Armero'),
(N'Wenzo Roma'),
(N'KILIMGRIN'),
(N'Исток'),
(N'RUIZ'),
(N'Husqvarna'),
(N'Delta');

INSERT INTO Supplier (Name) VALUES
(N'М500'),
(N'Изостронг'),
(N'Knauf'),
(N'MixMaster'),
(N'ЛСР'),
(N'ВОЛМА'),
(N'Vinylon'),
(N'Павловский завод'),
(N'Weber'),
(N'Hesler'),
(N'Armero'),
(N'Wenzo Roma'),
(N'KILIMGRIN'),
(N'Исток'),
(N'RUIZ'),
(N'Husqvarna'),
(N'Delta');

INSERT INTO Product (Article, Name, UnitOfMeasurement, Price, SupplierID, ManufacturerID, CategoryID, Discount, Quantity, Description, Image) VALUES
(N'PMEZMH', N'Цемент', N'шт.', 440.00, 1, 1, 1, 8, 34, N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг', N'/Images/PMEZMH.jpg'),
(N'BPV4MM', N'Пленка техническая', N'шт.', 8.00, 2, 2, 1, 8, 2, N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м', N'/Images/BPV4MM.jpg'),
(N'JVL42J', N'Пленка техническая', N'шт.', 13.00, 2, 2, 1, 4, 34, N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м', N'/Images/JVL42J.jpg'),
(N'F895RB', N'Песок строительный', N'шт.', 102.00, 3, 3, 1, 6, 7, N'Песок строительный 50 кг', N'/Images/F895RB.jpg'),
(N'3XBOTN', N'Керамзит фракция', N'шт.', 110.00, 4, 4, 1, 5, 21, N'Керамзит фракция 10-20 мм 0,05 куб.м', N'/Images/3XBOTN.jpeg'),
(N'3L7RCZ', N'Газобетон', N'шт.', 7400.00, 5, 5, 2, 2, 20, N'Газобетон ЛСР 100х250х625 мм D400', N'/Images/3L7RCZ.jpg'),
(N'S72AM3', N'Пазогребневая плита', N'шт.', 500.00, 6, 6, 2, 5, 35, N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая', N'/Images/S72AM3.jpg'),
(N'2G3280', N'Угол наружный', N'шт.', 795.00, 7, 7, 2, 9, 20, N'Угол наружный Vinylon 3050 мм серо-голубой', N'/Images/2G3280.jpg'),
(N'MIO8YV', N'Кирпич', N'шт.', 30.00, 6, 6, 2, 9, 31, N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF', N'/Images/MIO8YV.jpg'),
(N'UER2QD', N'Скоба для пазогребневой плиты', N'шт.', 25.00, 3, 3, 2, 8, 27, N'Скоба для пазогребневой плиты Knauf С1 120х100 мм', N'/Images/UER2QD.jpg'),
(N'ZR70B4', N'Кирпич', N'шт.', 16.00, 8, 8, 2, 3, 0, N'Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF', NULL),
(N'LPDDM4', N'Штукатурка гипсовая', N'шт.', 500.00, 3, 3, 3, 6, 38, N'Штукатурка гипсовая Knauf Ротбанд 30 кг', NULL),
(N'LQ48MW', N'Штукатурка гипсовая', N'шт.', 462.00, 9, 9, 3, 6, 33, N'Штукатурка гипсовая Knauf МП-75 машинная 30 кг', NULL),
(N'O43COU', N'Шпаклевка', N'шт.', 750.00, 6, 6, 3, 1, 16, N'Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг', NULL),
(N'M26EXW', N'Клей для плитки, керамогранита и камня', N'шт.', 340.00, 3, 3, 3, 8, 0, N'Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг', NULL),
(N'K0YACK', N'Смесь цементно-песчаная', N'шт.', 160.00, 4, 4, 3, 8, 19, N'Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг', NULL),
(N'ASPXSG', N'Ровнитель', N'шт.', 711.00, 9, 9, 3, 10, 20, N'Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг', NULL),
(N'ZKQ5FF', N'Лезвие для ножа', N'шт.', 65.00, 10, 10, 4, 6, 6, N'Лезвие для ножа Hesler 18 мм прямое (10 шт.)', NULL),
(N'4WZEOT', N'Лезвие для ножа', N'шт.', 110.00, 11, 11, 4, 6, 17, N'Лезвие для ножа Armero 18 мм прямое (10 шт.)', NULL),
(N'4JR1HN', N'Шпатель', N'шт.', 26.00, 10, 10, 4, 6, 7, N'Шпатель малярный 100 мм с пластиковой ручкой', NULL),
(N'Z3XFSP', N'Нож строительный', N'шт.', 63.00, 10, 10, 4, 8, 5, N'Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус', NULL),
(N'I6MH89', N'Валик', N'шт.', 326.00, 12, 12, 4, 12, 3, N'Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой', NULL),
(N'83M5ME', N'Кисть', N'шт.', 122.00, 11, 11, 4, 9, 26, N'Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе', NULL),
(N'61PGH3', N'Очки защитные', N'шт.', 184.00, 13, 13, 5, 6, 25, N'Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами', NULL),
(N'GN6ICZ', N'Каска защитная', N'шт.', 154.00, 14, 14, 5, 15, 8, N'Каска защитная Исток (КАС001О) оранжевая', NULL),
(N'Z3LO0U', N'Очки защитные', N'шт.', 228.00, 15, 15, 5, 9, 11, N'Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами', NULL),
(N'QHNOKR', N'Маска защитная', N'шт.', 251.00, 14, 14, 5, 2, 22, N'Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая', NULL),
(N'EQ6RKO', N'Подшлемник', N'шт.', 36.00, 16, 16, 5, 17, 22, N'Подшлемник для каски одноразовый', NULL),
(N'81F1WG', N'Каска защитная', N'шт.', 1500.00, 17, 17, 5, 2, 13, N'Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая', NULL),
(N'0YGHZ7', N'Очки защитные', N'шт.', 700.00, 16, 16, 5, 9, 36, N'Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами', NULL);

INSERT INTO PickUpPoint (Address) VALUES
(N'420151, г. Лесной, ул. Вишневая, 32'),
(N'125061, г. Лесной, ул. Подгорная, 8'),
(N'630370, г. Лесной, ул. Шоссейная, 24'),
(N'400562, г. Лесной, ул. Зеленая, 32'),
(N'614510, г. Лесной, ул. Маяковского, 47'),
(N'410542, г. Лесной, ул. Светлая, 46'),
(N'620839, г. Лесной, ул. Цветочная, 8'),
(N'443890, г. Лесной, ул. Коммунистическая, 1'),
(N'603379, г. Лесной, ул. Спортивная, 46'),
(N'603721, г. Лесной, ул. Гоголя, 41'),
(N'410172, г. Лесной, ул. Северная, 13'),
(N'614611, г. Лесной, ул. Молодежная, 50'),
(N'454311, г.Лесной, ул. Новая, 19'),
(N'660007, г.Лесной, ул. Октябрьская, 19'),
(N'603036, г. Лесной, ул. Садовая, 4'),
(N'394060, г.Лесной, ул. Фрунзе, 43'),
(N'410661, г. Лесной, ул. Школьная, 50'),
(N'625590, г. Лесной, ул. Коммунистическая, 20'),
(N'625683, г. Лесной, ул. 8 Марта'),
(N'450983, г.Лесной, ул. Комсомольская, 26'),
(N'394782, г. Лесной, ул. Чехова, 3'),
(N'603002, г. Лесной, ул. Дзержинского, 28'),
(N'450558, г. Лесной, ул. Набережная, 30'),
(N'344288, г. Лесной, ул. Чехова, 1'),
(N'614164, г.Лесной, ул. Степная, 30'),
(N'394242, г. Лесной, ул. Коммунистическая, 43'),
(N'660540, г. Лесной, ул. Солнечная, 25'),
(N'125837, г. Лесной, ул. Шоссейная, 40'),
(N'125703, г. Лесной, ул. Партизанская, 49'),
(N'625283, г. Лесной, ул. Победы, 46'),
(N'614753, г. Лесной, ул. Полевая, 35'),
(N'426030, г. Лесной, ул. Маяковского, 44'),
(N'450375, г. Лесной ул. Клубная, 44'),
(N'625560, г. Лесной, ул. Некрасова, 12'),
(N'630201, г. Лесной, ул. Комсомольская, 17'),
(N'190949, г. Лесной, ул. Мичурина, 26');

INSERT INTO StatusOrder (Name) VALUES
(N'Завершен'),
(N'Новый');

INSERT INTO [Order] (OrderDate, DeliveryDate, PickUpPointID, UserID, Code, StatusID) VALUES
('2025-02-27', '2025-04-20', 1, 7, N'901', 1),
('2024-09-28', '2025-04-21', 11, 8, N'902', 1),
('2025-03-21', '2025-04-22', 2, 9, N'903', 1),
('2025-02-20', '2025-04-23', 11, 10, N'904', 1),
('2025-03-17', '2025-04-24', 2, 7, N'905', 1),
('2025-03-01', '2025-04-25', 15, 8, N'906', 1),
('2025-02-28', '2025-04-26', 3, 9, N'907', 1),
('2025-03-31', '2025-04-27', 19, 10, N'908', 2),
('2025-04-02', '2025-04-28', 5, 9, N'909', 2),
('2025-04-03', '2025-04-29', 19, 10, N'910', 2);

INSERT INTO OrderProduct (OrderID, ProductID, CountProduct) VALUES
(1, 1, 2), (1, 2, 2),
(2, 3, 1), (2, 4, 1),
(3, 5, 10), (3, 6, 10),
(4, 7, 5), (4, 8, 4),
(5, 9, 2), (5, 10, 2),
(6, 11, 1), (6, 12, 1),
(7, 13, 10), (7, 14, 10),
(8, 15, 5), (8, 16, 4),
(9, 17, 5), (9, 18, 1),
(10, 19, 5), (10, 20, 5);
GO