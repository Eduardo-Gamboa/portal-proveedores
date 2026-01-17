using Microsoft.AspNetCore.Components.Forms;

namespace SupplierPortal.Abstractions.Models
{
    public class PaymentComplementModel
    {
        public IBrowserFile? Xml { get; set; }
        public IBrowserFile? Pdf { get; set; }

        public bool IsValid { get { return Xml is not null && Pdf is not null && XmlDirty && Pdfdirty; } }

        public bool XmlDirty { get; set; } = false;
        public bool Pdfdirty { get; set; } = false;

        public void SetAllDirty()
        {
            XmlDirty = true;
            Pdfdirty = true;
        }

        public void Reset()
        {
            Xml = null;
            Pdf = null;
            XmlDirty = false;
            Pdfdirty = XmlDirty;
        }
    }
}
