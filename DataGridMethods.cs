using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace SoftwarePackageFLOWMODEL
{
    class DataGridMethods
    {
        public List<T> GetDataFromDataGrid<T>(DataGrid DataGrid) where T : new()
        {
            List<T> Result = new List<T>();

            foreach (var Item in DataGrid.Items)
            {
                if (Item is T TypedItem)
                {
                    Result.Add(TypedItem);
                }
            }

            return Result;
        }
    }
}
