using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace VENTAS.Infraestructura.Helper
{
    public static class ExeptionManager
    {
        /// <summary>
        /// Escribe el detalle de la exeption en un archivo txt
        /// </summary>
        /// <param name="ex"></param>
        public static void WriteLogExeption(this Exception ex)
        {
            //Task.Factory.StartNew(() => WriteLog(ex));
            WriteLog(ex);
        }
        //public static void LogWrite<T>(this T objectClass, MethodBase method, Exception ex) where T : class
        //{
        //    Task.Factory.StartNew(() => LogWriteText(ex));
        //}
        private static async Task WriteLog(Exception ex)
        {
            StackTrace trace = new StackTrace(ex, true);
            var objectClass = trace.GetFrame(trace.FrameCount - 1).GetMethod();

            var message = ex.Message;
            var detalle = ex.InnerException == null ? ex.Message : ex.InnerException.InnerException == null ? ex.InnerException.Message : ex.InnerException.InnerException.Message;

            //Se obtiene la ruta del bin
            var pathAssemby = AssemblyDirectory;
            //Se obtiene el Nombre del Archivo (Ej:LogExeption.txt). Por defecto el Nombre_Proyecto.txt
            var fileName = ConfigurationManager.AppSettings["ExeptionManager.FileName"];
            var logFileName = string.IsNullOrEmpty(fileName) ? objectClass.DeclaringType.Assembly.GetName().Name + "Log" : fileName;

            //Se obtien la ruta donde se guardará el archivo. Por defecto en el bin
            var pathLog = ConfigurationManager.AppSettings["ExeptionManager.PathLog"];
            if (string.IsNullOrEmpty(pathLog))
            {
                pathLog = Path.Combine(pathAssemby, "Error");
                if (!Directory.Exists(pathLog))
                {
                    Directory.CreateDirectory(pathLog);
                }
            }

            var pathFile = Path.Combine(string.IsNullOrEmpty(pathLog) ? pathAssemby : pathLog, logFileName + ".txt");

            //crea el archivo si no existe
            if (!File.Exists(pathFile))
            {
                using (var fileCreate = File.Create(pathFile))
                { fileCreate.Close(); }
            }
            else
            {
                //elimina el archivo si supera el maximo
                //obtiene el tamaño max. en Mb. Por defecto 10Mb
                var maxSizeMb = ConfigurationManager.AppSettings["ExeptionManager.MaxSizeMb"];
                var sizeMax = string.IsNullOrEmpty(maxSizeMb) ? 10 : Convert.ToInt32(maxSizeMb);//10Mb default

                var fileInfo = new FileInfo(pathFile);
                var sizeFile = ((fileInfo.Length / 1000) / 1024);

                if (sizeFile > sizeMax)
                {
                    fileInfo.Delete();
                    using (var fileCreate = File.Create(pathFile))
                    { fileCreate.Close(); }
                }

            }


            try
            {
                //************************DETALLE DEL ERROR************************
                var sb = new StringBuilder();
                sb.AppendLine();
                sb.AppendFormat("===============================Nro. Error {0}======================================================", DateTime.Now.ToString("ddMMyyyyhhmmss"));
                sb.AppendFormat("\r\n -Fecha: {0} ", DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
                sb.AppendFormat("\r\n -Proyecto: {0} ", objectClass.DeclaringType.Assembly.GetName().Name);
                sb.AppendFormat("\r\n -NameSpace: {0} |  Clase: {1}  ", objectClass.DeclaringType.Namespace, objectClass.DeclaringType.Name);
                sb.Append("\r\n---------------------------------------TRAZA------------------------------------------------------");
                sb.AppendFormat("\r\n-Método: {0}", trace.GetFrame(trace.FrameCount - 1).GetMethod().Name);
                sb.AppendFormat("\r\n-Nº Linea: {0}", trace.GetFrame(trace.FrameCount - 1).GetFileLineNumber());
                sb.AppendFormat("\r\n-Error : {0}", message);
                sb.AppendFormat("\r\n-Detalle :{0}", detalle);
                sb.Append("\r\n=============================================================================================");
                //****************************************************************

                //******VERIFICA SI EL ARCHIVO ESTA EN USO EN 5 INTENTOS*********
                var fileInUse = FileInUse(pathFile);
                var intentos = 1;
                while (fileInUse && intentos <= 5)
                {
                    fileInUse = FileInUse(pathFile);
                    intentos++;
                }
                //*****************************************************************

                //********************ESCRIBE EL ARCHIVO***************************
                if (!fileInUse)
                {
                    using (StreamWriter w = new StreamWriter(pathFile, true)) //File.AppendText(pathFile))
                    {
                        w.WriteLine(sb);
                    }

                }
                else
                {
                    //Si el archivo esta en uso, crea un nuevo archivo
                    pathFile = Path.Combine(string.IsNullOrEmpty(pathLog) ? pathAssemby : pathLog, logFileName + DateTime.Now.ToString("mmss") + ".txt");
                    using (var fileCreate = File.Create(pathFile))
                    { fileCreate.Close(); }

                    using (StreamWriter w = new StreamWriter(pathFile, true))
                    {
                        w.WriteLine(sb);
                    }
                }
                //*****************************************************************

            }
            catch (Exception)
            {

            }


        }
        public static string AssemblyDirectory
        {
            get
            {
                //string codeBase = Assembly.GetExecutingAssembly().CodeBase;
                //UriBuilder uri = new UriBuilder(codeBase);
                //string pathDll = Uri.UnescapeDataString(uri.Path);
                //string pathBin = Path.GetDirectoryName(uri.Path);
                //string pathWeb = Path.GetDirectoryName(pathBin);
                //return pathWeb;
                string codeBase = Assembly.GetExecutingAssembly().CodeBase;
                UriBuilder uri = new UriBuilder(codeBase);
                string pathDll = Uri.UnescapeDataString(uri.Path);
                string pathBin = Path.GetDirectoryName(pathDll);
                string pathWeb = Path.GetDirectoryName(pathBin);
                return pathWeb;
            }
        }
        public static bool FileInUse(string file)
        {
            try
            {
                using (var stream = File.OpenRead(file))
                    return false;

            }
            catch (IOException ex)
            {
                return true;
            }
        }
    }
}
