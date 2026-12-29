# PCCC

[HT2 Professional](../README.md) · [Mã nguồn](../src/Route/FireRun922.cs)

1. Chọn nhóm đầu phun, ống mềm, nhánh hoặc tủ chữa cháy. Chọn kiểu theo sơ đồ HT2.
2. Nhập thông số của kiểu đã chọn. Khi chọn tự động, kiểm tra bán kính tìm đầu phun. Chọn ống và thiết bị theo nhắc lệnh.
3. Kiểm tra từng điểm nối trong 3D, hướng đầu phun và phụ kiện. Đây là công cụ dựng hình, cần duyệt thiết kế riêng.
## 22 kiểu kết nối PCCC

| Nhóm | Kiểu | Đường đi | Thông số (mm) | Chọn đầu phun |
| --- | --- | --- | --- | --- |
| Phun lên | 1 | Rẽ ngang rồi lên | DN, Bán kính khi tự động | Tự động / thủ công |
| Phun lên | 2 | Lệch dọc tuyến | DN, Bán kính khi tự động, A | Tự động / thủ công |
| Phun lên | 3 | Hạ bậc rồi lên | DN, Bán kính khi tự động, A, B | Tự động / thủ công |
| Phun lên | 4 | Lên thẳng từ ống | DN, Bán kính khi tự động | Tự động / thủ công |
| Phun xuống | 1 | Rẽ ngang rồi xuống | DN, Bán kính khi tự động | Tự động / thủ công |
| Phun xuống | 2 | Vượt lên rồi xuống | DN, Bán kính khi tự động, A | Tự động / thủ công |
| Phun xuống | 3 | Vượt lên và lệch dọc | DN, Bán kính khi tự động, A, B | Tự động / thủ công |
| Phun xuống | 4 | Hạ bậc rồi xuống | DN, Bán kính khi tự động, A, B | Tự động / thủ công |
| Phun xuống | 5 | Vượt lên và hạ bậc | DN, Bán kính khi tự động, A, B, C | Tự động / thủ công |
| Ống mềm | 1 | Ống mềm uốn vồng | DN, Bán kính khi tự động | Tự động / thủ công |
| Ống mềm | 2 | Ống mềm trực tiếp | DN, Bán kính khi tự động | Tự động / thủ công |
| Ống mềm | 3 | Ống cứng nối mềm | DN, Bán kính khi tự động, A | Tự động / thủ công |
| Nối nhánh | 1 | Nối hai tuyến giao nhau | DN | — |
| Tủ 1 đầu | 1 | Nối thẳng từ trên | Theo đầu nối | — |
| Tủ 1 đầu | 2 | Nối từ cạnh tủ | A | — |
| Tủ 2 đầu | 1 | Hai đường độc lập từ trên | Theo đầu nối | — |
| Tủ 2 đầu | 2 | Hai đường độc lập bên hông | A | — |
| Tủ 2 đầu | 3 | Chung ống đứng bên hông | DN, A | — |
| Tủ 2 đầu | 4 | Chia giữa đỉnh tủ | DN, A | — |
| Tủ 2 đầu | 5 | Chia lệch đỉnh tủ | DN, A | — |
| Tủ 2 đầu | 6 | Chia giữa hai bên | DN, A, B | — |
| Tủ 2 đầu | 7 | Chia lệch hai bên | DN, A, B | — |

## Thao tác ống PCCC

- Kéo tuyến từ đầu nối trống
- Cút lên 90°
- Cút xuống 90°
- Cút lên 45°
- Cút xuống 45°
- Cút trái 90°
- Cút phải 90°
- Đặt chân rẽ
- Căn cao độ nhánh
- Căn nhánh vuông góc theo độ dốc ống chủ
- Chia hệ có nhiều mạng rời
- Xóa hệ logic
- Dời và nối
- Dời, căn và nối
- Căn đầu nối trong 3D
- Ngắt cặp đầu nối
- Xoay phụ kiện theo góc
- Xoay phụ kiện 180°
- Lật nhiều family
