using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class FileUploaderService
    {
        public FileUploaderService(FileHandlerAdapter adapter)
        {
            Adapter = adapter;
        }

        public FileHandlerAdapter Adapter { get; set; }
        public void OnPost(string filepath)
        {
            // I will not call this!
            // MinioMockService.Upload(Byte[], name);
            Adapter.UploadFile(filepath);
        }
    }
}
