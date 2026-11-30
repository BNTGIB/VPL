using System;
using System.Collections.Generic;
using System.Text;

namespace TodoList
{
    internal class ToDo
    {
        public int stt { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public bool check {  get; set; }

        public ToDo(int stt, string title, string description, bool check)
        {
            this.stt = stt;
            this.title = title;
            this.description = description;
            this.check = check;
        }
    }
}
