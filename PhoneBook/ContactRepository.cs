using System;

namespace PhoneBook
{
    internal class ContactRepository
    {
        Contact[] _contactArr;
        int _count;
        int _nextId;
        int _maxTagsPerContact;

        public ContactRepository(int maxContacts, int maxTagsPerContact)
        {
            _contactArr = new Contact[maxContacts];
            _count = 0;
            _nextId = 1;
            _maxTagsPerContact = maxTagsPerContact;
        }

        // Tạo object nhưng chưa lưu vào mảng
        public Contact CreateNewContact()
        {
            Contact contact = new Contact(_nextId, _maxTagsPerContact);
            return contact;
        }

        // [F1] Thêm liên hệ
        public void Add(Contact contact)
        {
            if (_count >= _contactArr.Length)
                throw new Exception("Danh ba da day, khong the them!");

            // [Validation] Kiểm tra trùng SĐT
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].GetPhone() == contact.GetPhone())
                    throw new Exception($"So dien thoai {contact.GetPhone()} da ton tai!");
            }

            // Lưu vào mảng và tăng count
            _contactArr[_count] = contact;
            _count++;
            _nextId++; // Chỉ tăng ID khi add thành công để ID liên tục hơn
        }

        // [F2] Hiển thị tất cả
        public void PrintAllContacts()
        {
            if (_count == 0)
            {
                Console.WriteLine("(Trong)");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                _contactArr[i].DisplayString();
            }
        }

        // [F3] Tìm kiếm theo từ khóa
        public void Search(string keyword)
        {
            bool found = false;
            for (int i = 0; i < _count; i++)
            {
                // Gọi hàm Matches (đa hình) của Contact
                if (_contactArr[i].Matches(keyword))
                {
                    _contactArr[i].DisplayString();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("(Khong tim thay)");
        }

        // [F6] Lọc theo Tag
        public void FilterByTag(string tag)
        {
            bool found = false;
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].HasTag(tag))
                {
                    _contactArr[i].DisplayString();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("(Khong co ket qua)");
        }

        // Helper: Tìm contact theo ID
        public Contact FindById(int id)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].GetId() == id)
                    return _contactArr[i];
            }
            return null;
        }

        // [F5] Xóa liên hệ và dồn mảng
        public void Delete(int id)
        {
            int index = -1;
            for (int i = 0; i < _count; i++)
            {
                if (_contactArr[i].GetId() == id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
                throw new Exception("Khong tim thay ID de xoa.");

            // Thuật toán dồn mảng (Shift Left)
            for (int i = index; i < _count - 1; i++)
            {
                _contactArr[i] = _contactArr[i + 1];
            }

            _contactArr[_count - 1] = null; // Xóa phần tử cuối thừa
            _count--;
            Console.WriteLine("Da xoa thanh cong.");
        }

        // Kiểm tra SĐT trùng (dùng cho chức năng Update)
        public bool IsPhoneExist(string phone, int ignoreId)
        {
            for (int i = 0; i < _count; i++)
            {
                // Nếu trùng SĐT nhưng khác ID (tức là trùng với người khác)
                if (_contactArr[i].GetId() != ignoreId && _contactArr[i].GetPhone() == phone)
                    return true;
            }
            return false;
        }
    }
}