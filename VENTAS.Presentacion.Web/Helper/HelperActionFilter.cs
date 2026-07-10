using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace VENTAS.Presentacion.Web.Helper
{
    public class HelperActionFilter
    {
        public class HelperActionFilterAttribute : ActionFilterAttribute
        {
            public override void OnActionExecuting(ActionExecutingContext filterContext)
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

                var action = string.Format("{0}/{1}", filterContext.ActionDescriptor.ControllerDescriptor.ControllerName.ToUpper(), filterContext.ActionDescriptor.ActionName.ToUpper());

                //if ((transporteEncrypt) && !((filterContext.ActionDescriptor.ControllerDescriptor.ControllerName.ToUpper().Equals("APP")) && filterContext.ActionDescriptor.ActionName.ToUpper().Equals("AUTENTICADO")))
                if (!actionExceptions.Contains(action))
                {
                    #region SESSION
                    var session = filterContext.HttpContext.Session;
                    var request = filterContext.HttpContext.Request;
                    var response = filterContext.HttpContext.Response;
                    //HelperSession.UsuarioLogin
                    if ((session == null || session["usuario_login"] == null) && action != "APP/AUTENTICAR")
                    {

                        if (request.IsAjaxRequest())
                        {
                            var data = new { StateError = true, StatusCode = 999, message = "La sesión de usuario ha terminado." };
                            if (webAplicationEncrypt)
                            {
                                var dataJson = JsonConvert.SerializeObject(data);
                                var dataEncrypt = HelperAES.EncryptStringAES(dataJson, webAplicationEncryptKey, true);

                                filterContext.Result = new JsonResult() { Data = dataEncrypt, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
                            }
                            else
                            {
                                filterContext.Result = new JsonResult() { Data = data, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
                            }

                        }
                        else
                        {
                            var url = new UrlHelper(filterContext.HttpContext.Request.RequestContext);
                            response.Redirect(url.Action("SesionExpirada", "Error", new { area = "" }));
                            filterContext.Result = new EmptyResult();
                        }



                        base.OnActionExecuting(filterContext);
                    }
                    #endregion
                    #region Encrypt
                    if (webAplicationEncrypt && session != null)
                    {
                       
                        //HelperSession.UsuarioLogin
                        #region
                        //2. Si la accion tiene parametros
                        if (filterContext.ActionParameters.Count > 0)
                        {
                            //3.Se obtiene el valor del parametro encriptado
                            string valueParameter;
                            if (filterContext.Controller.ValueProvider.GetValue("filter").RawValue.GetType().Name.ToUpper().Equals("STRING[]"))
                                valueParameter = ((string[])filterContext.Controller.ValueProvider.GetValue("filter").RawValue)[0];
                            else
                                valueParameter = filterContext.Controller.ValueProvider.GetValue("filter").RawValue.ToString();

                            if (!string.IsNullOrWhiteSpace(valueParameter))
                            {
                                //4.Se desencripta el valor

                                string valueDecrypt = HelperAES.DecryptStringAES(valueParameter, webAplicationEncryptKey, true);

                                //5.Se verifica si tiene el formato JSON
                                if (ValidateJson(valueDecrypt))
                                {

                                    //6.Se convierte a JSON
                                    var oJson = JObject.Parse(valueDecrypt);

                                    //7. Se obtienen los parametros del action
                                    var actionParameters = filterContext.ActionDescriptor.GetParameters();
                                    foreach (var args in actionParameters)
                                    {
                                        //8.Se verifica si existe el parametro de la action en el objeto JSON
                                        var tag = oJson[args.ParameterName];

                                        if (tag != null)
                                        {

                                            //9. Verifica si el parametro es un objeto
                                            if (tag.HasValues)
                                            {
                                                //9.1 Se convierten al tipo del parametro de la action
                                                var settingsJson = new JsonSerializerSettings()
                                                {
                                                    NullValueHandling = NullValueHandling.Ignore,
                                                    DateFormatString = "dd/MM/yyyy"
                                                };
                                                var argValue = JsonConvert.DeserializeObject(tag.ToString(), args.ParameterType, settingsJson);
                                                filterContext.ActionParameters[args.ParameterName] = argValue;

                                            }
                                            else
                                            {
                                                //9.2 Se convierten al tipo del parametro de la action
                                                if (args.ParameterType != null)
                                                {
                                                    var argValue = Convert.ChangeType(tag.ToString(), args.ParameterType);
                                                    filterContext.ActionParameters[args.ParameterName] = argValue;
                                                }
                                                else
                                                {
                                                    //9.3 Se convierten al tipo del parametro de la action
                                                    var argValue = tag.Value<string>();
                                                    filterContext.ActionParameters[args.ParameterName] = argValue;
                                                }
                                            }

                                        }
                                        else
                                        {
                                            //Intenta deserializar el obj JSON
                                            var argValue = JsonConvert.DeserializeObject(oJson.ToString(), args.ParameterType);
                                            filterContext.ActionParameters[args.ParameterName] = argValue;

                                        }
                                    }
                                    var actionParameter = filterContext.ActionDescriptor.GetParameters().FirstOrDefault();

                                }

                            }
                        }
                        #endregion



                    }
                    #endregion
                }
                

            }

            public override void OnActionExecuted(ActionExecutedContext filterContext)
            {
                var webAplicationEncrypt = ConfigurationManager.AppSettings["WebAplication.Encrypt"] == "true";
                var webAplicationEncryptKey = ConfigurationManager.AppSettings["WebAplication.Encrypt.Key"];

                if (webAplicationEncrypt)
                {
                    if (filterContext.HttpContext.Response.StatusCode == (int)HttpStatusCode.OK)
                    {
                        var returnType = filterContext.Result.GetType();
                        if (returnType == typeof(JsonResult))
                        {
                            var result = filterContext.Result as JsonResult;
                            var dataJson = JsonConvert.SerializeObject(result.Data);
                            var dataEncrypt = HelperAES.EncryptStringAES(dataJson, webAplicationEncryptKey, true);
                            result.Data = dataEncrypt;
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