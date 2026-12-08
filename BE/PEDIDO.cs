using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BE
{
    public class PEDIDO : IVerificarDigitos
    {
        public PEDIDO()
        {
			items = new List<ITEM_CARRITO> ();
        }

        private int id;
		public int Id
		{
			get { return id; }
			set { id = value; }
		}

		private DateTime fecha;
		public DateTime Fecha
		{
			get { return fecha; }
			set { fecha = value; }
		}

		private USUARIO cliente;
		public USUARIO Cliente
		{
			get { return cliente; }
			set { cliente = value; }
		}

		private List<ITEM_CARRITO> items;
		public List<ITEM_CARRITO> Items
		{
			get { return items; }
			set { items = value; }
		}

		private Decimal montoTotal;
		public Decimal MontoTotal
		{
			get { return montoTotal; }
			set { montoTotal = value; }
		}

		private string estado;
        public string Estado
		{
			get { return estado; }
			set { estado = value; }
		}

        private string dvh;
        public string Dvh
        {
            get { return dvh; }
            set { dvh = value; }
        }

        public string CalcularDVH()
        {
            string clienteId = "";
            if (Cliente != null)
            {
                clienteId = Cliente.Id.ToString();
            }

            string fechaStr = Fecha.ToString("yyyyMMddHHmmss");
            string montoStr = MontoTotal.ToString("0.00", CultureInfo.InvariantCulture);

            string hashFecha = SEGURIDAD.ENCRIPTADO.Hashear(fechaStr).Substring(0, 6);
            string hashCliente = SEGURIDAD.ENCRIPTADO.Hashear(clienteId).Substring(0, 6);
            string hashMonto = SEGURIDAD.ENCRIPTADO.Hashear(montoStr).Substring(0, 6);
            string hashEstado = SEGURIDAD.ENCRIPTADO.Hashear(Convert.ToString(Estado)).Substring(0, 6);

            string resultado = "Fecha:" + hashFecha + ";" +
                               "Cliente:" + hashCliente + ";" +
                               "MontoTotal:" + hashMonto + ";" +
                               "Estado:" + hashEstado;

            return resultado;
        }
    }
}