create procedure usp_UpdateSubscription
	@SubscriptionID int,
	@CustomerID int,
	@DurationType tinyint,
	@StartDate date,
	@EndDate date,
	@Price money
as
begin
	set nocount on;

	update Subscriptions
	set CustomerID = @CustomerID,
		DurationType = @DurationType,
		StartDate = @StartDate,
		EndDate = @EndDate,
		Price = @Price,
		UpdateDate = GETDATE()
	where SubscriptionID = @SubscriptionID

	return 0;
end