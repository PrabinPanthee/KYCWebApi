CREATE PROCEDURE [dbo].[spProvince_GetAll]

AS
BEGIN
    SET NOCOUNT ON;
	SELECT [ProvinceId], [ProvinceName] FROM [dbo].[Province]
END