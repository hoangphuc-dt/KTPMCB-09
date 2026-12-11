package edu.hcmue.edureg;

import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;

import static org.junit.jupiter.api.Assertions.assertEquals;

/** Bài 9.3: kiểm thử tham số hóa (JUnit 5) với các giá trị biên BVA của xepLoaiHocLuc. */
class HocLucTest {

    @ParameterizedTest(name = "điểm {0} -> {1}")
    @CsvSource({
        "0.0, Yếu",
        "1.99, Yếu",
        "2.0, Trung bình",
        "2.49, Trung bình",
        "2.5, Khá",
        "3.19, Khá",
        "3.2, Giỏi",
        "3.59, Giỏi",
        "3.6, Xuất sắc",
        "4.0, Xuất sắc",
        "-0.01, Không hợp lệ",
        "4.01, Không hợp lệ"
    })
    void xepLoai_cacBienVaGiaTriKhongHopLe(double diem, String mongDoi) {
        assertEquals(mongDoi, HocLuc.xepLoaiHocLuc(diem));
    }
}