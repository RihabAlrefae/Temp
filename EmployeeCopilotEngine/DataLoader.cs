using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class DataLoader
    {

        public DataLoader() { }

        public List<OrderDefintion> LoadDiscussionStartOrders(string orderDefinitionPath)
        {
            var orders = new List<OrderDefintion>();
            //loop on all files in the path to load the orders expressions
            foreach (string filePath in Directory.GetFiles(orderDefinitionPath))
            {
                StreamReader streamReader = new StreamReader(filePath);

                string orderCode = streamReader.ReadLine();//First line is the order code
                                                           //loop to real all order expressions
                while (!streamReader.EndOfStream)
                {
                    var line = streamReader.ReadLine();
                    orders.Add(new OrderDefintion { OrderExpression = line, OrderCode = orderCode });
                }

                streamReader.Close();
            }
            return orders;
        }
    }
}