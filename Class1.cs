using System;

namespace PersonName
{
    internal class PersonName
    {
        // Fields
        private string _fullname, _title, _firstName, _lastName;

        // Properties
        public string fullname
        {
            get { return _fullname; }
            set { _fullname = value; }
        }
        public string title
        {
            get { return _title; }
            set { _title = value; }
        }
        public string firstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }
        public string lastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        // Constructor
        public PersonName()
        {
            this.fullname = "";
            this.title = "";
            this.firstName = "";
            this.lastName = "";
        }

        // Overloaded constructor
        public PersonName(string fullname)
        {
            this.fullname = fullname;
            this.title = "";
            this.firstName = "";
            this.lastName = "";
            splitName();
        }

        // Methods
        public void splitName()
        {
            string[] prefix = { "นาย", "นางสาว", "นาง", "เด็กชาย", "เด็กหญิง" };
            this.title = "";
            this.firstName = "";
            this.lastName = "";

            if (string.IsNullOrEmpty(fullname)) return;

            // กรณีมีจุด (คำนำหน้าแบบย่อ เช่น ด.ช., น.ส.)
            if (fullname.Contains("."))
            {
                int lastDot = fullname.LastIndexOf('.');
                this.title = fullname.Substring(0, lastDot + 1);
                string nameLeft = fullname.Substring(lastDot + 1).Trim();

                int firstSpace = nameLeft.IndexOf(' ');
                if (firstSpace != -1)
                {
                    this.firstName = nameLeft.Substring(0, firstSpace);
                    this.lastName = nameLeft.Substring(firstSpace + 1).Trim();
                }
                else
                {
                    this.firstName = nameLeft;
                    this.lastName = "";
                }
            }
            else
            {
                // กรณีไม่มีจุด (คำนำหน้าปกติ)
                string[] name = fullname.Split(' ');

                // ตรวจสอบว่ามีคำนำหน้าหรือไม่
                int lengthOfPrefix = 0;
                for (int i = 0; i < prefix.Length; i++)
                {
                    if (name[0].Contains(prefix[i]))
                    {
                        this.title = prefix[i];
                        lengthOfPrefix = prefix[i].Length;
                        break;
                    }
                }

                if (lengthOfPrefix > 0)
                {
                    // มีคำนำหน้าติดกับชื่อ เช่น "นายสมชาย"
                    this.firstName = name[0].Substring(lengthOfPrefix);
                    for (int i = 1; i < name.Length; i++)
                    {
                        this.lastName += name[i] + " ";
                    }
                    this.lastName = this.lastName.Trim();
                }
                else
                {
                    // ไม่มีคำนำหน้า
                    this.firstName = name[0];
                    for (int i = 1; i < name.Length; i++)
                    {
                        this.lastName += name[i] + " ";
                    }
                    this.lastName = this.lastName.Trim();
                }
            }
        }

        // Overloaded method
        public void splitName(string fullname)
        {
            this.fullname = fullname;
            splitName();
        }
    }
}
