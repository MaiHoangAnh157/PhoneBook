using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook
{
    internal class Entity // lớp cha
    {
        private int _id; // biến cục bộ
        //public/protected

        protected Entity(int id) // protected: chỉ cho phép truy cập trong lớp kế thừa - tính đống gói
        { 
            _id = id;
        }
        public int GetId()
        { 
            return _id;
        }

        public virtual bool Matches(string keyword)
        {
            return false;
        }
    }
}
