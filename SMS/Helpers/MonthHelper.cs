using SMS.Models.ViewModels.Helpers;
using System.Collections.Generic;

namespace SMS.Helpers
{
    public static class MonthHelper
    {
        public static List<ValuePairModel> GetMonths()
        {
            return new List<ValuePairModel>
            {
                new ValuePairModel{ Name = "June", Value = "June"},
                new ValuePairModel{ Name = "July", Value = "July"},
                new ValuePairModel{ Name = "August", Value = "August"},
                new ValuePairModel{ Name = "September", Value = "September"},
                new ValuePairModel{ Name = "October", Value = "October"},
                new ValuePairModel{ Name = "November", Value = "November"},
                new ValuePairModel{ Name = "December", Value = "December"},
                new ValuePairModel{ Name = "Januarye", Value = "January"},
                new ValuePairModel{ Name = "February", Value = "February"},
                new ValuePairModel{ Name = "March", Value = "March"},
                new ValuePairModel{ Name = "April", Value = "April"},
                new ValuePairModel{ Name = "May", Value = "May"},
            };
        }
    }
}
