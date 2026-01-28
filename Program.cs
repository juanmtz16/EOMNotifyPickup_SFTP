using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using SFTPFileProcessor.Config;
using SFTPFileProcessor.Logs;
using SFTPFileProcessor.Services;
using Renci.SshNet.Messages;
using static System.Net.WebRequestMethods;
using Newtonsoft.Json;
using SFTPFileProcessor.Models;

namespace SFTPFileProcessor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Iniciando el proceso de obtención de datos...");

                // Obtener la configuración SFTP desde la BD
                var config = SFTPConfig.GetConfiguration();
                Console.WriteLine("Configuración SFTP obtenida con éxito.");

                // Crear el servicio SFTP
                var sftpService = new SFTPService(
                    config.Host,
                    config.User,
                    config.Password,
                    config.SftpDirectory
                );

                // Crear el procesador de archivos
                var fileProcessor = new FileProcessor();

                // listar los archivos en el directorio SFTP
                Console.WriteLine("Conectando al servidor SFTP...");
                var files = sftpService.ListFiles();
                Console.WriteLine($"Conexión exitosa. Se encontraron {files.Count()} archivos.");

                DateTime currentDate = DateTime.Now;

                DateTime dateLimit = currentDate.AddHours(-48); // Los archivos de las últimas 48 horas
                var recentFiles = files.Where(f => f.LastWriteTime >= dateLimit).ToList();
                Console.WriteLine($"Se encontraron {recentFiles.Count()} archivos en las ultimas 48 horas");

                //DateTime dateLimit = new DateTime(2025, 12, 1);
                //var recentFiles = files.Where(f => f.LastWriteTime >= dateLimit).ToList();
                //Console.WriteLine($"Se encontraron {recentFiles.Count} archivos desde diciembre del 2025.");

                //// Filtrar archivos específicamente del 22 de octubre de 2025
                //DateTime targetDate = new DateTime(2025, 10, 22);
                //var recentFiles = files.Where(f => f.LastWriteTime.Date == targetDate.Date).ToList();
                //Console.WriteLine($"Se encontraron {recentFiles.Count} archivos del {targetDate:dd/MM/yyyy}");

                // Procesar cada archivo encontrado
                foreach (var file in recentFiles)
                {
                    string localFilePath = Path.Combine(config.LocalPath, file.Name);

                    // Verificar si el archivo ya fue procesado (es decir, si existe en la carpeta local sin el sufijo "_Processed")
                    string processedFilePath = Path.Combine(
                        config.LocalPath,
                        Path.GetFileNameWithoutExtension(file.Name) + "_Processed.json"
                    );

                    if (System.IO.File.Exists(processedFilePath))
                    {
                        Console.WriteLine($"El archivo {file.Name} ya ha sido procesado, omitiendo...");
                        continue;
                    }

                    Console.WriteLine($"Procesando el archivo: {file.Name}");

                    // Descargar el archivo SFTP a la ruta local
                    Console.WriteLine($"Descargando archivo {file.Name} a la ruta local...");
                    sftpService.DownloadFile(file.FullName, localFilePath);
                    Console.WriteLine($"Archivo {file.Name} descargado exitosamente.");

                    // Procesar el archivo
                    Console.WriteLine($"Procesando el archivo {file.Name}...");
                    fileProcessor.ProcessFile(localFilePath);
                    Console.WriteLine($"Archivo {file.Name} procesado.");

                    // Renombrar el archivo después de procesarlo
                    string newFilePath = Path.Combine(
                        config.LocalPath,
                        Path.GetFileNameWithoutExtension(file.Name) + "_Processed.json"
                    );

                    Console.WriteLine($"Renombrando archivo a {newFilePath}...");
                    fileProcessor.RenameFile(localFilePath, newFilePath);
                    Console.WriteLine($"Archivo renombrado a {newFilePath}.");
                }

                Console.WriteLine("Proceso completado con éxito.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                LogHelper.LogError("Error en el procesamiento de archivos SFTP", ex);
            }
        }
    }
}

// ******************LEER ARCHIVOS LOCALES*************************** 
//private static void TimerElapsed(object sender, ElapsedEventArgs e)
//{
//    try
//    {
//        Console.WriteLine("Iniciando el proceso de lectura de archivos locales...");

//        string jsonFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Files");

//        if (!Directory.Exists(jsonFolderPath))
//        {
//            Console.WriteLine($"La carpeta {jsonFolderPath} no existe. Creándola...");
//            Directory.CreateDirectory(jsonFolderPath);
//        }

//        var fileProcessor = new FileProcessor();

//        // Filtrar solo archivos JSON que no tengan "_Processed" en el nombre
//        string[] jsonFiles = Directory.GetFiles(jsonFolderPath, "*.json")
//                                      .Where(f => !Path.GetFileName(f).Contains("_Processed"))
//                                      .ToArray();

//        if (jsonFiles.Length == 0)
//        {
//            Console.WriteLine("No se encontraron archivos JSON nuevos en la carpeta.");
//        }

//        foreach (var jsonFilePath in jsonFiles)
//        {
//            Console.WriteLine($"Procesando archivo: {Path.GetFileName(jsonFilePath)}");

//            fileProcessor.ProcessFile(jsonFilePath);

//            string processedFilePath = Path.Combine(
//                jsonFolderPath,
//                Path.GetFileNameWithoutExtension(jsonFilePath) + "_Processed.json"
//            );

//            fileProcessor.RenameFile(jsonFilePath, processedFilePath);
//            Console.WriteLine($"Archivo renombrado a {Path.GetFileName(processedFilePath)}.");
//        }

//        Console.WriteLine("Proceso completado con éxito.");
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"❌ ERROR: {ex.Message}");
//    }
//}