USE MyPlaygroundDB;

DROP TABLE Pyu;
DROP TABLE PersonAdress;
DROP TABLE Adress;
DROP TABLE City;
DROP TABLE Person;
DROP TABLE Country;
DROP TABLE PersonDeletedLog;
DROP FUNCTION GetAge;
 
GO
CREATE FUNCTION GetAge (@PersonBirthDate DATE)
RETURNS INT
AS
BEGIN
    DECLARE @Age INT;

    SET @Age = DATEDIFF(YEAR, @PersonBirthDate, GETDATE())
               - CASE 
                     WHEN MONTH(@PersonBirthDate) > MONTH(GETDATE()) 
                          OR (MONTH(@PersonBirthDate) = MONTH(GETDATE()) AND DAY(@PersonBirthDate) > DAY(GETDATE()))
                     THEN 1 
                     ELSE 0 
                 END;

    RETURN @Age;
END;


GO

CREATE TABLE Person

(
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    [Name] NVARCHAR(100),
    Surname NVARCHAR(100),
    Age INT,
    Mail VARCHAR(100) UNIQUE,
    NationalID VARCHAR(20) UNIQUE,
    Gender VARCHAR(10),
    PhoneNumber VARCHAR(20),
    DateOfBirth DATE

);

CREATE TABLE Pyu
(
    [Name] NVARCHAR(100),
    Surname NVARCHAR(100)
);

CREATE TABLE Country
(
    CountryId INT IDENTITY(11,1) PRIMARY KEY,
    CountryName NVARCHAR(100) UNIQUE,
    CountryContinent VARCHAR(20),
    CountryPopulation BIGINT,
    CountryCurrency VARCHAR(10)

);

CREATE TABLE City
(
    CityId INT IDENTITY(101, 1) PRIMARY KEY,
    CountryId INT,
    CityName NVARCHAR(100),
    CityPopulation BIGINT,

    FOREIGN KEY(CountryId) REFERENCES Country(CountryId)
);

CREATE TABLE Adress
(
    AdressId INT IDENTITY(1001, 1) PRIMARY KEY,
    CityId INT,
    Adress NVARCHAR(100),
    ZipCode NVARCHAR(100),

    FOREIGN KEY(CityId) REFERENCES City(CityId)
    
);

CREATE TABLE PersonAdress
(
    PersonId INT,
    AdressId INT,

    PRIMARY KEY (PersonId, AdressId),
    FOREIGN KEY (PersonId) REFERENCES Person(Id),
    FOREIGN KEY (AdressId) REFERENCES Adress(AdressId)

); 

CREATE TABLE PersonDeletedLog
(
    Id INT,
    [Name] NVARCHAR,
    Surname NVARCHAR,
    DeletedDate DATE
);

GO

CREATE TRIGGER trg_InsertAge ON Person 
AFTER INSERT 
AS
BEGIN 
    UPDATE Person 
    SET Age = dbo.GetAge(i.DateOfBirth)
    FROM Person AS p
    INNER JOIN inserted  i ON p.Id = i.Id;
END;

GO

CREATE TRIGGER trg_LogDeletedPerson ON Person
AFTER DELETE
AS 
BEGIN
    INSERT INTO PersonDeletedLog(Id,[Name], Surname, DeletedDate)
    SELECT d.Id, d.[Name], d.Surname, GETDATE()
    FROM deleted d;
END;

GO

INSERT INTO Person ([Name], Surname, Mail, NationalID, Gender, PhoneNumber, DateOfBirth)
VALUES 
('Ruben', 'Melkumyan',  'ruben.melkumyan@email.com', 'AM123456', 'Male', '+37444111222', '2002-04-15'),
('Anna', 'Hakobyan', 'anna.hakobyan@email.com', 'AM234567', 'Female', '+37455987654', '2000-07-22'),
('John', 'Smith', 'john.smith@email.com', 'US345678', 'Male', '+1-202-555-0177', '1994-09-11'),
('Maria', 'Gonzalez',  'maria.gonzalez@email.com', 'ES456789', 'Female', '+34-612-345-678', '1997-02-03'),
('David', 'Brown','david.brown@email.com', 'US567890', 'Male', '+1-303-555-0192', '1990-12-30'),
('Elena', 'Ivanova', 'elena.ivanova@email.com', 'RU678901', 'Female', '+7-495-555-0135', '1999-05-14'),
('Aram', 'Petrosyan', 'aram.petrosyan@email.com', 'AM789012', 'Male', '+37477456789', '1996-08-09'),
('Lucy', 'Williams', 'lucy.williams@email.com', 'GB890123', 'Female', '+44-7911-123456', '2001-10-19'),
('Robert', 'Manukyan', 'robert.manukyan@email.com', 'AM901234', 'Male', '+37499456780', '1992-06-07');

INSERT INTO Country (CountryName, CountryContinent, CountryPopulation, CountryCurrency)
VALUES 
('Armenia', 'Asia', 2963000, 'AMD'),
('USA', 'North America', 331000000, 'USD'),
('China', 'Asia', 1412000000, 'CNY'),
('Russia', 'Europe/Asia', 146000000, 'RUB'),
('Spain', 'Europe', 47400000, 'EUR'),
('Germany', 'Europe', 83200000, 'EUR'),
('France', 'Europe', 68000000, 'EUR');

INSERT INTO City (CountryId, CityName, CityPopulation)
VALUES
(11, 'Yerevan', 1075000),
(12, 'New York', 8419000),
(12, 'Los Angeles', 3980000),
(13, 'Hong Kong', 7450000),
(14, 'Moscow', 11920000),
(15, 'Madrid', 3266000),
(16, 'Berlin', 3769000),
(17, 'Paris', 2148000);

INSERT INTO Adress(CityId, Adress, ZipCode)
VALUES
(101, 'Aram Khachatryan 27', '0051'),
(101, 'Tumanyan 45', '0010'),
(102, '5th Avenue 712', '10019'),
(103, 'Sunset Blvd 1023', '90028'),
(104, 'Nathan Road 56', '78098'),
(105, 'Lenina 54', '117312'),
(106, 'Calle Mayor 22', '28013'),
(107, 'Unter den Linden 9', '10117'),
(108, 'Rue de Rivoli 45', '75001'),
(101, 'Komitas Ave 12', '0026'),
(101, 'Baghramyan 5', '0019'),
(108, 'Boulevard Saint-Germain 18', '75005');

INSERT INTO PersonAdress (PersonId, AdressId)
VALUES
(1, 1001),
(1, 1002),
(2, 1002),
(3, 1003), 
(4, 1006),
(5, 1007),
(6, 1008),
(7, 1010),
(8, 1012),
(8, 1006),
(9, 1001); 




-- SELECT 
--     person.[Name], 
--     person.Surname, 
--     person.Age,
--     person.Mail,
--     person.NationalID,
--     person.Gender,
--     person.PhoneNumber,
--     person.DateOfBirth,
--     adress.ZipCode,
--     adress.Adress,
--     city.CityName,
--     city.CityPopulation,
--     country.CountryContinent,
--     country.CountryCurrency,
--     country.CountryName,
--     country.CountryPopulation

--     FROM Person AS person 
--     INNER JOIN PersonAdress AS personAdress ON person.Id = personAdress.PersonId
--     INNER JOIN Adress AS adress ON personAdress.AdressId = adress.AdressId
--     INNER JOIN City AS city ON adress.CityId = city.CityId
--     INNER JOIN Country AS country ON city.CountryId = country.CountryId;

SELECT * FROM Pyu ;