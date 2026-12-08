using System.Security.Cryptography;

namespace LuminaApp.BLL
{
    // Băm và kiểm tra mật khẩu bằng PBKDF2-SHA256 (không lưu mật khẩu gốc).
    // Định dạng lưu trong cột MatKhau: PBKDF2$<số vòng lặp>$<salt base64>$<hash base64>
    public static class MatKhauHelper
    {
        // Giá trị giữ chỗ trong LuminaData.sql: tài khoản chưa có mật khẩu thật
        public const string MatKhauChuaThietLap = "CHUA_THIET_LAP_DANG_NHAP";

        private const string Prefix = "PBKDF2";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 210_000;

        public static string BamMatKhau(string matKhau)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                matKhau, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            return Prefix + "$" + Iterations + "$"
                 + Convert.ToBase64String(salt) + "$"
                 + Convert.ToBase64String(hash);
        }

        public static bool KiemTra(string matKhau, string giaTriDaLuu)
        {
            string[] parts = giaTriDaLuu.Split('$');
            if (parts.Length != 4 || parts[0] != Prefix) return false;
            if (!int.TryParse(parts[1], out int iterations) || iterations <= 0) return false;

            byte[] salt;
            byte[] expected;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                matKhau, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
