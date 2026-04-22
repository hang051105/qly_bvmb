# Hướng dẫn tạo file .rpt Crystal Report 9

## Lưu ý quan trọng

File `.rpt` của Crystal Report là file **nhị phân** — không thể tạo bằng tay.  
Bạn phải tạo trực tiếp trong **Visual Studio** bằng Crystal Report Designer.

---

## Cách tạo từng file .rpt

### Bước 1 — Thêm file .rpt vào project

Trong **Solution Explorer** → chuột phải project `QLy_BVMB` →  
**Add** → **New Item** → chọn **Crystal Report** → đặt tên đúng theo bảng dưới.

---

## File 1: `RptHoaDon.rpt` — Hóa đơn thanh toán

### DataSet cần tạo (Add to report → ADO.NET → XML)

Tên DataSet: **HoaDon**

| Tên field         | Kiểu        | Hiển thị                        |
|-------------------|-------------|----------------------------------|
| SoHoaDon          | Number      | Số hóa đơn                      |
| MaVe              | String      | Mã vé                           |
| HoTen             | String      | Họ tên hành khách               |
| SDT               | String      | Số điện thoại                   |
| Email             | String      | Email                           |
| CCCD              | String      | Số CCCD                         |
| MaCB              | String      | Mã chuyến bay                   |
| HangHangKhong     | String      | Hãng hàng không                 |
| SanBayDi          | String      | Tên sân bay đi                  |
| ThanhPhoDi        | String      | Thành phố đi                    |
| SanBayDen         | String      | Tên sân bay đến                 |
| ThanhPhoDen       | String      | Thành phố đến                   |
| NgayGioDi         | DateTime    | Ngày giờ khởi hành              |
| NgayGioDen        | DateTime    | Ngày giờ hạ cánh dự kiến        |
| MaGhe             | String      | Mã ghế                          |
| LoaiGhe           | String      | Loại ghế (Phổ thông/Thương gia) |
| GiaVe             | Number      | Giá vé (đồng)                   |
| HanhLyKg          | Number      | Hành lý (kg)                    |
| PhiHanhLy         | Number      | Phí hành lý thêm                |
| PhuongThuc        | String      | Phương thức thanh toán          |
| TongTien          | Number      | Tổng tiền phải trả              |
| ThoiGianDat       | DateTime    | Thời gian đặt vé                |
| NgayIn            | DateTime    | Ngày in hóa đơn                 |

### Layout gợi ý

```
┌─────────────────────────────────────────────────────┐
│ REPORT HEADER                                        │
│  ✈  HÃNG HÀNG KHÔNG VIET AIR                        │
│     HÓA ĐƠN THANH TOÁN VÉ MÁY BAY                  │
│  Số HĐ: {SoHoaDon}    Mã vé: {MaVe}                │
│  Ngày in: {NgayIn}                                  │
├─────────────────────────────────────────────────────┤
│ DETAILS                                             │
│  THÔNG TIN HÀNH KHÁCH                               │
│   Họ tên:  {HoTen}     SDT: {SDT}                  │
│   Email:   {Email}     CCCD: {CCCD}                 │
│                                                     │
│  THÔNG TIN CHUYẾN BAY                               │
│   Chuyến bay: {MaCB}  |  {HangHangKhong}            │
│   {SanBayDi} ({ThanhPhoDi}) → {SanBayDen}           │
│   Khởi hành: {NgayGioDi}                            │
│   Hạ cánh:   {NgayGioDen}                           │
│   Ghế: {MaGhe}  ({LoaiGhe})                         │
│                                                     │
│  CHI TIẾT THANH TOÁN                                │
│   Giá vé:           {GiaVe}                         │
│   Hành lý ({HanhLyKg}kg):  {PhiHanhLy}              │
│   Phương thức:      {PhuongThuc}                    │
│   ─────────────────────────────                     │
│   TỔNG TIỀN:        {TongTien}                      │
├─────────────────────────────────────────────────────┤
│ REPORT FOOTER                                       │
│   Xin cảm ơn quý khách! Chúc quý khách có          │
│   một chuyến bay thoải mái và an toàn.              │
└─────────────────────────────────────────────────────┘
```

**Lưu ý định dạng số tiền:**  
Chọn field TongTien/GiaVe → Format Field → Number → chọn 1,000.00  
Sau đó thêm hậu tố " đ" bằng Custom Format.

---

## File 2: `RptBaoCaoDoanhThu.rpt` — Doanh thu vé

DataSet: **BaoCao** — các field:  
`SoHoaDon, MaVe, HoTen, MaChuyenBay, SanBayDi, SanBayDen, NgayGioDi, MaGhe, LoaiGhe, GiaVe, PhiHanhLy, PhuongThuc, TongTien, ThoiGianDat`

Gợi ý: Thêm **Group** theo `MaChuyenBay`, **Summary** SUM của `TongTien` ở Group Footer.

---

## File 3: `RptBCVeBanNgay.rpt` — Vé bán theo ngày

DataSet: **BaoCao** — các field:  
`Ngay (Date), SoVeDaBan (Number), DoanhThu (Number)`

---

## File 4: `RptBaoCaoKhachVip.rpt` — Khách VIP

DataSet: **BaoCao** — các field:  
`MaHK, HoTen, Email, SDT, SoVe, TongChiTieu, LanDatCuoi`

Gợi ý: Sort giảm dần theo `TongChiTieu`.

---

## File 5: `RptBaoCaoGheTrong.rpt` — Ghế trống

DataSet: **BaoCao** — các field:  
`MaCB, HangHangKhong, SanBayDi, SanBayDen, NgayGioDi, MaGhe, LoaiGhe, GiaVe, TrangThai`

Gợi ý: Thêm Group theo `MaCB`.

---

## Kết nối DataSource trong CR Designer

Khi Crystal Report Wizard hỏi Data Source:
1. Chọn **"In Project Data"** → **ADO.NET DataSets**
2. Nếu không thấy DataSet → chọn **"Create New Connection"** → **ADO.NET (XML)**
3. Nhập schema: kéo bảng vào "Fields to Display"

> **Quan trọng:** Tên DataSet trong designer **phải khớp** với tên DataTable trong code.  
> Code dùng `dt.TableName` mặc định (không set) — Crystal Report sẽ nhận DataTable đầu tiên.  
> Hoặc set `dt.TableName = "BaoCao"` và trong designer đặt tên bảng là `BaoCao`.

---

## Sau khi tạo xong file .rpt

1. Đặt file vào thư mục `Reports\` trong project
2. Properties của file → **Copy to Output Directory** → **Copy Always**
3. Build project → file `.rpt` sẽ copy vào `bin\Debug\Reports\`
4. Chạy → vào menu **Báo Cáo** → **Hóa Đơn Thanh Toán** hoặc **Báo Cáo Crystal Report**

---

## Cấu trúc thư mục sau khi build

```
bin\Debug\
  QLy_BVMB.exe
  Reports\
    RptHoaDon.rpt
    RptBaoCaoDoanhThu.rpt
    RptBCVeBanNgay.rpt
    RptBaoCaoKhachVip.rpt
    RptBaoCaoGheTrong.rpt
```
