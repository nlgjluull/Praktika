using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolEquipment12.AppData
{
    public class Connection
    {
        public static SchoolEquipmentEntities C;
        public static SchoolEquipmentEntities Context
        {
            get
            {
                if (C == null)
                {
                    C = new SchoolEquipmentEntities();
                }
                return C;
            }
        }

    }
}
