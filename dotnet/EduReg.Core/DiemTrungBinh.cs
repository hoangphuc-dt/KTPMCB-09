using System;

namespace EduReg.Core
{
    /// <summary>Bài 9.4: điểm trung bình có trọng số theo tín chỉ.</summary>
    public static class DiemTrungBinh
    {
        /// <summary>
        /// Điểm TB = Σ(điểm × tín chỉ) / Σ(tín chỉ), làm tròn 2 chữ số.
        /// Mảng rỗng trả 0. Hai mảng khác độ dài ném ArgumentException.
        /// </summary>
        public static double TinhDiemTB(double[] diem, int[] tinChi)
        {
            if (diem.Length != tinChi.Length)
                throw new ArgumentException("Hai mảng điểm và tín chỉ phải cùng độ dài.");

            if (diem.Length == 0)
                return 0;

            double tongDiem = 0;
            int tongTinChi = 0;

            for (int i = 0; i < diem.Length; i++)
            {
                tongDiem += diem[i] * tinChi[i];
                tongTinChi += tinChi[i];
            }

            if (tongTinChi == 0)
                return 0;

            return Math.Round(tongDiem / tongTinChi, 2, MidpointRounding.AwayFromZero);
        }
    }
}
