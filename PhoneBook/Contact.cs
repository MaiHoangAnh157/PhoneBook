using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook
{
    //lớp contact kế thừa Entity
    // contact là lớp con - lớp kế thừa
    // entity lớp cha, dc kế thưa
    //lớp con dc sdung lại toàn bộ mã nguồn của lớp cha
    internal class Contact : Entity
    {
        private string _name;
        private string _email;
        private string _phone;
        // tag: Gia - đình, bạn - bè, công - việc,...
        private string[] _tags;
        private int _tagCount;
        // for(int i=0;i< _tagCount; i++)
        // print _tag[i]
        private int _maxTags;

        public Contact(int id, int maxTag)
            : base(id) // khới tạo id cho contact
                       // base(id) cấu tử lớp cha
        {
            _tagCount = 0;
            _name = "";
            _email = "";
            _phone = "";
            _tags = new string[_maxTags];

        }

        public string GetName()
        {
            return _name;
        }
        public string GetEmail()
        {
            return _email;
        }
        public string GetPhone()
        {
            return _phone;

        }
        public int GetTagCount()
        {
            return _tagCount;
        }

        public void SetName(string name)
        {
            string cleanName = TrimSafe(name);
            if (cleanName.Length == 0)
                throw new Exception("Ten khong duoc de trong.");
            _name = cleanName;
        }

        public void SetPhone(string phone)
        {
            string cleanPhone = TrimSafe(phone);
            if (!ValidatePhone(cleanPhone))
                throw new Exception("So dien thoai khong hop le (10-12 so, co the bat dau bang +).");
            _phone = cleanPhone;
        }

        public void SetEmail(string email)
        {
            string cleanEmail = TrimSafe(email);
            if (cleanEmail.Length > 0)
            {
                // Kiểm tra sơ bộ: phải có @ và dấu . sau @
                int atIndex = -1;
                int dotIndex = -1;
                for (int i = 0; i < cleanEmail.Length; i++)
                {
                    if (cleanEmail[i] == '@') atIndex = i;
                }
                if (atIndex != -1)
                {
                    for (int i = atIndex + 1; i < cleanEmail.Length; i++)
                    {
                        if (cleanEmail[i] == '.') dotIndex = i;
                    }
                }

                if (atIndex == -1 || dotIndex == -1)
                    throw new Exception("Email khong hop le (phai co @ va dau cham sau @).");
            }
            _email = cleanEmail;
        }

        public void SetTags(string rawTags)
        {
            _tagCount = 0; // Reset tags
            if (string.IsNullOrEmpty(rawTags)) return;

            string currentTag = "";
            for (int i = 0; i <= rawTags.Length; i++)
            {
                if (i == rawTags.Length || rawTags[i] == ',')
                {
                    string tagToAdd = TrimSafe(currentTag);
                    if (tagToAdd.Length > 0 && !IsTagExist(tagToAdd))
                    {
                        if (_tagCount < _maxTags)
                        {
                            _tags[_tagCount] = tagToAdd;
                            _tagCount++;
                        }
                    }
                    currentTag = "";
                }
                else
                {
                    currentTag += rawTags[i];
                }
            }
        }

        private bool IsTagExist(string tag)
        {
            for (int i = 0; i < _tagCount; i++)
            {
                if (CompareStringIgnoreCase(_tags[i], tag)) return true;
            }
            return false;
        }

        private bool CompareStringIgnoreCase(string s1, string s2)
        {
            return s1.ToLower() == s2.ToLower();
        }

        private bool ContainsStringIgnoreCase(string source, string keyword)
        {
            if (source == null) return false;
            return source.ToLower().Contains(keyword.ToLower());
        }

        public override bool Matches(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return true;
            if (ContainsStringIgnoreCase(_name, keyword)) return true;
            if (ContainsStringIgnoreCase(_phone, keyword)) return true;
            if (ContainsStringIgnoreCase(_email, keyword)) return true;
            for (int i = 0; i < _tagCount; i++)
            {
                if (ContainsStringIgnoreCase(_tags[i], keyword)) return true;
            }
            return false;
        }

        public bool HasTag(string tagKeyword)
        {
            for (int i = 0; i < _tagCount; i++)
            {
                if (ContainsStringIgnoreCase(_tags[i], tagKeyword)) return true;
            }
            return false;
        }

        private string TrimSafe(string s)
        {
            if (s == null) return "";
            return s.Trim();
        }

        private bool ValidatePhone(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            if (s.Length < 10 || s.Length > 12) return false;
            int start = 0;
            if (s[0] == '+') start = 1;
            for (int i = start; i < s.Length; i++)
            {
                if (s[i] < '0' || s[i] > '9') return false;
            }
            return true;
        }

        public void DisplayString()
        {
            string tagString = "";
            for (int i = 0; i < _tagCount; i++)
            {
                tagString += _tags[i];
                if (i < _tagCount - 1) tagString += ", ";
            }
            Console.WriteLine($"Id={GetId()} | {_name} | {_phone} | {_email} | Tags: {tagString}");
        }
    }
}