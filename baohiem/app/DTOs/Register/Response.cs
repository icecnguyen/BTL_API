namespace app.DTOs.Register
{
    public class Response
    {
        public int Id
        {
            get;
            set;
        }

        public string TenNguoiDung 
        { 
            get; 
            set; 
        } = string.Empty;

        public string HoTen 
        { 
            get; 
            set; 
        } = string.Empty;

        public string? Email 
        { 
            get; 
            set; 
        }

        public string? Sdt 
        { 
            get; 
            set; 
        }

        public string VaiTro 
        { get; 
            set; 
        } = string.Empty;
    }
}