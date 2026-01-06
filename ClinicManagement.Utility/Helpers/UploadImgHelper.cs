using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Utility.Helpers
{
    public static class UploadImgHelper
    {
        private static string GenerateUniqueKey()
        {
            return Guid.NewGuid().ToString();
        }

        private static string GetFileNameExtension(string fileName)
        {
            return Path.GetExtension(fileName);
        }

        public static async Task<string?> UploadFileAsync(IFormFile? file, string path)
        {
            if (file == null)
                return null;

            try
            {
                string fileName = file.FileName;
                string ext = GetFileNameExtension(fileName);
                if (!ext.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    fileName = GenerateUniqueKey() + ext;

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return fileName;
            }
            catch (Exception)
            {
                return null;
            }
        }


        public static bool DeleteFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                return true;
            }
            return false;
        }
    }
}
