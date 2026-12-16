using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFAPP6.Models;

namespace WPFAPP6
{
    internal class Helper
    {
        private static Computer_Fix_CompanyDBEntities _context;

        public static Computer_Fix_CompanyDBEntities GetContext()
        {
            if (_context == null)
            {
                _context = new Computer_Fix_CompanyDBEntities();
            }
            return _context;
        }
    }
}
