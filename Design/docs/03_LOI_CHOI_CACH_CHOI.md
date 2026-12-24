# Hậu Duệ Hắc Hổ · Lối chơi và cách chơi

Tài liệu luật chơi cho agent dựng game. Nguồn chính là concept đã duyệt (`01_CONCEPT.md`).

- **[Chốt]**: lấy từ concept, không tự đổi.
- **[Đề xuất]**: Claude thêm để đủ làm prototype. Mọi con số [Đề xuất] để trong ScriptableObject, đo lại khi chơi thử rồi báo người dùng.

## 1. Tóm tắt lối chơi [Chốt]

Hành động màn ngang 2D: đi ngang, đánh đám đông, gặp trùm cuối mỗi màn, có cảnh kể giữa màn. Chiến đấu xoay quanh ba việc: **đánh, đỡ đúng lúc và vật ngã**. **Nhịp trống là tín hiệu chính**: người chơi nghe được thế trận trước khi nhìn thấy, kèm biểu tượng nhỏ cho người tắt tiếng.

Vòng chơi một màn: vào màn → đánh qua từng đoạn (khóa màn hình tới khi sạch địch) → nhặt binh khí, thuốc, trang quyền phổ → sới vật phụ (tùy chọn) → trùm nhiều pha → cảnh kể.

Lựa chọn xuyên suốt: **đang cầm binh khí thì không vào thế vật được**, nên người chơi luôn phải chọn giữa đánh nhanh (binh khí, đánh gục) và tha người (tay không, quật ngửa, cộng Tâm).

## 2. Điều khiển

### Bàn phím [Chốt]

| Phím | Việc |
| --- | --- |
| A / D | Đi trái, phải |
| W | Nhảy |
| S | Ngồi, hạ thấp |
| J | Đòn nhẹ |
| K | Đòn nặng |
| L | Đỡ; bấm đúng lúc (khoảng 0,1 giây) là hóa giải |
| I | Chiêu đặc biệt, tốn nội khí |
| O | Nắm, vào thế vật |
| U | Đổi thế tấn |
| Q / E | Đổi binh khí |

Thêm [Đề xuất]: Esc tạm dừng; Enter hoặc J bỏ qua hoặc lật tranh kể; phím mũi tên dùng như A, W, S, D cho người quen.

### Tay cầm [Đề xuất]

Concept chưa có tay cầm. Gợi ý theo bố cục Xbox, dùng Input System của Unity để một bộ hành động chạy cả hai.

| Nút | Việc |
| --- | --- |
| Cần trái / D-pad | Đi, ngồi (xuống) |
| A (nam) | Nhảy |
| X (tây) | Đòn nhẹ |
| Y (bắc) | Đòn nặng |
| B (đông) | Nắm, vào thế vật |
| RB | Đỡ, hóa giải |
| RT | Chiêu đặc biệt |
| LB | Đổi thế tấn |
| D-pad trái / phải khi đứng yên, hoặc LT + cần trái | Đổi binh khí |
| Start | Tạm dừng |

Trong thế vật, “bấm đúng hướng” dùng cần trái hoặc A/D (và W/S nếu cần 4 hướng).

### Tên hành động trong Input System [Đề xuất]

`Move`, `Jump`, `Crouch`, `LightAttack`, `HeavyAttack`, `Guard`, `Special`, `Grab`, `SwitchStance`, `WeaponPrev`, `WeaponNext`, `Pause`, `Confirm`. Xem `data/dieu_khien.json`.

## 3. Di chuyển [Đề xuất về số]

| Thông số | Giá trị gợi ý |
| --- | --- |
| Tốc độ đi | 4 đơn vị/giây (64 px/giây ở PPU 16) |
| Nhảy | cao khoảng 2,5 đơn vị, lên tới đỉnh trong 0,35 giây |
| Ngồi | hạ hitbox còn 60%; né được đòn cao |
| Trục sâu | **Không có**: game chạy trên một mặt phẳng ngang, có nhảy (như dòng màn ngang cổ điển). Màn thuyền và bãi muối dùng nền nổi, bậc, nước |

Ghi chú: concept không nói có đi lên xuống theo chiều sâu kiểu “beat 'em up” hay không. Gói này chọn một mặt phẳng có nhảy vì phím W là nhảy và S là ngồi. Hỏi người dùng nếu muốn đổi.

## 4. Đánh

### Đòn nhẹ và nặng

- **[Chốt]** J đòn nhẹ, K đòn nặng.
- **[Đề xuất] Chuỗi đòn tay không:** J, J, J (3 đòn nhẹ), đòn 3 đẩy lùi. J, J, K kết thúc bằng đòn nặng làm choáng. K đơn lẻ: đòn nặng chậm, phá thế đỡ của địch thường.
- **[Đề xuất] Đòn theo hướng:** S + K quét thấp (trước khi có Hổ Vĩ Tảo thì yếu hơn); W rồi K trên không đạp xuống.

| Đòn [Đề xuất] | Sát thương | Khởi | Ra đòn | Hồi | Ghi chú |
| --- | --- | --- | --- | --- | --- |
| Nhẹ 1 | 4 | 4 khung | 3 | 8 | Ở 60 khung/giây |
| Nhẹ 2 | 4 | 4 | 3 | 9 | |
| Nhẹ 3 | 6 | 6 | 3 | 14 | Đẩy lùi |
| Nặng | 12 | 14 | 4 | 18 | Phá thế đỡ địch thường |
| Nặng kết chuỗi (J, J, K) | 10 | 10 | 4 | 16 | Choáng 0,8 giây |

### Đòn nhử [Chốt]

Bấm K rồi hủy bằng L để lừa địch đỡ sớm, mở đường cho tay trảo. **[Đề xuất]:** được hủy trong 8 khung đầu của đòn nặng; địch có AI đỡ sẽ giơ tay đỡ, rồi bị mở thế 0,5 giây.

## 5. Đỡ và hóa giải

- **[Chốt]** Giữ L để đỡ. Bấm L đúng lúc, khoảng 0,1 giây trước khi đòn trúng, là **hóa giải**.
- **[Chốt]** Mức Dễ nới khung hóa giải.
- **[Đề xuất]:**
  - Đỡ thường giảm 80% sát thương, đẩy lùi nhẹ, tốn một chút sức đỡ (thanh ẩn, vỡ sau 5 đòn nặng liên tiếp thì choáng 1 giây).
  - Hóa giải: không mất máu, địch mất thế 0,6 giây, cộng nội khí (xem mục 8).
  - Khung hóa giải: Dễ 10 khung, Thường 6 khung, Khó 4 khung (ở 60 khung/giây; 6 khung = 0,1 giây).
  - Không đỡ được đòn vật (nắm). Đòn vật phải thoát trong thế vật hoặc né bằng nhảy/ngồi.

## 6. Ba thế tấn [Chốt]

Bấm U để đổi vòng: thấp → trung bình → một chân → thấp.

| Thế | Dùng để | Đề xuất hiệu ứng |
| --- | --- | --- |
| Tấn thấp | Vững để vật | Vào thế vật nhanh hơn, khó bị đẩy lùi, đi chậm hơn 30% |
| Tấn trung bình | Đánh | Thế mặc định, chuỗi đòn đầy đủ |
| Tấn một chân | Đá và né | Đòn nặng thành đá xa hơn, né lùi nhanh, dễ bị quật hơn khi bị nắm |

Hiện thế tấn bằng dáng đứng nhân vật và một biểu tượng nhỏ trên HUD [Đề xuất].

## 7. Thế vật và nhịp trống

### Luật [Chốt]

- Bấm **O** khi sát địch để vào thế vật. **Trống đánh nhanh** là đã vào thế.
- Khi **trống dồn**, bấm đúng hướng để **quật hoặc thoát**.
- Quật ngửa được là thắng keo vật. Địch bị quật ngửa thì **chịu thua và rời trận**, cộng điểm Tâm.
- Đang cầm binh khí thì không vào thế vật.
- Luật lấy từ vật cổ truyền có thật: không được đánh, thắng khi lưng đối thủ chạm đất. Đòn kết thúc khi quật ngửa tên là **“Lấm Lưng Trắng Bụng”**.
- Nhịp trống báo trước đòn vật **của địch và của Trường**.

### Bốn tín hiệu trống [Chốt]

| id | Tín hiệu | Nghĩa trong game |
| --- | --- | --- |
| `vao_the` | Trống nhanh | Đã vào thế vật (mình hoặc địch nắm được) |
| `qua_nguy` | Trống chậm lại | Vừa thoát một lần bị quật, đang qua nguy |
| `sap_nga` | Trống dồn | Cửa sổ bấm hướng để quật hoặc thoát đang mở |
| `phan_thang_bai` | Một tiếng | Keo vật xong |

Mỗi tín hiệu có biểu tượng nhỏ trên đầu nhân vật cho người tắt tiếng [Chốt: “kèm biểu tượng nhỏ cho người tắt tiếng”].

### Cách chạy một keo vật [Đề xuất]

1. Trường bấm O trong tầm 0,8 đơn vị trước mặt, tay không. Thành công nếu địch không đang ra đòn; nếu địch đang ra đòn thì Trường bị trúng.
2. Trống `vao_the`. Hai bên giằng co 1,0 đến 2,0 giây (ngẫu nhiên theo độ khó). Trong lúc này bấm J/K để “ghì” cộng lợi thế, địch cũng ghì lại.
3. Trống `sap_nga`. Một mũi tên hướng hiện ra (trái, phải, hoặc xuống). Người chơi có 0,5 giây (Dễ 0,8, Khó 0,35) để bấm đúng hướng.
   - Đúng: quật ngửa → đòn “Lấm Lưng Trắng Bụng” → trống `phan_thang_bai`. Địch thường chịu thua và rời trận. Trùm mất một nấc máu vật (xem tài liệu màn chơi).
   - Sai hoặc không bấm: mất lợi thế; nếu lợi thế đã thấp thì Trường bị quật, mất máu, trống `qua_nguy`, có 1 lần nữa.
4. **Khi địch nắm Trường:** trống `vao_the` báo trước 0,4 giây khi địch sắp nắm (đủ để đỡ không được nhưng nhảy, ngồi hay lùi được). Nếu bị nắm, đến `sap_nga` thì bấm hướng ngược với mũi tên để thoát.

Địch chịu thua [Đề xuất]: quỳ xuống 3 giây rồi bỏ chạy khỏi màn hình. Đánh trúng họ lúc đang quỳ là “đánh quá tay”, trừ Tâm.

## 8. Nội khí [Chốt]

- Vạch ba đoạn. Đầy dần khi **đỡ đúng** và **vật thành công**. Dùng cho **chiêu đặc biệt** (phím I).
- Hắc Hổ Liên Hoàn tốn **hai vạch**.

Đề xuất số: mỗi đoạn 100 điểm. Hóa giải +35, đỡ thường +5, thắng keo vật +60, đánh trúng bằng đòn thường +0 (để nội khí đến từ phòng thủ và vật, đúng tinh thần concept).

## 9. Chiêu Hắc Hổ quyền

### Danh sách [Chốt về tên và mô tả]

| # | id | Chiêu | Mô tả |
| --- | --- | --- | --- |
| 1 | `ho_xuat_son` | Hổ Xuất Sơn | Lao tới đấm thẳng, mở đầu chuỗi đòn |
| 2 | `ho_vi_tao` | Hổ Vĩ Tảo | Quét chân thấp như đuôi hổ, dùng đòn chân của vật |
| 3 | `ho_trao` | Hổ Trảo | Tay trảo đánh vào điểm yếu, phá thế đỡ |
| 4 | `ho_khieu` | Hổ Khiếu | Hét dồn nội khí, đẩy lùi đám đông |
| 5 | `ho_phuc` | Hổ Phục | Hạ thấp né đòn cao rồi phản đòn ngay |
| 6 | `ho_duoc_gian` | Hổ Dược Giản | Nhảy qua mương, đạp từ trên xuống |
| 7 | `ho_bao_son` | Hổ Bão Sơn | Ôm khóa sau, nhấc bổng rồi quật ngửa |
| 8 | `hac_ho_lien_hoan` | Hắc Hổ Liên Hoàn | Chuỗi đòn dài, tốn hai vạch nội khí |
| 9 | `ho_quy_son` | Hổ Quy Sơn | Chỉ hóa giải, không ra đòn; chiêu của kết cục Truyền Quyền |

Tất cả tên chiêu là hư cấu. Bản đầu có 5 trong 9 chiêu [Chốt]; gói này đề xuất chiêu 1 đến 5 (xem `02_COT_TRUYEN.md` mục 7).

### Cách bấm [Đề xuất]

Concept chỉ nói phím I là chiêu đặc biệt. Để có 9 chiêu với một phím, gợi ý ghép I với hướng và thế tấn:

| Chiêu | Bấm | Nội khí |
| --- | --- | --- |
| Hổ Xuất Sơn | I (đứng, tấn trung bình) | 1 vạch |
| Hổ Vĩ Tảo | S + I | 1 vạch |
| Hổ Trảo | Tiến (về phía địch) + I | 1 vạch |
| Hổ Khiếu | Lùi + I | 1 vạch |
| Hổ Phục | Giữ L, khi hóa giải được đòn cao thì bấm I | 0 (thưởng của hóa giải) |
| Hổ Dược Giản | Trên không + I | 1 vạch |
| Hổ Bão Sơn | Trong thế vật, khi trống `sap_nga`, bấm I thay cho hướng | 1 vạch, quật chắc chắn |
| Hắc Hổ Liên Hoàn | Tấn thấp + I | 2 vạch [Chốt] |
| Hổ Quy Sơn | Không bấm: tự kích hoạt ở pha ẩn trận cuối, chỉ L có tác dụng | 0 |

Chiêu chưa mở thì phím tổ hợp không làm gì (hoặc ra đòn thường). Hiện cửa sổ “Chiêu mới” khi nhặt trang, có dòng hướng dẫn bấm và một bức tranh nhỏ.

## 10. Binh khí [Chốt]

| id | Binh khí | Điểm mạnh | Điểm yếu |
| --- | --- | --- | --- |
| `tay_khong` | Tay không | Nhanh, vào thế vật được | Tầm ngắn |
| `gay_tre` | Gậy tre | Tầm xa, quét được đám đông | Yếu khi bị áp sát |
| `con` | Côn | Đòn nặng, phá thế đỡ | Chậm |
| `xich` | Xích | Kéo địch lại gần để vật | Dễ bị hóa giải |
| `dao` | Đao | Sát thương cao | Không vào thế vật khi đang cầm |
| `song_kiem` | Song kiếm (chỉ Lam) | Rất nhanh | Ít máu |

- Binh khí nhặt từ địch và **rơi khi bị đánh mạnh** [Chốt].
- Đang cầm binh khí thì không vào thế vật [Chốt].
- [Đề xuất] Mang tối đa 2 binh khí + tay không; Q/E xoay vòng. Mỗi binh khí có độ bền (số đòn trúng) rồi gãy: gậy tre 20, côn 25, xích 18, đao 15. Xích: K kéo địch trong tầm 3 đơn vị lại sát người, rồi tự chuyển sang tay không để bấm O ngay.
- Số liệu gợi ý từng binh khí ở `data/binh_khi.json`.

## 11. Máu, chết và lưu [Đề xuất]

| Thông số | Giá trị gợi ý |
| --- | --- |
| Máu Trường | 100 |
| Máu Lam (hồi tưởng) | 70 (“ít máu”) |
| Hồi máu | Chỉ bằng thuốc nam của Bà Lang và gói xôi/bánh đặt sẵn trong màn |
| Chết | Chơi lại từ đầu đoạn (đoạn khóa màn hình) hoặc đầu pha trùm |
| Lưu | Tự lưu cuối màn và ở mỗi trạm (miếu nhỏ ven đường ở phông nền, hoặc lều nghỉ). Lưu: màn đã qua, trang đã nhặt, Tâm, chiêu đã học, độ khó |
| Màn chơi lại | Được chọn lại màn đã qua để tìm trang bỏ lỡ; Tâm ghi theo lần chơi tốt nhất của mỗi màn |

## 12. Tiến trình và nâng cấp [Chốt]

Không có cửa hàng nâng chỉ số. Trường mạnh lên bằng:

- **Trang quyền phổ:** chín trang giấu trong năm màn, mỗi trang mở một chiêu.
- **Học từ người làng:** ở màn nghỉ, ông Hắc Hổ, các đô vật trong làng và dân chài dạy thêm miếng vật và cách đỡ.
- **Thuốc nam của Bà Lang:** hồi máu và tăng nội khí tạm thời.
- **Sới vật phụ:** mỗi màn có một sới nhỏ để vật với người làng lấy phần thưởng.
- **Điểm Tâm:** ẩn, quyết định kết cục.

### Màn nghỉ [Đề xuất]

Màn nghỉ là một cảnh ngắn giữa hai màn (sân nhà, bến, lều chài). Mỗi lần học được một trong hai:

- **Miếng vật** (đề xuất): thêm thời gian giằng co có lợi, thêm một hướng quật phụ, hay cửa sổ `sap_nga` dài hơn 0,1 giây.
- **Cách đỡ** (đề xuất): sức đỡ thêm 1 đòn, hay hóa giải cộng thêm 10 nội khí.

### Sới vật phụ [Đề xuất]

Một keo vật 1 chọi 1, không binh khí, luật như mục 7. Thắng 2 trong 3 keo nhận một phần thưởng: thuốc nam, một lần học thêm ở màn nghỉ, hay gợi ý chỗ giấu trang. Thua không mất gì.

### Thuốc nam của Bà Lang [Đề xuất]

| id | Tên | Tác dụng |
| --- | --- | --- |
| `thuoc_hoi_mau` | Thuốc hồi | Hồi 40 máu |
| `thuoc_khi` | Thuốc khí | Đầy một vạch nội khí, nội khí tăng nhanh hơn 50% trong 30 giây |

Mang tối đa 2 mỗi loại. Mua bằng đồng tiền nhặt trong màn, hoặc nhận khi cứu dân làng.

## 13. Trống chèo của Chú Kép [Chốt]

Ở vài đoạn, Chú Kép Trống đi theo và đánh ba kiểu nhịp:

| id | Nhịp | Tác dụng | Đề xuất số |
| --- | --- | --- | --- |
| `nhip_hoi` | Nhịp hội | Tăng tốc độ đánh | +20% tốc độ đòn, 15 giây |
| `nhip_don` | Nhịp dồn | Tăng sức vật | Lợi thế giằng co +30%, cửa sổ `sap_nga` +0,15 giây, 15 giây |
| `nhip_lang` | Nhịp lắng | Hồi nội khí | +10 nội khí mỗi giây, 10 giây |

[Đề xuất] Chú đổi nhịp tự động theo đoạn (đông địch thì nhịp hội, gặp đô vật thì nhịp dồn, sau trận thì nhịp lắng). Chú không đánh, không chết; địch đánh chú thì chú ngừng trống 5 giây.

## 14. Địch thường

**Lính Bóng** [Chốt]: nhiều biến thể dao, gậy, ném bùn, vật. Bảng số [Đề xuất]:

| id | Biến thể | Máu | Hành vi |
| --- | --- | --- | --- |
| `linh_bong_tay_khong` | Tay không | 20 | Đấm 2 đòn, hay đỡ |
| `linh_bong_dao` | Dao | 18 | Lao tới đâm nhanh, rơi `dao` |
| `linh_bong_gay` | Gậy | 24 | Quét tầm xa, rơi `gay_tre` |
| `linh_bong_nem_bun` | Ném bùn | 14 | Đứng xa ném bùn làm chậm 1 giây |
| `linh_bong_vat` | Vật | 30 | Tìm cách nắm Trường; trống báo trước |

Ở màn 3, dân chài đi cà kheo đánh giúp Trường [Chốt]; đề xuất: họ làm choáng địch xung quanh mỗi 8 giây, không chết.

Dân làng cần cứu [Đề xuất]: bị Lính Bóng giữ ở vài đoạn; hạ hết lính quanh họ thì cứu được (+4 Tâm). Đánh trúng dân làng −3 Tâm.

**Giới hạn địch trên màn hình** [Đề xuất]: tối đa 4 địch cùng tấn công, những kẻ khác đứng vòng ngoài chờ (giữ cho đỡ và vật đọc được).

## 15. Độ khó [Chốt]

Ba mức **Dễ, Thường, Khó**. Mức Dễ **nới khung hóa giải** và làm **nhịp trống báo sớm hơn**.

| Thông số [Đề xuất] | Dễ | Thường | Khó |
| --- | --- | --- | --- |
| Khung hóa giải | 10 khung | 6 khung | 4 khung |
| Trống báo địch sắp nắm | sớm 0,6 giây | 0,4 giây | 0,25 giây |
| Cửa sổ `sap_nga` | 0,8 giây | 0,5 giây | 0,35 giây |
| Sát thương địch | ×0,6 | ×1 | ×1,3 |
| Số địch cùng tấn công | 3 | 4 | 5 |

## 16. Giao diện trong trận [Đề xuất]

- Góc trên trái: máu Trường, ba đoạn nội khí, biểu tượng thế tấn, binh khí đang cầm (và độ bền).
- Trên đầu nhân vật: biểu tượng tín hiệu trống, mũi tên hướng khi `sap_nga`.
- Thanh máu trùm ở dưới màn hình, chia nấc theo pha.
- Không có thanh Tâm (Tâm ẩn).
- Chữ tiếng Việt có dấu, phông pixel đủ dấu.

## 17. Hình, khung hình và camera [Chốt về độ phân giải]

- Độ phân giải nội bộ **384×216**, **Pixel Perfect Camera** của Unity, nhân vật cao khoảng **48 px**.
- Pixel art theo tinh thần tranh Đông Hồ: viền đen dày như bản khắc gỗ, mảng màu phẳng. Bảng 8 màu ở `data/bang_mau.json`.
- **Ánh sáng [Đề xuất, chưa chốt]:** concept chọn mảng màu phẳng kiểu tranh khắc gỗ. Dùng URP 2D Renderer để sẵn sàng 2D Lights, nhưng M0 chỉ dùng Global Light 2D cường độ 1 (trông như phẳng). Đèn và đuốc cho đêm lũ (màn 4) và hang (màn 5) là gợi ý sau; hỏi người dùng trước khi làm.
- [Đề xuất] Pixels Per Unit 16: khung 384×216 là 24×13,5 đơn vị; nhân vật 48 px = 3 đơn vị.
- Camera theo Trường trên trục ngang, khóa lại khi vào đoạn đánh (cửa trái và phải đóng tới khi sạch địch), mở khi xong.
- Không vẽ theo khuôn mặt hay hình ảnh người thật [Chốt].

## 18. Âm thanh [Chốt về hướng]

- Trống hội vật theo bốn tín hiệu (mục 7). Đây là phần âm thanh quan trọng nhất, cần có ngay từ M1 (âm thanh tạm cũng được).
- Nhạc cụ chèo: trống chèo, nhị, sáo, mõ cho nhạc nền làng và cảnh kể.
- Âm thanh môi trường: ếch nhái đồng chiêm, mái chèo thuyền nan, sóng bãi muối, mưa đêm lũ, nước nhỏ giọt trong hang.
- Tiếng hô ngắn bằng tiếng Việt khi ra chiêu, không lồng tiếng thoại dài.
- Mỗi trùm một nhịp trống riêng; trận với Lam dùng làn chèo chậm và buồn.
- Không dùng nhạc nghi lễ tín ngưỡng như hát văn làm nhạc đánh nhau.
