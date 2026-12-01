namespace Veteriner_Kliniği.Models;

public static class Roller
{
    public const string admin = "Admin";
    public const string veteriner = "Veteriner";
    public const string üye = "Üye";
    public const string admin_ve_üye = admin + "," + üye;
    public const string admin_ve_veteriner = admin + "," + veteriner;
}
