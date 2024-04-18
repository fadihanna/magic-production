using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models.Railway
{

    public class RailwayDTO
    {

    }
    public class LocalizationMap
    {
        public string ar { get; set; }
        public string en { get; set; }
    }

    public class AuthenticationResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class CoachclassLocalizationMap
    {
        public string ar { get; set; }
        public string en { get; set; }
    }

    public class FromLocalizationMap
    {
        public string ar { get; set; }
        public string en { get; set; }
    }

    public class Person
    {
        public string lastName { get; set; }
        public string firstName { get; set; }
        public string nationalID { get; set; }
    }

    public class ProfileLocalizationMap
    {
        public string ar { get; set; }
        public string en { get; set; }
    }
    public class LockTicketResponceDTO
    {
        public LockTicketResponce lockTicketResponce { get; set; }
    }
    public class LockTicketResponce
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public string correlationId { get; set; }
        public string epayBillRecId { get; set; }
        public string billingAccount { get; set; }
        public string billNumber { get; set; }
        public double originalAmount { get; set; }
        public double fees { get; set; }
        public double totalAmount { get; set; }
        public string currency { get; set; }
        public List<Ticket> tickets { get; set; }
        public string signature { get; set; }
    }
    public class TicketIDDescription
    {
        public string Key { get; set; }
        public string value { get; set; }
    }
    public class TicketPaymentResponseAndroid
    {
        public string TransactionId { get; set; }
        public string Invoice_num { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public string ProviderFooter { get; set; }
        public string AddedTime { get; set; }
        public string BalanceNow { get; set; }
        public string TotalWithAddedMoney { get; set; }
        public string Total_Amount { get; set; }
        public string AddedMoney { get; set; }
        public string ProviderTransactionID { get; set; }
        public string ProviderPaymentID { get; set; }
        public string Description { get; set; }
        public string BillingAccount { get; set; }
        public List<PurchasedTicket> Tickets { get; set; }
    }
    public class PurchasedTicket
    {
        public string ticketId { get; set; }
        public string qrCode { get; set; }
        public string description { get; set; }
    }
    public class Seat
    {
        public string id { get; set; }
        public string number { get; set; }
        public TopLeft topLeft { get; set; }
    }

    public class Ticket
    {
        public string ticketid { get; set; }
        public string timeStart { get; set; }
        public string timeFinish { get; set; }
        public int status { get; set; }
        public string activationDate { get; set; }
        public double amount { get; set; }
        public double agentCommission { get; set; }
        public string amountCurrency { get; set; }
        public string distance { get; set; }
        public string trainName { get; set; }
        public TrainTypeLocalizationMap trainTypeLocalizationMap { get; set; }
        public string coachName { get; set; }
        public FromLocalizationMap fromLocalizationMap { get; set; }
        public ToLocalizationMap toLocalizationMap { get; set; }
        public Seat seat { get; set; }
        public CoachclassLocalizationMap coachclassLocalizationMap { get; set; }
        public ProfileLocalizationMap profileLocalizationMap { get; set; }
        public Person person { get; set; }
    }

    public class ToLocalizationMap
    {
        public string ar { get; set; }
        public string en { get; set; }
    }

    public class TopLeft
    {
        public double x { get; set; }
        public double y { get; set; }
    }

    public class TrainTypeLocalizationMap
    {
        public string ar { get; set; }
        public string en { get; set; }
    }

    public class GetGovernoratesDTO
    {

    }
    public class Params
    {
        public string code { get; set; }
        public string templateName { get; set; }
        public string used { get; set; }
        public string Sheet { get; set; }
        public string key { get; set; }
        public string region_code { get; set; }
        public string ar { get; set; }
        public string en { get; set; }
    }
    public class GetGovernoratesResponces
    {
        List<GetGovernoratesResponce> getGovernoratesResponce { get; set; }
    }
    public class GetGovernoratesResponce
    {
        public string id { get; set; }
        public string valueType { get; set; }
        public string shortName { get; set; }
        public string name { get; set; }
        public string key { get; set; }
        public Params param { get; set; }
        public string implClass { get; set; }
        public int seqno { get; set; }
        public bool leaf { get; set; }
        public bool onlyRestructureChild { get; set; }
        public bool needUpgrade { get; set; }
        public LocalizationMap localizationMap { get; set; }
        public string localization { get; set; }
        public string templateId { get; set; }
    }

    public class GetStationsResponce
    {
        public string id { get; set; }
        public DateTime createdDate { get; set; }
        public string shortName { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int type { get; set; }
        public int seqno { get; set; }
        public bool active { get; set; }
        public string governorateCode { get; set; }
        public LocalizationMap localizationMap { get; set; }
        public string address { get; set; }
        public string placeId { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class CoachClass
    {
        public string id { get; set; }
        public string name { get; set; }
        public string shortName { get; set; }
        public string arDesc { get; set; }
        public string enDesc { get; set; }
    }
    public class TripsSearchRequest
    {
        public SearchTripRequest searchTripRequest { get; set; }
    }

    public class SearchTripRequest
    {
        public string fromStation { get; set; }
        public string toStation { get; set; }
        public string departureDate { get; set; }
    }


    public class TripsSearchResponce
    {
        public string correlationId { get; set; }
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public SearchTripResponse searchTripResponse { get; set; }
    }

    public class SearchTripResponse
    {
        public List<Trip> trips { get; set; }
    }

    public class ServicePoint
    {
        public string id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string workOrderId { get; set; }
        public double cost { get; set; }
        public int availableSeatsCount { get; set; }
        public CoachClass coachClass { get; set; }
        public List<string> availableSeats { get; set; }
    }

    public class Train
    {
        public string id { get; set; }
        public string name { get; set; }
        public string trainWorkOrderId { get; set; }
        public TrainTypeLocalizationMap trainTypeLocalizationMap { get; set; }
        public List<ServicePoint> servicePoints { get; set; }
    }


    public class Trip
    {
        public Trip2 trip { get; set; }
    }

    public class Trip2
    {
        public string duration { get; set; }
        public string currency { get; set; }
        public double startingPrice { get; set; }
        public int distance { get; set; }
        public int totalSeatsAvailable { get; set; }
        public string startTime { get; set; }
        public string finishTime { get; set; }
        public List<string> route { get; set; }
        public Train train { get; set; }
    }



    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class AdditionInfo
    {
        public Values Values { get; set; }
    }

    public class PurchaseTicketRequest
    {
        public string senderId { get; set; }
        public string bankId { get; set; }
        public string billingAccount { get; set; }
        public string billNumber { get; set; }
        public string currency { get; set; }
        public string epayBillRecId { get; set; }
        public double fees { get; set; }
        public double originalAmount { get; set; }
        public string BnkPmt { get; set; }
        public List<string> tickets { get; set; }
        public SourceAddressDetails SourceAddressDetails { get; set; }
        public string signature { get; set; }
    }

    public class PurchaseTicketRequests
    {
        public PurchaseTicketRequest purchaseTicketRequest { get; set; }
    }

    public class SourceAddressDetails
    {
        public string TerminalId { get; set; }
        public string GovernorateCode { get; set; }
        public string city { get; set; }
        public string Area { get; set; }
        public string Police { get; set; }
        public string Street { get; set; }
        public string PostalCode { get; set; }
        public string Location { get; set; }
        public AdditionInfo AdditionInfo { get; set; }
    }

    public class Values
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class SearchTripResponseforAndroid
    {
        public List<SearchTripResponseList> searchTripResponseLists { get; set; }
        public int BRN { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
    }
    public class SearchTripResponseList
    {
        public string trainWorkOrderId { get; set; }
        public double cost { get; set; }
        public int availableSeatsCount { get; set; }
        public string CoachClassid { get; set; }
        public string CoachName { get; set; }
        public string startTime { get; set; }
        public string finishTime { get; set; }
        public string startpoint { get; set; }
        public string endpoint { get; set; }

    }
    public class LockTicketResponseforAndroid
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string BillNumber { get; set; }
        public decimal Amount { get; set; }
        public decimal Fees { get; set; }
        public decimal TotalAmount { get; set; }
        public List<string> ListofTicketID { get; set; }
        public List<string> ListofDetails { get; set; }
        public string Brn { get; set; }
    }
    public class LockTicketRequestAndroid
    {
        public int noOfSeats { get; set; }
        public string BillingAccount { get; set; }
        public int BRN { get; set; }
        public string coachClass { get; set; }
        public string trainWorkOrderId { get; set; }
    }

}
