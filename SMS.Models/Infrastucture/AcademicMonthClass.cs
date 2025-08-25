using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.Infrastucture
{
    public class AcademicMonthClass
    {
        //singleton class
        private static AcademicMonthClass _instance;

        private static DataTable _monthtable = null;

        protected AcademicMonthClass()
        {

        }

        public static AcademicMonthClass Instance()
        {
            if (_instance == null)
                _instance = new AcademicMonthClass();

            return _instance;
        }

        public DataTable setAcademicMonth(string academicyear)
        {
            String[] academicyr = academicyear.Split('-');

            if (_monthtable == null)
            {
                _monthtable = new DataTable();
                _monthtable.Columns.Add("month", typeof(string));
                _monthtable.Columns.Add("id", typeof(int));
            }
            _monthtable.Rows.Clear();

            _monthtable.Rows.Add("June " + academicyr[0], 0);
            _monthtable.Rows.Add("July " + academicyr[0], 1);
            _monthtable.Rows.Add("August " + academicyr[0], 2);
            _monthtable.Rows.Add("September " + academicyr[0], 3);
            _monthtable.Rows.Add("October " + academicyr[0], 4);
            _monthtable.Rows.Add("November " + academicyr[0], 5);
            _monthtable.Rows.Add("December " + academicyr[0], 6);
            _monthtable.Rows.Add("January " + academicyr[1], 7);
            _monthtable.Rows.Add("February " + academicyr[1], 8);
            _monthtable.Rows.Add("March " + academicyr[1], 9);
            _monthtable.Rows.Add("April " + academicyr[1], 10);
            _monthtable.Rows.Add("May " + academicyr[1], 11);

            return _monthtable;


        }


        public DataTable setAcademicMonth(List<string> monthlist, string academicyear)
        {
            String[] academicyr = academicyear.Split('-');

            if (_monthtable != null)
            {
                _monthtable.Rows.Clear();
                _monthtable = null;
            }
            _monthtable = new DataTable();
            _monthtable.Columns.Add("month", typeof(string));
            _monthtable.Columns.Add("id", typeof(int));

            foreach (string strmonth in monthlist)
            {
                switch (strmonth)
                {
                    case "June":
                        _monthtable.Rows.Add("June " + academicyr[0], 0);
                        break;
                    case "July":
                        _monthtable.Rows.Add("July " + academicyr[0], 1);
                        break;
                    case "August":
                        _monthtable.Rows.Add("August " + academicyr[0], 2); break;
                    case "September":
                        _monthtable.Rows.Add("September " + academicyr[0], 3); break;
                    case "October":
                        _monthtable.Rows.Add("October " + academicyr[0], 4); break;
                    case "November":
                        _monthtable.Rows.Add("November " + academicyr[0], 5); break;
                    case "December":
                        _monthtable.Rows.Add("December " + academicyr[0], 6); break;
                    case "January":
                        _monthtable.Rows.Add("January " + academicyr[1], 7); break;
                    case "February":
                        _monthtable.Rows.Add("February " + academicyr[1], 8); break;
                    case "March":
                        _monthtable.Rows.Add("March " + academicyr[1], 9); break;
                    case "April":
                        _monthtable.Rows.Add("April " + academicyr[1], 10); break;
                    case "May":
                        _monthtable.Rows.Add("May " + academicyr[1], 11); break;

                }


            }

            return _monthtable;
        }

        public string getNextAcademicMonth(string month, string academicyear)
        {
            string nextmonth = "";
            setAcademicMonth(academicyear);

            if (month == "")
            {
                nextmonth = _monthtable.Rows[0][0].ToString();
            }
            else
            {
                DataRow row = _monthtable.AsEnumerable().Where(r => r.Field<string>("month").Equals(month)).DefaultIfEmpty(null).FirstOrDefault();

                if (row != null)
                {
                    int id = Convert.ToInt32(row[1]);
                    id = id + 1;//set the next id value for month to be retrieved
                    DataRow row2 = _monthtable.AsEnumerable().Where(r => r.Field<int>("id").Equals(id)).DefaultIfEmpty(null).FirstOrDefault();
                    if (row2 != null)
                        nextmonth = row2[0].ToString();
                    else
                        nextmonth = "";
                }
                else
                    nextmonth = "";
            }


            return nextmonth;
        }

        public string getSeriesofMonth(string tomonth, string academicyear)
        {

            setAcademicMonth(academicyear);
            StringBuilder strbldr = new StringBuilder();

            //get the id of the current tomonth variable
            DataRow row = _monthtable.AsEnumerable().Where(r => r.Field<string>("month").Equals(tomonth)).DefaultIfEmpty(null).FirstOrDefault();
            if (row != null)
            {
                int id = Convert.ToInt32(row[1]);

                var rows = _monthtable.AsEnumerable().Where(r => r.Field<int>("id") <= id);

                foreach (DataRow rs in rows)
                {
                    if (strbldr.Length == 0)
                        strbldr.Append("'" + rs[0].ToString().Split(' ')[0] + "'");
                    else
                        strbldr.Append(",'" + rs[0].ToString().Split(' ')[0] + "'");
                }



            }

            return strbldr.ToString();
        }

        public string getSeriesofMonth(string tomonth, string excludemonth, string academicyear)
        {

            setAcademicMonth(academicyear);
            StringBuilder strbldr = new StringBuilder();

            //get the id of the current tomonth variable
            DataRow row = _monthtable.AsEnumerable().Where(r => r.Field<string>("month").Equals(tomonth)).DefaultIfEmpty(null).FirstOrDefault();
            if (row != null)
            {
                int id = Convert.ToInt32(row[1]);

                var rows = _monthtable.AsEnumerable().Where(r => r.Field<int>("id") <= id);

                foreach (DataRow rs in rows)
                {
                    if (rs[0].ToString().Split(' ')[0].Equals(excludemonth))
                    {
                        //donot add excluded month in fees month
                    }
                    else
                    {
                        if (strbldr.Length == 0)
                            strbldr.Append("'" + rs[0].ToString().Split(' ')[0] + "'");
                        else
                            strbldr.Append(",'" + rs[0].ToString().Split(' ')[0] + "'");
                    }
                }



            }

            return strbldr.ToString();
        }

        public List<string> getSeriesofMonthList(string tomonth, string excludemonth, string academicyear)
        {

            setAcademicMonth(academicyear);
            List<string> monthslist = new List<string>();

            //get the id of the current tomonth variable
            DataRow row = _monthtable.AsEnumerable().Where(r => r.Field<string>("month").Equals(tomonth)).DefaultIfEmpty(null).FirstOrDefault();
            if (row != null)
            {
                int id = Convert.ToInt32(row[1]);

                var rows = _monthtable.AsEnumerable().Where(r => r.Field<int>("id") <= id);

                foreach (DataRow rs in rows)
                {
                    if (rs[0].ToString().Split(' ')[0].Equals(excludemonth))
                    {
                        //donot add excluded month in fees month
                    }
                    else
                    {
                        monthslist.Add(rs[0].ToString().Split(' ')[0]);
                    }
                }



            }

            return monthslist;
        }

        public List<string> getSeriesofMonthList(string excludemonth, string academicyear)
        {

            setAcademicMonth(academicyear);
            List<string> monthslist = new List<string>();


            foreach (DataRow rs in _monthtable.Rows)
            {
                if (rs[0].ToString().Split(' ')[0].Equals(excludemonth))
                {
                    //donot add excluded month in fees month
                }
                else
                {
                    monthslist.Add(rs[0].ToString().Split(' ')[0]);
                }

            }

            return monthslist;
        }

        public string getSeriesofMonthAll(string academicyear)
        {
            setAcademicMonth(academicyear);
            StringBuilder strbldr = new StringBuilder();

            foreach (DataRow rs in _monthtable.Rows)
            {
                if (strbldr.Length == 0)
                    strbldr.Append("'" + rs[0].ToString().Split(' ')[0] + "'");
                else
                    strbldr.Append(",'" + rs[0].ToString().Split(' ')[0] + "'");
            }

            return strbldr.ToString();


        }

        public string getSeriesofMonthAll(string excludemonth, string academicyear)
        {
            setAcademicMonth(academicyear);
            StringBuilder strbldr = new StringBuilder();

            foreach (DataRow rs in _monthtable.Rows)
            {
                if (rs[0].ToString().Split(' ')[0].Equals(excludemonth))
                {
                    //donot add excluded month in fees month
                }
                else
                {
                    if (strbldr.Length == 0)
                        strbldr.Append("'" + rs[0].ToString().Split(' ')[0] + "'");
                    else
                        strbldr.Append(",'" + rs[0].ToString().Split(' ')[0] + "'");
                }
            }

            return strbldr.ToString();


        }

    }

}
