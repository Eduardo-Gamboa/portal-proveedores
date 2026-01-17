namespace SupplierPortal.HttpSap.Models
{
    public class GoodReceiptResult
    {
        [JsonProperty("MaterialDocument")]
        public string MaterialDocument;

        [JsonProperty("MaterialDocumentItem")]
        public string MaterialDocumentItem;

        [JsonProperty("Material")]
        public string Material;

        [JsonProperty("Plant")]
        public string Plant;

        [JsonProperty("StorageLocation")]
        public string StorageLocation;

        [JsonProperty("Batch")]
        public string Batch;

        [JsonProperty("GoodsMovementType")]
        public string GoodsMovementType;

        [JsonProperty("QuantityInEntryUnit")]
        public double QuantityInEntryUnit;

        [JsonProperty("EntryUnit")]
        public string EntryUnit;

        [JsonProperty("IssuingOrReceivingPlant")]
        public string IssuingOrReceivingPlant;

        [JsonProperty("IssuingOrReceivingStorageLoc")]
        public string IssuingOrReceivingStorageLoc;

        [JsonProperty("PurchaseOrder")]
        public string PurchaseOrder;

        [JsonProperty("PurchaseOrderItem")]
        public string PurchaseOrderItem;

        [JsonProperty("Supplier")]
        public string Supplier;

        [JsonProperty("GoodsMovementRefDocType")]
        public string GoodsMovementRefDocType;

        [JsonProperty("IsAutomaticallyCreated")]
        public string IsAutomaticallyCreated;

        [JsonProperty("MaterialDocumentHeaderText")]
        public string MaterialDocumentHeaderText;

        [JsonProperty("ReferenceDocument")]
        public string ReferenceDocument;

        [JsonProperty("MaterialDocumentYear")]
        public string MaterialDocumentYear;

        [JsonProperty("CreationDate")]
        public DateTime CreationDate;

        [JsonProperty("GoodsMovementCode")]
        public string GoodsMovementCode;
    }
}
