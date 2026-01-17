using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace SupplierPortal.Abstractions.Helpers
{
    /// <summary>
    /// Clase auxiliar para el manejo de cadenas
    /// </summary>
    public static class ExtensionStrings
    {
        public static string CleanFileName(this string fileName)
        {                        
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c.ToString(), "");
            }
            return fileName;
        }
        public static string GetRandomToken()
        {
            byte[] randomBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

           return Convert.ToBase64String(randomBytes).Replace("/", "_").Replace("+", "-");
        }
        public static bool IsEmail(this string? input)
        {
            if (string.IsNullOrEmpty(input))
                return false;
            string regex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(input, regex);
        }
        /// <summary>
        /// Formateo de la url de clientes
        /// </summary>
        /// <param name="inputString">cadena de entrada.</param>
        /// <returns></returns>
        public static string PathURLFormat(this string inputString)
        {
            string lastChar = inputString.Substring(inputString.Length - 1, 1);
            if (lastChar == "/") return inputString;
            else return $"{inputString}/";
        }
        /// <summary>
        /// Converite una cadena en un objeto.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="inputString">cadena de entrada.</param>
        /// <returns></returns>
        public static T? ConvertJsonToObject<T>(this string? inputString)
        {
            if (String.IsNullOrEmpty(inputString))
                return default;
            try
            {
                return JsonConvert.DeserializeObject<T>(inputString);
            }
            catch
            {
                return default;
            }
        }

        /// <summary>
        /// Convierte un objeto en una cadena
        /// </summary>
        /// <param name="inputObject">The input object.</param>
        /// <returns></returns>
        public static string ConvertObjectToJson(this object inputObject)
        {
            if (inputObject == null)
                return "";
            return JsonConvert.SerializeObject(inputObject);
        }

        /// <summary>
        /// Searches the element in XML.
        /// </summary>
        /// <param name="comprobante">The comprobante.</param>
        /// <param name="element">The element.</param>
        /// <param name="attribute">The attribute.</param>
        /// <param name="attributeInElement">if set to <c>true</c> [attribute in element].</param>
        /// <returns></returns>
        public static string SearchElementInXml(this byte[] comprobante, string element, string attribute, bool attributeInElement = false)
        {
            //Cargamos el documento xml generado en bytes en memoria para evitar el acceso a disco
            using (Stream loXmlStream = new MemoryStream(comprobante))
            {
                using (XmlTextReader loLector = new XmlTextReader(loXmlStream))
                {
                    if (loLector.Read())
                    {
                        //Buscando el inicio de los datos "ns:WebServiceError"
                        while ((loLector.Name != element.Trim()))
                        {
                            if (!loLector.Read())
                            {
                                //No hubo error                                   
                                return "@error";
                            }
                        }
                        if (attributeInElement)
                        {
                            return loLector.ReadElementString(element);
                        }
                        else
                        {
                            return loLector.GetAttribute(attribute);
                        }
                    }
                    else
                    {
                        //El documento XML está vacio                         
                        return "@error";
                    }
                }
            }
        }
        /// <summary>
        /// Determines whether [is XML file].
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <returns>
        ///   <c>true</c> if [is XML file] [the specified buffer]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsXmlFile(this byte[] buffer)
        {
            try
            {
                ConvertArrayByteToString(buffer);
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// Converts the array byte to string.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <returns></returns>
        public static string ConvertArrayByteToString(this byte[] buffer)
        {
            using (var memoryStream = new System.IO.MemoryStream(buffer))
            {
                using (var streamReader = new System.IO.StreamReader(memoryStream))
                {
                    return XDocument.Load(streamReader).ToString();
                }
            }
        }
        /// <summary>
        /// Convertirs the string XML reader.
        /// </summary>
        /// <param name="inputString">The input string.</param>
        /// <returns></returns>
        public static XmlReader ConvertirStringXmlReader(this string inputString)
        {
            var xmlReaderSettings = new XmlReaderSettings { ConformanceLevel = ConformanceLevel.Fragment, IgnoreWhitespace = true, IgnoreComments = true };
            var xmlReader = XmlReader.Create(new StringReader(inputString), xmlReaderSettings);
            xmlReader.Read();
            return xmlReader;
        }
        /// <summary>
        /// Gets the bytes.
        /// </summary>
        /// <param name="inputString">The input string.</param>
        /// <returns></returns>
        public static byte[] GetBytes(this string inputString)
        {
            return  Encoding.UTF8.GetBytes(inputString);
        }
        public static string GetString(this byte[] buffer)
        {
            return Encoding.UTF8.GetString(buffer);
        }
        public static string GetString(this Stream buffer)
        {
            using (var memoryStream = new MemoryStream())
            {
                buffer.CopyToAsync(memoryStream).GetAwaiter().GetResult();
                return GetString( memoryStream.ToArray());                
            }
           
        }
        public static byte[] GetBytes(this Stream buffer)
        {
            using (var memoryStream = new MemoryStream())
            {
                buffer.CopyToAsync(memoryStream).ConfigureAwait(false);
                return memoryStream.ToArray();
            }

        }
        /// <summary>
        /// Converts to base64.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <returns></returns>
        public static string ToBase64(this byte[] buffer)
        {
            if (buffer == null)
                return "";
            return Convert.ToBase64String(buffer);
        }
        /// <summary>
        /// Converts to boolean.
        /// </summary>
        /// <param name="inputString">The input string.</param>
        /// <returns></returns>
        public static bool ToBoolean(this string inputString)
        {
            if (inputString == null)
                return false;
            switch(inputString.ToLower ())
            {
                case "true": return true;
                case "1": return true;
                case "false": return false;
                case "0": return false;
                default: return false;
            }
        }
        /// <summary>
        /// Converts the XML to obtect.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input.</param>
        /// <returns></returns>
        public static T? ConvertXMLToObtect<T>(this string input)
        {
            return ConvertXMLToObtect<T>(input.GetBytes());
        }
        /// <summary>
        /// Converts the byte to obtect.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="buffer">The buffer.</param>
        /// <returns></returns>
        public static T? ConvertXMLToObtect<T>(this byte[] buffer)
        {
            try
            {
                System.Xml.Serialization.XmlSerializer xmlSerializer;
                System.Xml.XmlReader xmlReader;
                string outputString;
                if (buffer == null)
                {
                    return default;
                }
                //Obtenemos la informacion del cliente serializada
                //Obtenemos el objeto de serializacion
                xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
                //Obtenemos el archivo xml de la serializacion
                outputString = buffer.ConvertArrayByteToString();
                //Leemos el archivos xml
                xmlReader = outputString.ConvertirStringXmlReader();
                //Instanciamos la clase del archivo xml
                return (T)xmlSerializer.Deserialize(xmlReader);
            }catch
            {
                return default;
            }
        }
        /// <summary>
        /// Gets the MD5 hash.
        /// </summary>
        /// <param name="input">cadena de entrada.</param>
        /// <returns></returns>
        public static string GetMd5Hash(this string input)
        {
            // Convertir la cadena de entrada a un arreglo de bytes
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(input);
                // Calcular el hash
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                // Convertir el hash a formato hexadecimal
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // 'x2' para formato hexadecimal
                }

                return sb.ToString();
            }
        }
        public static bool IsNumeric(this string value)
        {
            return Double.TryParse(value, out double result);
        }
    }
}
