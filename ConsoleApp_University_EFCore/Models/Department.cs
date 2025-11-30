using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_University_EFCore.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int InsId { get; set; }

        public DateTime HiringDate { get; set; }



    }
}
