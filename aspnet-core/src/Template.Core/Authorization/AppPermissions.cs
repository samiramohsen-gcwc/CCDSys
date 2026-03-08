namespace Template.Authorization
{
    /// <summary>
    /// Defines string constants for application's permission names.
    /// <see cref="AppAuthorizationProvider"/> for permission definitions.
    /// </summary>
    public static class AppPermissions
    {
        public const string Pages = "Pages";

        public const string Pages_Tenants = "Pages.Tenants";
        public const string Pages_Tenants_Create = "Pages.Tenants.Create";
        public const string Pages_Tenants_Edit = "Pages.Tenants.Edit";
        public const string Pages_Tenants_Delete = "Pages.Tenants.Delete";

        public const string Pages_Administration = "Pages.Administration";

        public const string Pages_Administration_Users = "Pages.Administration.Users";
        public const string Pages_Administration_Users_Create = "Pages.Administration.Users.Create";
        public const string Pages_Administration_Users_Edit = "Pages.Administration.Users.Edit";
        public const string Pages_Administration_Users_Delete = "Pages.Administration.Users.Delete";
        public const string Pages_Administration_Users_ChangePermissions = "Pages.Administration.Users.ChangePermissions";
        public const string Pages_Administration_Users_Impersonation = "Pages.Administration.Users.Impersonation";
        public const string Pages_Administration_Users_Unlock = "Pages.Administration.Users.Unlock";

        public const string Pages_Administration_Roles = "Pages.Administration.Roles";
        public const string Pages_Administration_Roles_Create = "Pages.Administration.Roles.Create";
        public const string Pages_Administration_Roles_Edit = "Pages.Administration.Roles.Edit";
        public const string Pages_Administration_Roles_Delete = "Pages.Administration.Roles.Delete";

        public const string Pages_Administration_OrganizationUnits = "Pages.Administration.OrganizationUnits";
        public const string Pages_Administration_OrganizationUnits_ManageOrganizationTree = "Pages.Administration.OrganizationUnits.ManageOrganizationTree";
        public const string Pages_Administration_OrganizationUnits_ManageMembers = "Pages.Administration.OrganizationUnits.ManageMembers";
        public const string Pages_Administration_OrganizationUnits_ManageRoles = "Pages.Administration.OrganizationUnits.ManageRoles";

        

        public const string Pages_Administration_HangfireDashboard = "Pages.Administration.HangfireDashboard";

        public const string Pages_Administration_ExternalParties = "Pages.Administration.ExternalParties";
        public const string Pages_Administration_ExternalParties_Create = "Pages.Administration.ExternalParties.Create";
        public const string Pages_Administration_ExternalParties_Edit = "Pages.Administration.ExternalParties.Edit";
        public const string Pages_Administration_ExternalParties_Delete = "Pages.Administration.ExternalParties.Delete";

        public const string Pages_Administration_AuditLogs = "Pages.Administration.AuditLogs";
        public const string Pages_Administration_Host_Maintenance = "Pages.Administration.Host.Maintenance";

        public const string Pages_CompanyData = "Pages.CompanyData";

        public const string Pages_CompanyData_DataFieldRecords = "Pages.CompanyData.DataFieldRecords";
        public const string Pages_CompanyData_DataFieldRecords_Create = "Pages.CompanyData.DataFieldRecords.Create";
        public const string Pages_CompanyData_DataFieldRecords_Edit = "Pages.CompanyData.DataFieldRecords.Edit";
        public const string Pages_CompanyData_DataFieldRecords_Delete = "Pages.CompanyData.DataFieldRecords.Delete";

        public const string Pages_CompanyData_DataFinancialYears = "Pages.CompanyData.DataFinancialYears";
        public const string Pages_CompanyData_DataFinancialYears_Create = "Pages.CompanyData.DataFinancialYears.Create";
        public const string Pages_CompanyData_DataFinancialYears_Edit = "Pages.CompanyData.DataFinancialYears.Edit";
        public const string Pages_CompanyData_DataFinancialYears_Delete = "Pages.CompanyData.DataFinancialYears.Delete";

        public const string Pages_CompanyData_DataFields = "Pages.CompanyData.DataFields";
        public const string Pages_CompanyData_DataFields_Create = "Pages.CompanyData.DataFields.Create";
        public const string Pages_CompanyData_DataFields_Edit = "Pages.CompanyData.DataFields.Edit";
        public const string Pages_CompanyData_DataFields_Delete = "Pages.CompanyData.DataFields.Delete";

        public const string Pages_CompanyData_DataSources = "Pages.CompanyData.DataSources";
        public const string Pages_CompanyData_DataSources_Create = "Pages.CompanyData.DataSources.Create";
        public const string Pages_CompanyData_DataSources_Edit = "Pages.CompanyData.DataSources.Edit";
        public const string Pages_CompanyData_DataSources_Delete = "Pages.CompanyData.DataSources.Delete";

        public const string Pages_CompanyData_DataUnits = "Pages.CompanyData.DataUnits";
        public const string Pages_CompanyData_DataUnits_Create = "Pages.CompanyData.DataUnits.Create";
        public const string Pages_CompanyData_DataUnits_Edit = "Pages.CompanyData.DataUnits.Edit";
        public const string Pages_CompanyData_DataUnits_Delete = "Pages.CompanyData.DataUnits.Delete";

        public const string Pages_CompanyData_DataCategories = "Pages.CompanyData.DataCategories";
        public const string Pages_CompanyData_DataCategories_Create = "Pages.CompanyData.DataCategories.Create";
        public const string Pages_CompanyData_DataCategories_Edit = "Pages.CompanyData.DataCategories.Edit";
        public const string Pages_CompanyData_DataCategories_Delete = "Pages.CompanyData.DataCategories.Delete";
                                  
        public const string Pages_CompanyData_DataTypes = "Pages.CompanyData.DataTypes";
        public const string Pages_CompanyData_DataTypes_Create = "Pages.CompanyData.DataTypes.Create";
        public const string Pages_CompanyData_DataTypes_Edit = "Pages.CompanyData.DataTypes.Edit";
        public const string Pages_CompanyData_DataTypes_Delete = "Pages.CompanyData.DataTypes.Delete";

        public const string Pages_Template = "Pages.Template";


        #region TENANT-ADMINISTRATION PERMISSIONS
        //public const string Pages_Tenant_Dashboard = "Pages.Tenant.Dashboard";
        public const string Pages_Administration_Tenant_Settings = "Pages.Administration.Tenant.Settings";
        //public const string Pages_Administration_Tenant_SubscriptionManagement = "Pages.Administration.Tenant.SubscriptionManagement";
        #endregion

    }
}
