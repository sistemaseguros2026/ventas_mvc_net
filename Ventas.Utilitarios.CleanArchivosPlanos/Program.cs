using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;
using VENTAS.Infraestructura.Helper;

namespace Ventas.Utilitarios.CleanArchivosPlanos
{
    class Program
    {
        static void Main(string[] args)
        {



            //1.Obtener Los comprobantes enviados
            Console.Write("INICIANDO LIMPIEZA DE COMPROBANTES");
            var comprobantes = GetComprobantes();

            Console.WriteLine("Verificando si existen comprobantes.");
            if (comprobantes.Any())
            {
                //2. Sacar BK de la BD del Facturador Sunat
                Console.WriteLine("BACKUP BD FACTURADOR SUNAT.");
                if (BkFacturadorSunat())
                {
                    //3. Copiar y Elminar archivos planos
                    Console.WriteLine("COPIANDI ARCHIVOS.");
                    CopiarArchivos(comprobantes);
                }
                //4. Activo el envío del facturador

                //5. Actualizar estado en Ventas.

                //6. Inactivo el envío del facturador
            }
            Console.WriteLine("PROCESO FINALIZADO.");
            Console.Read();
            
        }

        private static bool BkFacturadorSunat()
        {

            try
            {
                var fsDbPath = ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB.PATH"];
                var fsDbPathBk = ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB.PATH_BK"];

                if (File.Exists(fsDbPath))
                {
                    if (Directory.Exists(fsDbPathBk))
                    {
                        var fsDbFileTarget = Path.Combine(fsDbPathBk, "BDFacturador" + DateTime.Now.ToString("dd.MM.yyyy") + ".db");
                        System.IO.File.Copy(fsDbPath, fsDbFileTarget, true);
                    }
                    else
                    {
                        throw new Exception("No se encontró el directorio: " + fsDbPathBk);
                    }
                }
                else
                {
                    throw new Exception("No se encontró el archivo: " + fsDbPath);
                }

            }
            catch (Exception e)
            {
                e.WriteLogExeption();
                return false;
            }
            return true;
        }
        private static IEnumerable<facturador_sunat> GetComprobantes()
        {
            var response = new List<facturador_sunat>();
            try
            {
                Console.WriteLine("Abriendo conexion BD SqlLite.");
                using (var con = new SQLiteConnection(ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB"]))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(con))
                    {
                        Console.WriteLine("Obteniendo QueryGetComprobantes.");
                        var sqlQuery = ConfigurationManager.AppSettings["QueryGetComprobantes"];
                        cmd.CommandText = sqlQuery;

                        Console.WriteLine("Ejecutando consulta.");
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            Console.WriteLine("Leyendo registros.");
                            while (reader.Read())
                            {
                                var item = new facturador_sunat();
                                item.NUM_RUC = reader["NUM_RUC"].ToString();
                                item.TIP_DOCU = reader["TIP_DOCU"].ToString();
                                item.NUM_DOCU = reader["NUM_DOCU"].ToString();
                                item.FEC_CARG = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                item.FEC_GENE = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                item.FEC_ENVI = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                item.DES_OBSE = reader["DES_OBSE"].ToString();
                                item.NOM_ARCH = reader["NOM_ARCH"].ToString();
                                item.IND_SITU = reader["IND_SITU"].ToString();
                                item.TIP_ARCH = reader["TIP_ARCH"].ToString();
                                item.FIRM_DIGITAL = reader["FIRM_DIGITAL"].ToString();
                                response.Add(item);
                            }
                            Console.WriteLine("Nro Registro: "+ response.Count());
                        }
                    }
                    Console.WriteLine("Cerrando conexion.");
                    con.Close();
                    
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error GetComprobantes:"+ ex.Message);
                ex.WriteLogExeption();
            }
            return response;
        }
        private static bool CopiarArchivos(IEnumerable<facturador_sunat> comprobantes)
        {
            try
            {
                Console.WriteLine("Obteniendo configuracion [pathSource] y [pathTarget]");
                var pathSource = ConfigurationManager.AppSettings["FACT.VENTAS.PLANOS.DATA"];
                var pathTarget = ConfigurationManager.AppSettings["FACT.VENTAS.PLANOS.DATA_BK"];

                Console.WriteLine("Recorriendo comprobantes");
                var index = 1;
                foreach (var comprobante in comprobantes)
                {
                    Console.WriteLine("{0}. {1}:", index, comprobante.NUM_DOCU);

                    Console.WriteLine("Verificando si existe directorio pathSource");
                    if (Directory.Exists(pathSource))
                    {
                        Console.WriteLine("Verificando si existe directorio pathTarget");
                        if (Directory.Exists(pathTarget))
                        {
                            var fileName = string.Format("{0}-{1}-{2}",comprobante.NUM_RUC,comprobante.TIP_DOCU, comprobante.NUM_DOCU);
                            //CAB
                            
                            var fileSourceCab = Path.Combine(pathSource, $"{fileName}.CAB");
                            Console.WriteLine("Copiando archivo:{0}", fileSourceCab);
                            if (File.Exists(fileSourceCab))
                            {
                                var fileTargetCab = Path.Combine(pathTarget, $"{fileName}.CAB");
                                System.IO.File.Copy(fileSourceCab, fileTargetCab, true);
                            }
                            else
                            {
                                Console.WriteLine("Archivo no existe");
                            }
                            


                            //DET
                            var fileSourceDet = Path.Combine(pathSource, $"{fileName}.DET");
                            Console.WriteLine("Copiando archivo:{0}", fileSourceDet);
                            if (File.Exists(fileSourceDet))
                            {
                                var fileTargetDet = Path.Combine(pathTarget, $"{fileName}.DET");
                                System.IO.File.Copy(fileSourceDet, fileTargetDet, true);
                            }
                            else
                            {
                                Console.WriteLine("Archivo no existe");
                            }


                            //LEY
                            var fileSourceLey = Path.Combine(pathSource, $"{fileName}.LEY");
                            Console.WriteLine("Copiando archivo:{0}", fileSourceLey);
                            if (File.Exists(fileSourceLey))
                            {
                                var fileTargetLey = Path.Combine(pathTarget, $"{fileName}.LEY");
                                System.IO.File.Copy(fileSourceLey, fileTargetLey, true);
                            }
                            else
                            {
                                Console.WriteLine("Archivo no existe");
                            }

                            //TRI
                            var fileSourceTri = Path.Combine(pathSource, $"{fileName}.TRI");
                            Console.WriteLine("Copiando archivo:{0}", fileSourceTri);
                            if (File.Exists(fileSourceTri))
                            {
                                var fileTargetTri = Path.Combine(pathTarget, $"{fileName}.TRI");
                                System.IO.File.Copy(fileSourceTri, fileTargetTri, true);
                            }
                            else
                            {
                                Console.WriteLine("Archivo no existe");
                            }



                            try
                            {   //Eliminamos del la BD
                                Console.WriteLine("Eliminando comprobante {0}", comprobante.NUM_DOCU);
                                if (DeleteComprobante(comprobante.NUM_DOCU))
                                {
                                    //Eliminanos el archivo
                                    Console.WriteLine("Eliminando archivos .CAB,.DET,.LEY,.TRI");
                                    File.Delete(fileSourceCab);
                                    File.Delete(fileSourceDet);
                                    File.Delete(fileSourceLey);
                                    File.Delete(fileSourceTri);
                                }
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine("Error CopiarArchivos:" + e.Message);
                                e.WriteLogExeption();
                            }



                        }
                        else
                        {
                            throw new Exception("No se encontró el directorio: " + pathTarget);
                        }
                    }
                    else
                    {
                        throw new Exception("No se encontró el directorio: " + pathSource);
                    }

                    index++;
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("Error CopiarArchivos:" + e.Message);
                e.WriteLogExeption();
                return false;
            }
            return true;
        }
        private static bool DeleteComprobante(string comprobante)
        {
            var result = 0;
            try
            {
                Console.WriteLine("Abriendo conexion" );
                using (var con = new SQLiteConnection(ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB"]))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(con))
                    {
                        //var sqlQuery = "DELETE FROM TXXXX_BANDFACT WHERE NUM_DOCU = '" + comprobante + "' ";
                        Console.WriteLine("Obteniendo QueryDeleteComprobantes");
                        var sqlQuery = string.Format(ConfigurationManager.AppSettings["QueryDeleteComprobantes"], comprobante);
                        cmd.CommandText = sqlQuery;

                        Console.WriteLine("Ejecutando QueryDeleteComprobantes");
                        result = cmd.ExecuteNonQuery();

                    }
                    con.Close();
                    Console.WriteLine("Cerrando conexion");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error GetComprobantes:" + ex.Message);
                ex.WriteLogExeption();
                return false;
            }
            return result > 0;
        }
        private static bool ActivarEnvioFacturador()
        {
            var result = 0;
            try
            {
                Console.WriteLine("Abriendo conexion");
                using (var con = new SQLiteConnection(ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB"]))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(con))
                    {
                        //var sqlQuery = "DELETE FROM TXXXX_BANDFACT WHERE NUM_DOCU = '" + comprobante + "' ";
                        Console.WriteLine("Obteniendo QueryActivarEnvio");
                        var sqlQuery = ConfigurationManager.AppSettings["QueryActivarEnvio"];
                        cmd.CommandText = sqlQuery;

                        Console.WriteLine("Ejecutando QueryActivarEnvio");
                        result = cmd.ExecuteNonQuery();

                    }
                    con.Close();
                    Console.WriteLine("Cerrando conexion");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error ActivarEnvioFacturador:" + ex.Message);
                ex.WriteLogExeption();
                return false;
            }
            return result > 0;
        }
        private static bool InactivarEnvioFacturador()
        {
            var result = 0;
            try
            {
                Console.WriteLine("Abriendo conexion");
                using (var con = new SQLiteConnection(ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB"]))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(con))
                    {
                        //var sqlQuery = "DELETE FROM TXXXX_BANDFACT WHERE NUM_DOCU = '" + comprobante + "' ";
                        Console.WriteLine("Obteniendo QueryInactivarEnvio");
                        var sqlQuery = ConfigurationManager.AppSettings["QueryInactivarEnvio"];
                        cmd.CommandText = sqlQuery;

                        Console.WriteLine("Ejecutando QueryInactivarEnvio");
                        result = cmd.ExecuteNonQuery();

                    }
                    con.Close();
                    Console.WriteLine("Cerrando conexion");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error InactivarEnvioFacturador:" + ex.Message);
                ex.WriteLogExeption();
                return false;
            }
            return result > 0;
        }
        private static int GetTotalComprobantes()
        {
            var result = 0;
            try
            {
                Console.WriteLine("Abriendo conexion");
                using (var con = new SQLiteConnection(ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB"]))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(con))
                    {
                        
                        Console.WriteLine("Obteniendo GetTotalComprobantes");
                        var sqlQuery = ConfigurationManager.AppSettings["GetTotalComprobantes"];
                        cmd.CommandText = sqlQuery;

                        Console.WriteLine("Ejecutando GetTotalComprobantes");
                        result = (int)cmd.ExecuteScalar(CommandBehavior.CloseConnection);

                    }
                    con.Close();
                    Console.WriteLine("Cerrando conexion");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error GetTotalComprobantes:" + ex.Message);
                ex.WriteLogExeption();
                return 0;
            }
            return result;
        }

    }

}
