using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Comments;

namespace MasterTask.Application.Interfaces;

public interface ICommentService
{
    Task<Result<CommentResponseDto>> CreateAsync(
        CreateCommentDto request,
        CancellationToken cancellationToken = default);

    Task<Result<CommentResponseDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}