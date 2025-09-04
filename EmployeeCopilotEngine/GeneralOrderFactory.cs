using HtmlAgilityPack;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;

using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class GeneralOrderFactory
    {
        string _lookupPath = string.Empty;
        string _htmlTemplatesPath = string.Empty;
        public GeneralOrderFactory(string LookupPath, string htmlTemplatesPath)
        {
            _lookupPath = LookupPath;
            _htmlTemplatesPath = htmlTemplatesPath;
        }
        public OrderDefintion OrderDefintion { get; set; }

        public GeneralOrderFactory(OrderDefintion orderDefintion, string LookupPath, string htmlTemplatesPath)
        {
            this.OrderDefintion = orderDefintion;
            _lookupPath += LookupPath;
            _htmlTemplatesPath = htmlTemplatesPath;
        }

        public List<OrderParameterDefinition> FillInOrderParamters(OrderDefintion orderDefintion)
        {
            List<OrderParameter> orderParameters = new List<OrderParameter>();

            foreach (OrderParameterDefinition orderParameterDef in orderDefintion.OrderParameters)
            {
                OrderParameter orderParameter = new OrderParameter();

                switch (orderParameterDef.Type)
                {
                    case OrderParamterType.Normal:
                        Regex regex = new Regex(orderParameterDef.Format);
                        MatchCollection matches = regex.Matches(orderDefintion.OrderExpression.Replace(" / ", "/").Replace(" - ", "-").Replace(" -", "-").Replace("- ", ""));

                        if (matches != null & matches.Count > 0)
                        {
                            orderParameter.ParameterValue = matches[0].Value;
                            orderParameter.ParameterCode = orderParameterDef.Code;
                            orderParameter.IsReady = true;
                            orderParameters.Add(orderParameter);
                        }
                        else if(!string.IsNullOrEmpty(orderParameterDef.DefaultValue))
                        {
                            orderParameter.ParameterValue = orderParameterDef.DefaultValue;
                            orderParameter.ParameterCode = orderParameterDef.Code;
                            orderParameter.IsReady = true;
                            orderParameters.Add(orderParameter);
                        }

                        break;

                    case OrderParamterType.Lookup:
                        List<string> lookupValues = new List<string>();
                        StreamReader streamReader = null;
                        //read the lookup based on the value
                        switch (Enum.Parse(typeof(LookupCode), orderParameterDef.LookupCode))
                        {
                            case LookupCode.AREAS:
                                streamReader = new StreamReader(_lookupPath + "Areas.txt");
                                break;
                            case LookupCode.PROCEDURES:
                                streamReader = new StreamReader(_lookupPath + "Procedures.txt");
                                break;
                            case LookupCode.DURATIONS:
                                streamReader = new StreamReader(_lookupPath + "Durations.txt");
                                break;
                        }
                        while (!streamReader.EndOfStream)
                        {
                            lookupValues.Add(streamReader.ReadLine().CleanString());
                        }
                        streamReader.Close();
                        //Match the value
                        foreach (string lookupValue1 in lookupValues)
                        {
                            string lookupValue = lookupValue1.Split('|')[0];
                            if (orderDefintion.OrderExpression.CleanString().Replace(" ", "").Replace("ال", "").IndexOf(lookupValue.CleanString().Replace(" ", "").Replace("ال", ""), StringComparison.OrdinalIgnoreCase) != -1)
                            {
                                orderParameter.ParameterValue = lookupValue1.Split('|')[1];
                                orderParameter.ParameterCode = orderParameterDef.Code;
                                orderParameter.IsReady = true;
                                orderParameters.Add(orderParameter);
                                break;
                            }
                            else if (!string.IsNullOrEmpty(orderParameterDef.DefaultValue))
                            {
                                orderParameter.ParameterValue = orderParameterDef.DefaultValue;
                                orderParameter.ParameterCode = orderParameterDef.Code;
                                orderParameter.IsReady = true;
                                orderParameters.Add(orderParameter);
                            }
                        }
                        break;

                }

                orderParameterDef.GeneratedOrderParameter = orderParameter;
            }

            return orderDefintion.OrderParameters;
        }

        public List<OrderParameterDefinition> FillInOrderParamters(OrderDefintion orderDefintion, string parentOrder, string encyptionKey)
        {
            //first decrypt the parent order
            string parentOrderJson = new EncrypterEngine().DecryptString(parentOrder, encyptionKey);

            OrderQueryFilter parentOrderDefintion = JsonConvert.DeserializeObject<OrderQueryFilter>(parentOrderJson);

            foreach (OrderParameterDefinition orderParameterDef in orderDefintion.OrderParameters)
            {
                OrderParameter orderParameter = new OrderParameter();
                string matchedOrderParamter = parentOrderDefintion.Filters.FirstOrDefault(p => p.Key == orderParameterDef.Code).Value;

                if (matchedOrderParamter != null)
                {
                    orderParameter.ParameterValue = matchedOrderParamter;
                    orderParameter.ParameterCode = orderParameterDef.Code;
                    orderParameter.IsReady = true;

                    orderParameterDef.GeneratedOrderParameter = orderParameter;
                }
                else if(!string.IsNullOrEmpty(orderParameterDef.DefaultValue) && orderParameterDef.IsRequired)
                {
                    orderParameter.ParameterValue = orderParameterDef.DefaultValue;
                    orderParameter.ParameterCode = orderParameterDef.Code;
                    orderParameter.IsReady = true;

                    orderParameterDef.GeneratedOrderParameter = orderParameter;
                }

            }

            return orderDefintion.OrderParameters;
        }

        public string EncryptOrder(OrderDefintion orderDefintion, string orderId, string encryptionKey)
        {
            DataTable result = new DataTable();

            result.Columns.Add("Column1");
            result.Columns.Add("Column2");

            result.Rows.Add("Sale", "10/2024");

            StreamReader streamReader = new StreamReader(_htmlTemplatesPath + orderDefintion.OrderCode + "_Template.html");
            string html = streamReader.ReadToEnd();
            streamReader.Close();
            //Replace the values
            //Encrypt the order and set the attribute
            string encryptedValue = new EncrypterEngine().EncryptString(orderDefintion.ToString(), encryptionKey);
            //return the filled in HTML
            html = FillInHTMLData(html, orderId, encryptedValue);

            return html;
        }

        public string FillInHTMLData(string html, string orderId, string orderEncryptedValue)
        {
            HtmlDocument doc = new HtmlDocument();

            doc.LoadHtml(html);

            string main_div_attr = "main";
            string main_div_value_true = "true";

            HtmlNode mainDivNode = doc.DocumentNode.SelectSingleNode($"//*[@{main_div_attr}='{main_div_value_true}']");

            mainDivNode.Attributes.Add("order", orderEncryptedValue);

            mainDivNode.Attributes.Add("id", orderId);

            return doc.DocumentNode.InnerHtml;
        }
    }
}
