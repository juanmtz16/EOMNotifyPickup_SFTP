using Renci.SshNet.Sftp;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Mail;

namespace SFTPFileProcessor.Services
{
    public class SFTPService
    {
        private string _host;
        private string _user;
        private string _password;
        private string _sftpDirectory;

        public SFTPService(string host, string user, string password, string sftpDirectory)
        {
            _host = host;
            _user = user;
            _password = password;
            _sftpDirectory = sftpDirectory;
        }

        public IEnumerable<SftpFile> ListFiles()
        {
            var connectionInfo = new ConnectionInfo(_host, _user, new PasswordAuthenticationMethod(_user, _password));

            using (var sftp = new SftpClient(connectionInfo))
            {
                sftp.Connect();
                var files = sftp.ListDirectory(_sftpDirectory);

                // Filtrar solo archivos (no directorios) que terminan con ".json"
                return files.Where(f => !f.IsDirectory && f.Name.EndsWith(".json")).Cast<SftpFile>();
            }
        }

        public void DownloadFile(string remoteFilePath, string localFilePath)
        {
            var connectionInfo = new ConnectionInfo(_host, _user, new PasswordAuthenticationMethod(_user, _password));

            using (var sftp = new SftpClient(connectionInfo))
            {
                sftp.Connect();
                using (var fileStream = File.Create(localFilePath))
                {
                    sftp.DownloadFile(remoteFilePath, fileStream);
                }
            }
        }
    }
}
