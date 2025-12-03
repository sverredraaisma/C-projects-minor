using Insta.Ui.Shared.Dals;
using Insta.Ui.Shared.Models;

namespace Insta.Ui.Dals;

public class CommentDal : ICommentDal
{
    private List<Comment> Comments { get; } = [
        new()
        {
            Id = Guid.NewGuid(),
            PhotoId = Guid.NewGuid(),
            Text = "This is a comment",
            Author = "Sverre"
        }
    ];
    
    public Task<IEnumerable<Comment>> GetCommentsPhotoAsync(Guid photoId)
    {
        return Task.FromResult(Comments.AsEnumerable());
    }

    public Task SaveCommentAsync(Comment comment)
    {
        Comments.Add(comment);
        return Task.CompletedTask;
    }
}