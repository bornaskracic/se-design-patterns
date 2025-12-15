using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class FileHandlerAdapter : FileHandler
    {
        public MockMinioLibrary AdaptedMinio { get; set; }

        public FileHandlerAdapter(MockMinioLibrary adaptee)
        {
            AdaptedMinio = adaptee;
        }

        public void UploadFile(string filepath)
        {
            // conversion will be performed here

            var bytes = File.ReadAllBytes(filepath);
            var pathParts = filepath.Split('/');
            var name = pathParts[pathParts.Length - 1];

            AdaptedMinio.Upload(bytes, name);
        }
    }
}
