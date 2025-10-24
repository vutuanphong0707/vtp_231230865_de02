using System.ComponentModel.DataAnnotations;

namespace vtp_231230865_de02.Models
{
    public class VtpCatalog
    {
        [Key]
        public int VtpId { get; set; }

        [Required]
        [Display(Name = "Tên sản phẩm")]
        public string VtpCateName { get; set; }

        [Required]
        [Display(Name = "Giá")]
        [DataType(DataType.Currency)]
        public decimal VtpCatePrice { get; set; }

        [Required]
        [Display(Name = "Số lượng")]
        public int VtpCateQty { get; set; }

        [Display(Name = "Hình ảnh")]
        public string VtpPicture { get; set; }

        [Required]
        [Display(Name = "Kích hoạt")]
        public bool VtpCateActive { get; set; }
    }
}
