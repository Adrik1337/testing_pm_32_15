CREATE DATABASE CalculatorTestsDB;
GO

USE CalculatorTestsDB;
GO

DROP TABLE IF EXISTS ModTestCases;
GO

CREATE TABLE ModTestCases
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    A BIGINT NOT NULL,
    B BIGINT NOT NULL,
    ExpectedResult INT NULL,
    ExpectedException NVARCHAR(50) NULL,
    Description NVARCHAR(200) NOT NULL
);
GO
INSERT INTO ModTestCases
    (A, B, ExpectedResult, ExpectedException, Description)
VALUES
    (10, 3, 1, NULL, 'Звичайне ділення з остачею'),
    (15, 5, 0, NULL, 'Ділення без остачі'),
    (0, 5, 0, NULL, 'Нульове ділене'),
    (-10, 3, -1, NULL, 'Відємне ділене'),
    (10, -3, 1, NULL, 'Відємний дільник'),
    (-10, -3, -1, NULL, 'Два відємних числа'),
    (10, 0, NULL, 'DivideByZeroException',
        'Ділення на нуль'),
    (2147483648, 2, NULL, 'ArgumentOutOfRangeException',
        'Ділене більше за Int32.MaxValue'),
    (-2147483649, 2, NULL, 'ArgumentOutOfRangeException',
        'Ділене менше за Int32.MinValue');
GO
SELECT * FROM ModTestCases;
GO