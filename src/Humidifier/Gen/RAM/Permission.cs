namespace Humidifier.RAM
{
    using global::System.Collections.Generic;
    using PermissionTypes;

    public class Permission : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveStatus, IHaveResourceType
    {
        public class Attributes
        {
            public static string Version =  "Version" ;
            public static string PermissionType =  "PermissionType" ;
            public static string Arn =  "Arn" ;
            public static string IsResourceTypeDefault =  "IsResourceTypeDefault" ;
        }

        public override string AWSTypeName { get => AWS.RAM.Permission; }
        /// <summary>
        /// Status
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permission.html#cfn-ram-permission-status
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Status { get; set; }

        /// <summary>
        /// ResourceType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permission.html#cfn-ram-permission-resourcetype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ResourceType { get; set; }
        /// <summary>
        /// PermissionTemplateParameters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permission.html#cfn-ram-permission-permissiontemplateparameters
        /// Required: False
        /// UpdateType: Immutable
        /// Type: List
        /// ItemType: PermissionTemplateParameterDeclaration
        /// </summary>
        public List<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> PermissionTemplateParameters { get; set; }

        /// <summary>
        /// PolicyTemplate
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permission.html#cfn-ram-permission-policytemplate
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        [Required]
        public dynamic PolicyTemplate { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-ram-permission.html#cfn-ram-permission-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace PermissionTypes
    {
        public class PermissionTemplateParameterDeclaration : Humidifier.Base.BaseSubResource, IHaveName, IHaveDescription, IHaveType
        {
            /// <summary>
            /// Type
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-permission-permissiontemplateparameterdeclaration.html#cfn-ram-permission-permissiontemplateparameterdeclaration-type
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Type { get; set; }
            /// <summary>
            /// Description
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-permission-permissiontemplateparameterdeclaration.html#cfn-ram-permission-permissiontemplateparameterdeclaration-description
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Description { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-ram-permission-permissiontemplateparameterdeclaration.html#cfn-ram-permission-permissiontemplateparameterdeclaration-name
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }
    }
}