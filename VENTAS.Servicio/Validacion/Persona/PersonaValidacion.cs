using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Enumerados;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Servicio.Servicios
{
    public class PersonaValidacion
    {

        private IPersonaRepository _personaRepository;

        public PersonaValidacion(IPersonaRepository personaRepository)
        {
            _personaRepository = personaRepository;
        }

        public List<string> Insertar(persona data)
        {
            var response = new List<string>();
            try
            {
                //buscamos la persona
                var existe = _personaRepository.Validar(new persona()
                {
                    NUMERO_DOCUMENTO = data.NUMERO_DOCUMENTO,
                    ID_TIPO_DOCUMENTO = data.ID_TIPO_DOCUMENTO,
                });
                if (!string.IsNullOrEmpty(existe))
                {
                    response.Add(existe);
                }

                //
                if (string.IsNullOrEmpty(data.NUMERO_DOCUMENTO))
                {
                    response.Add("El número de documento está vacío o es inválido.");
                }
                else if (data.ID_TIPO_DOCUMENTO == TipoDocumento.DNI && data.NUMERO_DOCUMENTO.Length != 8)
                {
                    response.Add("El número de DNI debe tener 8 dígitos.");
                }
                else if (data.ID_TIPO_DOCUMENTO == TipoDocumento.RUC && data.NUMERO_DOCUMENTO.Length != 11)
                {
                    response.Add("El número de RUC debe tener 11 dígitos.");
                }

                //NUMERO CELULAR
                //if (!string.IsNullOrEmpty(data.CELULAR) && data.CELULAR.Length != 9)
                //{
                //    response.Add("El número de celular no es correcto debe tener 09 dígitos.");
                //}

                //Domicilios
                if (data.Domicilios.Any())
                {
                    var domicilioVacio = data.Domicilios.Any(x => string.IsNullOrEmpty(x.DIRECCION));
                    if (domicilioVacio)
                    {
                        response.Add("Existe una dirección con un dato vacío.");
                    }
                }


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.Add("Ocurrió un error al validar los datos");
            }
            return response;
        }
        public List<string> Actualizar(persona data)
        {
            var response = new List<string>();
            try
            {
                //buscamos la persona
                var existe = _personaRepository.Validar(new persona()
                {
                    ID_PERSONA = data.ID_PERSONA,
                    NUMERO_DOCUMENTO = data.NUMERO_DOCUMENTO,
                    ID_TIPO_DOCUMENTO = data.ID_TIPO_DOCUMENTO,
                });
                if (!string.IsNullOrEmpty(existe))
                {
                    response.Add(existe);
                }

                //
                if (string.IsNullOrEmpty(data.NUMERO_DOCUMENTO))
                {
                    response.Add("El número de documento está vacío o es inválido.");
                }
                else if (data.ID_TIPO_DOCUMENTO == TipoDocumento.DNI && data.NUMERO_DOCUMENTO.Length != 8)
                {
                    response.Add("El número de DNI debe tener 8 dígitos.");
                }
                else if (data.ID_TIPO_DOCUMENTO == TipoDocumento.RUC && data.NUMERO_DOCUMENTO.Length != 11)
                {
                    response.Add("El número de RUC debe tener 11 dígitos.");
                }

                //NUMERO CELULAR
                //if (!string.IsNullOrEmpty(data.CELULAR)&& data.CELULAR.Length!=9)
                //{
                //    response.Add("El número de celular no es correcto debe tener 09 dígitos.");
                //}

                //Domicilios
                if (data.Domicilios.Any())
                {
                    var domicilioVacio = data.Domicilios.Any(x => string.IsNullOrEmpty(x.DIRECCION));
                    if (domicilioVacio)
                    {
                        response.Add("Existe una dirección con un dato vacío.");
                    }
                }


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.Add("Ocurrió un error al validar los datos");
            }
            return response;
        }

    }
}

