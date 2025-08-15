CREATE TABLE [dbo].[District]
(
	[DistrictId] INT NOT NULL PRIMARY KEY IDENTITY,
	[ProvinceId] INT NOT NULL,
	[DistrictName] NVARCHAR(30) NOT NULL, 
    CONSTRAINT [FK_District_ToProvince] FOREIGN KEY ([ProvinceId]) REFERENCES [dbo].[Province]([ProvinceId]),


)
