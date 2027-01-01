namespace Humidifier.InspectorV2
{
    using global::System.Collections.Generic;
    using CodeSecurityIntegrationTypes;

    public class CodeSecurityIntegration : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveType
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string AuthorizationUrl =  "AuthorizationUrl" ;
            public static string LastUpdatedAt =  "LastUpdatedAt" ;
            public static string StatusReason =  "StatusReason" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.InspectorV2.CodeSecurityIntegration; }
        /// <summary>
        /// Type
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-inspectorv2-codesecurityintegration.html#cfn-inspectorv2-codesecurityintegration-type
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Type { get; set; }
        /// <summary>
        /// CreateIntegrationDetails
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-inspectorv2-codesecurityintegration.html#cfn-inspectorv2-codesecurityintegration-createintegrationdetails
        /// Required: False
        /// UpdateType: Immutable
        /// Type: CreateDetails
        /// </summary>
        public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateDetails CreateIntegrationDetails { get; set; }
        /// <summary>
        /// UpdateIntegrationDetails
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-inspectorv2-codesecurityintegration.html#cfn-inspectorv2-codesecurityintegration-updateintegrationdetails
        /// Required: False
        /// UpdateType: Mutable
        /// Type: UpdateDetails
        /// </summary>
        public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateDetails UpdateIntegrationDetails { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-inspectorv2-codesecurityintegration.html#cfn-inspectorv2-codesecurityintegration-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: Map
        /// PrimitiveItemType: String
        /// </summary>
        public Dictionary<string, dynamic> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace CodeSecurityIntegrationTypes
    {
        public class CodeSecurityIntegrationVpcConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// tlsCertificate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration.html#cfn-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration-tlscertificate
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic tlsCertificate { get; set; }
            /// <summary>
            /// securityGroups
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration.html#cfn-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration-securitygroups
            /// Required: False
            /// UpdateType: Immutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic securityGroups { get; set; }
            /// <summary>
            /// codeConnectionsHostArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration.html#cfn-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration-codeconnectionshostarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic codeConnectionsHostArn { get; set; }
            /// <summary>
            /// vpcId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration.html#cfn-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration-vpcid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic vpcId { get; set; }
            /// <summary>
            /// vpcEndpointId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration.html#cfn-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration-vpcendpointid
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic vpcEndpointId { get; set; }
            /// <summary>
            /// subnetIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration.html#cfn-inspectorv2-codesecurityintegration-codesecurityintegrationvpcconfiguration-subnetids
            /// Required: False
            /// UpdateType: Immutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic subnetIds { get; set; }
        }

        public class CreateDetails : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// gitlabSelfManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-createdetails.html#cfn-inspectorv2-codesecurityintegration-createdetails-gitlabselfmanaged
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CreateGitLabSelfManagedIntegrationDetail
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitLabSelfManagedIntegrationDetail gitlabSelfManaged { get; set; }
            /// <summary>
            /// githubEnterprise
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-createdetails.html#cfn-inspectorv2-codesecurityintegration-createdetails-githubenterprise
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CreateGitHubEnterpriseIntegrationDetail
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitHubEnterpriseIntegrationDetail githubEnterprise { get; set; }
        }

        public class CreateGitHubEnterpriseIntegrationDetail : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// instanceUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-creategithubenterpriseintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-creategithubenterpriseintegrationdetail-instanceurl
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic instanceUrl { get; set; }
            /// <summary>
            /// vpcConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-creategithubenterpriseintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-creategithubenterpriseintegrationdetail-vpcconfiguration
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CodeSecurityIntegrationVpcConfiguration
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration vpcConfiguration { get; set; }
        }

        public class CreateGitLabSelfManagedIntegrationDetail : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// accessToken
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-creategitlabselfmanagedintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-creategitlabselfmanagedintegrationdetail-accesstoken
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic accessToken { get; set; }
            /// <summary>
            /// instanceUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-creategitlabselfmanagedintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-creategitlabselfmanagedintegrationdetail-instanceurl
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic instanceUrl { get; set; }
            /// <summary>
            /// vpcConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-creategitlabselfmanagedintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-creategitlabselfmanagedintegrationdetail-vpcconfiguration
            /// Required: False
            /// UpdateType: Immutable
            /// Type: CodeSecurityIntegrationVpcConfiguration
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration vpcConfiguration { get; set; }
        }

        public class GitHubEnterpriseServerAppRegistrationDetail : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// manifestCode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-githubenterpriseserverappregistrationdetail.html#cfn-inspectorv2-codesecurityintegration-githubenterpriseserverappregistrationdetail-manifestcode
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic manifestCode { get; set; }
        }

        public class UpdateDetails : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// gitlabSelfManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updatedetails.html#cfn-inspectorv2-codesecurityintegration-updatedetails-gitlabselfmanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: UpdateGitLabSelfManagedIntegrationDetail
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitLabSelfManagedIntegrationDetail gitlabSelfManaged { get; set; }
            /// <summary>
            /// githubEnterpriseServer
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updatedetails.html#cfn-inspectorv2-codesecurityintegration-updatedetails-githubenterpriseserver
            /// Required: False
            /// UpdateType: Mutable
            /// Type: UpdateGitHubEnterpriseServerIntegrationDetail
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubEnterpriseServerIntegrationDetail githubEnterpriseServer { get; set; }
            /// <summary>
            /// github
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updatedetails.html#cfn-inspectorv2-codesecurityintegration-updatedetails-github
            /// Required: False
            /// UpdateType: Mutable
            /// Type: UpdateGitHubIntegrationDetail
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubIntegrationDetail github { get; set; }
        }

        public class UpdateGitHubEnterpriseServerAppInstallationDetail : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// code
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubenterpriseserverappinstallationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubenterpriseserverappinstallationdetail-code
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic code { get; set; }
            /// <summary>
            /// stateToken
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubenterpriseserverappinstallationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubenterpriseserverappinstallationdetail-statetoken
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic stateToken { get; set; }
            /// <summary>
            /// installationId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubenterpriseserverappinstallationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubenterpriseserverappinstallationdetail-installationid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic installationId { get; set; }
        }

        public class UpdateGitHubEnterpriseServerIntegrationDetail : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// appRegistration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubenterpriseserverintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubenterpriseserverintegrationdetail-appregistration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: GitHubEnterpriseServerAppRegistrationDetail
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.GitHubEnterpriseServerAppRegistrationDetail appRegistration { get; set; }
            /// <summary>
            /// appInstallation
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubenterpriseserverintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubenterpriseserverintegrationdetail-appinstallation
            /// Required: False
            /// UpdateType: Mutable
            /// Type: UpdateGitHubEnterpriseServerAppInstallationDetail
            /// </summary>
            public Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubEnterpriseServerAppInstallationDetail appInstallation { get; set; }
        }

        public class UpdateGitHubIntegrationDetail : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// code
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubintegrationdetail-code
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic code { get; set; }
            /// <summary>
            /// stateToken
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubintegrationdetail-statetoken
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic stateToken { get; set; }
            /// <summary>
            /// installationId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategithubintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-updategithubintegrationdetail-installationid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic installationId { get; set; }
        }

        public class UpdateGitLabSelfManagedIntegrationDetail : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// authCode
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategitlabselfmanagedintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-updategitlabselfmanagedintegrationdetail-authcode
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic authCode { get; set; }
            /// <summary>
            /// stateToken
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-inspectorv2-codesecurityintegration-updategitlabselfmanagedintegrationdetail.html#cfn-inspectorv2-codesecurityintegration-updategitlabselfmanagedintegrationdetail-statetoken
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic stateToken { get; set; }
        }
    }
}