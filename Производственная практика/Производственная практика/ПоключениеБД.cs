
using System.Data.SqlClient;

namespace Производственная_практика
{
    public static class ПодключениеБД
    {
        private static string строкаПодключения =
    @"Data Source=DESKTOP-AONC88M\SQLEXPRESS01;
      Initial Catalog=ПП; 
      Integrated Security=True;
      TrustServerCertificate=True;";

        public static SqlConnection ПолучитьПодключение()
        {
            return new SqlConnection(строкаПодключения);
        }
    }
}
