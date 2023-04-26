	
exec CheckTokenValidityNew @AccountID=1,@Token=N'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6InVzZXJ8MXwxfDIiLCJuYmYiOjE2NDg5MTQ4NjksImV4cCI6MTY0OTAwMTI2OSwiaWF0IjoxNjQ4OTE0ODY5fQ.yPwwdzjuE-mRqvy-Mk4WFcmBeMlZ0iLIuD_B0aOqj9Y',@ChannelIdentifier=N'1',@UserID=2	
	
exec GetTopUpServId @Type=N'TopUp',@Provider=N'موبينيل'
	
exec CheckTopUpValue @Provider=N'موبينيل',@Value=200	
	
exec GetDenominationsDetails @OldServiceId=153,@Value=200,@BillerId=N'8'	
	
exec GetDenominationServiceProviderDetails @DenominationID=154	
	
exec GetDenominationProviderConfigurationDetails @DenominationID=154	
	
exec GetDenominationsDetailsByServiceEntityID @ServiceEntityID=3,@APIValue=200.00000000	
	
exec GetFees @DenominationID=154,@OriginalAmount=200.000,@AccountID=1,@lang='ar',@ToAccountID=1,@BalanceTypeID=1	
	
exec GetCurrentBalance @CentralId=1	
	
exec GetTopUpServId @Type=N'TopUp',@Provider=N'موبينيل'	
	
exec SelectCountForbiddenNumbers @mobile_number=N'01287895654'	
	
exec GetLimitTopUp @provider_company=N'موبينيل',@CenterId=1	
	
exec valid_charge @client_phone=N'01287895654'	
	
exec [AddRequest] @HostRequestId=N'0',@AccountId=1,@DenominationId=154,@Amount=200.000,@BillingAccount=N'01287895654',@ChannelID=N'1'	
	
exec InsertElectronicChargeLog @provider_company=N'موبينيل',@mobile_number=N'01287895654',@value=200,@total_amount=286,@charge_status=N'',@status_transfer=0,@UserId=2,@ServId=153	
	
exec valid_Service_center @provider_company=N'موبينيل',@type=1,@CenID=1	
	
exec GetPSCByDenominationID @DenominationID=154	
	
exec [UpdateRequestStatus] @RequestStatus=2,@RequestId=27	
	
exec InsertElectronicCharge @provider_company='???????',@mobile_number='01287895654',@value=200.000,@total_amount=286.000,@charge_status='200 Successful Payment Transaction ????  ???? 11',@status_transfer=1,@UserId=2,@Log_Id=11,@ServId=153	
	
exec [AddTransactions] @AccountFrom=1,@TotalAmount=286.000,@OriginalAmount=200.000,@Fees=86.000,@AccountTo=0,@DenominationID=N'154',@InvoiceID=7,@OriginalTrx=N'',@IsReversed=0,@RequestId=27	
	
exec electronic_charge_proc_bee_aw_Income_new @Id=7,@value=200.000,@ServId=153,@center_id=1,@UserId=2,@invoice_price=286.000,@mobile_number='01287895654'	

exec AddCommission @TransactionID=8,@AccountID=1,@DenominationID=154,@Amount=286.000	
	
exec GetMessage @ID=1,@ProviderID=0,@lang='ar'	
	
exec valid_Service_center @provider_company=N'موبينيل',@type=3,@CenID=1	
	
exec GetCurrentBalance @CentralId=1	
	
exec return_topup_originalAmount @provider_company='???????',@value=200,@UserId=2	
	
exec [UpdateRequest] @TransactionId=N'8',@RequestId=27,@RRN=N'',@RequestStatus=2,@UserID=2,@ProviderServiceRequestID=NULL	
