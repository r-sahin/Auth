namespace Auth.Domain.Constants;
public static class Permissions
{
    public const string UserView = "user.view";
    public const string UserCreate = "user.create";
    public const string UserUpdate = "user.update";
    public const string UserDelete = "user.delete";

    public const string RoleView = "role.view";
    public const string RoleCreate = "role.create";
    public const string RoleUpdate = "role.update";
    public const string RoleDelete = "role.delete";

    public const string PermissionView = "permission.view";
    public const string PermissionCreate = "permission.create";
    public const string PermissionUpdate = "permission.update";
    public const string PermissionDelete = "permission.delete";


    public static readonly Dictionary<string, string> All = new()
    {
        { UserView, "Kullanıcıları Görüntüleme" },
        { UserCreate, "Kullanıcı Oluşturma" },
        { UserUpdate, "Kullanıcı Güncelleme" },
        { UserDelete, "Kullanıcı Silme" },

        { RoleView, "Rolleri Görüntüleme" },
        { RoleCreate, "Rol Oluşturma" },
        { RoleUpdate, "Rol Güncelleme" },
        { RoleDelete, "Rol Silme" },

        { PermissionView, "Yetkileri Görüntüleme" },
        { PermissionCreate, "Yetki Oluşturma" },
        { PermissionUpdate, "Yetki Güncelleme" },
        { PermissionDelete, "Yetki Silme" }
    };
}
