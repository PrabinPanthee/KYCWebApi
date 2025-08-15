CREATE PROCEDURE [dbo].[spDistrict_GetAllBYProvinceId]
	@ProvinceId int
	
AS
BEGIN
	SET NOCOUNT ON;
	SELECT [DistrictId], [ProvinceId], [DistrictName] FROM [dbo].District
	WHERE [ProvinceId] = @ProvinceId
End
