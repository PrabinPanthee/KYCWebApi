CREATE PROCEDURE [dbo].[spKYC_GetById]
	@KycId INT
	
AS
BEGIN
	SELECT [KycId], [CustomerName], [DateOfBirth], [PhoneNumber], 
	[Gender], [ProvinceId], [DistrictId], [MunicipalityId], [WardId], [ToleId]
	FROM [dbo].[KYC]
	WHERE KycId = @KycId
END
