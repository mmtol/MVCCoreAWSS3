using Amazon.S3;
using Amazon.S3.Model;
using System.Net;

namespace MVCCoreAWSS3.Services
{
    public class ServiceStorageS3
    {
        private string bucket;
        private IAmazonS3 client;

        public ServiceStorageS3(IConfiguration conf, IAmazonS3 client)
        {
            bucket = conf.GetValue<string>("AWS:BucketName");
            this.client = client;
        }

        //metodo para subir ficheros
        public async Task<int> UploadFileAsync(string name, Stream stream)
        {
            PutObjectRequest request = new PutObjectRequest
            {
                Key = name,
                BucketName = bucket,
                InputStream = stream
            };

            PutObjectResponse response = await client.PutObjectAsync(request);
            if (response.HttpStatusCode == HttpStatusCode.OK)
            {
                //...
            }
            int code = (int)response.HttpStatusCode;
            return code;
        }

        //delete fichero
        public async Task DeleteFileAsync(string name)
        {
            DeleteObjectResponse response = await client.DeleteObjectAsync(bucket, name);
        }

        //recuperar todos los ficheros
        //debemos indicar la version aunque no haya
        public async Task<List<string>> GetFilesAsync()
        {
            ListVersionsResponse response = await client.ListVersionsAsync(bucket);
            //extraemos las keys (filename)
            //por defecto nos devuelve la ultima
            List<string> files = response.Versions.Select(x => x.Key).ToList();
            return files;
        }
    }
}
