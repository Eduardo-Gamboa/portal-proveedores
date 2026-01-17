namespace SupplierPortal.HttpSap.Models
{
    public class PurchaseResult
    {
        [JsonProperty("PurchaseOrder")]
        public string PurchaseOrder { get; set; }

        [JsonProperty("PurchaseOrderItem")]
        public string PurchaseOrderItem{ get; set; }

        [JsonProperty("PurchaseOrderItemText")]
        public string PurchaseOrderItemText{ get; set; }

        [JsonProperty("Material")]
        public string Material{ get; set; }

        [JsonProperty("CompanyCode")]
        public string CompanyCode{ get; set; }

        [JsonProperty("Plant")]
        public string Plant{ get; set; }

        [JsonProperty("PurchaseOrderQuantityUnit")]
        public string PurchaseOrderQuantityUnit{ get; set; }

        [JsonProperty("OrderPriceUnit")]
        public string OrderPriceUnit{ get; set; }

        [JsonProperty("OrderQuantity")]
        public double OrderQuantity{ get; set; }

        [JsonProperty("NetPriceAmount")]
        public double NetPriceAmount{ get; set; }

        [JsonProperty("Batch")]
        public string Batch{ get; set; }

        [JsonProperty("TaxCode")]
        public string TaxCode{ get; set; }

        [JsonProperty("ManufacturerPartNmbr")]
        public string ManufacturerPartNmbr{ get; set; }

        [JsonProperty("SupplierMaterialNumber")]
        public string SupplierMaterialNumber{ get; set; }

        [JsonProperty("StorageLocation")]
        public string StorageLocation{ get; set; }

        [JsonProperty("NetAmount")]
        public double NetAmount{ get; set; }

        [JsonProperty("PurchaseOrderItemCategory")]
        public string PurchaseOrderItemCategory{ get; set; }

        [JsonProperty("AccountAssignmentCategory")]
        public string AccountAssignmentCategory{ get; set; }

        [JsonProperty("IsCompletelyDelivered")]
        public string IsCompletelyDelivered{ get; set; }

        [JsonProperty("IsFinallyInvoiced")]
        public bool IsFinallyInvoiced{ get; set; }

        [JsonProperty("IsReturnsItem")]
        public bool IsReturnsItem { get; set; }

        [JsonProperty("PurchaseOrderType")]
        public string PurchaseOrderType{ get; set; }

        [JsonProperty("CreationDate")]
        public string CreationDate{ get; set; }

        [JsonProperty("PurchaseOrderDate")]
        public DateTime PurchaseOrderDate{ get; set; }

        [JsonProperty("Supplier")]
        public string Supplier{ get; set; }

        [JsonProperty("PurchasingGroup")]
        public string PurchasingGroup{ get; set; }

        [JsonProperty("PurchasingOrganization")]
        public string PurchasingOrganization{ get; set; }

        [JsonProperty("PurchasingProcessingStatus")]
        public string PurchasingProcessingStatus{ get; set; }

        [JsonProperty("PurchaseContract")]
        public string PurchaseContract{ get; set; }

        [JsonProperty("ScheduleLine")]
        public string ScheduleLine{ get; set; }

        [JsonProperty("ScheduleLineDeliveryDate")]
        public DateTime ScheduleLineDeliveryDate{ get; set; }

        [JsonProperty("ScheduleLineOrderQuantity")]
        public string ScheduleLineOrderQuantity{ get; set; }

        [JsonProperty("OpenPurchaseOrderQuantity")]
        public string OpenPurchaseOrderQuantity{ get; set; }

        [JsonProperty("ScheduleLineOrderDate")]
        public string ScheduleLineOrderDate{ get; set; }

        [JsonProperty("Status")]
        public string Status { get; set; }

        [JsonProperty("NetPriceQuantity")]
        public double NetPriceQuantity { get; set; }
    }
}
