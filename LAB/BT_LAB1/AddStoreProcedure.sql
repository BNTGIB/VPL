--GetAll()
CREATE OR ALTER PROCEDURE sp_GetAll
AS
BEGIN
	SELECT * FROM SANPHAM
END
GO

--Delete()
CREATE OR ALTER PROCEDURE sp_Delete
	@Id varchar(50)
AS
BEGIN
	DELETE FROM SANPHAM
	WHERE MaSP = @id
END
GO

--Add()
CREATE OR ALTER PROCEDURE sp_Add
	@id   VARCHAR(50),
    @ten  NVARCHAR(100),
    @dongia   DECIMAL(18, 2),
    @sl       INT,
    @dvt      NVARCHAR(50)
AS
BEGIN
    INSERT INTO SANPHAM (MaSP, TenSP, DonGia, SL, DVT)
    VALUES (@id, @ten, @dongia, @sl, @dvt)
END
GO

--Find()
CREATE OR ALTER PROCEDURE sp_Find
    @text NVARCHAR(100)
AS
BEGIN
    SELECT * FROM SANPHAM
    WHERE MaSP = @text OR TenSP LIKE CONCAT('%', @text, '%')
END
GO

--UpdateItem()
CREATE OR ALTER PROCEDURE sp_Update
	@id   VARCHAR(50),
    @ten  NVARCHAR(100),
    @dongia   DECIMAL(18, 2),
    @sl       INT,
    @dvt      NVARCHAR(50)
AS
BEGIN
    UPDATE SANPHAM
    SET TenSP = @ten,
        DonGia = @dongia,
        SL = @sl,
        DVT = @dvt
    WHERE MaSP = @id
END
GO

--NewID()
CREATE OR ALTER PROCEDURE sp_MaxID
AS
BEGIN
    SELECT MAX(CAST(SUBSTRING(MaSP, 3, LEN(MaSP))AS INT))
    FROM SANPHAM
    WHERE MaSP LIKE 'SP%' AND ISNUMERIC(SUBSTRING(MaSP, 3, LEN(MaSP))) = 1
END
GO

--