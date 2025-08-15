CREATE PROCEDURE [dbo].[spWard_GetAllByMunicipalityId]
	@MunicipalityId int
	
AS
BEGIN
	SELECT [WardId], [MunicipalityId], [WardNumber] 
	FROM [dbo].[Ward]
	WHERE [MunicipalityId] = @MunicipalityId
	
END
