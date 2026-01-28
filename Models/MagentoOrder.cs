using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFTPFileProcessor.Models
{
    public class MagentoOrder
    {
        public string applied_rule_ids { get; set; }
        public string base_currency_code { get; set; }
        public decimal? base_discount_amount { get; set; }
        public decimal? base_discount_invoiced { get; set; }
        public decimal? base_grand_total { get; set; }
        public decimal? base_discount_tax_compensation_amount { get; set; }
        public decimal? base_discount_tax_compensation_invoiced { get; set; }
        public decimal? base_shipping_amount { get; set; }
        public decimal? base_shipping_discount_amount { get; set; }
        public decimal? base_shipping_discount_tax_compensation_amnt { get; set; }
        public decimal? base_shipping_incl_tax { get; set; }
        public decimal? base_shipping_invoiced { get; set; }
        public decimal? base_shipping_tax_amount { get; set; }
        public decimal? base_subtotal { get; set; }
        public decimal? base_subtotal_incl_tax { get; set; }
        public decimal? base_subtotal_invoiced { get; set; }
        public decimal? base_tax_amount { get; set; }
        public decimal? base_tax_invoiced { get; set; }
        public decimal? base_total_due { get; set; }
        public decimal? base_total_invoiced { get; set; }
        public decimal? base_total_invoiced_cost { get; set; }
        public decimal? base_total_paid { get; set; }
        public decimal? base_to_global_rate { get; set; }
        public decimal? base_to_order_rate { get; set; }
        public int billing_address_id { get; set; }
        public string created_at { get; set; }
        public string customer_dob { get; set; }
        public string customer_email { get; set; }
        public string customer_firstname { get; set; }
        public int customer_gender { get; set; }
        public int customer_group_id { get; set; }
        public int customer_id { get; set; }
        public int customer_is_guest { get; set; }
        public string customer_lastname { get; set; }
        public int customer_note_notify { get; set; }
        public decimal? discount_amount { get; set; }
        public string discount_description { get; set; }
        public decimal? discount_invoiced { get; set; }
        public int entity_id { get; set; }
        public string global_currency_code { get; set; }
        public decimal? grand_total { get; set; }
        public decimal? discount_tax_compensation_amount { get; set; }
        public decimal? discount_tax_compensation_invoiced { get; set; }
        public string increment_id { get; set; }
        public int is_virtual { get; set; }
        public string order_currency_code { get; set; }
        public string protect_code { get; set; }
        public int quote_id { get; set; }
        public decimal? shipping_amount { get; set; }
        public string shipping_description { get; set; }
        public decimal? shipping_discount_amount { get; set; }
        public decimal? shipping_discount_tax_compensation_amount { get; set; }
        public decimal? shipping_incl_tax { get; set; }
        public decimal? shipping_invoiced { get; set; }
        public decimal? shipping_tax_amount { get; set; }
        public string state { get; set; }
        public string status { get; set; }
        public string store_currency_code { get; set; }
        public int store_id { get; set; }
        public string store_name { get; set; }
        public decimal? store_to_base_rate { get; set; }
        public decimal? store_to_order_rate { get; set; }
        public decimal? subtotal { get; set; }
        public decimal? subtotal_incl_tax { get; set; }
        public decimal? subtotal_invoiced { get; set; }
        public decimal? tax_amount { get; set; }
        public decimal? tax_invoiced { get; set; }
        public decimal? total_due { get; set; }
        public decimal? total_invoiced { get; set; }
        public int total_item_count { get; set; }
        public decimal? total_paid { get; set; }
        public int total_qty_ordered { get; set; }
        public string updated_at { get; set; }
        public float weight { get; set; }
        public Item1[] items { get; set; }
        public Billing_Address billing_address { get; set; }
        public Payment payment { get; set; }
        public Status_Histories[] status_histories { get; set; }
        public Extension_Attributes extension_attributes { get; set; }
    }

    public class Billing_Address
    {
        public string address_type { get; set; }
        public string city { get; set; }
        public string country_id { get; set; }
        public string email { get; set; }
        public int entity_id { get; set; }
        public string fax { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public int parent_id { get; set; }
        public string postcode { get; set; }
        public string region { get; set; }
        public string region_code { get; set; }
        public int region_id { get; set; }
        public string[] street { get; set; }
        public string telephone { get; set; }
    }

    public class Extension_Attributes
    {
        public Shipping_Assignments[] shipping_assignments { get; set; }
        public Payment_Additional_Info[] payment_additional_info { get; set; }
        public Applied_Taxes[] applied_taxes { get; set; }
        public Item_Applied_Taxes[] item_applied_taxes { get; set; }
        public bool converting_from_quote { get; set; }
        public Tax[] taxes { get; set; }
        public Additional_Itemized_Taxes[] additional_itemized_taxes { get; set; }
        public object[] gift_cards { get; set; }
        public decimal? base_gift_cards_amount { get; set; }
        public decimal? gift_cards_amount { get; set; }
        public string gw_base_price { get; set; }
        public string gw_price { get; set; }
        public string gw_items_base_price { get; set; }
        public string gw_items_price { get; set; }
        public string gw_card_base_price { get; set; }
        public string gw_card_price { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string order_discount_percent_mivit { get; set; }
        public string order_discount_amount_mivit { get; set; }
        public string order_pickup_short_number { get; set; }
        public string crm_customer_id { get; set; }
        public string additional_people { get; set; }
        public string additional_telephone { get; set; }
    }

    public class Shipping_Assignments
    {
        public Shipping shipping { get; set; }
        public Item[] items { get; set; }
    }

    public class Shipping
    {
        public Address address { get; set; }
        public string method { get; set; }
        public Total total { get; set; }
    }

    public class Address
    {
        public string address_type { get; set; }
        public string city { get; set; }
        public string country_id { get; set; }
        public int customer_address_id { get; set; }
        public string email { get; set; }
        public int entity_id { get; set; }
        public string fax { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public int parent_id { get; set; }
        public string postcode { get; set; }
        public string region { get; set; }
        public string region_code { get; set; }
        public int region_id { get; set; }
        public string[] street { get; set; }
        public string telephone { get; set; }
    }

    public class Total
    {
        public decimal? base_shipping_amount { get; set; }
        public decimal? base_shipping_discount_amount { get; set; }
        public decimal? base_shipping_discount_tax_compensation_amnt { get; set; }
        public decimal? base_shipping_incl_tax { get; set; }
        public decimal? base_shipping_invoiced { get; set; }
        public decimal? base_shipping_tax_amount { get; set; }
        public decimal? shipping_amount { get; set; }
        public decimal? shipping_discount_amount { get; set; }
        public decimal? shipping_discount_tax_compensation_amount { get; set; }
        public decimal? shipping_incl_tax { get; set; }
        public decimal? shipping_invoiced { get; set; }
        public decimal? shipping_tax_amount { get; set; }
    }

    public class Payment_Additional_Info
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public class Applied_Taxes
    {
        public string code { get; set; }
        public string title { get; set; }
        public decimal? percent { get; set; }
        public decimal? amount { get; set; }
        public decimal? base_amount { get; set; }
    }

    public class Item_Applied_Taxes
    {
        public string type { get; set; }
        public Applied_Taxes1[] applied_taxes { get; set; }
        public int item_id { get; set; }
    }

    public class Applied_Taxes1
    {
        public string code { get; set; }
        public string title { get; set; }
        public decimal? percent { get; set; }
        public decimal? amount { get; set; }
        public decimal? base_amount { get; set; }
    }

    public class Tax
    {
        public int tax_id { get; set; }
        public int order_id { get; set; }
        public string code { get; set; }
        public string title { get; set; }
        public decimal? percent { get; set; }
        public decimal? amount { get; set; }
        public decimal? base_amount { get; set; }
        public decimal? base_real_amount { get; set; }
        public int priority { get; set; }
        public int position { get; set; }
        public int process { get; set; }
    }

    public class Additional_Itemized_Taxes
    {
        public int tax_item_id { get; set; }
        public int tax_id { get; set; }
        public string tax_code { get; set; }
        public decimal? tax_percent { get; set; }
        public decimal? amount { get; set; }
        public decimal? base_amount { get; set; }
        public decimal? real_amount { get; set; }
        public decimal? real_base_amount { get; set; }
        public string taxable_item_type { get; set; }
    }

    public class Item1
    {
        public decimal? amount_refunded { get; set; }
        public string applied_rule_ids { get; set; }
        public decimal? base_amount_refunded { get; set; }
        public decimal? base_discount_amount { get; set; }
        public decimal? base_discount_invoiced { get; set; }
        public decimal? base_discount_tax_compensation_amount { get; set; }
        public decimal? base_discount_tax_compensation_invoiced { get; set; }
        public decimal? base_original_price { get; set; }
        public decimal? base_price { get; set; }
        public decimal? base_price_incl_tax { get; set; }
        public decimal? base_row_invoiced { get; set; }
        public decimal? base_row_total { get; set; }
        public decimal? base_row_total_incl_tax { get; set; }
        public decimal? base_tax_amount { get; set; }
        public decimal? base_tax_invoiced { get; set; }
        public string created_at { get; set; }
        public decimal? discount_amount { get; set; }
        public decimal? discount_invoiced { get; set; }
        public decimal? discount_percent { get; set; }
        public decimal? free_shipping { get; set; }
        public decimal? discount_tax_compensation_amount { get; set; }
        public decimal? discount_tax_compensation_invoiced { get; set; }
        public int is_qty_decimal { get; set; }
        public int is_virtual { get; set; }
        public int item_id { get; set; }
        public string name { get; set; }
        public int no_discount { get; set; }
        public int order_id { get; set; }
        public decimal? original_price { get; set; }
        public decimal? price { get; set; }
        public decimal? price_incl_tax { get; set; }
        public int product_id { get; set; }
        public string product_type { get; set; }
        public int qty_canceled { get; set; }
        public int qty_invoiced { get; set; }
        public int qty_ordered { get; set; }
        public int qty_refunded { get; set; }
        public int qty_returned { get; set; }
        public int qty_shipped { get; set; }
        public int quote_item_id { get; set; }
        public decimal? row_invoiced { get; set; }
        public decimal? row_total { get; set; }
        public decimal? row_total_incl_tax { get; set; }
        public decimal? row_weight { get; set; }
        public string sku { get; set; }
        public int store_id { get; set; }
        public decimal? tax_amount { get; set; }
        public decimal? tax_invoiced { get; set; }
        public decimal? tax_percent { get; set; }
        public string updated_at { get; set; }
        public string weee_tax_applied { get; set; }
        public float weight { get; set; }
        public Extension_Attributes1 extension_attributes { get; set; }
    }

    public class Extension_Attributes1
    {
        public Itemized_Taxes[] itemized_taxes { get; set; }
        public string sku_id { get; set; }
        public decimal? item_discount_percent_mivit { get; set; }
        public decimal? item_discount_amount_mivit { get; set; }
        public decimal? item_discount_inc_tax { get; set; }
    }

    public class Itemized_Taxes
    {
        public int tax_item_id { get; set; }
        public int tax_id { get; set; }
        public int item_id { get; set; }
        public string tax_code { get; set; }
        public decimal? tax_percent { get; set; }
        public decimal? amount { get; set; }
        public decimal? base_amount { get; set; }
        public decimal? real_amount { get; set; }
        public decimal? real_base_amount { get; set; }
        public string taxable_item_type { get; set; }
    }

    public class Status_Histories
    {
        public string comment { get; set; }
        public string created_at { get; set; }
        public int entity_id { get; set; }
        public string entity_name { get; set; }
        public int? is_customer_notified { get; set; }
        public int is_visible_on_front { get; set; }
        public int parent_id { get; set; }
        public string status { get; set; }
    }
}
