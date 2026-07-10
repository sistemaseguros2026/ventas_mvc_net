using System;
using System.Collections.Generic;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;
using System.Configuration;
using System.Linq;

namespace VENTAS.Servicio.Servicios
{
    public class UsuarioService : IUsuarioService
    {

        private IUsuarioRepository _usuarioRepository;
        private IMenuRepository _menuRepository;
        public UsuarioService(IUsuarioRepository usuarioRepository, IMenuRepository menuRepository)
        {
            _usuarioRepository = usuarioRepository;
            _menuRepository = menuRepository;
        }

        public TransactionResponse UsuarioInsertar(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //1.- VALIDAR NOMBRE DE USUARIO
                    var validarNombreUsuario = _usuarioRepository.ValidarNombreUsuario(entidad.Data);
                    if (validarNombreUsuario)
                    {
                        //2.INSERTA USUARIO
                        entidad.Data.ID_USUARIO = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                        response = _usuarioRepository.Insertar(entidad);

                        if (response.StateResult)
                        {
                            response.Data = entidad.Data.ID_USUARIO;
                            transaction.Complete();
                        }

                    }
                    else
                    {
                        response.StateResult = false;
                        response.Message = "Ya existe un usuario con el nombre " + entidad.Data.USUARIO;
                    }

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse UsuarioSucursalGuardar(TransactionEntityRequest<usuario_sucursal_registrar> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {

                    if (string.IsNullOrEmpty(entidad.Data.ID_USUARIO_SUCURSAL))
                    {
                        entidad.Data.ID_USUARIO_SUCURSAL = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                        entidad.Data.USUARIO_REGISTRO = entidad.UsuarioId;
                        response.StateResult = _usuarioRepository.InsertarSucursal(entidad.Data);
                        response.Data = entidad.Data.ID_USUARIO_SUCURSAL;

                    }
                    else
                    {
                        entidad.Data.USUARIO_REGISTRO = entidad.UsuarioId;
                        response.StateResult = _usuarioRepository.ActualizarSucursal(entidad.Data);

                    }

                    if (response.StateResult)
                        transaction.Complete();
                    else
                    {
                        response.Message = "No se pudo guardar la sucursal " + entidad.Data.RAZON_SOCIAL;
                        response.StateResult = false;
                    }

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse UsuarioSucursalMenuGuardar(TransactionEntityRequest<usuario_sucursal_menu> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {

                    entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                    response.StateResult = _usuarioRepository.InsertarMenu(entidad.Data);


                    if (response.StateResult)
                        transaction.Complete();
                    else
                    {
                        response.Message = "No se pudo guardar el menú " + entidad.Data.ID_MENU;
                        response.StateResult = false;
                    }
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse UsuarioActualizar(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {

                    //2.INSERTA USUARIO
                    response = _usuarioRepository.Actualizar(entidad);

                    if (response.StateResult)
                        transaction.Complete();

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse UsuarioEliminar(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _usuarioRepository.Eliminar(entidad);

                    if (response.StateResult)
                        transaction.Complete();
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<usuario> UsuarioDar(usuario entidad)
        {
            var response = new ResultEntityResponse<usuario>();
            try
            {
                //response = _usuarioRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<usuario_listar>> UsuarioListar(usuario_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<usuario_listar>>();
            try
            {
                response.Data = _usuarioRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<usuario_sucursal_listar>> SucursalListar(usuario entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<usuario_sucursal_listar>>();
            try
            {
                response.Data = _usuarioRepository.SucursalesListar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<menuArbol>> MenuListar(usuario_sucursal entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<menuArbol>>();
            try
            {
                var padres = new List<menuArbol>();
                var menu = _usuarioRepository.MenuListar(entidad);
                var menuArbol = menu.Where(x => x.NIVEL == 1).Select(x => new menuArbol()
                {
                    ID_MENU = x.ID_MENU,
                    ID_MENU_PADRE = x.ID_MENU_PADRE,
                    NOMBRE = x.NOMBRE,
                    NIVEL = x.NIVEL,
                    ESTADO = x.ESTADO
                }).ToList();

                foreach (var item in menuArbol)
                {
                    var hijos = menu.Where(x => x.ID_MENU_PADRE == item.ID_MENU).Select(x => new menuHijo()
                    {
                        ID_MENU = x.ID_MENU,
                        ID_MENU_PADRE = x.ID_MENU_PADRE,
                        NOMBRE = x.NOMBRE,
                        NIVEL = x.NIVEL,
                        ESTADO = x.ESTADO
                    }).AsEnumerable();

                    item.HIJOS = new List<menuHijo>();
                    item.HIJOS.AddRange(hijos);

                }

                response.Data = menuArbol;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<usuario_listar> UsuarioListarPaginado(PaginadoRequest<usuario_listar> entidad)
        {
            var response = new PaginadoResponse<usuario_listar>();
            try
            {
                response = _usuarioRepository.ListarPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<usuario_login> Autenticar(usuario entidad)
        {
            var response = new ResultEntityResponse<usuario_login>();
            try
            {
                var dic = new Dictionary<string, string>();

                var dataSuperUsuario = Configuracion.GetValoresSuperUsuario;
                response.Data.SuperUsuario = (entidad.USUARIO == dataSuperUsuario.Key && entidad.CONTRASENIA == dataSuperUsuario.Value);

                // ES SUPER USUARIO
                if (response.Data.SuperUsuario == true)
                {
                    #region SUPER USUARIO
                    //1. obtener datos del usuario
                    response.Data.Usuario = _usuarioRepository.Dar(entidad);

                    //2. Obtener sucursales por usuario
                    response.Data.Sucursales = _usuarioRepository.SucursalesAutenticar(entidad);

                    //3. Obtener menu por sucursal principal
                    if (response.Data.Sucursales != null && response.Data.Sucursales.Any())
                    {
                        var sucursalPrincipal = response.Data.Sucursales.FirstOrDefault(x => x.PRINCIPAL == true);
                        if (sucursalPrincipal == null)
                            sucursalPrincipal = response.Data.Sucursales.FirstOrDefault();

                        response.Data.Menu = _usuarioRepository.MenuAutenticar(new usuario_sucursal() { ID_USUARIO_SUCURSAL = sucursalPrincipal.ID_USUARIO_SUCURSAL });
                    }
                    else
                    {
                        //4. Si no tiene sucursal, listar todo las opciones de menu
                        response.Data.Menu = _menuRepository.Listar(new menu());
                    }
                    if (response.Data.Usuario == null)
                    {
                        response.Data.Usuario = new usuario() { ID_USUARIO = "ADMIN", USUARIO = "ADMINISTRADOR" };
                    }

                    #endregion

                }
                else//USUARIO NORMAL
                {
                    #region USUARIO NORMAL
                    //1. validar usuario
                    var usuario = _usuarioRepository.Autenticar(entidad);
                    if (usuario != null)
                    {
                        //1. obtener datos del usuario
                        response.Data.Usuario = _usuarioRepository.Dar(entidad);

                        //2. Obtener sucursales por usuario
                        response.Data.Sucursales = _usuarioRepository.SucursalesAutenticar(response.Data.Usuario);

                        if (response.Data.Sucursales != null && response.Data.Sucursales.Any())
                        {
                            //3. Obtener menu por sucursal principal
                            var sucursalPrincipal = response.Data.Sucursales.FirstOrDefault(x => x.PRINCIPAL == true);
                            if (sucursalPrincipal == null)
                                sucursalPrincipal = response.Data.Sucursales.FirstOrDefault();

                            var menuListar = _usuarioRepository.MenuAutenticar(new usuario_sucursal() { ID_USUARIO_SUCURSAL = sucursalPrincipal.ID_USUARIO_SUCURSAL });

                            var menuActivos =menuListar.Where(x => x.ESTADO == 1).Select(x => x.ID_MENU_PADRE).Distinct();
                            menuListar =menuListar.Where(x => menuActivos.Contains(x.ID_MENU_PADRE) || menuActivos.Contains(x.ID_MENU));
                            if (menuListar.Any())
                            {
                                response.Data.Menu = menuListar;
                                if (response.Data.Menu != null && !response.Data.Menu.Any())
                                {
                                    response.StateResult = false;
                                    response.Message = "Ud. no cuenta con opciones de menú. Comuniquese con el administrador";
                                }
                            }
                            
                        }
                    }
                    else
                    {
                        response.StateResult = false;
                        response.Message = "usuario o contraseña no válida";
                    }
                    #endregion

                }


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public TransactionResponse CambiarContrasenia(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _usuarioRepository.CambiarContrasenia(entidad);

                    if (response.StateResult)
                        transaction.Complete();

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
    }
}

