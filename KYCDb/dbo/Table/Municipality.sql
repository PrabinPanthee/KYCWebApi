CREATE TABLE [dbo].[Municipality]
(
	[MunicipalityId] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[MunicipalityName] NVARCHAR(50) NOT NULL,
	[DistrictId] INT NOT NULL FOREIGN KEY REFERENCES [dbo].[District]([DistrictId]),
)
