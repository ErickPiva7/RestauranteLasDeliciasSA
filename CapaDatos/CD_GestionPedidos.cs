using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_GestionPedidos
    {
        CD_Conexion cd_conexion = new CD_Conexion();
        public DataTable MtdConsultar()
        {
            string QueryConsultar = "Select * from tbl_Pedidos";
            SqlDataAdapter SqlAdap = new SqlDataAdapter(QueryConsultar, cd_conexion.MtdAbrirConexion());
            DataTable Dt = new DataTable();
            SqlAdap.Fill(Dt);
            cd_conexion.MtdCerrarConexion();
            return Dt;
        }
        public void MtdAgregarPedidos(DateTime Fecha, string MenuProducto, int Cantidad, double Precio, double PrecioTotal, double Propina, double TotalPedido)
        {
            string QueryAgregar = "Insert into tbl_Pedidos (Fecha, MenuProducto, Cantidad, Precio, PrecioTotal, Propina, TotalPedido) values (@Fecha, @MenuProducto, @Cantidad, @Precio, @PrecioTotal, @Propina, @TotalPedido)";
            SqlCommand cmd = new SqlCommand(QueryAgregar, cd_conexion.MtdAbrirConexion());
            cmd.Parameters.AddWithValue("@Fecha", Fecha);
            cmd.Parameters.AddWithValue("@MenuProducto", MenuProducto);
            cmd.Parameters.AddWithValue("@Cantidad", Cantidad);
            cmd.Parameters.AddWithValue("@Precio", Precio);
            cmd.Parameters.AddWithValue("@PrecioTotal", PrecioTotal);
            cmd.Parameters.AddWithValue("@Propina", Propina);
            cmd.Parameters.AddWithValue("@TotalPedido", TotalPedido);
            cmd.ExecuteNonQuery();
            cd_conexion.MtdCerrarConexion();
        }
        public void MtdEditarPedidos(int CodigoDePedido, DateTime Fecha, string MenuProducto, int Cantidad, double Precio, double PrecioTotal, double Propina, double TotalPedido)
        {
            string QueryAgregar = "Update tbl_Pedidos set Fecha=@Fecha, MenuProducto=@MenuProducto, Cantidad=@Cantidad, Precio=@Precio, PrecioTotal=@PrecioTotal, Propina=@Propina, TotalPedido=@TotalPedido where CodigoDePedido=@CodigoDePedido";
            SqlCommand cmd = new SqlCommand(QueryAgregar, cd_conexion.MtdAbrirConexion());
            cmd.Parameters.AddWithValue("@CodigoDePedido", CodigoDePedido);
            cmd.Parameters.AddWithValue("@Fecha", Fecha);
            cmd.Parameters.AddWithValue("@MenuProducto", MenuProducto);
            cmd.Parameters.AddWithValue("@Cantidad", Cantidad);
            cmd.Parameters.AddWithValue("@Precio", Precio);
            cmd.Parameters.AddWithValue("@PrecioTotal", PrecioTotal);
            cmd.Parameters.AddWithValue("@Propina", Propina);
            cmd.Parameters.AddWithValue("@TotalPedido", TotalPedido);
            cmd.ExecuteNonQuery();
            cd_conexion.MtdCerrarConexion();
        }
        public void MtdEliminarPedidos(int CodigoDePedido)
        {
            string QueryEliminar = "Delete from tbl_Pedidos where CodigoDePedido=@CodigoDePedido";
            SqlCommand cmd = new SqlCommand(QueryEliminar, cd_conexion.MtdAbrirConexion());
            cmd.Parameters.AddWithValue("@CodigoDePedido", CodigoDePedido);
            cmd.ExecuteNonQuery();
            cd_conexion.MtdCerrarConexion();
        }



    }

}
