CREATE PROCEDURE [dbo].[spKYC_GetAll]
	
AS
BEGIN
	SELECT [k].[KycId], [k].[CustomerName], [k].[DateOfBirth], [k].[PhoneNumber], [k].[Gender], 
	 [p].[ProvinceName],[d].[DistrictName], [m].[MunicipalityName],[w].[WardNumber],[t].[ToleName]
	FROM dbo.KYC k
	JOIN dbo.Province p  ON k.ProvinceId = p.ProvinceId
	JOIN dbo.District  d ON k.DistrictId = d.DistrictId
	JOIN dbo.Municipality m ON k.MunicipalityId = m.MunicipalityId
	JOIN dbo.Ward w ON k.WardId = w.WardId
	JOIN dbo.Tole t ON k.ToleId = t.ToleId
END
