using System;
using System.Collections.Generic;

namespace Board.Models
{
    public class WriteModel
    {
        public string Writer { get; set; }
        public string Content { get; set; }

    }
    public class PostModel
    {
        public string Writer { get; set; }
        public string Content { get; set; }
        public int Id { get; set; }
        public DateTime Date { get; set; }
    }

    public class PostListViewModel
    {
        public List<PostModel> Posts { get; set; }

        public int PageCnt { get; set; }
        public int CurPage { get; set; } = 1;
        public int CntPerPage { get; set; } = 20;

        public string Writer { get; set; } = "";
        public string Content { get; set; } = "";
    }


}
