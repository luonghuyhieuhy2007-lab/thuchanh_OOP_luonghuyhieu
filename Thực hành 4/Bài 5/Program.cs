using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuanLyWorldCup
{
    class CauThu
    {
        public string HoTen { get; set; } = "";
        public int SoAo { get; set; }
        public string ViTri { get; set; } = "";

        public override string ToString() => $"#{SoAo} {HoTen} ({ViTri})";
    }

    class DoiBong
    {
        public string TenDoi { get; set; } = "";
        public string HuanLuyenVien { get; set; } = "";
        public List<CauThu> DanhSachCauThu { get; set; } = new List<CauThu>();

        // Thống kê vòng bảng
        public int DaDau { get; set; }
        public int Thang { get; set; }
        public int Hoa { get; set; }
        public int Thua { get; set; }
        public int BanThang { get; set; }
        public int BanThua { get; set; }
        public int Diem => Thang * 3 + Hoa;
        public int HieuSo => BanThang - BanThua;

        public void ResetThongKeBang()
        {
            DaDau = Thang = Hoa = Thua = BanThang = BanThua = 0;
        }

        public void HienThiTomTat()
        {
            Console.WriteLine(
                $"{TenDoi,-18} | HLV: {HuanLuyenVien,-16} | Cầu thủ: {DanhSachCauThu.Count}"
            );
        }
    }

    class TranDau
    {
        public string Vong { get; set; } = "";
        public string TenBang { get; set; } = "";
        public DoiBong DoiNha { get; set; } = null!;
        public DoiBong DoiKhach { get; set; } = null!;
        public int? BanThangNha { get; set; }
        public int? BanThangKhach { get; set; }
        public DoiBong? DoiThangKnockOut { get; set; }

        public bool DaKetThuc => BanThangNha.HasValue && BanThangKhach.HasValue;

        public override string ToString()
        {
            string prefix = string.IsNullOrEmpty(TenBang) ? $"[{Vong}]" : $"[{Vong} - Bảng {TenBang}]";
            if (!DaKetThuc)
                return $"{prefix} {DoiNha.TenDoi} vs {DoiKhach.TenDoi} (Chưa đá)";

            string extra = DoiThangKnockOut != null ? $" (Đi tiếp: {DoiThangKnockOut.TenDoi})" : "";
            return $"{prefix} {DoiNha.TenDoi} {BanThangNha} - {BanThangKhach} {DoiKhach.TenDoi}{extra}";
        }
    }

    class BangThiDau
    {
        public string TenBang { get; set; } = "";
        public List<DoiBong> DoiBongs { get; set; } = new List<DoiBong>();

        public List<DoiBong> LayBangXepHang()
        {
            return DoiBongs
                .OrderByDescending(d => d.Diem)
                .ThenByDescending(d => d.HieuSo)
                .ThenByDescending(d => d.BanThang)
                .ThenBy(d => d.TenDoi)
                .ToList();
        }

        public void HienThiBangXepHang()
        {
            Console.WriteLine($"\n--- BẢNG {TenBang} ---");
            Console.WriteLine($"{"Đội",-18} {"ST",2} {"T",2} {"H",2} {"B",2} {"BT",3} {"BB",3} {"HS",4} {"Đ",3}");
            foreach (var d in LayBangXepHang())
            {
                Console.WriteLine(
                    $"{d.TenDoi,-18} {d.DaDau,2} {d.Thang,2} {d.Hoa,2} {d.Thua,2} {d.BanThang,3} {d.BanThua,3} {d.HieuSo,4} {d.Diem,3}"
                );
            }
        }
    }

    class LichThiDau
    {
        public List<TranDau> CacTran { get; set; } = new List<TranDau>();

        public void HienThi(string tieuDe)
        {
            Console.WriteLine($"\n=== {tieuDe} ===");
            for (int i = 0; i < CacTran.Count; i++)
            {
                Console.WriteLine($"{i + 1,2}. {CacTran[i]}");
            }
        }
    }

    class GiaiDauWorldCup
    {
        public List<DoiBong> TatCaDoi { get; } = new List<DoiBong>();
        public List<BangThiDau> CacBang { get; } = new List<BangThiDau>();
        public LichThiDau LichVongBang { get; } = new LichThiDau();
        public Dictionary<string, LichThiDau> LichKnockOut { get; } = new Dictionary<string, LichThiDau>();
        public DoiBong? NhaVoDich { get; private set; }

        private int _viTriTranHienTai = 0;
        private string _giaiDoan = "Khởi tạo";
        private readonly List<TranDau> _hangDoiTran = new List<TranDau>();
        private bool _daSinhKnockOut = false;

        public void KhoiTaoDuLieuMau32Doi()
        {
            TatCaDoi.Clear();
            string[] tenCacBang = { "A", "B", "C", "D", "E", "F", "G", "H" };
            int idx = 1;

            foreach (var b in tenCacBang)
            {
                for (int i = 1; i <= 4; i++)
                {
                    var doi = new DoiBong
                    {
                        TenDoi = $"Đội {b}{i}",
                        HuanLuyenVien = $"HLV {b}{i}",
                        DanhSachCauThu = new List<CauThu>
                        {
                            new CauThu { HoTen = $"Cầu thủ {idx}A", SoAo = 9, ViTri = "TĐ" },
                            new CauThu { HoTen = $"Cầu thủ {idx}B", SoAo = 10, ViTri = "TV" }
                        }
                    };
                    TatCaDoi.Add(doi);
                    idx++;
                }
            }
            _giaiDoan = "Đã nhập 32 đội";
        }

        public void NhapThongTinDoiBong(int soLuong = 32)
        {
            TatCaDoi.Clear();
            for (int i = 0; i < soLuong; i++)
            {
                Console.WriteLine($"\n--- Nhập đội bóng thứ {i + 1}/{soLuong} ---");
                Console.Write("  Tên đội: ");
                string ten = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrWhiteSpace(ten)) ten = $"Đội {i + 1}";

                Console.Write("  Huấn luyện viên: ");
                string hlv = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrWhiteSpace(hlv)) hlv = "Chưa rõ";

                int soCt;
                Console.Write("  Số cầu thủ nhập nhanh (0 để bỏ qua): ");
                if (!int.TryParse(Console.ReadLine(), out soCt) || soCt < 0) soCt = 0;

                var doi = new DoiBong { TenDoi = ten, HuanLuyenVien = hlv };
                for (int j = 0; j < soCt; j++)
                {
                    Console.Write($"    Tên cầu thủ {j + 1}: ");
                    string tenCt = (Console.ReadLine() ?? "").Trim();
                    Console.Write($"    Số áo: ");
                    int.TryParse(Console.ReadLine(), out int soAo);
                    Console.Write($"    Vị trí: ");
                    string vt = (Console.ReadLine() ?? "TV").Trim();
                    doi.DanhSachCauThu.Add(new CauThu { HoTen = tenCt, SoAo = soAo, ViTri = vt });
                }
                TatCaDoi.Add(doi);
            }
            _giaiDoan = $"Đã nhập {TatCaDoi.Count} đội";
        }

        public void PhanBangVaLapLichToanGiai()
        {
            if (TatCaDoi.Count != 32)
            {
                Console.WriteLine("Cần đúng 32 đội bóng để chia 8 bảng!");
                return;
            }

            CacBang.Clear();
            LichVongBang.CacTran.Clear();
            LichKnockOut.Clear();
            _hangDoiTran.Clear();
            _viTriTranHienTai = 0;
            _daSinhKnockOut = false;
            NhaVoDich = null;

            string[] tenBang = { "A", "B", "C", "D", "E", "F", "G", "H" };
            for (int b = 0; b < 8; b++)
            {
                var bang = new BangThiDau { TenBang = tenBang[b] };
                for (int i = 0; i < 4; i++)
                {
                    var doi = TatCaDoi[b * 4 + i];
                    doi.ResetThongKeBang();
                    bang.DoiBongs.Add(doi);
                }
                CacBang.Add(bang);

                // Sinh lịch vòng tròn 1 lượt cho 4 đội (6 trận/bảng)
                for (int i = 0; i < bang.DoiBongs.Count; i++)
                {
                    for (int j = i + 1; j < bang.DoiBongs.Count; j++)
                    {
                        var tran = new TranDau
                        {
                            Vong = "Vòng bảng",
                            TenBang = bang.TenBang,
                            DoiNha = bang.DoiBongs[i],
                            DoiKhach = bang.DoiBongs[j]
                        };
                        LichVongBang.CacTran.Add(tran);
                        _hangDoiTran.Add(tran);
                    }
                }
            }

            _giaiDoan = "Vòng bảng";
            Console.WriteLine($"Đã chia 8 bảng và tạo {LichVongBang.CacTran.Count} trận vòng bảng.");
        }

        public bool ConTranTiepTheo() => _viTriTranHienTai < _hangDoiTran.Count;

        public void NhapKetQuaTranTiepTheo()
        {
            if (!ConTranTiepTheo())
            {
                Console.WriteLine("Đã nhập hết kết quả toàn giải.");
                return;
            }

            TranDau tran = _hangDoiTran[_viTriTranHienTai];
            Console.WriteLine($"\nNhập kết quả trận {_viTriTranHienTai + 1}/{_hangDoiTran.Count}: {tran}");

            int btNha = DocSoNguyenKhongAm($"  Bàn thắng {tran.DoiNha.TenDoi}: ");
            int btKhach = DocSoNguyenKhongAm($"  Bàn thắng {tran.DoiKhach.TenDoi}: ");

            tran.BanThangNha = btNha;
            tran.BanThangKhach = btKhach;

            if (tran.Vong == "Vòng bảng")
            {
                CapNhatThongKeBang(tran.DoiNha, btNha, btKhach);
                CapNhatThongKeBang(tran.DoiKhach, btKhach, btNha);
            }
            else
            {
                if (btNha > btKhach)
                    tran.DoiThangKnockOut = tran.DoiNha;
                else if (btKhach > btNha)
                    tran.DoiThangKnockOut = tran.DoiKhach;
                else
                {
                    Console.WriteLine("  Tỷ số hòa -> Nhập đội thắng luân lưu (1: Đội nhà, 2: Đội khách): ");
                    int chon;
                    while (!int.TryParse(Console.ReadLine(), out chon) || (chon != 1 && chon != 2))
                        Console.Write("  Chọn 1 hoặc 2: ");
                    tran.DoiThangKnockOut = chon == 1 ? tran.DoiNha : tran.DoiKhach;
                }
            }

            _viTriTranHienTai++;

            // Khi kết thúc toàn bộ 48 trận vòng bảng -> tự động sinh vòng 1/8 -> Tứ kết -> Bán kết -> Chung kết
            if (_viTriTranHienTai == 48 && !_daSinhKnockOut)
            {
                _daSinhKnockOut = true;
                SinhToanBoLichKnockOut();
            }

            // Khi kết thúc trận chung kết (trận thứ 64)
            if (tran.Vong == "Chung kết")
            {
                NhaVoDich = tran.DoiThangKnockOut;
                _giaiDoan = "Kết thúc";
                Console.WriteLine($"\nNHÀ VÔ ĐỊCH WORLD CUP: {NhaVoDich?.TenDoi}!");
            }
        }

        private void CapNhatThongKeBang(DoiBong doi, int bt, int bb)
        {
            doi.DaDau++;
            doi.BanThang += bt;
            doi.BanThua += bb;
            if (bt > bb) doi.Thang++;
            else if (bt == bb) doi.Hoa++;
            else doi.Thua++;
        }

        private void SinhToanBoLichKnockOut()
        {
            // Lấy Nhất - Nhì từng bảng (chỉ dùng cho việc ghép cặp ban đầu của vòng 1/8)
            var nhat = new Dictionary<string, DoiBong>();
            var nhi = new Dictionary<string, DoiBong>();
            foreach (var b in CacBang)
            {
                var xh = b.LayBangXepHang();
                nhat[b.TenBang] = xh[0];
                nhi[b.TenBang] = xh[1];
            }

            var vong18 = new LichThiDau();
            string[,] cap18 =
            {
                { "A", "B" }, { "C", "D" }, { "E", "F" }, { "G", "H" },
                { "B", "A" }, { "D", "C" }, { "F", "E" }, { "H", "G" }
            };

            for (int i = 0; i < 8; i++)
            {
                string b1 = cap18[i, 0];
                string b2 = cap18[i, 1];
                var tran = new TranDau
                {
                    Vong = "Vòng 1/8",
                    DoiNha = i < 4 ? nhat[b1] : nhat[b1],
                    DoiKhach = i < 4 ? nhi[b2] : nhi[b2]
                };
                vong18.CacTran.Add(tran);
                _hangDoiTran.Add(tran);
            }
            LichKnockOut["Vòng 1/8"] = vong18;

            // Tạo khung trận cho Tứ kết, Bán kết, Chung kết (đội sẽ được điền động khi vòng trước hoàn tất)
            TaoKhungVongTiepTheo("Tứ kết", vong18.CacTran, 4);
            TaoKhungVongTiepTheo("Bán kết", LichKnockOut["Tứ kết"].CacTran, 2);
            TaoKhungVongTiepTheo("Chung kết", LichKnockOut["Bán kết"].CacTran, 1);

            // Liên kết tự động chọn đội vào vòng kế tiếp sau mỗi trận knock-out
            GanDongDoiDiTiep();
            _giaiDoan = "Vòng 1/8";
            Console.WriteLine("\nĐã hoàn tất vòng bảng và tự động lập lịch các vòng knock-out!");
        }

        private void TaoKhungVongTiepTheo(string tenVong, List<TranDau> vongTruoc, int soTran)
        {
            var lich = new LichThiDau();
            for (int i = 0; i < soTran; i++)
            {
                var tran = new TranDau
                {
                    Vong = tenVong,
                    DoiNha = vongTruoc[i * 2].DoiNha,
                    DoiKhach = vongTruoc[i * 2 + 1].DoiNha
                };
                lich.CacTran.Add(tran);
                _hangDoiTran.Add(tran);
            }
            LichKnockOut[tenVong] = lich;
        }

        private void GanDongDoiDiTiep()
        {
            // Sau khi nhập xong từng trận knock-out, cập nhật cặp đấu vòng sau
            // Thực hiện trong NhapKetQuaTranTiepTheo bằng hàm DongBoVongKnockOut()
        }

        public void DongBoVongKnockOut()
        {
            if (!_daSinhKnockOut) return;
            CapNhatCapDau("Vòng 1/8", "Tứ kết");
            CapNhatCapDau("Tứ kết", "Bán kết");
            CapNhatCapDau("Bán kết", "Chung kết");

            if (LichKnockOut["Tứ kết"].CacTran.Any(t => t.DaKetThuc)) _giaiDoan = "Bán kết";
            if (LichKnockOut["Bán kết"].CacTran.Any(t => t.DaKetThuc)) _giaiDoan = "Chung kết";
            if (NhaVoDich != null) _giaiDoan = "Kết thúc";
        }

        private void CapNhatCapDau(string vongTruoc, string vongSau)
        {
            var truoc = LichKnockOut[vongTruoc].CacTran;
            var sau = LichKnockOut[vongSau].CacTran;
            for (int i = 0; i < sau.Count; i++)
            {
                if (truoc[i * 2].DoiThangKnockOut != null)
                    sau[i].DoiNha = truoc[i * 2].DoiThangKnockOut!;
                if (truoc[i * 2 + 1].DoiThangKnockOut != null)
                    sau[i].DoiKhach = truoc[i * 2 + 1].DoiThangKnockOut!;
            }
        }

        public void HienThiThongTinGiai()
        {
            Console.WriteLine("\n================ THÔNG TIN GIẢI ĐẤU ================");
            Console.WriteLine($"Giai đoạn hiện tại: {_giaiDoan}");
            Console.WriteLine($"Tiến độ trận: {_viTriTranHienTai}/{_hangDoiTran.Count}");
            if (NhaVoDich != null)
                Console.WriteLine($"Nhà vô địch: {NhaVoDich.TenDoi}");

            foreach (var bang in CacBang)
                bang.HienThiBangXepHang();

            foreach (var kv in LichKnockOut)
                kv.Value.HienThi(kv.Key);
        }

        private static int DocSoNguyenKhongAm(string loiNhac)
        {
            int val;
            Console.Write(loiNhac);
            while (!int.TryParse(Console.ReadLine(), out val) || val < 0)
                Console.Write("Nhập số nguyên >= 0: ");
            return val;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var giai = new GiaiDauWorldCup();
            giai.KhoiTaoDuLieuMau32Doi();
            giai.PhanBangVaLapLichToanGiai();

            while (true)
            {
                Console.WriteLine("\n--- MENU QUẢN LÝ WORLD CUP ---");
                Console.WriteLine("1. Nhập lại 32 đội bóng & phân bảng/lịch");
                Console.WriteLine("2. Xem lịch thi đấu vòng bảng");
                Console.WriteLine("3. Nhập kết quả trận tiếp theo");
                Console.WriteLine("4. Mô phỏng nhanh toàn bộ kết quả (test)");
                Console.WriteLine("5. Xem thông tin giải / bảng xếp hạng / nhánh đấu");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string? chon = Console.ReadLine();

                switch (chon)
                {
                    case "1":
                        giai.NhapThongTinDoiBong(32);
                        giai.PhanBangVaLapLichToanGiai();
                        break;
                    case "2":
                        giai.LichVongBang.HienThi("Lịch thi đấu vòng bảng");
                        break;
                    case "3":
                        giai.NhapKetQuaTranTiepTheo();
                        giai.DongBoVongKnockOut();
                        break;
                    case "4":
                        var rnd = new Random();
                        while (giai.ConTranTiepTheo())
                        {
                            // Tự động ghi nhận tỷ số ngẫu nhiên phục vụ kiểm thử nhanh
                            int a = rnd.Next(0, 4);
                            int b = rnd.Next(0, 4);
                            var oldIn = Console.In;
                            Console.SetIn(new System.IO.StringReader($"{a}\n{b}\n1\n"));
                            giai.NhapKetQuaTranTiepTheo();
                            Console.SetIn(oldIn);
                            giai.DongBoVongKnockOut();
                        }
                        break;
                    case "5":
                        giai.HienThiThongTinGiai();
                        break;
                    case "0":
                        return;
                }
            }
        }
    }
}