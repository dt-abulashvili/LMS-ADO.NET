create function fn_IsSubscriptionOwnedByCustomer (
    @SubscriptionID int,
    @CustomerID int
)
returns bit
as
begin
    declare @IsValid bit = 0;

    if exists (
        select 1
        from Subscriptions
        where SubscriptionID = @SubscriptionID
          and CustomerID = @CustomerID
    )
    begin
        set @IsValid = 1;
    end

    return @IsValid;
end