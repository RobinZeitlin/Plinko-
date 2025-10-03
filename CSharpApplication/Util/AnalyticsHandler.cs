namespace CSharpApplication
{
    internal class AnalyticsHandler
    {
        List<float> data = new List<float>();

        public AnalyticsHandler() { }

        public void Analyze()
        {
            DebugLogger.Log("Analyzing...");
            DebugLogger.Log(GenerateChartUrl());

            data.Clear();
        }

        public void AddData(float _value)
        {
            data.Add(_value);
        }
        public string GenerateChartUrl()
        {
            // groups and sorts each group based on the value
            var groupedData = data.GroupBy(value => value).OrderBy(group => group.Key);

            // takes a list of values and builds a string
            string labels = string.Join(",", groupedData.Select(group => $"'{group.Key}'"));
            string values = string.Join(",", groupedData.Select(group => group.Count()));

            // url takes in arays of json objects
            return $"https://quickchart.io/chart?c={{type:'horizontalBar',data:{{labels:[{labels}],datasets:[{{label:'Count',data:[{values}],backgroundColor:'blue'}}]}}}}";
        }
    }
}
