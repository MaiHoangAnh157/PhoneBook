using PhoneBook;
using System;

// Cài đặt mã hóa font chữ để hiển thị tiếng Việt (nếu console hỗ trợ)
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== SMART PHONEBOOK (CONSOLE) ===");

// Khởi tạo Repository: Max 200 contacts, mỗi contact max 10 tags
ContactRepository repo = new ContactRepository(200, 10);

while (true)
{
    Console.WriteLine("\n--- MENU ---");
    Console.WriteLine("1. Them lien he");
    Console.WriteLine("2. Hien thi danh sach");
    Console.WriteLine("3. Tim kiem (Keyword)");
    Console.WriteLine("4. Sua lien he (theo ID)");
    Console.WriteLine("5. Xoa lien he (theo ID)");
    Console.WriteLine("6. Loc theo Tag");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    string choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1": // Thêm
                Contact newContact = repo.CreateNewContact();

                Console.Write("Nhap Ten: ");
                newContact.SetName(Console.ReadLine());

                Console.Write("Nhap SDT: ");
                newContact.SetPhone(Console.ReadLine());

                Console.Write("Nhap Email (enter de bo qua): ");
                newContact.SetEmail(Console.ReadLine());

                Console.Write("Nhap Tags (cach nhau boi dau phay): ");
                newContact.SetTags(Console.ReadLine());

                repo.Add(newContact);
                Console.WriteLine("-> Them thanh cong!");
                break;

            case "2": // Hiển thị
                Console.WriteLine("\n[Danh sach lien he]");
                repo.PrintAllContacts();
                break;

            case "3": // Tìm kiếm
                Console.Write("Nhap tu khoa tim kiem: ");
                string kw = Console.ReadLine();
                Console.WriteLine($"\nKet qua tim voi '{kw}':");
                repo.Search(kw);
                break;

            case "4": // Sửa
                Console.Write("Nhap ID can sua: ");
                if (int.TryParse(Console.ReadLine(), out int editId))
                {
                    Contact c = repo.FindById(editId);
                    if (c == null)
                    {
                        Console.WriteLine("Khong tim thay ID nay.");
                    }
                    else
                    {
                        Console.WriteLine($"Dang sua: {c.GetName()}");

                        // Sửa Tên
                        Console.Write("Nhap Ten moi (bo trong giu nguyen): ");
                        string nName = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nName)) c.SetName(nName);

                        // Sửa Phone (Có check trùng)
                        Console.Write("Nhap SDT moi (bo trong giu nguyen): ");
                        string nPhone = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nPhone))
                        {
                            if (repo.IsPhoneExist(nPhone, editId))
                                Console.WriteLine("Loi: SDT nay da thuoc ve nguoi khac!");
                            else
                                c.SetPhone(nPhone);
                        }

                        // Sửa Email
                        Console.Write("Nhap Email moi (bo trong giu nguyen): ");
                        string nEmail = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nEmail)) c.SetEmail(nEmail);

                        // Sửa Tags
                        Console.Write("Co muon sua Tags khong (y/n)? ");
                        if (Console.ReadLine().ToLower() == "y")
                        {
                            Console.Write("Nhap Tags moi: ");
                            c.SetTags(Console.ReadLine());
                        }

                        Console.WriteLine("-> Cap nhat thanh cong!");
                    }
                }
                else Console.WriteLine("ID phai la so.");
                break;

            case "5": // Xóa
                Console.Write("Nhap ID can xoa: ");
                if (int.TryParse(Console.ReadLine(), out int delId))
                {
                    repo.Delete(delId);
                }
                else Console.WriteLine("ID phai la so.");
                break;

            case "6": // Lọc Tag
                Console.Write("Nhap Tag can loc: ");
                repo.FilterByTag(Console.ReadLine());
                break;

            case "0":
                return; // Thoát chương trình

            default:
                Console.WriteLine("Chuc nang khong ton tai.");
                break;
        }
    }
    catch (Exception ex)
    {
        // [F1] Báo lỗi rõ ràng, không crash chương trình
        Console.WriteLine($"LOI: {ex.Message}");
    }
}