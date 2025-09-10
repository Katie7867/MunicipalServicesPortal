using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace MunicipalServicesMvc.Extensions
{
    public  static class TempDataExtensions
    {
        public static void AddOk(this ITempDataDictionary tempData, string message)
           => Add(tempData, "Ok", message);

        public static void AddErr(this ITempDataDictionary tempData, string message)
            => Add(tempData, "Err", message);

        private static void Add(ITempDataDictionary tempData, string key, string message)
        {
            // if a stack already exists, append; else start a new stack
            var list = tempData[key] as List<string> ?? new List<string>();
            list.Add(message);
            tempData[key] = list;  // ASP.NET Core CookieTempDataProvider will JSON-serialize this
        }
    }
}
