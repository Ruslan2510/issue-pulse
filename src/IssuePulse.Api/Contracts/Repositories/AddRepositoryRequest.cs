using System.ComponentModel.DataAnnotations;

namespace IssuePulse.Api.Contracts.Repositories;

public record AddRepositoryRequest(
	[Required, 
		MaxLength(39), 
		RegularExpression("[A-Za-z0-9_-]+", ErrorMessage = "Invalid repository owner.")] string Owner,
	[Required, 
		MaxLength(100),
		RegularExpression(@"(?!\.{1,2}$)[A-Za-z0-9._-]+", ErrorMessage = "Invalid repository name.")] string Name
);