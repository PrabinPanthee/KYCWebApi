CREATE TABLE [dbo].[Ward]
(
	[WardId] INT NOT NULL PRIMARY KEY IDENTITY,
	[MunicipalityId] INT NOT NULL FOREIGN KEY ([MunicipalityId]) REFERENCES [dbo].[Municipality] ([MunicipalityId]),
	[WardNumber] INT NOT NULL,
)
