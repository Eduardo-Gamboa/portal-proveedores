using Newtonsoft.Json.Converters;

namespace SupplierPortal.Abstractions.Helpers
{
    public class DateFormatConverter : IsoDateTimeConverter
    {
        public DateFormatConverter(string format)
        {
            DateTimeFormat = format;
        }
    }
}
