CREATE TABLE [dbo].[KYC]
(
	[KycId] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[CustomerName] NVARCHAR(30) NOT NULL,
	[DateOfBirth] Date NOT NULL,
	[PhoneNumber] NVARCHAR(10) NOT NULL,
	[Gender] NVARCHAR(10) NOT NULL,
	[ProvinceId] INT NOT NULL FOREIGN KEY REFERENCES [dbo].[Province]([ProvinceId]),
	[DistrictId] INT NOT NULL FOREIGN KEY REFERENCES [dbo].[District]([DistrictId]),
	[MunicipalityId] INT NOT NULL FOREIGN KEY REFERENCES [dbo].[Municipality]([MunicipalityId]),
	[WardId] INT NOT NULL FOREIGN KEY REFERENCES [dbo].[Ward]([WardId]),
	[ToleId] INT NOT NULL FOREIGN KEY REFERENCES [dbo].[Tole]([ToleId])

)
