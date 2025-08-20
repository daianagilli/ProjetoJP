using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoJP2._15._08
{
    public class Conexao
    {

        public SqlConnection conn = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=ProjetoJP;Data Source=DESKTOP-JHONATA\\SQLEXPRESS");
        //public SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\daiana.gilli\\Documents\\MeuBanco\\BancoJP.mdf;Integrated Security=True;Connect Timeout=30");
         public void Conectar()
         {
            conn.Open();
         }

         public void Desconectar()
         {
            conn.Close();
         }
       
    }
}
