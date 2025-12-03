using Insta.Ui.Shared.Dals;
using Insta.Ui.Shared.Models;

namespace Insta.Ui.Client.Dals;

public class CommentDal : ICommentDal
{
    public Task<IEnumerable<Comment>> GetCommentsPhotoAsync(Guid photoId)
    {
        throw new NotImplementedException();
    }

    public Task SaveCommentAsync(Comment comment)
    {
        throw new NotImplementedException();
    }
}