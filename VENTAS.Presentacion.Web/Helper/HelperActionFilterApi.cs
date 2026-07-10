//using System;
//using System.Configuration;
//using System.Linq;
//using System.Net;
////using System.Web.Mvc;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using System.Collections.Generic;
//using System.Web.Http.Controllers;
//using System.Web.Http.Filters;

using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Web;
using System.IO;


namespace VENTAS.Presentacion.Web.Helper
{
    public class HelperActionFilterApi
    {
        public class HelperActionFilterApiAttribute : ActionFilterAttribute
        {
            public override void OnActionExecuting(HttpActionContext filterContext)
            {
                //1.Verifica si esta en modo encriptacion

                var webAplicationEncrypt = ConfigurationManager.AppSettings["WebAplication.Encrypt"] == "true";
                var webAplicationEncryptKey = ConfigurationManager.AppSettings["WebAplication.Encrypt.Key"];
                var actionExceptions = new List<string>()
                {
                    "APP/AUTENTICADO",
                    "ERROR/ACCESODENEGADO",
                    "ERROR/SESIONEXPIRADA",
                    "APP/LOGIN",
                    "APP/LOGOFF"
                };
                /***********************************************************/
                var action = string.Format("{0}/{1}", filterContext.ActionDescriptor.ControllerDescriptor.ControllerName.ToUpper(), filterContext.ActionDescriptor.ActionName.ToUpper());
                if (!actionExceptions.Contains(action))
                {
                    var context = (HttpContextBase)filterContext.Request.Properties["MS_HttpContext"];
                    var session = context.Session;

                    #region Session NULL
                    if ((session == null || session["usuario_login"] == null) && action != "APP/AUTENTICAR")
                    {
                        var data = new { StateError = true, StatusCode = 999, message = "La sesión de usuario ha terminado." };
                        if (webAplicationEncrypt)
                        {
                            var dataJson = JsonConvert.SerializeObject(data);
                            var dataEncrypt = HelperAES.EncryptStringAES(dataJson, webAplicationEncryptKey, true);


                        }

                        filterContext.Response=filterContext.Request.CreateResponse(HttpStatusCode.OK, data, "application/json");
                        base.OnActionExecuting(filterContext);
                    }
                    #endregion

                    #region Encrypt
                    if (webAplicationEncrypt && session != null)
                    {

                        if (filterContext.ActionArguments.Count() > 0)
                        {
                            var valueParameterFilter = "";
                            var memstream = new MemoryStream();

                            var request = context.Request;
                            request.InputStream.Position = 0;
                            request.InputStream.CopyTo(memstream);
                            memstream.Position = 0;
                            using (StreamReader reader = new StreamReader(memstream))
                            {
                                valueParameterFilter = reader.ReadToEnd();

                            }

                            if (!string.IsNullOrWhiteSpace(valueParameterFilter))
                            {
                                JObject valueParameter = JObject.Parse(valueParameterFilter);
                                string valueDecrypt = HelperAES.DecryptStringAES(valueParameter["filter"].ToString(), webAplicationEncryptKey, true);

                                if (ValidateJson(valueDecrypt))
                                {
                                    JObject oJson = JObject.Parse(valueDecrypt);
                                    var actionParameters = filterContext.ActionDescriptor.GetParameters();//GetParameterEnumerableType(actionContext);


                                    foreach (var args in actionParameters)
                                    {

                                        var tag = oJson[args.ParameterName];

                                        if (tag != null)
                                        {
                                            if (tag.HasValues)
                                            {
                                                var settingsJson = new JsonSerializerSettings()
                                                {
                                                    NullValueHandling = NullValueHandling.Ignore,
                                                    DateFormatString = "dd/MM/yyyy"
                                                };
                                                var argValue = Newtonsoft.Json.JsonConvert.DeserializeObject(tag.ToString(), args.ParameterType, settingsJson);
                                                filterContext.ActionArguments[args.ParameterName] = argValue;
                                            }
                                            else
                                            {
                                                if (args.ParameterType != null)
                                                {
                                                    filterContext.ActionArguments[args.ParameterName] = Convert.ChangeType(tag.ToString(), args.ParameterType);
                                                }
                                                else
                                                {
                                                    filterContext.ActionArguments[args.ParameterName] = tag.Value<string>(); //TODO, cuanto no tiene Tipo
                                                }
                                            }
                                        }
                                        else
                                        {
                                            //Intenta deserializar el obj JSON
                                            var argValue = Newtonsoft.Json.JsonConvert.DeserializeObject(oJson.ToString(), args.ParameterType);
                                            filterContext.ActionArguments[args.ParameterName] = argValue;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }




            }
            public override void OnActionExecuted(HttpActionExecutedContext filterContext)
            {
                var webAplicationEncrypt = ConfigurationManager.AppSettings["WebAplication.Encrypt"] == "true";
                var webAplicationEncryptKey = ConfigurationManager.AppSettings["WebAplication.Encrypt.Key"];

                if (webAplicationEncrypt)
                {
                    ObjectContent objectContent = filterContext.Response.Content as ObjectContent;

                    if (objectContent != null &&
                        objectContent.Value != null &&
                        filterContext.Response.StatusCode == HttpStatusCode.OK
                        )
                    {

                        var returnType = filterContext.Response.Content.Headers.ContentType.MediaType;
                        if (returnType.ToUpper() == "APPLICATION/JSON")
                        {
                            var dataJson = JsonConvert.SerializeObject(objectContent.Value);
                            var dataEncrypt = HelperAES.EncryptStringAES(dataJson, webAplicationEncryptKey, true);
                            objectContent.Value = dataEncrypt;
                        }

                    }
                }

            }

            public static bool ValidateJson(string s)
            {
                try
                {
                    JToken.Parse(s);
                    return true;
                }
                catch (JsonReaderException ex)
                {
                    return false;
                }
            }
        }
    }
}