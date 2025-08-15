CREATE PROCEDURE [dbo].[spMunicipality_GetByDIstrictId]
	@DistrictId int
AS
BEGIN
	SELECT [MunicipalityId], [MunicipalityName], [DistrictId] 
	FROM dbo.Municipality
	WHERE [DistrictId] = @DistrictId
END