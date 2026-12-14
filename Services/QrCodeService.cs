using QRCoder;

namespace Himmelbar.Services
{
    public class QrCodeService
    {
        public string GenerateQrCode(string url)
        {
            using var generator = new QRCodeGenerator();

            using var data = generator.CreateQrCode(
                url, QRCodeGenerator.ECCLevel.Q);

            using var qrCode = new PngByteQRCode(data);

            byte[] image = qrCode.GetGraphic(10);

            return "data:image/png;base64," +
                Convert.ToBase64String(image);
        }
    }
}