using System;
using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests
{
    /// <summary>Bài 9.4: kiểm thử TinhDiemTB bằng NUnit 4.</summary>
    [TestFixture]
    public class DiemTrungBinhTests
    {
        // Mẫu AAA: Arrange (dữ liệu trong [TestCase]) – Act (gọi hàm) – Assert (Assert.That)

        // Kiểm thử vòng lặp: 0, 1, 2, nhiều phần tử
        [Test]
        public void TinhDiemTB_mangRong_tra0()
        {
            // Arrange
            var diem = new double[0];
            var tinChi = new int[0];

            // Act
            double ketQua = DiemTrungBinh.TinhDiemTB(diem, tinChi);

            // Assert
            Assert.That(ketQua, Is.EqualTo(0));
        }

        [Test]
        public void TinhDiemTB_mot_phanTu()
        {
            // Arrange
            var diem = new[] { 8.0 };
            var tinChi = new[] { 3 };

            // Act
            double ketQua = DiemTrungBinh.TinhDiemTB(diem, tinChi);

            // Assert: 8.0 × 3 / 3 = 8.00
            Assert.That(ketQua, Is.EqualTo(8.00).Within(1e-9));
        }

        [Test]
        public void TinhDiemTB_hai_phanTu()
        {
            // Arrange
            var diem = new[] { 8.0, 6.0 };
            var tinChi = new[] { 3, 2 };

            // Act
            double ketQua = DiemTrungBinh.TinhDiemTB(diem, tinChi);

            // Assert: (8×3 + 6×2) / 5 = 36 / 5 = 7.20
            Assert.That(ketQua, Is.EqualTo(7.20).Within(1e-9));
        }

        [Test]
        public void TinhDiemTB_nhieu_phanTu()
        {
            // Arrange
            var diem = new[] { 9.0, 7.0, 8.0, 5.0 };
            var tinChi = new[] { 3, 3, 2, 4 };

            // Act
            double ketQua = DiemTrungBinh.TinhDiemTB(diem, tinChi);

            // Assert: (27 + 21 + 16 + 20) / 12 = 84 / 12 = 7.00
            Assert.That(ketQua, Is.EqualTo(7.00).Within(1e-9));
        }

        // Làm tròn 2 chữ số
        [Test]
        public void TinhDiemTB_lamTron2ChuSo()
        {
            // Arrange: (7×1 + 8×2) / 3 = 23 / 3 = 7.6666... → 7.67
            var diem = new[] { 7.0, 8.0 };
            var tinChi = new[] { 1, 2 };

            // Act
            double ketQua = DiemTrungBinh.TinhDiemTB(diem, tinChi);

            // Assert
            Assert.That(ketQua, Is.EqualTo(7.67).Within(1e-9));
        }

        // Hai mảng khác độ dài phải ném ArgumentException
        [Test]
        public void TinhDiemTB_khacDoDai_nemArgumentException()
        {
            // Arrange
            var diem = new[] { 8.0, 6.0, 7.0 };
            var tinChi = new[] { 3, 2 };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => DiemTrungBinh.TinhDiemTB(diem, tinChi));
        }

        // So sánh số thực có dung sai (dùng Within)
        [TestCase(new double[] { 7.0, 8.0 }, new int[] { 1, 2 }, 7.67)]
        [TestCase(new double[] { 8.0, 7.0, 7.0 }, new int[] { 3, 2, 2 }, 7.43)]
        [TestCase(new double[] { 10.0, 0.0 }, new int[] { 1, 1 }, 5.00)]
        public void TinhDiemTB_tuCacBoDuLieu(double[] diem, int[] tinChi, double mongDoi)
        {
            // Act
            double ketQua = DiemTrungBinh.TinhDiemTB(diem, tinChi);

            // Assert
            Assert.That(ketQua, Is.EqualTo(mongDoi).Within(1e-9));
        }
    }
}
