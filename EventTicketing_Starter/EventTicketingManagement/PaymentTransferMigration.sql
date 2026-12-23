IF COL_LENGTH('dbo.Orders','DiscountAmount') IS NULL
    ALTER TABLE dbo.Orders ADD DiscountAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Orders_DiscountAmount DEFAULT 0;
IF COL_LENGTH('dbo.Payments','GatewayCreateDate') IS NULL
    ALTER TABLE dbo.Payments ADD GatewayCreateDate VARCHAR(14) NULL;
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name='CK_Payments_Method' AND parent_object_id=OBJECT_ID('dbo.Payments'))
    ALTER TABLE dbo.Payments DROP CONSTRAINT CK_Payments_Method;
ALTER TABLE dbo.Payments ADD CONSTRAINT CK_Payments_Method CHECK (PaymentMethod IN (N'Cash',N'API',N'Bank',N'VNPay'));
