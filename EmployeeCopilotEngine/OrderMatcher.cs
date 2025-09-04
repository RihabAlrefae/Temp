using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public class OrderMatcher
    {
        List<string> mutipleOrdersKeyWords = new List<string>();
        List<string> keyWords = new List<string>();
        List<string> stopWords = new List<string>();

        string _enginePath = string.Empty;
        string _orderDefinitionPath = string.Empty;

        public OrderMatcher(string enginePath, string orderDefinitionPath)
        {
            _enginePath = enginePath;
            _orderDefinitionPath = orderDefinitionPath;
        }

        private void PrepareEngine()
        {
            StreamReader streamReader = new StreamReader(_enginePath + @"\MULTIPLE_ORDER_KEY_WORDS.txt");

            while (!streamReader.EndOfStream)
            {
                mutipleOrdersKeyWords.AddRange(streamReader.ReadLine().ToLower().Split(','));
            }

            //Get the keywords
            streamReader = new StreamReader(_enginePath + @"\KEY_WORDS.txt");



            while (!streamReader.EndOfStream)
            {
                keyWords.Add(streamReader.ReadLine().ToLower().CleanString());
            }

            streamReader.Close();

            //Get the stopwords
            streamReader = new StreamReader(_enginePath + @"\STOP_WORDS.txt");



            while (!streamReader.EndOfStream)
            {
                stopWords.AddRange(streamReader.ReadLine().ToLower().Split(','));
            }
        }
        public List<MatchingResult> GetMatchedQuery(string query, List<OrderDefintion> orderDefintions, int maxMatch = 1)
        {
            PrepareEngine();

            List<MatchingResult> matchingResults = new List<MatchingResult>();

            //we will separate the expression into mutiple order if any

            string[] orderSeparators = mutipleOrdersKeyWords.ToArray();
            string[] subOrders = query.Split(orderSeparators, StringSplitOptions.None);


            foreach (string subOrder in subOrders)
            {
                Dictionary<string, MatchingResult> orderMatchingResults = new Dictionary<string, MatchingResult>();

                foreach (OrderDefintion systemOrder in orderDefintions)
                {
                    double matchedCount = 0;
                    double matchedKeyWordCount = 0;
                    double matched = 1;

                    foreach (string token in subOrder.Split(' '))
                    {
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            if (stopWords.IndexOf(token) == -1)
                            {
                                if (systemOrder.OrderExpression.ToLower().CleanString().IndexOf(token.ToLower().CleanString()) >= 0)
                                {
                                    matchedCount += matched;

                                    if (keyWords.IndexOf(token.ToLower().CleanString()) != -1)
                                    {
                                        matchedCount += 20;
                                        matchedKeyWordCount++;
                                    }
                                }
                            }
                        }
                    }


                    //Calculate the matching result
                    MatchingResult matchingResult = new MatchingResult();
                    matchingResult.QueryWordMatchingCount = matchedCount;
                    matchingResult.QueryKeyWordMatchingCount = matchedKeyWordCount;
                    int wordCount = 0;
                    foreach (string word in systemOrder.OrderExpression.Split(' '))
                    {
                        if (!string.IsNullOrWhiteSpace(word))
                        {
                            if (stopWords.IndexOf(word.ToLower()) == -1)
                            {
                                wordCount++;
                            }
                        }
                    }

                    matchingResult.QueryWordMatchingPerc = matchedCount / wordCount * 100;

                    matchingResult.OrderDefinition = systemOrder;

                    orderMatchingResults[systemOrder.OrderExpression] = matchingResult;
                }

                //var sortedDict = from entry in result orderby entry.Value.QueryWordMatchingPerc ascending select entry;

                var sortedOrderMatchingResults = orderMatchingResults.Where(x => x.Value.QueryWordMatchingCount > 0)
                    .OrderByDescending(p => p.Value.QueryKeyWordMatchingCount)
                    .ThenByDescending(p => p.Value.QueryWordMatchingPerc)
                                .ThenByDescending(p => p.Value.QueryWordMatchingCount);


                for (int i = 0; i < sortedOrderMatchingResults.Count(); i++)
                {
                    //get the orde code
                    string orderCode = sortedOrderMatchingResults.Skip(i).ToList().FirstOrDefault().Value.OrderDefinition.OrderCode;

                    if (matchingResults.FirstOrDefault(x => x.OrderDefinition.OrderCode == orderCode) == null)
                    {
                        //add it if not added before
                        matchingResults.Add(sortedOrderMatchingResults.Skip(i).ToList().FirstOrDefault().Value);
                    }

                    if (matchingResults.Count == maxMatch)
                    {
                        //get out if reached the max
                        break;
                    }
                }

                //Replace the order definitions by the actual data

                foreach (var order in matchingResults)
                {
                    order.OrderDefinition = new OrderFactory(_orderDefinitionPath, string.Empty, string.Empty).LoadOrderDefinition(order.OrderDefinition.OrderCode);
                }
            }

            //clear the repeated
            List<MatchingResult> clearedResult = new List<MatchingResult>();

            foreach (var item in matchingResults)
            {
                if (item.OrderDefinition != null)
                {
                    if (clearedResult.FirstOrDefault(i => i.OrderDefinition.OrderExpression == item.OrderDefinition.OrderExpression) == null)
                    {
                        clearedResult.Add(item);
                    }
                }
            }

            return clearedResult;
        }
    }
}
