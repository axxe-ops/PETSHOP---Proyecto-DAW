using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class PRODUCTO : IVerificarDigitos
    {
		private int id;
		public int Id
		{
			get { return id; }
			set { id = value; }
		}

		private string  nombre;
		public string  Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}


		private string tipo;
		public string Tipo
		{
			get { return tipo; }
			set { tipo = value; }
		}

		private Decimal precio;
		public Decimal Precio
		{
			get { return precio; }
			set { precio = value; }
		}

		private int stockActual;
		public int StockActual
		{
			get { return stockActual; }
			set { stockActual = value; }
		}

		private int stockMinimo;
		public int StockMinimo
		{
			get { return stockMinimo; }
			set { stockMinimo = value; }
		}

        private string dvh;
        public string Dvh
        {
            get { return dvh; }
            set { dvh = value; }
        }

        public string CalcularDVH()
        {
            string precioStr = Precio.ToString("0.00", CultureInfo.InvariantCulture);

            string hashNombre = SEGURIDAD.ENCRIPTADO.Hashear(Convert.ToString(Nombre)).Substring(0, 6);
            string hashTipo = SEGURIDAD.ENCRIPTADO.Hashear(Convert.ToString(Tipo)).Substring(0, 6);
            string hashPrecio = SEGURIDAD.ENCRIPTADO.Hashear(precioStr).Substring(0, 6);
            string hashStockActual = SEGURIDAD.ENCRIPTADO.Hashear(StockActual.ToString()).Substring(0, 6);
            string hashStockMinimo = SEGURIDAD.ENCRIPTADO.Hashear(StockMinimo.ToString()).Substring(0, 6);

            string resultado = "Nombre:" + hashNombre + ";" +
                               "Tipo:" + hashTipo + ";" +
                               "Precio:" + hashPrecio + ";" +
                               "StockActual:" + hashStockActual + ";" +
                               "StockMinimo:" + hashStockMinimo;

            return resultado;
        }
    }
}
