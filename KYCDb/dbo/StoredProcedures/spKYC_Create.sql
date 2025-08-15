CREATE PROCEDURE [dbo].[spKYC_Create]
	@CustomerName NVARCHAR(30),
	@DateOfBirth DATE,
	@PhoneNumber NVARCHAR(10),
	@Gender NVARCHAR(10),
	@ProvinceId INT,
	@DistrictId INT,
	@MunicipalityId INT,
	@WardId INT,
	@ToleId INT
	
AS
BEGIN
	INSERT INTO dbo.KYC (CustomerName,DateOfBirth,PhoneNumber,Gender,ProvinceId,DistrictId,MunicipalityId,WardId,ToleId)
	VALUES (@CustomerName,@DateOfBirth, @PhoneNumber,@Gender,@ProvinceId, @DistrictId,@MunicipalityId,@WardId,@ToleId);
END
