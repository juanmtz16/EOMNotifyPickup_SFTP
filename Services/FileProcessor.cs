using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SFTPFileProcessor;
using SFTPFileProcessor.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace SFTPFileProcessor.Services
{
    public class FileProcessor
    {
        public void ProcessFile(string filePath)
        {
            // Leer el archivo JSON
            var fileContent = File.ReadAllText(filePath);

            // Deserializar el contenido JSON
            var orders = JsonConvert.DeserializeObject<List<SFTPOrderModel>>(fileContent);

            using (var dbContext = new EOMNotifyEntities())
            {
                foreach (var order in orders)
                {
                    // Verificar si el OrderType es "pickup" y si CustomData5 está vacío
                    if (order.OrderType == "pickup" && string.IsNullOrEmpty(order.CustomData5))
                    {
                        var tiendaId = order.AffiliateExternalID;
                        var orderNumber = order.OrderNumber;

                        // Verificar si ya existe el registro
                        bool existe = dbContext.EOMNotification_HeaderPickUp
                            .Any(x => x.OrderNumber == orderNumber && x.TiendaId == tiendaId);

                        if (existe)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"⚠️ El registro con OrderNumber {orderNumber} y TiendaId {tiendaId} ya existe en la base de datos. Se omitirá la inserción.");
                            Console.ResetColor();
                            continue; // Saltar al siguiente pedido
                        }

                        // Determinar canal de venta
                        int canalVentaId = GetSalesChannel(order);

                        // Crear objeto EOMNotification_HeaderPickUp
                        var headerPickUp = new EOMNotification_HeaderPickUp
                        {
                            OrderNumber = order.OrderNumber,
                            OrderDate = order.OrderDate,
                            TiendaId = order.AffiliateExternalID,
                            Tienda = CleanStoreName(order.AffiliateCompany),
                            NombreCliente = order.Customer.BillingAddress.FirstName,
                            ApellidoCliente = order.Customer.BillingAddress.LastName,
                            Direccion1 = order.Customer.BillingAddress.Address1,
                            Direccion2 = order.Customer.BillingAddress.Address2,
                            Ciudad = order.Customer.BillingAddress.City,
                            Estado = order.Customer.BillingAddress.State,
                            CodigoPostal = order.Customer.BillingAddress.Zip,
                            Pais = order.Customer.BillingAddress.Country,
                            TelefonoCliente = order.Customer.BillingAddress.PhoneNumbers[0].Phone,
                            CorreoCliente = order.Customer.Emails[0].Email,
                            MetodoPago = order.Payments.Count > 0 ? order.Payments[0].TypeCode : "Desconocido",
                            MetodoEntrega = order.OrderType,
                            TotalPiezas = CalculateTotalItems(order),
                            Estatus = order.OrderStatus,
                            TotalOrden = (decimal)order.OrderTotal,
                            canal_venta = canalVentaId,
                            MetodoPagoId = order.Payments.Count > 0 ? order.Payments[0].TypeID : 0
                        };
                        // subir al servidor 96

                        // Guardar registro nuevo
                        dbContext.EOMNotification_HeaderPickUp.Add(headerPickUp);
                        dbContext.SaveChanges();

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"✅ Registro insertado correctamente: OrderNumber {orderNumber}, TiendaId {tiendaId}");
                        Console.ResetColor();
                    }
                }
            }
        }

        // ****************** ACTUALIZAR CAMPOS EN LA BD *************************** 
        //public void ProcessFile(string filePath)
        //{
        //    string logsDir = @"C:\GNCMexico\EOMNotify\Logs";
        //    string logFilePath = string.Empty;
        //    bool huboError = false;

        //    void Log(string message)
        //    {
        //        try
        //        {
        //            if (!Directory.Exists(logsDir))
        //                Directory.CreateDirectory(logsDir);

        //            if (string.IsNullOrEmpty(logFilePath))
        //                logFilePath = Path.Combine(logsDir, $"Error_{Path.GetFileNameWithoutExtension(filePath)}_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

        //            File.AppendAllText(logFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
        //            huboError = true;
        //        }
        //        catch
        //        {
        //            // Evita que errores de log detengan el flujo
        //        }
        //    }

        //    try
        //    {
        //        string fileContent;

        //        try
        //        {
        //            fileContent = File.ReadAllText(filePath);
        //        }
        //        catch (Exception ex)
        //        {
        //            Log($"❌ ERROR al leer archivo: {ex.Message}");
        //            return;
        //        }

        //        List<SFTPOrderModel> orders;
        //        try
        //        {
        //            orders = JsonConvert.DeserializeObject<List<SFTPOrderModel>>(fileContent);
        //            if (orders == null)
        //            {
        //                Log("⚠️ El archivo JSON está vacío o no contiene una lista válida.");
        //                return;
        //            }
        //        }
        //        catch (JsonReaderException jex)
        //        {
        //            Log($"❌ ERROR: JSON corrupto en archivo {filePath}: {jex.Message}");
        //            return;
        //        }
        //        catch (Exception ex)
        //        {
        //            Log($"❌ ERROR inesperado al deserializar JSON: {ex.Message}");
        //            return;
        //        }

        //        using (var dbContext = new EOMNotifyEntities())
        //        {
        //            foreach (var order in orders)
        //            {
        //                try
        //                {
        //                    if (order.OrderType == "pickup" && string.IsNullOrEmpty(order.CustomData5))
        //                    {
        //                        var tiendaId = order.AffiliateExternalID;
        //                        var orderNumber = order.OrderNumber;

        //                        var registros = dbContext.EOMNotification_HeaderPickUp
        //                            .Where(x => x.OrderNumber == orderNumber
        //                                     && x.TiendaId == tiendaId
        //                                     && x.canal_venta == 0)
        //                            .ToList();

        //                        if (registros.Any())
        //                        {
        //                            int canalVentaId = GetSalesChannel(order);

        //                            foreach (var registro in registros)
        //                            {
        //                                registro.canal_venta = canalVentaId;

        //                                Console.ForegroundColor = ConsoleColor.Yellow;
        //                                Console.WriteLine($"🔄 canal_venta actualizado → OrderNumber {orderNumber}, TiendaId {tiendaId}");
        //                                Console.ResetColor();
        //                            }

        //                            dbContext.SaveChanges();

        //                            Console.ForegroundColor = ConsoleColor.Green;
        //                            Console.WriteLine($"✅ {registros.Count} registro(s) actualizado(s): OrderNumber {orderNumber}, TiendaId {tiendaId}");
        //                            Console.ResetColor();
        //                        }
        //                        else
        //                        {
        //                            Console.ForegroundColor = ConsoleColor.Cyan;
        //                            Console.WriteLine($"ℹ️ Sin cambios: OrderNumber {orderNumber}, TiendaId {tiendaId}");
        //                            Console.ResetColor();
        //                        }
        //                    }
        //                }
        //                catch (Exception exOrder)
        //                {
        //                    Log($"⚠️ ERROR al procesar OrderNumber {order?.OrderNumber ?? "N/A"}, TiendaId {order?.AffiliateExternalID ?? "N/A"}: {exOrder.Message}");
        //                    continue;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Log($"❌ ERROR global al procesar {filePath}: {ex.Message}");
        //    }

        //    // Si no hubo errores, eliminar log vacío si se creó por accidente
        //    if (!huboError && !string.IsNullOrEmpty(logFilePath) && File.Exists(logFilePath))
        //    {
        //        try { File.Delete(logFilePath); } catch { }
        //    }
        //}

        // Método para quitar guion inicial a nombre de tienda (-GNC eCommerce)
        private string CleanStoreName(string storeName)
        {
            if (string.IsNullOrWhiteSpace(storeName))
                return storeName;

            // Quita guiones iniciales y espacios
            storeName = storeName.TrimStart('-', ' ');
            // También elimina espacios extra al final
            return storeName.Trim();
        }

        // Método para calcular total de piezas
        public int CalculateTotalItems(SFTPOrderModel order)
        {
            int totalPiezas = 0;
            foreach (var shippingAddress in order.OrderShippingAddresses)
            {
                foreach (var item in shippingAddress.Items)
                {
                    totalPiezas += item.Quantity;
                }
            }
            return totalPiezas;
        }

        // Método para renombrar archivos
        public void RenameFile(string oldFilePath, string newFilePath)
        {
            if (File.Exists(oldFilePath))
            {
                File.Move(oldFilePath, newFilePath);
                Console.WriteLine($"Archivo renombrado: {oldFilePath} a {newFilePath}");
            }
        }

        private int GetSalesChannel(SFTPOrderModel order)
        {
            int id_canal = 0;
            var tienda = Int32.Parse(order.AffiliateExternalID);

            // Configuración de logs
            string logsDir = @"C:\GNCMexico\EOMNotify\Logs";
            string logFilePath = Path.Combine(logsDir, $"Magento_{DateTime.Now:yyyyMMdd}.txt");
            void LogMagento(string message)
            {
                try
                {
                    if (!Directory.Exists(logsDir))
                        Directory.CreateDirectory(logsDir);

                    File.AppendAllText(logFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
                }
                catch { /* evitar que errores de log interrumpan flujo */ }
            }

            try
            {
                // Si la tienda es 1198 - ecommerce (usa Magento)
                if (tienda == 1198)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        try
                        {
                            MagentoOrder magento_order = new MagentoOrder();
                            var magConfig = GetMagentoConfig();

                            client.DefaultRequestHeaders.Clear();
                            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", magConfig.ApiTokenMag);

                            string urlConsulta = magConfig.UrlBaseMag + order.OrderNumber;
                            HttpResponseMessage Res = client.GetAsync(urlConsulta).GetAwaiter().GetResult();

                            if (!Res.IsSuccessStatusCode)
                            {
                                LogMagento($"❌ Magento respondió con error HTTP {(int)Res.StatusCode} ({Res.ReasonPhrase}) para OrderNumber {order.OrderNumber} - URL: {urlConsulta}");
                                id_canal = 0;
                                return id_canal;
                            }

                            string response = Res.Content.ReadAsStringAsync().Result;
                            if (string.IsNullOrWhiteSpace(response))
                            {
                                LogMagento($"⚠️ Respuesta vacía desde Magento para OrderNumber {order.OrderNumber} - URL: {urlConsulta}");
                                id_canal = 0;
                                return id_canal;
                            }

                            try
                            {
                                magento_order = JsonConvert.DeserializeObject<MagentoOrder>(response);
                            }
                            catch (JsonException jex)
                            {
                                LogMagento($"❌ Error al deserializar JSON de Magento para OrderNumber {order.OrderNumber}: {jex.Message}");
                                id_canal = 0;
                                return id_canal;
                            }

                            if (magento_order == null || magento_order.status_histories == null)
                            {
                                LogMagento($"⚠️ Magento devolvió datos incompletos para OrderNumber {order.OrderNumber}");
                                id_canal = 0;
                                return id_canal;
                            }

                            bool match = magento_order.status_histories.Any(sh => sh.comment == "Order Placed by Store Administrator");

                            id_canal = match ? 3 : 1;
                            LogMagento($"✅ Canal de venta determinado correctamente para OrderNumber {order.OrderNumber}: {(match ? "3 (Administrador)" : "1 (Cliente Web)")}");
                        }
                        catch (HttpRequestException e)
                        {
                            LogMagento($"❌ Error de conexión HTTP con Magento para OrderNumber {order.OrderNumber}: {e.Message}");
                            id_canal = 0;
                        }
                        catch (TaskCanceledException)
                        {
                            LogMagento($"⏱️ Timeout al consultar Magento para OrderNumber {order.OrderNumber}");
                            id_canal = 0;
                        }
                        catch (Exception ex)
                        {
                            LogMagento($"❌ Error inesperado en GetSalesChannel (Magento) para OrderNumber {order.OrderNumber}: {ex.Message}");
                            id_canal = 0;
                        }
                    }
                }
                else
                {
                    // Identificar canal de venta por relación tienda <--> canal_venta
                    using (iRouteEntities db = new iRouteEntities())
                    {
                        id_canal = db.Rel_CanalVentaTienda
                            .Where(w => w.tienda_id == tienda)
                            .Select(s => s.canal_venta_id)
                            .FirstOrDefault();

                        id_canal = id_canal == 0 ? 4 : id_canal;
                    }
                }
            }
            catch (Exception ex)
            {
                LogMagento($"❌ Error global al determinar canal de venta para OrderNumber {order?.OrderNumber ?? "N/A"}: {ex.Message}");
                id_canal = 0;
            }

            return id_canal;
        }


        // Obtener valores para conexion a Magento
        private (string ApiTokenMag, string UrlBaseMag) GetMagentoConfig()
        {
            string logsDir = @"C:\GNCMexico\EOMNotify\Logs";
            string logFilePath = Path.Combine(logsDir, $"Magento_{DateTime.Now:yyyyMMdd}.txt");

            void LogMagento(string message)
            {
                try
                {
                    if (!Directory.Exists(logsDir))
                        Directory.CreateDirectory(logsDir);

                    File.AppendAllText(logFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
                }
                catch { /* evita que el fallo de log interrumpa flujo */ }
            }

            try
            {
                using (var db = new iRouteEntities())
                {
                    var token = db.ConfigRappi
                        .Where(c => c.Campo == "apiTokenMag")
                        .Select(c => c.Value)
                        .FirstOrDefault();

                    var url = db.ConfigRappi
                        .Where(c => c.Campo == "urlBaseMag")
                        .Select(c => c.Value)
                        .FirstOrDefault();

                    if (string.IsNullOrEmpty(token))
                    {
                        LogMagento("❌ No se encontró 'apiTokenMag' en la tabla ConfigRappi.");
                    }

                    if (string.IsNullOrEmpty(url))
                    {
                        LogMagento("❌ No se encontró 'urlBaseMag' en la tabla ConfigRappi.");
                    }

                    if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(url))
                    {
                        throw new Exception("Faltan valores en ConfigRappi para conexión Magento (token o URL).");
                    }

                    LogMagento("✅ Configuración de Magento obtenida correctamente desde base de datos.");
                    return (token, url);
                }
            }
            catch (System.Data.Entity.Core.EntityException ex)
            {
                LogMagento($"❌ Error de conexión a base de datos (EntityException): {ex.Message}");
                throw new Exception("No se pudo conectar a la base de datos para obtener configuración de Magento.", ex);
            }
            catch (InvalidOperationException ex)
            {
                LogMagento($"⚠️ Error al ejecutar consulta en ConfigRappi: {ex.Message}");
                throw new Exception("Error al consultar tabla ConfigRappi para Magento.", ex);
            }
            catch (Exception ex)
            {
                LogMagento($"❌ Error inesperado en GetMagentoConfig(): {ex.Message}");
                throw; // se relanza para que lo capture el nivel superior
            }
        }
    }
}