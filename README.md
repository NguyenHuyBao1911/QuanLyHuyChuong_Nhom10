# QUẢN LÝ VẬN ĐỘNG VIÊN VÀ HUY CHƯƠNG SEA GAMES 33

Ứng dụng C# Windows Forms, Visual Studio, .NET Framework 4.8 và SQL Server.

## Mở nhanh

1. Tải file ZIP và **giải nén toàn bộ** vào một thư mục trên máy Windows.
2. Mở thư mục vừa giải nén.
3. Nhấp đúp `QuanLyHuyChuong.sln` để mở bằng Visual Studio 2019/2022.
4. Chọn cấu hình `Debug` và `Any CPU`.
5. Nhấn **F5** (Start).

**Ứng dụng tự tạo database `HUYCHUONG` và 3 bảng khi chạy lần đầu. Bạn không cần mở SSMS hoặc chạy `Database.sql` trước.** Khi mở lần đầu, LocalDB có thể mất vài giây để khởi động.

## Yêu cầu trên máy

- Windows 10/11.
- Visual Studio 2019 hoặc 2022 có workload **.NET desktop development**.
- .NET Framework 4.8 Developer Pack/Targeting Pack.
- SQL Server Express LocalDB (trong Visual Studio Installer, vào `Modify` → `Individual components` và cài `SQL Server Express LocalDB` nếu máy chưa có).

Ứng dụng dùng LocalDB theo cấu hình mặc định. Nếu máy đã có SQL Server Express hoặc SQL Server riêng, mở `QuanLyHuyChuong/App.config` và sửa `Data Source` thành tên máy chủ đang dùng. Ví dụ SQL Express thường là `Data Source=.\SQLEXPRESS;...`.

## Các chức năng theo đề

### F1 – Thêm nội dung thi đấu

- Mở từ menu **Chức năng → Thêm nội dung thi đấu** hoặc nhấn `F1`.
- Tên nội dung bắt buộc, tối đa 100 ký tự.
- Môn thi không bắt buộc, tối đa 50 ký tự.
- Để trống môn thi sẽ lưu `NULL` trong SQL Server.
- Thêm thành công thì đóng cửa sổ và quay về bảng tổng sắp.

### F2 – Quản lý vận động viên

- Mở từ menu **Chức năng → Quản lý vận động viên** hoặc nhấn `F2`.
- Có mã VĐV (tối đa 10 ký tự), tên, giới tính Nam/Nữ và danh sách chọn 11 quốc gia theo đề.
- DataGridView hiển thị mã, họ tên, giới tính, quốc gia.
- Chọn một dòng sẽ đưa dữ liệu của vận động viên đó lên các ô nhập.
- Nút **Thêm / Cập nhật** tự xác định theo mã: mã chưa tồn tại thì thêm mới, mã đã tồn tại thì cập nhật.
- Mã VĐV và tên VĐV không được để trống.
- Nếu VĐV chưa có huy chương, ứng dụng cho phép xóa trực tiếp. Nếu đã có huy chương, ứng dụng hỏi xác nhận Yes/No; chọn Yes sẽ xóa các bản ghi huy chương liên quan và VĐV trong cùng một transaction.

### F3 – Ghi nhận huy chương

- Mở từ menu **Chức năng → Ghi nhận huy chương** hoặc nhấn `F3`.
- Ba combobox gồm vận động viên, nội dung thi đấu, huy chương (Vàng/Bạc/Đồng).
- Quốc tịch và môn thi hiển thị ở TextBox chỉ đọc, thay đổi theo lựa chọn combobox.
- Một vận động viên không thể có hai loại huy chương ở cùng một nội dung thi đấu. Quy tắc được kiểm tra ở giao diện và được bảo vệ thêm bằng UNIQUE constraint trong CSDL.

### Yêu cầu 4 – Bảng tổng sắp huy chương

- Bảng chính luôn hiển thị đủ 11 quốc gia trong đề.
- Tự đếm số huy chương Vàng, Bạc, Đồng và Tổng.
- Xếp hạng ưu tiên Vàng giảm dần, sau đó Bạc giảm dần, rồi Đồng giảm dần.
- Hai hoặc nhiều quốc gia bằng nhau cả ba chỉ số sẽ đồng hạng (`RANK()`); thứ tự quốc gia chỉ dùng để hiển thị ổn định, không làm thay đổi hạng.
- Mở lại F1/F2/F3 xong, bảng tổng sắp tự tải lại.

## Cấu trúc CSDL

CSDL `HUYCHUONG` gồm đúng 3 bảng chính theo đề:

- `VanDongVien(MaVDV, TenVDV, GioiTinh, QuocGia)`.
- `NoiDungThiDau(MaNoiDung, TenNoiDung, MonThi)`.
- `HuyChuong(MaHuyChuong, MaVDV, MaNoiDung, LoaiHuyChuong)`.

`MaVDV` là khóa chính; `MaNoiDung` và `MaHuyChuong` tự tăng. `MonThi` và `LoaiHuyChuong` được phép NULL theo sơ đồ đề. Có khóa ngoại từ `HuyChuong` tới hai bảng cha và UNIQUE `(MaVDV, MaNoiDung)` để bảo đảm quy tắc mỗi vận động viên chỉ có một loại huy chương ở một nội dung.

## File trong gói

- `QuanLyHuyChuong.sln`: solution mở trực tiếp bằng Visual Studio.
- `QuanLyHuyChuong/`: mã nguồn ứng dụng Windows Forms.
- `Database.sql`: script SQL Server tạo CSDL thủ công (không bắt buộc nếu chạy ứng dụng vì có tự khởi tạo).
- `README.md`: hướng dẫn sử dụng.

## Lưu ý kiểm thử

CSDL mới tạo không có dữ liệu mẫu, nên lần đầu bảng tổng sắp hiển thị 11 quốc gia với 0 huy chương. Hãy thêm nội dung thi đấu ở F1, thêm vận động viên ở F2 rồi ghi nhận huy chương ở F3 để kiểm tra bảng tổng sắp.
