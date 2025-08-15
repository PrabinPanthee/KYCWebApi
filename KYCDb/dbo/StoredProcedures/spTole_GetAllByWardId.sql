CREATE PROCEDURE [dbo].[spTole_GetAllByWardId]
	@WardId int 
AS
BEGIN
	SELECT *
	FROM dbo.Tole
	WHERE WardId = @WardId
end
