using System.ComponentModel.DataAnnotations;

namespace Shared.Rest.IssueBoard;

public class IssueDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "記入者氏名は必須です。")]
    [StringLength(50, ErrorMessage = "記入者氏名は50文字以内で入力してください。")]
    public string AuthorName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    [StringLength(30, ErrorMessage = "カテゴリ名は30文字以内で入力してください。")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "課題タイトルは必須です。")]
    [StringLength(100, ErrorMessage = "課題タイトルは100文字以内で入力してください。")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "課題の文面は必須です。")]
    [StringLength(2000, ErrorMessage = "課題の文面は2000文字以内で入力してください。")]
    public string Description { get; set; } = string.Empty;

    public IssueStatus Status { get; set; }

    [StringLength(2000, ErrorMessage = "解決の文面は2000文字以内で入力してください。")]
    public string? Resolution { get; set; }

    [StringLength(50, ErrorMessage = "解決担当者名は50文字以内で入力してください。")]
    public string? ResolverName { get; set; }

    public DateTime? ResolvedAt { get; set; }
}

public class CreateIssueDto
{
    [Required(ErrorMessage = "記入者氏名は必須です。")]
    [StringLength(50, ErrorMessage = "記入者氏名は50文字以内で入力してください。")]
    public string AuthorName { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "カテゴリ名は30文字以内で入力してください。")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "課題タイトルは必須です。")]
    [StringLength(100, ErrorMessage = "課題タイトルは100文字以内で入力してください。")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "課題の文面は必須です。")]
    [StringLength(2000, ErrorMessage = "課題の文面は2000文字以内で入力してください。")]
    public string Description { get; set; } = string.Empty;
}

public class UpdateIssueDto
{
    [StringLength(30, ErrorMessage = "カテゴリ名は30文字以内で入力してください。")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "課題タイトルは必須です。")]
    [StringLength(100, ErrorMessage = "課題タイトルは100文字以内で入力してください。")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "課題の文面は必須です。")]
    [StringLength(2000, ErrorMessage = "課題の文面は2000文字以内で入力してください。")]
    public string Description { get; set; } = string.Empty;

    public IssueStatus Status { get; set; }

    [StringLength(2000, ErrorMessage = "解決の文面は2000文字以内で入力してください。")]
    public string? Resolution { get; set; }

    [StringLength(50, ErrorMessage = "解決担当者名は50文字以内で入力してください。")]
    public string? ResolverName { get; set; }
}
