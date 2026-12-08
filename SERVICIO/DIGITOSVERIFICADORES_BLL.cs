using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO
{
    public class DIGITOSVERIFICADORES_BLL
    {
        DAL.MP_DIGITOSVERIFICADORES mapperDigitos = new DAL.MP_DIGITOSVERIFICADORES();
        DAL.MP_USUARIO mapperUsuario = new DAL.MP_USUARIO();
        DAL.MP_PRODUCTO mapperProducto = new DAL.MP_PRODUCTO();
        DAL.MP_PEDIDO mapperPedido = new DAL.MP_PEDIDO();

        public List<string> VerificarIntegridadSistema()
        {
            List<string> erroresTotales = new List<string>();

            //USUARIOS - verificar
            List<IVerificarDigitos> listaUsuarios = mapperUsuario.Listar().Cast<IVerificarDigitos>().ToList();
            erroresTotales.AddRange(VerificarIntegridad(listaUsuarios, "USUARIO"));

            //PRODUCTOS - verificar
            List<IVerificarDigitos> listaProductos = mapperProducto.Listar().Cast<IVerificarDigitos>().ToList();
            erroresTotales.AddRange(VerificarIntegridad(listaProductos, "PRODUCTO"));

            //PEDIDOS - verificar
            List<IVerificarDigitos> listaPedidos = mapperPedido.Listar().Cast<IVerificarDigitos>().ToList();
            erroresTotales.AddRange(VerificarIntegridad(listaPedidos, "PEDIDO"));

            return erroresTotales;
        }

        public List<string> VerificarIntegridad(List<IVerificarDigitos> lista, string nombreTabla)
        {
            List<string> errores = new List<string>();
            int sumaDVH = 0;

            foreach (var item in lista)
            {
                string dvhCalculado = item.CalcularDVH();
                
                // comprobar si se insertó una fila
                if (string.IsNullOrEmpty(item.Dvh))
                {
                    errores.Add(nombreTabla + "|" + item.Id + "|Problema de inserción: se agregó este registro directamente en la base de datos por fuera del sistema.");
                }

                // comprobar si modificaron un dato
                else if (item.Dvh != dvhCalculado)
                {
                    string[] partesGuardadas = item.Dvh.Split(';');
                    string[] partesCalculadas = dvhCalculado.Split(';');
                    string camposCambiados = "";

                    if (partesGuardadas.Length == partesCalculadas.Length)
                    {
                        for (int i = 0; i < partesCalculadas.Length; i++)
                        {
                            if (partesGuardadas[i] != partesCalculadas[i])
                            {
                                // Cortamos por ":" para quedarnos solo con el nombre del campo (ej: "Nombre")
                                string nombreCampo = partesCalculadas[i].Split(':')[0];

                                if (camposCambiados == "")
                                {
                                    camposCambiados = nombreCampo;
                                }
                                else
                                {
                                    camposCambiados = camposCambiados + ", " + nombreCampo;
                                }
                            }
                        }
                    }

                    if (camposCambiados != "")
                    {
                        errores.Add(nombreTabla + "|" + item.Id + "|Problema de modificación: se alteró el campo '" + camposCambiados + "' directamente en la base de datos.");
                    }
                    else
                    {
                        errores.Add(nombreTabla + "|" + item.Id + "|Problema de modificación: se alteró el registro o su dígito verificador en la base de datos.");
                    }
                }

                // Sumamos el valor numérico de cada letra del DVH para el DVV vertical
                foreach (char letra in dvhCalculado)
                {
                    sumaDVH = sumaDVH + (int)letra;
                }                
            }

            int dvvBase = mapperDigitos.ObtenerDVV(nombreTabla);

            // comprobar si borraron una fila
            if (sumaDVH != dvvBase && errores.Count == 0)
            {
                errores.Add(nombreTabla + "|Tabla completa| Problema de eliminación: se borró una fila de la tabla por fuera del sistema.");
            }

            return errores;
        }

        public void RecalcularDigitosSistema()
        {
            // USUARIOS - Recalcular
            List<IVerificarDigitos> listaUsuarios = mapperUsuario.Listar().Cast<IVerificarDigitos>().ToList();
            int sumaDVH = 0;

            foreach (var item in listaUsuarios)
            {
                string nuevoDvh = item.CalcularDVH();

                mapperDigitos.ActualizarDVH("USUARIO", item.Id, nuevoDvh);

                int valorNumericoFila = 0;
                foreach (char letra in nuevoDvh)
                {
                    sumaDVH = sumaDVH + (int)letra;
                }
                sumaDVH += valorNumericoFila;
            }

            mapperDigitos.ActualizarDVV("USUARIO", sumaDVH);


            //PRODUCTOS - Recalcular

            List<IVerificarDigitos> listaProductos = mapperProducto.Listar().Cast<IVerificarDigitos>().ToList();
            int sumaDVHProductos = 0;

            foreach (var item in listaProductos)
            {
                string nuevoDvh = item.CalcularDVH();
                mapperDigitos.ActualizarDVH("PRODUCTO", item.Id, nuevoDvh);

                int valorNumericoFila = 0;
                foreach (char letra in nuevoDvh)
                {
                    sumaDVHProductos = sumaDVHProductos + (int)letra;
                }
                sumaDVHProductos += valorNumericoFila;
            }
            mapperDigitos.ActualizarDVV("PRODUCTO", sumaDVHProductos);


            //PEDIDOS - Recalcular

            List<IVerificarDigitos> listaPedidos = mapperPedido.Listar().Cast<IVerificarDigitos>().ToList();
            int sumaDVHPedidos = 0;

            foreach (var item in listaPedidos)
            {
                string nuevoDvh = item.CalcularDVH();
                mapperDigitos.ActualizarDVH("PEDIDO", item.Id, nuevoDvh);

                int valorNumericoFila = 0;
                foreach (char letra in nuevoDvh)
                {
                    sumaDVHPedidos = sumaDVHPedidos + (int)letra;
                }
                sumaDVHPedidos += valorNumericoFila;
            }
            mapperDigitos.ActualizarDVV("PEDIDO", sumaDVHPedidos);
        }


    }
}
