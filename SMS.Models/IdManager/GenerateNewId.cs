using SMS.Models.IActiveInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Models.IdManager
{
    public static class GenerateNewId
    {
        private static readonly long fixkey = 637000000000000000;
        private static  long changekey = DateTime.UtcNow.Ticks - fixkey;

        public static string NextId
        {
            get
            {
                long original, values;
                do
                {
                    original =changekey;
                    long now = DateTime.UtcNow.Ticks - fixkey;
                    values = Math.Max(now, original + 1);
                }
                while (Interlocked.CompareExchange(ref changekey, values, original) != original);
                return values.ToString("");
            }
        }



        public static string GetNextValue(this IEntity entity)
        {
            return NextId.ToString();
        }
        //public static string GetNextValue(this IEntity entity, string id)
        //{
        //    return entity.PrifixKey() + (id ?? NextId);
        //}


    }

 }
