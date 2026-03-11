using System;

[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Delete = 4,
    Publish = 8,
    Admin = 16
}

class Program
{
    static void Main()
    {
        Permissions normalUser = Permissions.Read | Permissions.Write;

        Permissions adminUser = Permissions.Read | Permissions.Write |
                                Permissions.Delete | Permissions.Publish |
                                Permissions.Admin;

        Console.WriteLine("Normal User Permissions: " + normalUser);
        Console.WriteLine("Admin Permissions: " + adminUser);

        Console.WriteLine("\nChecking Permissions...\n");

        Console.Write("Normal user trying to Delete: ");
        CheckPermission(normalUser, Permissions.Delete);

        Console.Write("Admin trying to Publish: ");
        CheckPermission(adminUser, Permissions.Publish);

        Console.Write("Normal user trying to Read: ");
        CheckPermission(normalUser, Permissions.Read);
    }

    static void CheckPermission(Permissions userPermissions, Permissions requiredPermission)
    {
        if ((userPermissions & requiredPermission) == requiredPermission)
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Access Denied");
        }
    }
}