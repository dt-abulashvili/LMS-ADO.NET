create procedure usp_UpdateSubscription
	@SubscriptionID int,
	@CustomerID int,
	@DurationType tinyint,
	@StartDate date,
	@Price money
as
begin
	set nocount on;

	declare @EndDate date;

	set @EndDate = case @DurationType
        when 1 then dateadd(month, 1, @StartDate) -- 1 month
        when 2 then dateadd(month, 3, @StartDate) -- 3 months
        when 3 then dateadd(month, 6, @StartDate) -- 6 months
        when 4 then dateadd(year, 1, @StartDate)  -- 12 months
        else null
    end

	if @EndDate is null
    begin
        raiserror('Invalid DurationType. Must be between 1 and 4.', 16, 1);
        return;
    end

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