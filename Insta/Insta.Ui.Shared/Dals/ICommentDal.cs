using Insta.Ui.Shared.Models;

namespace Insta.Ui.Shared.Dals;

public interface ICommentDal
{
    public Task<IEnumerable<Comment>> GetCommentsPhotoAsync(Guid photoId);
    public Task SaveCommentAsync(Comment comment);
}