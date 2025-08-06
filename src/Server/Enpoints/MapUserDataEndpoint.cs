using ckEditor2.Shared;
using ckEditor2.Shared.Logic;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.Options;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;

namespace ckEditor2.Server.Enpoints
{
    public static class MapUserDataEndpoint
    {

        public static RouteGroupBuilder MapUserEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/", UserModel.Get);
            group.MapPost("/", UserModel.Post);
            group.MapPost("/encrypt", UserModel.PostEncrypt);
            group.MapPost("/md5", UserModel.PostMd5);

            return group;
        }
    }

    public static class UserModel
    {
        public static async Task<IResult> Get(
            HttpRequest request,
            IOptions<AzureBlobUserSettings> optionsUserSettings)
        {
            var res = string.Empty;
            var blob = new AzureBlob(optionsUserSettings.Value);
            var userId = GetUserId(request.HttpContext);
            var tFileName = userId + "/" + optionsUserSettings.Value.BlobNameUserSettings;

            res = await blob.ReadBlob(tFileName);

            if (string.IsNullOrEmpty(res))
            {
                res = File.ReadAllText(@"./data/User_settings.json");

                await blob.WriteBlob(tFileName, res);
            }

            return Results.Ok(res);
        }

        public static async Task<IResult> Post(
            HttpRequest request,
            IOptions<AzureBlobUserSettings> optionsUserSettings,
            UserSettingsModel val)
        {
            var userId = GetUserId(request.HttpContext);
            var tFileName = userId + "/" + optionsUserSettings.Value.BlobNameUserSettings;

            var blob = new AzureBlob(optionsUserSettings.Value);
            var json = JsonSerializer.Serialize(val);
            var res = await blob.WriteBlob(tFileName, json);

            return Results.Ok();
        }

        private static string GetUserId(
            HttpContext httpContext)
        {
            var res = Guid.Empty.ToString();

            var identity = httpContext.User.Identity as ClaimsIdentity;
            List<Claim> claims = new List<Claim>();
            claims.AddRange(identity.Claims);

            res =
                claims?.
                Where(x => x.Type == ClaimTypes.NameIdentifier)?.
                FirstOrDefault(new Claim("default", res)).
                Value;

            return res;
        }

        [HttpPost]
        public static IResult PostMd5([FromBody] byte[] val)
        {
            var res = AesProcesing.md5(val);

            return Results.Ok(res);
        }

        [HttpPost]
        public static IResult PostEncrypt(Dictionary<string, byte[]> val)
        {
            var res = new Dictionary<string, byte[]>();
            var keyStr = AesProcesing.md5(val["pinMd5"]);
            val.Remove("pinMd5");

            foreach (var item in val)
            {
                var hardWareCode = Convert.ToUInt32(StaticValues.hidPageNumberMacros, 16) * 65536 + Convert.ToUInt32(item.Key, 16);
                //var json = string.Join("", item.Value);
                byte[] encrypted;

                using (Aes myAes = Aes.Create())
                {
                    // var key = new byte[] { 0x2b, 0x7e, 0x15, 0x16, 0x28, 0xae, 0xd2, 0xa6, 0xab, 0xf7, 0x15, 0x88, 0x09, 0xcf, 0x4f, 0x3c }; //Encoding.UTF8.GetBytes("2b7e151628aed2a6abf7158809cf4f3c");
                    var key = Calculations.ToBytes(keyStr);
                    var iv = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0a, 0x0b, 0x0c, 0x0d, 0x0e, 0x0f };
                    encrypted = AesProcesing.EncryptStringToBytes_Aes(item.Value, key, iv);
                    //encrypted = Encoding.UTF8.GetBytes(item.Value);
                    var roundtrip = AesProcesing.DecryptStringFromBytes_Aes(encrypted, key, iv);

                };

                res.Add($"macro.{hardWareCode}", encrypted);
            }

            return Results.Ok(res);
        }
    }
}
