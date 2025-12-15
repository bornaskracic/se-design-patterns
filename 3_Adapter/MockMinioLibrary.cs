using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class MockMinioLibrary
    {
        public void Upload(Byte[] content, string filename) { 
            // perform upload to minio service using byte array, file name and other metadata...
        
        }
    }
}
