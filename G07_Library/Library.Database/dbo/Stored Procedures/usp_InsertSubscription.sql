create procedure usp_InsertSubscription
	@CustomerID int,
	@DurationType tinyint,
	@StartDate date,
	@EndDate date,
	@Price money,
	@SubscriptionID int output
as
begin
	set nocount on;

	insert into Subscriptions (CustomerID, DurationType, StartDate, EndDate, Price)
	values (@CustomerID, @DurationType, @StartDate, @EndDate, @Price)
	
	set @SubscriptionID = SCOPE_IDENTITY();

	return 0;
end