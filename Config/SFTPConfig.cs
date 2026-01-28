using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using SFTPFileProcessor.Config;

namespace SFTPFileProcessor.Config
{
    public class SFTPConfig
    {
        public string Host { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string LocalPath { get; set; }
        public string SftpDirectory { get; set; }

        // Obtener configuración desde la BD 
        public static SFTPConfig GetConfiguration()
        {
            //return new SFTPConfig
            //{
            //    Host = "ftp-maxiva-uat.aptos.io",
            //    User = "maxiva_jboss_user",
            //    Password = "sH4384kJ",
            //    LocalPath = @"C:\\GNCMexico\\EOMNotify\\OrderCreated",
            //    SftpDirectory = "/uat/ODXFileOutput/OrderCreated"
            //};

            using (iRouteEntities iRoute = new iRouteEntities())
            {
                // Obtener los valores desde la base de datos usando LINQ
                var config = iRoute.ConfigRappi.ToList();

                if (config.Any())
                {
                    // Buscar los valores correspondientes a cada campo en la base de datos
                    var host = config.FirstOrDefault(c => c.Campo == "host_sftp")?.Value;
                    var user = config.FirstOrDefault(c => c.Campo == "user_sftp")?.Value;
                    var password = config.FirstOrDefault(c => c.Campo == "password_sftp")?.Value;

                    //var localPath = "C:\\GNCMexico\\iRoute\\OrderCreated";
                    var localPath = config.FirstOrDefault(c => c.Campo == "localpath_sftp_create")?.Value;

                    //var sftpDirectory = "/uat/ODXFileOutput/OrderCreated";
                    var sftpDirectory = config.FirstOrDefault(c => c.Campo == "path_sftp_create")?.Value;

                    // Verificamos si todos los valores necesarios fueron encontrados
                    if (host != null && user != null && password != null && localPath != null && sftpDirectory != null)
                    {
                        return new SFTPConfig
                        {
                            Host = host,
                            User = user,
                            Password = password,
                            LocalPath = localPath,
                            SftpDirectory = sftpDirectory
                        };
                    }
                    else
                    {
                        throw new InvalidOperationException("No se encontraron todos los valores de configuración en la base de datos..");
                    }
                }
                else
                {
                    throw new InvalidOperationException("No se encontró ninguna configuración en la base de datos..");
                }
            }
        }
    }
}

//CREATE TABLE EOMNotification_HeaderPickUp (
//    Id INT IDENTITY(1,1) PRIMARY KEY,    -- Campo Id como clave primaria, con auto incremento
//    OrderNumber VARCHAR(50),              -- Asumimos que es un string
//    OrderDate DATETIME,                   -- Fecha y hora del pedido
//    TiendaId VARCHAR(50),                 -- String que almacena el ID de la tienda
//    Tienda VARCHAR(100),                  -- Nombre de la tienda
//    NombreCliente VARCHAR(100),           -- Primer nombre del cliente
//    ApellidoCliente VARCHAR(100),         -- Apellido del cliente
//    Direccion1 VARCHAR(255),              -- Dirección 1
//    Direccion2 VARCHAR(255),              -- Dirección 2
//    Ciudad VARCHAR(100),                  -- Ciudad
//    Estado VARCHAR(100),                  -- Estado
//    CodigoPostal VARCHAR(20),             -- Código postal
//    Pais VARCHAR(100),                    -- País
//    TelefonoCliente VARCHAR(50),          -- Teléfono del cliente
//    CorreoCliente VARCHAR(100),           -- Correo electrónico del cliente
//    MetodoPago VARCHAR(50),               -- Método de pago
//    MetodoEntrega VARCHAR(50),            -- Método de entrega
//    TotalPiezas INT,                      -- Número total de piezas (int)
//    Estatus VARCHAR(50),                  -- Estado del pedido
//    TotalOrden DECIMAL(10, 2)             -- Total de la orden (decimal)
//);