using FluentAssertions;
using FluentValidation.TestHelper;
using PCComparator.Application.DTOs.Requests;
using PCComparator.Application.Validators;

namespace PCComparator.Tests.Validators;

public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _sut = new();

    [Fact]
    public void ValidCredentials_NoErrors()
    {
        var request = new LoginRequest("admin@example.com", "password123");
        var result = _sut.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyEmail_HasError()
    {
        var request = new LoginRequest("", "password123");
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void InvalidEmailFormat_HasError()
    {
        var request = new LoginRequest("not-an-email", "password123");
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void EmptyPassword_HasError()
    {
        var request = new LoginRequest("admin@example.com", "");
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void PasswordTooShort_HasError()
    {
        var request = new LoginRequest("admin@example.com", "12345");
        var result = _sut.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void PasswordExactly6Chars_NoError()
    {
        var request = new LoginRequest("admin@example.com", "123456");
        var result = _sut.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.Password);
    }
}
