using Microsoft.AspNetCore.Identity;

namespace Veteriner_Kliniği.Yetkilendirme;

public class Türkçe_Kimlik_Hataları : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
    {
        return new IdentityError { Code = nameof(DuplicateEmail), Description = email + " adresiyle kayıtlı bir hesap zaten var." };
    }

    public override IdentityError DuplicateUserName(string userName)
    {
        return new IdentityError { Code = nameof(DuplicateUserName), Description = userName + " adresiyle kayıtlı bir hesap zaten var." };
    }

    public override IdentityError InvalidEmail(string? email)
    {
        return new IdentityError { Code = nameof(InvalidEmail), Description = "Geçerli bir e-posta adresi giriniz." };
    }

    public override IdentityError InvalidUserName(string? userName)
    {
        return new IdentityError { Code = nameof(InvalidUserName), Description = "Kullanıcı adı geçersiz." };
    }

    public override IdentityError PasswordTooShort(int length)
    {
        return new IdentityError { Code = nameof(PasswordTooShort), Description = "Şifre en az " + length + " karakter olmalıdır." };
    }

    public override IdentityError PasswordMismatch()
    {
        return new IdentityError { Code = nameof(PasswordMismatch), Description = "Şifre hatalı." };
    }

    public override IdentityError DefaultError()
    {
        return new IdentityError { Code = nameof(DefaultError), Description = "Bilinmeyen bir hata oluştu." };
    }

    public override IdentityError ConcurrencyFailure()
    {
        return new IdentityError { Code = nameof(ConcurrencyFailure), Description = "Kayıt başka biri tarafından değiştirildi, sayfayı yenileyip tekrar deneyiniz." };
    }
}
