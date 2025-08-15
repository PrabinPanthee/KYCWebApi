CREATE PROCEDURE [dbo].[spKYC_Update]
	@KycId int,
	@CustomerName nvarchar(30),
	@DateOfBirth date,
	@PhoneNumber nvarchar(10),
	@Gender nvarchar(10),
	@ProvinceId int,
	@DistrictId int,
	@MunicipalityId int,
	@WardId int,
	@ToleId int
	
AS
BEGIN
	UPDATE dbo.KYC
	SET 
	    CustomerName = @CustomerName,
	    DateOfBirth = @DateOfBirth,
		PhoneNumber =@PhoneNumber,
		Gender = @Gender,
		ProvinceId = @ProvinceId,
		DistrictId = @DistrictId,
		MunicipalityId = @MunicipalityId,
		WardId = @WardId,
		ToleId = @ToleId
	WHERE
		KycId = @KycId;
END
