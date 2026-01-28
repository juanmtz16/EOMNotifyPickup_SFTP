using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SFTPFileProcessor.Models
{
    public class SFTPOrderModel
    {
        public string Version { get; set; }
        public string Action { get; set; }
        public string OrderNumber { get; set; }
        public string OrderID { get; set; }
        public string TransactionID { get; set; }
        public string OrderType { get; set; }
        public string ParentLinkedOrderID { get; set; }
        public string ParentLinkedExternalOrderID { get; set; }
        public string ChildLinkedOrderID { get; set; }
        public string ChildLinkedExternalOrderID { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public string AffiliateID { get; set; }
        public string AffiliateExternalID { get; set; }
        public string AffiliateCompany { get; set; }
        public string AffiliateType { get; set; }
        public double OrderTotal { get; set; }
        public double OrderTotalShipping { get; set; }
        public double OrderTotalTax { get; set; }
        public string CurrencyCode { get; set; }
        public string CouponCode { get; set; }
        public string SalesAssociate { get; set; }
        public string SalesAssociateNumber { get; set; }
        public double GiftCardAmount { get; set; }
        public string ServicesCreditShipDate { get; set; }
        public string CustomData1 { get; set; }
        public string CustomData2 { get; set; }
        public string CustomData3 { get; set; }
        public string CustomData4 { get; set; }
        public string CustomData5 { get; set; }
        public Customer Customer { get; set; }
        public List<CustomAttribute> CustomAttributes { get; set; }
        public List<OrderShippingAddress> OrderShippingAddresses { get; set; }
        public List<Payment> Payments { get; set; }
        public List<Item> Items { get; set; }
        public ShipmentLevelTax ShipmentLevelTax { get; set; }
        public List<Tender> Tenders { get; set; }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public string CrmID { get; set; }
        public string ExternalCustomerID { get; set; }
        public List<Emails> Emails { get; set; }
        public BillingAddress BillingAddress { get; set; }
    }

    public class Emails
    {
        public string Email { get; set; }
    }

    public class BillingAddress
    {
        public int AddressID { get; set; }
        public string ExternalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Company { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Country { get; set; }
        public List<PhoneNumber> PhoneNumbers { get; set; }
        public List<Item> Items { get; set; }
    }

    public class PhoneNumber
    {
        public string Phone { get; set; }
        public string Type { get; set; }
    }

    public class CustomAttribute
    {
        public int ID { get; set; }
        public string AttributeName { get; set; }
        public string Value { get; set; }
        public string Option { get; set; }
    }

    public class OrderShippingAddress
    {
        public int AddressID { get; set; }
        public string ExternalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Company { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Country { get; set; }
        public List<PhoneNumber> PhoneNumbers { get; set; }
        public List<Item> Items { get; set; }
    }

    public class Item
    {
        public string ItemID { get; set; }
        public string ItemType { get; set; }
        public string OrderItemType { get; set; }
        public string ItemStatusId { get; set; }
        public string ItemStatusDescription { get; set; }
        public string ItemCancelledReason { get; set; }
        public string ItemCancelledReasonCode { get; set; }
        public int Quantity { get; set; }
        public double ItemPrice { get; set; }
        public double ItemCost { get; set; }
        public double ItemTotal { get; set; }
        public double ItemShipping { get; set; }
        public string ItemShippingTracking { get; set; }
        public string ItemShippingCarrierName { get; set; }
        public string ItemShippingCarrierService { get; set; }
        public double? ItemCreditAmount { get; set; }
        public double? ItemDiscountDetailsTotal { get; set; }
        public double? ItemCouponAmount { get; set; }
        public double ItemTax { get; set; }
        public double ItemShippingTax { get; set; }
        public int ItemLineNumber { get; set; }
        public DateTime ItemTransactionDate { get; set; }
        public string SupplierName { get; set; }
        public bool ItemGiftWrap { get; set; }
        public double? ItemGiftWrapCost { get; set; }
        public string ItemPersonalization { get; set; }
        public string ItemCustomData1 { get; set; }
        public string ItemCustomData2 { get; set; }
        public string ItemCustomData3 { get; set; }
        public string ItemCustomData4 { get; set; }
        public string ItemCustomData5 { get; set; }

        public Product ItemProduct { get; set; }
        public ItemTaxAuthorities ItemTaxAuthorities { get; set; }
        public ItemDiscounts ItemDiscounts { get; set; }
        public string MerchPONumber { get; set; }
        public string GiftWrapTaxRate { get; set; }
        public string GiftWrapTaxAmount { get; set; }
        public object ReturnLocation { get; set; } 

        public string ReturnOption { get; set; }
        public string LineType { get; set; }
        public string ServiceTaxAuthorities { get; set; }

        public ExtensionAttributes ExtensionAttributes { get; set; }
    }


    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string SKU { get; set; }
        public string AlternateSKU { get; set; }
        public string UPC { get; set; }
        public int? OptionID { get; set; }
        public string OptionSKU { get; set; }
        public string OptionUPC { get; set; }
        public string OptionAlternateSKU { get; set; }
        public string OptionText { get; set; }
    }

    public class ItemTaxAuthorities
    {
        [JsonProperty("ItemTaxAuthorities")]
        public List<ItemTaxAuthority> TaxAuthorities { get; set; }
    }

    public class ItemTaxAuthority
    {
        public int ItemTaxAuthorityID { get; set; }
        public int ItemID { get; set; }
        public string TaxAuthName { get; set; }
        public int TaxAuthID { get; set; }
        public int TaxAuthZoneID { get; set; }
        public double TaxAuthAmount { get; set; }
        public double TaxAuthUnroundedAmount { get; set; }
        public bool TaxAuthIsVAT { get; set; }
        public string TaxAuthVATCode { get; set; }
        public double TaxAuthRate { get; set; }
        public int TaxAuthRuleID { get; set; }
        public int TaxAuthNumber { get; set; }
    }

    public class ItemDiscounts
    {
        [JsonProperty("ItemDiscounts")]
        public List<ItemDiscount> Discounts { get; set; }
    }

    public class ItemDiscount
    {
        public int ItemDiscountID { get; set; }
        public int ItemID { get; set; }
        public int ItemDiscNo { get; set; }
        public string ItemDiscName { get; set; }
        public string ItemDiscDesc { get; set; }
        public bool ItemDiscIsAtCost { get; set; }
        public double ItemDiscAmount { get; set; }
        public string ItemDiscLevel { get; set; }
        public bool ItemDiscIsLoyalty { get; set; }
        public bool ItemDiscIsEmployee { get; set; }
        public string ItemDiscAuthorizedBy { get; set; }
        public string ItemDiscAuthorizedByCaptureMethod { get; set; }
        public string ItemDiscPromoNo { get; set; }
        public string ItemDiscPromoName { get; set; }
        public string ItemDiscReasonCode { get; set; }
        public string ItemDiscReasonDesc { get; set; }
        public string ItemDiscGenInfo { get; set; }
        public string ItemDiscCouponNo { get; set; }

        // Ahora puede ser decimal o null
        public double? ItemDiscPercent { get; set; }
    }

    public class ExtensionAttributes
    {
        [JsonProperty("item_discount_percent_mivit")]
        public decimal? ItemDiscountPercentMivit { get; set; }
    }

    public class Payment
    {
        public int ID { get; set; }
        public int? AuthID { get; set; }
        public string TransactionType { get; set; }
        public double Amount { get; set; }
        public double? AmountCaptured { get; set; }
        public double? AmountFulFilled { get; set; }
        public double? AmountRemaining { get; set; }
        public DateTime CreateDate { get; set; }
        public string PaymentTender { get; set; }
        public string TypeCode { get; set; }
        public int TypeID { get; set; }
        public string AuthOrderNumber { get; set; }
        public string CardAuthCode { get; set; }
        public string RequestToken { get; set; }
        public string SettlementData { get; set; }
        public string CreditType { get; set; }
        public int? CreditID { get; set; }
        public string ItemID { get; set; }
        public string GiftCardNumber { get; set; }
        public string GiftCardPIN { get; set; }
        public string ProviderRefNum { get; set; }
        public string CardExp { get; set; }
        public string PaymentDisplay { get; set; }
    }

    public class ShipmentLevelTax
    {
        public double TotalTax { get; set; }
        public ItemTaxAuthorities ItemTaxAuthorities { get; set; }
    }

    public class Tender
    {
    }
}
