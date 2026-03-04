using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AppraisalSystemUtility
{
    public static class ToModel
    {
        public static T DataRowToModel<T>(this DataRow Row)
        {
            Type TheType = typeof(T);
            T TheModel = (T)Activator.CreateInstance(TheType);
            foreach (var Prop in TheType.GetProperties())
            {
                Prop.SetValue(TheModel, Row[Prop.Name]);
            }

            return TheModel;
        }
    }
}
