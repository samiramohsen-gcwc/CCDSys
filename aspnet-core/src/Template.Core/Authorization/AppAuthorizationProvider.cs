using App.Authorization;
using App.Configuration.Startup;
using App.Localization;
using App.MultiTenancy;

namespace Template.Authorization
{
    public class AppAuthorizationProvider : AuthorizationProvider
    {
        private readonly bool _isMultiTenancyEnabled;

        public AppAuthorizationProvider(bool isMultiTenancyEnabled)
        {
            _isMultiTenancyEnabled = isMultiTenancyEnabled;
        }

        public AppAuthorizationProvider(IMultiTenancyConfig multiTenancyConfig)
        {
            _isMultiTenancyEnabled = multiTenancyConfig.IsEnabled;
        }
        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            var pages = context.GetPermissionOrNull(AppPermissions.Pages) ?? context.CreatePermission(AppPermissions.Pages, L("Pages"));

            var administration = pages.CreateChildPermission(AppPermissions.Pages_Administration, L("Administration"));
            var companyData = pages.CreateChildPermission(AppPermissions.Pages_CompanyData, L("CompanyData"));

            var dataCategories = companyData.CreateChildPermission(AppPermissions.Pages_CompanyData_DataCategories, L("DataCategories"));
            dataCategories.CreateChildPermission(AppPermissions.Pages_CompanyData_DataCategories_Create, L("CreatingNewDataCategory"));
            dataCategories.CreateChildPermission(AppPermissions.Pages_CompanyData_DataCategories_Edit, L("EditingDataCategory"));
            dataCategories.CreateChildPermission(AppPermissions.Pages_CompanyData_DataCategories_Delete, L("DeletingDataCategory"));

            var dataUnits = companyData.CreateChildPermission(AppPermissions.Pages_CompanyData_DataUnits, L("DataUnits"));
            dataUnits.CreateChildPermission(AppPermissions.Pages_CompanyData_DataUnits_Create, L("CreatingNewDataUnit"));
            dataUnits.CreateChildPermission(AppPermissions.Pages_CompanyData_DataUnits_Edit, L("EditingDataUnit"));
            dataUnits.CreateChildPermission(AppPermissions.Pages_CompanyData_DataUnits_Delete, L("DeletingDataUnit"));

            var dataTypes = companyData.CreateChildPermission(AppPermissions.Pages_CompanyData_DataTypes, L("DataTypes"));
            dataTypes.CreateChildPermission(AppPermissions.Pages_CompanyData_DataTypes_Create, L("CreatingNewDataType"));
            dataTypes.CreateChildPermission(AppPermissions.Pages_CompanyData_DataTypes_Edit, L("EditingDataType"));
            dataTypes.CreateChildPermission(AppPermissions.Pages_CompanyData_DataTypes_Delete, L("DeletingDataType"));

            var dataSources = companyData.CreateChildPermission(AppPermissions.Pages_CompanyData_DataSources, L("DataSources"));
            dataSources.CreateChildPermission(AppPermissions.Pages_CompanyData_DataSources_Create, L("CreatingNewDataSource"));
            dataSources.CreateChildPermission(AppPermissions.Pages_CompanyData_DataSources_Edit, L("EditingDataSource"));
            dataSources.CreateChildPermission(AppPermissions.Pages_CompanyData_DataSources_Delete, L("DeletingDataSource"));

            var dataFields = companyData.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFields, L("DataFields"));
            dataFields.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFields_Create, L("CreatingNewDataField"));
            dataFields.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFields_Edit, L("EditingDataField"));
            dataFields.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFields_Delete, L("DeletingDataField"));

            var dataFinancialYears = companyData.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFinancialYears, L("DataFinancialYears"));
            dataFinancialYears.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFinancialYears_Create, L("CreatingNewDataFinancialYear"));
            dataFinancialYears.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFinancialYears_Edit, L("EditingDataFinancialYear"));
            dataFinancialYears.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFinancialYears_Delete, L("DeletingDataFinancialYear"));

            var dataFieldRecords = companyData.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFieldRecords, L("DataFieldRecords"));
            dataFieldRecords.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFieldRecords_Create, L("CreatingNewDataFieldRecord"));
            dataFieldRecords.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFieldRecords_Edit, L("EditingDataFieldRecord"));
            dataFieldRecords.CreateChildPermission(AppPermissions.Pages_CompanyData_DataFieldRecords_Delete, L("DeletingDataFieldRecord"));

            var users = administration.CreateChildPermission(AppPermissions.Pages_Administration_Users, L("Users"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Create, L("CreatingNewUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Edit, L("EditingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Delete, L("DeletingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_ChangePermissions, L("ChangingPermissions"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Impersonation, L("LoginForUsers"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Unlock, L("Unlock"));

            var roles = administration.CreateChildPermission(AppPermissions.Pages_Administration_Roles, L("Roles"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Create, L("CreatingNewRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Edit, L("EditingRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Delete, L("DeletingRole"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_AuditLogs, L("AuditLogs"));
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Maintenance, L("Maintenance"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_HangfireDashboard, L("HangfireDashboard"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);

            var tenants = pages.CreateChildPermission(AppPermissions.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Create, L("CreatingNewTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Edit, L("EditingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Delete, L("DeletingTenant"), multiTenancySides: MultiTenancySides.Host);


            //var template = pages.CreateChildPermission(AppPermissions.Pages_Template, L("ViolationsManagement"));


        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, TemplateConsts.LocalizationSourceName);
        }
    }
}
