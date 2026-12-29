using System;
using System.Collections.Generic;

namespace Board.Models
{
    public class PostSubmitModel
    {
        public string PostContent { get; set; }

    }

    public class CommentSubmitModel
    {
        public int PostId { get; set; }
        public string CommentContent { get; set; }
    }

    public class CommentModel
    {
        public string CommentWriter { get; set; }
        public string CommentContent { get; set; }
        public DateTime CommentDate { get; set; }
        public int PostId { get; set; }
    }

    public class PostModel
    {
        public string Writer { get; set; }
        public string Content { get; set; }
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public List<CommentModel> Comments { get; set; }
    }

    public class PostListViewModel
    {
        public List<PostModel> Posts { get; set; }

        public int PageCnt { get; set; }
        public int CurPage { get; set; }
        public int CntPerPage { get; set; }

        public string Writer { get; set; }
        public string Content { get; set; }
    }


}
