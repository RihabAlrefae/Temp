using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class OrderFactory
    {
        string _orderDefinitionPath = string.Empty;
        string _lookupPath = string.Empty;
        string _htmlTemplatesPath = string.Empty;
        public OrderFactory(string orderDefinitionPath, string lookupPath, string htmlTemplatesPath)
        {
            _orderDefinitionPath = orderDefinitionPath;
            _lookupPath = lookupPath;
            _htmlTemplatesPath = htmlTemplatesPath;
        }
        public GeneralOrderFactory GetOrderFactory(OrderDefintion orderDefintion)
        {
            switch (orderDefintion.OrderCode)
            {
                case EngineConstants.OrderCodes.LAND_ENQUIRY:
                    return new GeneralOrderFactory(orderDefintion, _lookupPath, _htmlTemplatesPath);
                default:
                    return new GeneralOrderFactory(orderDefintion, _lookupPath, _htmlTemplatesPath);
            }
        }

        public OrderDefintion LoadOrderDefinition(string orderCode)
        {
            string fileName = _orderDefinitionPath + orderCode + ".json";

            OrderDefintion orderDefintion = null;

            if (File.Exists(fileName))
            {
                StreamReader streamReader = new StreamReader(_orderDefinitionPath + orderCode + ".json");

                string jsonText = streamReader.ReadToEnd();

                streamReader.Close();

                orderDefintion = JsonConvert.DeserializeObject<OrderDefintion>(jsonText);
            }

            return orderDefintion;

        }
    }
}
