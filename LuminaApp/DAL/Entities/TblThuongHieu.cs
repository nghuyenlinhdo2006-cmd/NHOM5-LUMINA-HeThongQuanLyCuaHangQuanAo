using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Entities;

[Table("tblThuongHieu")]
[Index("TenThuongHieu", Name = "UQ__tblThuon__98D6A834F9A6DEE1", IsUnique = true)]
public partial class TblThuongHieu
{
    [Key]
    public int MaThuongHieu { get; set; }

    [StringLength(100)]
    public string TenThuongHieu { get; set; } = null!;

    [StringLength(500)]
    public string? MoTa { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [InverseProperty("MaThuongHieuNavigation")]
    public virtual ICollection<TblSanPham> TblSanPhams { get; set; } = new List<TblSanPham>();
}
