create table Subscriptions (
	SubscriptionID int primary key identity(1,1),
	CustomerID int not null,
	--We need to add additional validation to verify type against dates.
	DurationType tinyint not null check (DurationType between 1 and 4),
	StartDate date not null default GETDATE(),
	EndDate date not null,
	Price money not null check (Price >= 0),
	IsActive bit not null default 1,
	CreateDate datetime not null default GETDATE(),
	UpdateDate datetime null,
	foreign key (CustomerID) references Customers(CustomerID),
	check (EndDate > StartDate)
)