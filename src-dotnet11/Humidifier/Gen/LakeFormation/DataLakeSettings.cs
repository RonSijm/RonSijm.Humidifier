namespace Humidifier.LakeFormation
{
    using global::System.Collections.Generic;
    using DataLakeSettingsTypes;

    public class DataLakeSettings : Humidifier.Base.BaseResource, IHaveAllowExternalDataFiltering_Boolean, IHaveListOfLakeFormationDataLakeSettingsTypesDataLakePrincipalExternalDataFilteringAllowList, IHaveListOfLakeFormationDataLakeSettingsTypesPrincipalPermissionsCreateTableDefaultPermissions, IHaveMutationType, IHaveStringDictionaryOfParameters, IHaveListOfLakeFormationDataLakeSettingsTypesDataLakePrincipalReadOnlyAdmins, IHaveAllowFullTableExternalDataAccess_Boolean, IHaveListOfLakeFormationDataLakeSettingsTypesDataLakePrincipalAdmins, IHaveListOfLakeFormationDataLakeSettingsTypesPrincipalPermissionsCreateDatabaseDefaultPermissions, IHaveStringListOfAuthorizedSessionTagValueList, IHaveStringListOfTrustedResourceOwners
    {
        public class Attributes
        {
            public static string UniqueId =  "UniqueId" ;
            public static string CatalogId =  "CatalogId" ;
        }

        public override string AWSTypeName { get => AWS.LakeFormation.DataLakeSettings; }
        /// <summary>
        /// AllowExternalDataFiltering
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-allowexternaldatafiltering
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? AllowExternalDataFiltering { get; set; }
        /// <summary>
        /// ExternalDataFilteringAllowList
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-externaldatafilteringallowlist
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: DataLakePrincipal
        /// </summary>
        public Union<IReadOnlyList<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal>, IReadOnlyList<Union<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal, BaseFunction>>, BaseFunction>? ExternalDataFilteringAllowList { get; set; }
        /// <summary>
        /// CreateTableDefaultPermissions
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-createtabledefaultpermissions
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: PrincipalPermissions
        /// </summary>
        public Union<IReadOnlyList<Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions>, IReadOnlyList<Union<Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions, BaseFunction>>, BaseFunction>? CreateTableDefaultPermissions { get; set; }
        /// <summary>
        /// MutationType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-mutationtype
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? MutationType { get; set; }
        /// <summary>
        /// Parameters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-parameters
        /// Required: False
        /// UpdateType: Mutable
        /// Type: Map
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyDictionary<string, string>, IReadOnlyDictionary<string, Union<string, BaseFunction>>, BaseFunction>? Parameters { get; set; }
        /// <summary>
        /// ReadOnlyAdmins
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-readonlyadmins
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: DataLakePrincipal
        /// </summary>
        public Union<IReadOnlyList<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal>, IReadOnlyList<Union<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal, BaseFunction>>, BaseFunction>? ReadOnlyAdmins { get; set; }
        /// <summary>
        /// AllowFullTableExternalDataAccess
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-allowfulltableexternaldataaccess
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Boolean
        /// </summary>
        public Union<bool, BaseFunction>? AllowFullTableExternalDataAccess { get; set; }
        /// <summary>
        /// Admins
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-admins
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: DataLakePrincipal
        /// </summary>
        public Union<IReadOnlyList<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal>, IReadOnlyList<Union<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal, BaseFunction>>, BaseFunction>? Admins { get; set; }
        /// <summary>
        /// CreateDatabaseDefaultPermissions
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-createdatabasedefaultpermissions
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: PrincipalPermissions
        /// </summary>
        public Union<IReadOnlyList<Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions>, IReadOnlyList<Union<Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions, BaseFunction>>, BaseFunction>? CreateDatabaseDefaultPermissions { get; set; }
        /// <summary>
        /// AuthorizedSessionTagValueList
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-authorizedsessiontagvaluelist
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AuthorizedSessionTagValueList { get; set; }
        /// <summary>
        /// TrustedResourceOwners
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-lakeformation-datalakesettings.html#cfn-lakeformation-datalakesettings-trustedresourceowners
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? TrustedResourceOwners { get; set; }
    }

    namespace DataLakeSettingsTypes
    {
        public class DataLakePrincipal : Humidifier.Base.BaseSubResource, IHaveDataLakePrincipalIdentifier
        {
            /// <summary>
            /// DataLakePrincipalIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-lakeformation-datalakesettings-datalakeprincipal.html#cfn-lakeformation-datalakesettings-datalakeprincipal-datalakeprincipalidentifier
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DataLakePrincipalIdentifier { get; set; }
        }

        public class PrincipalPermissions : Humidifier.Base.BaseSubResource, IHaveStringListOfPermissions, IHaveLakeFormationDataLakeSettingsTypesDataLakePrincipalPrincipal
        {
            /// <summary>
            /// Permissions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-lakeformation-datalakesettings-principalpermissions.html#cfn-lakeformation-datalakesettings-principalpermissions-permissions
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Permissions { get; set; }
            /// <summary>
            /// Principal
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-lakeformation-datalakesettings-principalpermissions.html#cfn-lakeformation-datalakesettings-principalpermissions-principal
            /// Required: True
            /// UpdateType: Mutable
            /// Type: DataLakePrincipal
            /// </summary>
            public Union<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal, BaseFunction>? Principal { get; set; }
        }
    }
}